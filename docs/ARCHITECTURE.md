# Architecture — Omnidas v1.0.0

Omnidas is structured around a lightweight core conversion orchestration library (`Omnidas.Core`), paired with two equal first-class entrypoints: a Windows 11 **WinUI 3** desktop interface (`Omnidas.WinUI`) and a cross-scriptable **CLI** (`Omnidas.Cli`).

## System Overview

```mermaid
flowchart LR
    User["Explorer Context Menu / Desktop / CLI"] --> UI["Omnidas.WinUI\n(Fluent 2 Mini-Window)"]
    User --> CLI["Omnidas.Cli\n(omnidas convert / formats)"]

    UI --> Batch["BatchConversionManager\n(CPU-aware Parallelism)"]
    CLI --> Batch
    UI --> Analyzer["ConversionAnalyzer\n(Pros, Cons, Scores)"]
    CLI --> Analyzer

    Batch --> Manager["ConversionManager\n(Safe Output Paths & Routing)"]
    Manager --> Registry["FormatRegistry\n& PresetCatalog"]
    Manager --> Magick["MagickImageEngineAdapter\n(ImageMagick / Magick.NET)"]
    Manager --> FFmpeg["FFmpegAdapter\n(External FFmpeg CLI)"]
```

## Module Responsibilities

- **`src/Omnidas.Core`** (`net10.0`)
  - **Models (`FormatDefinition`, `ConversionPreset`)**: Describes media categories (`Image`, `Audio`, `Video`), read/write capabilities, quality profiles (`BestQuality`, `Balanced`, `SmallestSize`, `WhatsAppWeb`, `Lossless`), and precomputed impact scores.
  - **Services (`FormatRegistry`, `PresetCatalog`, `ConversionAnalyzer`, `ConversionManager`, `BatchConversionManager`)**: Resolves valid conversion targets, prevents file overwrites via safe incrementing output suffixes (`file (1).ext`), computes trade-offs (`Pros`, `Cons`, `QualityScore`, `SizeScore`, `CompatibilityScore`), and throttles CPU thread pools based on processor count.
  - **Engines (`MagickImageEngineAdapter`, `FFmpegAdapter`)**: Implements `IEngineAdapter`. `MagickImageEngineAdapter` handles PNG, JPEG, WebP, AVIF, BMP, GIF, TIFF, and HEIC (read) natively offline with zero external runtime binaries; `FFmpegAdapter` handles audio and video transcoding when `ffmpeg` is available on `PATH`.
- **`src/Omnidas.WinUI`** (`net10.0-windows10.0.26100.0`)
  - Receives file/folder paths via Windows Explorer context menu (`scripts/register-context-menu.ps1`) or interactive WinRT `FileOpenPicker` / `FolderPicker`.
  - Dynamically renders target format pills, curated `PresetCatalog` options, live Pros/Cons bullets, Fidelity/Compression/Compatibility bars, and one-click *Open in Explorer*.
- **`src/Omnidas.Cli`** (`net10.0`)
  - Headless scriptable interface supporting single files, recursive batch folders, `--preset <profile>`, and `--threads <N>`.
- **`tests/Omnidas.Core.Tests`** (`xUnit`)
  - Covers format registry discovery, HEIC read-only constraints, analyzer warnings, safe filename conflict handling, preset lookups, single-file `Magick.NET` conversions on real generated images, and parallel batch conversions.

## Architecture Decision Records
- [ADR 0001 — Stack and Engines](adr/0001-stack-e-motores.md)
- [ADR 0002 — Image Engine (Magick.NET)](adr/0002-motor-imagens.md)
