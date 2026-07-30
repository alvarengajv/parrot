# Parrot for Windows (ParrotWin)

An ultra-minimalist, fast, and local push-to-talk speech dictation app for Windows. Fale e o texto transcrito será digitado automaticamente na posição do seu cursor em qualquer programa.

*Inspirado no projeto original [Parrot para macOS](https://github.com/digimata/parrot).*

---

## ⬇️ Download Direto (.exe)

Clique no botão abaixo para baixar o executável **ParrotWin.exe** (sem precisar de instalação ou descompactação):

[![Download ParrotWin.exe](https://img.shields.io/badge/Download-ParrotWin.exe%20(v1.0.0)-2563EB?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/alvarengajv/parrot/releases/download/v1.0.0/ParrotWin.exe)

> **Como usar:**
> 1. Baixe o arquivo `ParrotWin.exe`.
> 2. Clique duas vezes para executar.
> 3. Pressione e segure **CapsLock** (ou a tecla configurada no ícone da bandeja), fale o que deseja ditar e solte!

---

## ✨ Recursos & Superpowers

- 🎤 **Push-to-Talk Instantâneo**: Segure a tecla de atalho (`CapsLock`, `Alt+Space`, `RightCtrl`, `F12`, `F9`), fale e solte.
- 🔒 **100% Offline & Privado**: Transcrição local executada no seu computador via **Whisper.net** (modelos GGML).
- ☁️ **Modo Híbrido (Opcional)**: Suporte opcional à API OpenAI Whisper nas configurações.
- ⚡ **Injeção de Texto Inteligente**: Cola o texto automaticamente na janela ativa e restaura o conteúdo anterior da sua área de transferência.
- 📜 **Histórico de Ditados**: Painel visual com as últimas 100 transcrições ditadas para consulta ou cópia rápida.
- 🚀 **Inicialização Automática**: Opção de iniciar automaticamente junto com o Windows no System Tray.
- 🎨 **Interface Flutuante**: Indicador visual minimalista em dark mode exibindo o nível do microfone em tempo real.

---

## 🛠️ Compilar do Código Fonte (Devs)

### Requisitos
- Windows 10/11
- .NET 8 SDK

### Execução / Build
```powershell
# Clonar o repositório
git clone -b feat/windows https://github.com/alvarengajv/parrot.git
cd parrot

# Rodar via script de instalação rápida
.\windows\install.ps1
```

Ou via CLI do .NET:
```powershell
dotnet run --project windows/ParrotWin/ParrotWin.csproj
```

---

## 🏗️ Arquitetura (Windows Stack)

- **C# / .NET 8 WPF** — Aplicação nativa de segundo plano com System Tray icon & Floating Overlay.
- **Whisper.net** — Processamento offline do modelo Whisper via GGML.
- **NAudio (WASAPI)** — Captura do microfone com reamostragem em memória para 16kHz 16-bit Mono.
- **Win32 Keyboard Hooks (`SetWindowsHookEx`)** — Detecção global de atalhos em nível de sistema.
- **Clipboard API & SendInput (`Ctrl+V`)** — Injeção rápida de caracteres com suporte a acentuação e emojis.

---

## 📄 Licença e Créditos

Distribuído sob a licença **MIT**.  
Projeto desenvolvido por João Vitor Alvarenga, inspirado no conceito do [Parrot (macOS)](https://github.com/digimata/parrot) criado por digimata.
