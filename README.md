# parrot

A minimal dictation daemon for macOS and Windows. Push-to-talk, on-device transcription, text inserted at the cursor.

## Features

- **Push-to-Talk**: Hold a hotkey (e.g. `fn` on macOS or `CapsLock` / `Alt+Space` on Windows), speak, release.
- **On-Device & Fast**: Powered by Whisper models running locally with low latency.
- **Auto Text Injection**: Automatically types or pastes the transcript right where your cursor is blinking.
- **Subtle Visual Feedback**: Minimalist floating overlay indicator showing recording status and live mic audio levels.

---

## 🪟 Windows Version (ParrotWin)

The Windows version is built natively in **C# / .NET 8 (WPF)** using **Whisper.net** for offline transcription and **Win32 Hooks** for global hotkeys.

### Quick Start (Windows)

1. Clone this repository:
   ```cmd
   git clone https://github.com/digimata/parrot.git
   cd parrot
   ```
2. Build and run the Windows solution:
   ```cmd
   dotnet run --project windows/ParrotWin/ParrotWin.csproj
   ```
3. Use `CapsLock` (or your configured hotkey) to hold-to-talk, speak, and release to inject text at the active cursor position.

### Stack (Windows)
- **.NET 8 WPF** — Modern background application with System Tray icon & Floating Overlay.
- **Whisper.net** — Local offline Whisper STT inference via GGML models.
- **NAudio (WASAPI)** — High quality mic capture with automatic 16kHz resampler.
- **Win32 Keyboard Hooks (`SetWindowsHookEx`)** — Low-level global push-to-talk hotkey detection.
- **Clipboard & SendInput (`Ctrl+V`)** — Instant text insertion with automatic clipboard restoration.

---

## 🍎 macOS Version

```sh
curl -fsSL https://digimata.github.io/parrot/install.sh | sh
parrot setup                       # grants mic + accessibility, downloads the model
parrot install --launch-at-login   # optional — runs in the background on login
```

**Requires:** macOS 14+ on Apple Silicon (M1 or newer). Transcription runs on the Apple Neural Engine via CoreML.

### Stack (macOS)
- **Swift** — single SPM executable target
- **WhisperKit** — Whisper inference via CoreML, ANE-accelerated
- **AVAudioEngine** — mic capture
- **CGEventTap** — global hotkey
- **CGEvent** — text injection at cursor

## License

MIT License.
