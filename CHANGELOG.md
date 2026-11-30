# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2026-11-30

### Added
- **Native Offline Image Engine**: Added `MagickImageEngineAdapter` powered by `Magick.NET-Q8-AnyCPU` (Apache 2.0) supporting PNG, JPG/JPEG, WebP, AVIF, BMP, GIF, TIFF, and read support for Apple HEIC/HEIF with EXIF auto-orientation and alpha-to-white flattening for JPEG/BMP.
- **Preset Catalog**: Added curated presets (`BestQuality`, `Balanced`, `SmallestSize`, `WhatsAppWeb`, `Lossless`) across image, audio, and video formats.
- **Smart Diagnostic Analyzer**: Extended `ConversionAnalyzer` with dynamic **Pros (`+`)**, **Cons (`-`)**, and Fidelity / Compression / Compatibility scores for formats and presets.
- **WinUI 3 Desktop Enhancements**: Added interactive File & Folder pickers when launching standalone, Preset ComboBox, dynamic Pros/Cons panel, and Explorer reveal button.
- **CLI Preset Support**: Added `--preset <profile|id>` flag and image format listings to `Omnidas.Cli`.
- **Unit & Integration Test Suite**: Expanded `Omnidas.Core.Tests` from 4 to 17 passing tests covering real image conversions, presets, analyzer insights, and parallel batches.
- **Portable Self-Contained Release**: Configured self-contained unpackaged `win-x64` `.NET 10` + `WindowsAppSDK 2.6.5` publishing for both `Omnidas.WinUI.exe` and `Omnidas.Cli.exe`.

### Changed
- Standardized repository structure onto `.NET 10` (`global.json` `10.0.401`), root `Omnidas.slnx`, `Directory.Build.props`, and `.editorconfig`.
- Renamed `Omnidas_WinUI` to `Omnidas.WinUI` and removed legacy GUI scaffolding.
- Upgraded `scripts/register-context-menu.ps1` with explicit `-Action install|uninstall` and custom `-ExePath` parameters.
