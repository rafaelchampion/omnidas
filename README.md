**[English](README.md)** · **[Português (Brasil)](README.pt-BR.md)**

# Omnidas

**Universal offline media and image converter for Windows 11 with a fast Fluent 2 mini-window, Explorer context-menu integration, CPU-aware parallel batching, curated quality presets, and transparent Pros/Cons trade-off analysis.**

[![Release v1.0.0](https://img.shields.io/badge/release-v1.0.0-blue.svg)](https://github.com/rafaelchampion/omnidas/releases/tag/v1.0.0)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4.svg)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![License: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows%2011%20x64-0078D6.svg)](#installation)

![Omnidas Fluent 2 Converter UI](docs/screenshots/hero.png)

---

## Why Omnidas?

Most file converters either upload your private files to unknown web servers, bury simple tasks under bloated timelines, or convert blindly without telling you what quality or compatibility you are trading off.

**Omnidas v1.0.0** runs **100% locally** on Windows:
- **Zero File Overwrites**: Safe incremental output naming (`photo (1).webp`) protects originals automatically.
- **Native Offline Image Engine**: Powered by `Magick.NET` (Apache 2.0) — converts **PNG, JPG/JPEG, WebP, AVIF, BMP, GIF, TIFF**, and reads **Apple HEIC/HEIF** with zero external binaries.
- **Audio & Video via FFmpeg**: Converts **MP3, Opus, M4A/AAC, WAV, FLAC, OGG, WMA** and **MP4, MKV, WebM, MOV** when `ffmpeg` is available on `PATH`.
- **Smart Diagnostic & Pros/Cons Card**: Explains *why* a conversion behaves the way it does (e.g., alpha flattening on JPG, lossy-to-FLAC caveats) alongside **Fidelity**, **Compression**, and **Compatibility** meters.
- **Curated Quality Presets**: `Balanced`, `BestQuality`, `SmallestSize`, `WhatsAppWeb` (resizes & strips EXIF metadata), and `Lossless`.
- **Explorer Context Menu & Headless CLI**: Launch via right-click in Windows Explorer, pick files interactively in the WinUI 3 app, or script parallel folders from `Omnidas.Cli.exe`.

---

## Installation

### Option 1: Portable Self-Contained Release (`win-x64`) — *Recommended*

1. Download **`Omnidas-v1.0.0-win-x64.zip`** and verify **`SHA256SUMS.txt`** from the [Releases page](https://github.com/rafaelchampion/omnidas/releases/tag/v1.0.0).
2. Extract to any folder (e.g. `C:\Tools\Omnidas`). No `.NET` runtime installation is required.
3. Run **`Omnidas.WinUI.exe`** directly, or register the Windows Explorer right-click menu:

```powershell
.\scripts\register-context-menu.ps1 -Action install -ExePath "C:\Tools\Omnidas\Omnidas.WinUI.exe"
```

*(Optional)* For audio and video transcoding, install [FFmpeg](https://ffmpeg.org/) (`winget install Gyan.FFmpeg`) so `ffmpeg` is available on your `PATH`. Images work out of the box without FFmpeg.

### Option 2: Build from Source

Requires [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`10.0.401` per [`global.json`](global.json)) on Windows 10/11 x64:

```powershell
git clone https://github.com/rafaelchampion/omnidas.git
cd omnidas
dotnet build Omnidas.slnx -c Release
dotnet test Omnidas.slnx -c Release --no-build
```

---

## CLI Usage (`Omnidas.Cli`)

```powershell
# Convert a single PNG image to WebP using the Balanced preset
Omnidas.Cli.exe convert .\photo.png --to webp --preset Balanced

# Convert an entire folder of audio files to MP3 using 6 parallel workers
Omnidas.Cli.exe convert "D:\Recordings" --to mp3 --preset Balanced --threads 6 --recursive

# Inspect supported target formats for an extension
Omnidas.Cli.exe formats --from heic
```

---

## Architecture

Omnidas keeps a shared engine-agnostic core library (`Omnidas.Core`) consumed by both `Omnidas.WinUI` and `Omnidas.Cli`. See **[docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)** and ADRs ([0001](docs/adr/0001-stack-e-motores.md), [0002](docs/adr/0002-motor-imagens.md)) for full details.

```text
Omnidas/
├── src/
│   ├── Omnidas.Core/        # Engines (Magick.NET, FFmpeg), FormatRegistry, PresetCatalog, ConversionAnalyzer, Batch
│   ├── Omnidas.WinUI/       # Fluent 2 WinUI 3 desktop interface & Explorer integration
│   └── Omnidas.Cli/         # Headless batch & single-file CLI
├── tests/
│   └── Omnidas.Core.Tests/  # xUnit unit & integration tests (real image conversions)
├── scripts/
│   └── register-context-menu.ps1
└── docs/
    ├── ARCHITECTURE.md
    ├── adr/
    └── screenshots/hero.png
```

---

## Roadmap (`v1.1+`)

- **Document & Vector Engines**: LibreOffice headless integration (`docx` / `odt` -> `pdf`), SVG rasterization, and archive bundles (`M4`).
- **AI Transcription & GPU Acceleration**: Local Whisper transcription and NVENC/AMF hardware video encoding (`M5`).
- **Multilingual UI**: Full `en-US` and `pt-BR` WinUI localization toggle.

---

## License & Security

- Licensed under **[GNU GPL v3.0](LICENSE)**.
- Image processing powered by [Magick.NET](https://github.com/dlemstra/Magick.NET) (Apache 2.0).
- See **[CHANGELOG.md](CHANGELOG.md)**, **[CONTRIBUTING.md](CONTRIBUTING.md)**, and **[SECURITY.md](SECURITY.md)**.
