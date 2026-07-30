using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using ParrotWin.Models;
using ParrotWin.Services;
using ParrotWin.UI;

namespace ParrotWin
{
    public partial class App : Application
    {
        private SettingsService _settingsService = null!;
        private HistoryService _historyService = null!;
        private AudioRecorderService _audioRecorder = null!;
        private LocalWhisperService _localWhisper = null!;
        private CloudWhisperService _cloudWhisper = null!;
        private TextInjectorService _textInjector = null!;
        private GlobalHotkeyService _hotkeyService = null!;

        private FloatingOverlayWindow? _overlayWindow;

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            _settingsService = new SettingsService();
            _historyService = new HistoryService();
            _audioRecorder = new AudioRecorderService();
            _localWhisper = new LocalWhisperService();
            _cloudWhisper = new CloudWhisperService();
            _textInjector = new TextInjectorService();
            _hotkeyService = new GlobalHotkeyService();

            // Configura inicialização no Windows se ativada
            if (_settingsService.Current.LaunchAtStartup)
            {
                StartupService.SetLaunchAtStartup(true);
            }

            _audioRecorder.AudioLevelChanged += level =>
            {
                if (_overlayWindow != null && _overlayWindow.IsVisible)
                {
                    _overlayWindow.UpdateAudioLevel(level);
                }
            };

            ConfigureHotkey();

            _hotkeyService.HotkeyPressed += OnHotkeyPressed;
            _hotkeyService.HotkeyReleased += OnHotkeyReleased;
            _hotkeyService.Start();
        }

        private void ConfigureHotkey()
        {
            var hotkey = _settingsService.Current.Hotkey;
            if (hotkey == "AltSpace")
            {
                _hotkeyService.TargetKey = Key.Space;
                _hotkeyService.RequireAlt = true;
            }
            else
            {
                _hotkeyService.RequireAlt = false;
                _hotkeyService.TargetKey = hotkey switch
                {
                    "RightCtrl" => Key.RightCtrl,
                    "F12" => Key.F12,
                    "F9" => Key.F9,
                    _ => Key.Capital
                };
            }
        }

        private void OnHotkeyPressed()
        {
            if (_audioRecorder.IsRecording) return;

            if (_settingsService.Current.PlaySoundEffects)
            {
                SoundEffectService.PlayStartSound();
            }

            if (_settingsService.Current.ShowOverlay)
            {
                Dispatcher.Invoke(() =>
                {
                    _overlayWindow ??= new FloatingOverlayWindow();
                    _overlayWindow.SetRecordingState();
                    _overlayWindow.Show();
                });
            }

            _audioRecorder.StartRecording();
        }

        private async void OnHotkeyReleased()
        {
            if (!_audioRecorder.IsRecording) return;

            if (_settingsService.Current.ShowOverlay && _overlayWindow != null)
            {
                Dispatcher.Invoke(() => _overlayWindow.SetTranscribingState());
            }

            var audioData = await _audioRecorder.StopRecordingAsync();

            if (audioData != null && audioData.Length > 0)
            {
                try
                {
                    string text = string.Empty;
                    var settings = _settingsService.Current;
                    string providerName = settings.Provider == TranscriptionProvider.LocalWhisper ? "Local (Whisper.net)" : "Nuvem (OpenAI)";

                    if (settings.Provider == TranscriptionProvider.LocalWhisper)
                    {
                        text = await _localWhisper.TranscribeAsync(audioData, settings.WhisperModelName, settings.Language);
                    }
                    else
                    {
                        text = await _cloudWhisper.TranscribeAsync(audioData, settings.OpenAiApiKey, settings.OpenAiModel, settings.Language);
                    }

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        // Registra no histórico de transcrições
                        _historyService.AddItem(text, providerName);

                        // Injeta texto na janela ativa
                        await _textInjector.InjectTextAsync(text, settings.RestoreClipboard);

                        if (settings.PlaySoundEffects)
                        {
                            SoundEffectService.PlayStopSound();
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro na transcrição: {ex.Message}");
                }
            }

            if (_overlayWindow != null)
            {
                Dispatcher.Invoke(() => _overlayWindow.Hide());
            }
        }

        private void MenuSettings_Click(object sender, RoutedEventArgs e)
        {
            var win = new SettingsWindow(_settingsService, _historyService);
            win.ShowDialog();
            ConfigureHotkey();
        }

        private void MenuExit_Click(object sender, RoutedEventArgs e)
        {
            Shutdown();
        }

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            _hotkeyService?.Dispose();
            _audioRecorder?.Dispose();
            _overlayWindow?.Close();
        }
    }
}
