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

### ⬇️ Download Direto (Versão Pronta para Windows)

Clique no botão abaixo para baixar o executável pronto em 1 clique:

[![Download para Windows](https://img.shields.io/badge/Download-ParrotWin%20for%20Windows%20(v1.0.0)-2563EB?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/alvarengajv/parrot/releases/download/v1.0.0/ParrotWin-v1.0.0-x64.zip)

> **Como usar:**
> 1. Baixe e extraia o arquivo `ParrotWin-v1.0.0-x64.zip`.
> 2. Execute `ParrotWin.exe`.
> 3. Pressione e segure **CapsLock** (ou a tecla configurada), fale o que deseja ditar e solte!

---

### Quick Start (Devs / Build from Source)

1. Clone this repository branch:
   ```cmd
   git clone -b feat/windows https://github.com/alvarengajv/parrot.git
   cd parrot
   ```
2. Run installer / launcher:
   ```cmd
   .\windows\install.ps1
   ```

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
