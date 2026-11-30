# ADR 0002: Motor de Conversão de Imagens (Magick.NET-Q8-AnyCPU)

- **Status:** Aceito
- **Data:** 2026-11-30
- **Contexto:** O Omnidas v1.0.0 precisa converter imagens locais com alta fidelidade e suporte amplo de formatos modernos (PNG, JPEG, WebP, AVIF, BMP, GIF, TIFF, além de leitura de HEIC) mantendo compatibilidade com publicação self-contained em Windows x64 (`PublishTrimmed=false`) e sem dependências externas obrigatórias de runtime.

## Decisão
Adotar **`Magick.NET-Q8-AnyCPU`** (`15.1.1`) como motor principal de imagens via `MagickImageEngineAdapter : IEngineAdapter`.

## Alternativas Consideradas
1. **SixLabors.ImageSharp**: Excelente biblioteca 100% gerenciada, porém sua licença comercial exige cuidados em contextos mistos/distribuição e não suporta AVIF/HEIC nativamente com a mesma amplitude.
2. **SkiaSharp**: Ótima performance 2D, mas menor foco em transcodificação rica de metadados/formatos fotográficos (AVIF, TIFF multi-página, HEIC).
3. **FFmpeg para imagens**: Já presente no projeto para áudio/vídeo, mas menos ergonômico para controle fino de qualidade WebP/AVIF/TIFF, preservação de transparência e orientação EXIF em memória.

## Consequências
- **Positivas:** Suporte imediato a PNG, JPG/JPEG, WebP, AVIF, BMP, GIF, TIFF e leitura de HEIC em um único pacote Apache 2.0 (`Magick.NET`), sem exigir executáveis externos do usuário para imagens.
- **Negativas:** Aumenta o tamanho do pacote self-contained devido às bibliotecas nativas do ImageMagick (`Magick.Native-Q8-x64.dll`), aceitável para aplicação desktop Windows x64.
