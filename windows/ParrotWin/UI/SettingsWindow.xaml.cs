using System;
using System.Windows;
using System.Windows.Controls;
using ParrotWin.Models;
using ParrotWin.Services;

namespace ParrotWin.UI
{
    public partial class SettingsWindow : Window
    {
        private readonly SettingsService _settingsService;
        private readonly HistoryService _historyService;

        public SettingsWindow(SettingsService settingsService, HistoryService historyService)
        {
            InitializeComponent();
            _settingsService = settingsService;
            _historyService = historyService;
            
            HistoryListBox.ItemsSource = _historyService.Items;
            LoadSettingsIntoUi();
        }

        private void LoadSettingsIntoUi()
        {
            var s = _settingsService.Current;
            ProviderCombo.SelectedIndex = s.Provider == TranscriptionProvider.LocalWhisper ? 0 : 1;
            WhisperModelCombo.SelectedIndex = s.WhisperModelName.Contains("tiny") ? 1 : 0;
            OpenAiKeyBox.Password = s.OpenAiApiKey;

            LanguageCombo.SelectedIndex = s.Language switch
            {
                "pt" => 0,
                "en" => 1,
                _ => 2
            };

            HotkeyCombo.SelectedIndex = s.Hotkey switch
            {
                "RightCtrl" => 1,
                "AltSpace" => 2,
                "F12" => 3,
                "F9" => 4,
                _ => 0
            };

            LaunchAtStartupCheck.IsChecked = StartupService.IsLaunchAtStartupEnabled();
            PlaySoundCheck.IsChecked = s.PlaySoundEffects;
            ShowOverlayCheck.IsChecked = s.ShowOverlay;
            RestoreClipboardCheck.IsChecked = s.RestoreClipboard;

            UpdateProviderVisibility();
        }

        private void ProviderCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProviderVisibility();
        }

        private void UpdateProviderVisibility()
        {
            if (LocalModelPanel == null || OpenAiKeyPanel == null) return;

            bool isLocal = ProviderCombo.SelectedIndex == 0;
            LocalModelPanel.Visibility = isLocal ? Visibility.Visible : Visibility.Collapsed;
            OpenAiKeyPanel.Visibility = isLocal ? Visibility.Collapsed : Visibility.Visible;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            var s = _settingsService.Current;

            s.Provider = ProviderCombo.SelectedIndex == 0 ? TranscriptionProvider.LocalWhisper : TranscriptionProvider.OpenAiApi;
            s.WhisperModelName = WhisperModelCombo.SelectedIndex == 1 ? "ggml-tiny.bin" : "ggml-base.bin";
            s.OpenAiApiKey = OpenAiKeyBox.Password;

            s.Language = LanguageCombo.SelectedIndex switch
            {
                0 => "pt",
                1 => "en",
                _ => "auto"
            };

            s.Hotkey = HotkeyCombo.SelectedIndex switch
            {
                1 => "RightCtrl",
                2 => "AltSpace",
                3 => "F12",
                4 => "F9",
                _ => "CapsLock"
            };

            bool launchAtStartup = LaunchAtStartupCheck.IsChecked == true;
            s.LaunchAtStartup = launchAtStartup;
            StartupService.SetLaunchAtStartup(launchAtStartup);

            s.PlaySoundEffects = PlaySoundCheck.IsChecked == true;
            s.ShowOverlay = ShowOverlayCheck.IsChecked == true;
            s.RestoreClipboard = RestoreClipboardCheck.IsChecked == true;

            _settingsService.Save();
            MessageBox.Show("Configurações salvas com sucesso!", "Parrot", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }

        private void CopyHistory_Click(object sender, RoutedEventArgs e)
        {
            if (HistoryListBox.SelectedItem is DictationHistoryItem item)
            {
                Clipboard.SetText(item.Text);
                MessageBox.Show("Texto copiado para a área de transferência!", "Parrot", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ClearHistory_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Deseja realmente limpar todo o histórico de ditados?", "Parrot", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _historyService.Clear();
            }
        }
    }
}
