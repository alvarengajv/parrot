namespace ParrotWin.Models
{
    public enum TranscriptionProvider
    {
        LocalWhisper,
        OpenAiApi
    }

    public enum HotkeyMode
    {
        HoldToTalk,
        Toggle,
        Both
    }

    public class AppSettings
    {
        public TranscriptionProvider Provider { get; set; } = TranscriptionProvider.LocalWhisper;
        public string OpenAiApiKey { get; set; } = string.Empty;
        public string OpenAiModel { get; set; } = "whisper-1";
        
        public string WhisperModelName { get; set; } = "ggml-base.bin";
        public string Language { get; set; } = "pt"; // "pt", "en", "auto"

        public string Hotkey { get; set; } = "CapsLock"; // Tecla personalizada (ex: CapsLock, Space, D)
        public string HotkeyModifiers { get; set; } = "None"; // "None", "Alt", "Control", "Shift", "Control, Alt"
        public HotkeyMode HotkeyMode { get; set; } = HotkeyMode.Both;

        public bool LaunchAtStartup { get; set; } = false;
        public bool PlaySoundEffects { get; set; } = true;
        public bool ShowOverlay { get; set; } = true;
        public bool RestoreClipboard { get; set; } = true;
    }
}
