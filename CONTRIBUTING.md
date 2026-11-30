# Contributing to Omnidas

Thank you for helping improve **Omnidas**!

## Development Prerequisites

- Windows 10 (1809+) or Windows 11 (x64)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) matching [`global.json`](global.json) (`10.0.401`)
- Visual Studio 2022/2026 or Windows App SDK build tooling for `Omnidas.WinUI`
- *(Optional)* `ffmpeg` on `PATH` for audio and video transcoding tests/usage

## Branch & PR Workflow

1. Check open issues or create one describing the bug/feature.
2. Branch off `dsv` using `feature/issue-<ID>-<short-name>`.
3. Follow code conventions defined in [`.editorconfig`](.editorconfig) and [`Directory.Build.props`](Directory.Build.props).
4. Keep commits atomic (`feat:`, `fix:`, `docs:`, `test:`).
5. Ensure zero warnings and all tests pass in `Release` mode before submitting:

```powershell
dotnet build Omnidas.slnx -c Release
dotnet test Omnidas.slnx -c Release --no-build
```

## Documentation Integrity

When adding new formats or engines:
- Add an ADR under `docs/adr/` if introducing a new external engine dependency.
- Register capabilities accurately in `FormatRegistry` and `ConversionAnalyzer`.
- Update tests in `tests/Omnidas.Core.Tests/`.
