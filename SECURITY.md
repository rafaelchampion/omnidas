# Security Policy

## Supported Versions

| Version | Supported |
| :--- | :--- |
| `1.0.x` | Yes |
| `< 1.0.0` | No |

## Threat Model & Local Execution Guarantees

Omnidas runs **100% locally and offline**:
- No telemetry, crash uploaders, cloud uploads, or remote conversion endpoints.
- Safe non-destructive output naming prevents accidental overwrites of source files.
- `ProcessStartInfo` / `FFmpegAdapter` avoids shell execution (`UseShellExecute = false`).
- `scripts/register-context-menu.ps1` writes only under `HKCU:\Software\Classes` (per-user scope, no system-wide admin privileges required).

## Reporting a Vulnerability

Please report security issues privately via [GitHub Security Advisories](https://github.com/rafaelchampion/omnidas/security/advisories/new) instead of opening a public issue. Include steps to reproduce and affected version details.
