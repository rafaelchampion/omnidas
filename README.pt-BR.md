**[English](README.md)** · **[Português (Brasil)](README.pt-BR.md)**

# Omnidas

**Conversor universal offline de imagens, áudio e vídeo para Windows 11 com interface Fluent 2 rápida, integração ao menu de contexto do Explorer, conversão em lote paralela, presets curados e painel transparente de Prós e Contras.**

[![Release v1.0.0](https://img.shields.io/badge/release-v1.0.0-blue.svg)](https://github.com/rafaelchampion/omnidas/releases/tag/v1.0.0)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4.svg)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![Licença: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg)](LICENSE)
[![Plataforma](https://img.shields.io/badge/platform-Windows%2011%20x64-0078D6.svg)](#instala%C3%A7%C3%A3o)

![Interface WinUI 3 do Omnidas](docs/screenshots/hero.png)

---

## Por que o Omnidas?

Grande parte dos conversores envia arquivos privados para servidores desconhecidos, complica tarefas simples em editores pesados ou converte sem explicar o impacto na qualidade e compatibilidade.

O **Omnidas v1.0.0** executa **100% localmente** no Windows:
- **Zero Sobrescrita**: Nomenclatura incremental segura (`foto (1).webp`) protege automaticamente os arquivos originais.
- **Motor Nativo Offline de Imagens**: Baseado em `Magick.NET` (Apache 2.0) — converte **PNG, JPG/JPEG, WebP, AVIF, BMP, GIF, TIFF** e lê **HEIC/HEIF** da Apple sem depender de binários externos.
- **Áudio e Vídeo via FFmpeg**: Converte **MP3, Opus, M4A/AAC, WAV, FLAC, OGG, WMA** e **MP4, MKV, WebM, MOV** quando o `ffmpeg` está no `PATH`.
- **Diagnóstico Inteligente e Prós/Contras**: Explica o comportamento da conversão (como achatamento de transparência em JPG ou limites de lossless) junto a medidores de **Fidelidade**, **Compactação** e **Compatibilidade**.
- **Perfis de Qualidade Curados**: `Balanced`, `BestQuality`, `SmallestSize`, `WhatsAppWeb` (redimensiona e remove EXIF sensível) e `Lossless`.
- **Menu de Contexto e CLI**: Abra pelo botão direito no Explorer, escolha arquivos/pastas direto na janela Fluent 2 ou automatize lotes pela `Omnidas.Cli.exe`.

---

## Instalação

### Opção 1: Release Portátil Self-Contained (`win-x64`) — *Recomendado*

1. Baixe **`Omnidas-v1.0.0-win-x64.zip`** e confira **`SHA256SUMS.txt`** na [página de Releases](https://github.com/rafaelchampion/omnidas/releases/tag/v1.0.0).
2. Extraia para qualquer pasta (ex.: `C:\Tools\Omnidas`). Não exige instalação prévia do runtime `.NET`.
3. Execute **`Omnidas.WinUI.exe`** diretamente ou registre no menu de contexto do Explorer:

```powershell
.\scripts\register-context-menu.ps1 -Action install -ExePath "C:\Tools\Omnidas\Omnidas.WinUI.exe"
```

*(Opcional)* Para transcodificação de áudio e vídeo, instale o [FFmpeg](https://ffmpeg.org/) (`winget install Gyan.FFmpeg`) para disponibilizar `ffmpeg` no `PATH`. Imagens funcionam nativamente sem FFmpeg.

### Opção 2: Compilar do Código-Fonte

Requer [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`10.0.401` conforme [`global.json`](global.json)) no Windows 10/11 x64:

```powershell
git clone https://github.com/rafaelchampion/omnidas.git
cd omnidas
dotnet build Omnidas.slnx -c Release
dotnet test Omnidas.slnx -c Release --no-build
```

---

## Uso via CLI (`Omnidas.Cli`)

```powershell
# Converter uma imagem PNG para WebP usando o preset Balanced
Omnidas.Cli.exe convert .\foto.png --to webp --preset Balanced

# Converter uma pasta de áudios para MP3 em paralelo com 6 threads
Omnidas.Cli.exe convert "D:\Gravacoes" --to mp3 --preset Balanced --threads 6 --recursive

# Listar destinos suportados para uma extensão
Omnidas.Cli.exe formats --from heic
```

---

## Arquitetura

O Omnidas compartilha a biblioteca `Omnidas.Core` entre `Omnidas.WinUI` e `Omnidas.Cli`. Consulte **[docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)** e os ADRs ([0001](docs/adr/0001-stack-e-motores.md), [0002](docs/adr/0002-motor-imagens.md)) para detalhes completos.

---

## Roadmap (`v1.1+`)

- **Documentos e Vetores**: Integração LibreOffice headless (`docx` / `odt` -> `pdf`), rasterização SVG e compactação em pacotes (`M4`).
- **Transcrição IA e Aceleração por GPU**: Whisper local e codificação NVENC/AMF (`M5`).
- **Interface Bilíngue**: Seletor de idioma `pt-BR` / `en-US` na UI WinUI 3.

---

## Licença e Segurança

- Licenciado sob **[GNU GPL v3.0](LICENSE)**.
- Processamento de imagens com [Magick.NET](https://github.com/dlemstra/Magick.NET) (Apache 2.0).
- Consulte **[CHANGELOG.md](CHANGELOG.md)**, **[CONTRIBUTING.md](CONTRIBUTING.md)** e **[SECURITY.md](SECURITY.md)**.
