# Parrot for Windows (ParrotWin)

An ultra-minimalist, fast, and local push-to-talk speech dictation app for Windows. Speak and the transcribed text will be automatically typed at your cursor position in any application.

*Inspired by the original [Parrot for macOS](https://github.com/digimata/parrot) project.*

---

## ⬇️ Direct Download (.exe)

Click the button below to download the ready-to-run **ParrotWin.exe** (no installation or extraction required):

[![Download ParrotWin.exe](https://img.shields.io/badge/Download-ParrotWin.exe%20(v1.0.0)-2563EB?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/alvarengajv/parrot/releases/download/v1.0.0/ParrotWin.exe)

> **How to use:**
> 1. Download `ParrotWin.exe`.
> 2. Double-click to run.
> 3. Press and hold **CapsLock** (or your configured hotkey in the tray menu), speak, and release to dictate!

---

## ✨ Features & Superpowers

- 🎤 **Instant Push-to-Talk**: Hold a hotkey (`CapsLock`, `Alt+Space`, `RightCtrl`, `F12`, `F9`), speak, and release.
- 🔒 **100% Offline & Private**: Local transcription powered on-device via **Whisper.net** (GGML models).
- ☁️ **Hybrid Mode (Optional)**: Optional support for OpenAI Whisper API in settings.
- ⚡ **Smart Text Injection**: Pastes text automatically at the active cursor and restores previous clipboard contents.
- 📜 **Dictation History**: Visual history panel featuring your last 100 transcriptions for quick reference or copying.
- 🚀 **Launch at Startup**: Option to automatically start minimized in the System Tray on Windows boot.
- 🎨 **Floating Visual Overlay**: Minimalist dark-mode overlay showing real-time microphone volume levels.

---

## 🛠️ Build from Source (Devs)

### Requirements
- Windows 10/11
- .NET 8 SDK

### Execution / Build
```powershell
# Clone the repository
git clone -b feat/windows https://github.com/alvarengajv/parrot.git
cd parrot

# Run via quick installation script
.\windows\install.ps1
```

Or via .NET CLI:
```powershell
dotnet run --project windows/ParrotWin/ParrotWin.csproj
```

---

## 🏗️ Architecture (Windows Stack)

- **C# / .NET 8 WPF** — Native background application with System Tray icon & Floating Overlay.
- **Whisper.net** — Local offline Whisper model processing via GGML.
- **NAudio (WASAPI)** — High quality mic capture with automatic 16kHz resampler.
- **Win32 Keyboard Hooks (`SetWindowsHookEx`)** — Low-level global push-to-talk hotkey detection.
- **Clipboard API & SendInput (`Ctrl+V`)** — Instant text insertion with Unicode and emoji support.

---

## 📄 License & Credits

Distributed under the **MIT License**.  
Developed by João Vitor Alvarenga, inspired by the original [Parrot (macOS)](https://github.com/digimata/parrot) created by digimata.
