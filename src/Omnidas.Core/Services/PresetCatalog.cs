using Omnidas.Core.Models;

namespace Omnidas.Core.Services;

/// <summary>
/// Catálogo oficial de presets curados para áudio, vídeo e imagem.
/// </summary>
public static class PresetCatalog
{
    private static readonly IReadOnlyList<ConversionPreset> Presets = BuildPresets();

    public static IReadOnlyList<ConversionPreset> All => Presets;

    public static IReadOnlyList<ConversionPreset> GetForTarget(string targetExtension, MediaCategory? category = null)
    {
        var ext = NormalizeExt(targetExtension);
        return Presets
            .Where(p => p.TargetExtension.Equals(ext, StringComparison.OrdinalIgnoreCase)
                        || (category.HasValue && p.Category == category.Value && p.TargetExtension == "*"))
            .ToList();
    }

    public static ConversionPreset? FindPreset(string targetExtension, QualityProfile profile)
    {
        var ext = NormalizeExt(targetExtension);
        return Presets.FirstOrDefault(p =>
            p.TargetExtension.Equals(ext, StringComparison.OrdinalIgnoreCase) && p.Profile == profile)
            ?? Presets.FirstOrDefault(p => p.Profile == profile && p.TargetExtension == "*");
    }

    public static ConversionPreset? FindById(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        return Presets.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    private static string NormalizeExt(string ext)
    {
        var clean = (ext ?? string.Empty).Trim().TrimStart('.').ToLowerInvariant();
        return clean switch
        {
            "jpeg" => "jpg",
            "tif" => "tiff",
            _ => clean
        };
    }

    private static IReadOnlyList<ConversionPreset> BuildPresets() =>
    [
        // === IMAGENS ===
        new ConversionPreset(
            Id: "img-webp-balanced",
            Name: "Web Equilibrado (WebP Q84)",
            Description: "Excelente relação entre nitidez visual, transparência e redução de peso.",
            Category: MediaCategory.Image,
            TargetExtension: "webp",
            Profile: QualityProfile.Balanced,
            EngineParameters: new Dictionary<string, string> { ["quality"] = "84" },
            Pros: ["Reduz até 70% em relação a PNG/BMP", "Preserva transparência (alpha)", "Carregamento rápido na web"],
            Cons: ["Leve compressão com perdas (lossy)"],
            QualityScore: 88, SizeScore: 90, CompatibilityScore: 90),

        new ConversionPreset(
            Id: "img-webp-lossless",
            Name: "WebP Sem Perdas (Lossless)",
            Description: "Mantém cada pixel idêntico ao original com compressão moderna.",
            Category: MediaCategory.Image,
            TargetExtension: "webp",
            Profile: QualityProfile.Lossless,
            EngineParameters: new Dictionary<string, string> { ["lossless"] = "true" },
            Pros: ["Fidelidade 100% pixel a pixel", "Menor que PNG em capturas e UI"],
            Cons: ["Arquivo maior que WebP lossy", "Softwares legados podem não abrir"],
            QualityScore: 100, SizeScore: 68, CompatibilityScore: 86),

        new ConversionPreset(
            Id: "img-jpg-best",
            Name: "Fotografia Alta Qualidade (JPG Q94)",
            Description: "Preserva detalhes e gradientes sutis para impressão ou portfólio.",
            Category: MediaCategory.Image,
            TargetExtension: "jpg",
            Profile: QualityProfile.BestQuality,
            EngineParameters: new Dictionary<string, string> { ["quality"] = "94" },
            Pros: ["Compatibilidade universal de 100%", "Ótima preservação de detalhes em fotos"],
            Cons: ["Não suporta transparência (fundo branco)", "Arquivo maior que WebP/AVIF"],
            QualityScore: 93, SizeScore: 62, CompatibilityScore: 100),

        new ConversionPreset(
            Id: "img-jpg-web",
            Name: "Compartilhamento Rápido / WhatsApp (JPG Q80)",
            Description: "Redimensiona imagens acima de 2048px e remove EXIF sensível.",
            Category: MediaCategory.Image,
            TargetExtension: "jpg",
            Profile: QualityProfile.WhatsAppWeb,
            EngineParameters: new Dictionary<string, string>
            {
                ["quality"] = "80",
                ["max_dimension"] = "2048",
                ["strip_metadata"] = "true"
            },
            Pros: ["Remove metadados EXIF/GPS por privacidade", "Envio instantâneo em mensageiros"],
            Cons: ["Reduz resolução acima de 2048px", "Sem canal alpha"],
            QualityScore: 80, SizeScore: 92, CompatibilityScore: 100),

        new ConversionPreset(
            Id: "img-png-lossless",
            Name: "Arquivo Mestre Sem Perdas (PNG)",
            Description: "Ideal para logos, screenshots, ícones e artes com transparência.",
            Category: MediaCategory.Image,
            TargetExtension: "png",
            Profile: QualityProfile.Lossless,
            EngineParameters: new Dictionary<string, string> { ["lossless"] = "true" },
            Pros: ["Sem artefatos em texto e linhas finas", "Suporte total a transparência", "Amplamente aceito"],
            Cons: ["Arquivos grandes para fotografias"],
            QualityScore: 100, SizeScore: 48, CompatibilityScore: 100),

        new ConversionPreset(
            Id: "img-avif-compact",
            Name: "Ultra Compacto (AVIF Q65)",
            Description: "Máxima economia de espaço com codec AV1 de última geração.",
            Category: MediaCategory.Image,
            TargetExtension: "avif",
            Profile: QualityProfile.SmallestSize,
            EngineParameters: new Dictionary<string, string> { ["quality"] = "65", ["strip_metadata"] = "true" },
            Pros: ["Menor tamanho possível mantendo nitidez", "Suporta HDR e transparência"],
            Cons: ["Codificação mais lenta em CPU", "Menor compatibilidade em apps antigos"],
            QualityScore: 86, SizeScore: 98, CompatibilityScore: 72),

        // === ÁUDIO ===
        new ConversionPreset(
            Id: "aud-mp3-balanced",
            Name: "MP3 Equilibrado (192 kbps)",
            Description: "Padrão confiável para players automotivos, celulares e distribuição geral.",
            Category: MediaCategory.Audio,
            TargetExtension: "mp3",
            Profile: QualityProfile.Balanced,
            EngineParameters: new Dictionary<string, string> { ["-c:a"] = "libmp3lame", ["-b:a"] = "192k" },
            Pros: ["Funciona em praticamente qualquer dispositivo", "Bom equilíbrio entre peso e clareza"],
            Cons: ["Inferior a Opus/AAC na mesma taxa de bits"],
            QualityScore: 82, SizeScore: 76, CompatibilityScore: 100),

        new ConversionPreset(
            Id: "aud-mp3-best",
            Name: "MP3 Máxima Qualidade (320 kbps)",
            Description: "Taxa máxima do padrão MP3 para escuta crítica.",
            Category: MediaCategory.Audio,
            TargetExtension: "mp3",
            Profile: QualityProfile.BestQuality,
            EngineParameters: new Dictionary<string, string> { ["-c:a"] = "libmp3lame", ["-b:a"] = "320k" },
            Pros: ["Fidelidade praticamente indistinguível em uso cotidiano", "Compatibilidade universal"],
            Cons: ["Cerca de 65% maior que 192 kbps"],
            QualityScore: 92, SizeScore: 55, CompatibilityScore: 100),

        new ConversionPreset(
            Id: "aud-opus-compact",
            Name: "Opus Eficiente (96 kbps)",
            Description: "Qualidade transparente com fração do tamanho do MP3.",
            Category: MediaCategory.Audio,
            TargetExtension: "opus",
            Profile: QualityProfile.SmallestSize,
            EngineParameters: new Dictionary<string, string> { ["-c:a"] = "libopus", ["-b:a"] = "96k" },
            Pros: ["Excelente eficiência em voz e música", "Arquivo muito compacto"],
            Cons: ["Players muito antigos podem não reproduzir"],
            QualityScore: 88, SizeScore: 96, CompatibilityScore: 78),

        new ConversionPreset(
            Id: "aud-flac-lossless",
            Name: "FLAC Arquivamento (Sem Perdas)",
            Description: "Preserva 100% do áudio original comprimido sem descartar informação.",
            Category: MediaCategory.Audio,
            TargetExtension: "flac",
            Profile: QualityProfile.Lossless,
            EngineParameters: new Dictionary<string, string> { ["-c:a"] = "flac" },
            Pros: ["Zero perda de qualidade", "Metadados completos preservados"],
            Cons: ["Arquivos grandes (3x a 5x maiores que MP3)"],
            QualityScore: 100, SizeScore: 40, CompatibilityScore: 86),

        // === VÍDEO ===
        new ConversionPreset(
            Id: "vid-mp4-balanced",
            Name: "MP4 H.264 Universal (CRF 22)",
            Description: "Ideal para upload, apresentação e reprodução em qualquer navegador/TV.",
            Category: MediaCategory.Video,
            TargetExtension: "mp4",
            Profile: QualityProfile.Balanced,
            EngineParameters: new Dictionary<string, string> { ["-c:v"] = "libx264", ["-crf"] = "22", ["-c:a"] = "aac", ["-b:a"] = "160k" },
            Pros: ["Reproduz em Windows, macOS, Android, iOS e TVs", "Bom controle de bitrate"],
            Cons: ["Re-encoding exige uso moderado de CPU"],
            QualityScore: 88, SizeScore: 78, CompatibilityScore: 99),

        new ConversionPreset(
            Id: "vid-mp4-whatsapp",
            Name: "MP4 Compacto Web / WhatsApp (CRF 28)",
            Description: "Prioriza envio rápido e limite reduzido de megabytes.",
            Category: MediaCategory.Video,
            TargetExtension: "mp4",
            Profile: QualityProfile.WhatsAppWeb,
            EngineParameters: new Dictionary<string, string> { ["-c:v"] = "libx264", ["-crf"] = "28", ["-c:a"] = "aac", ["-b:a"] = "128k" },
            Pros: ["Redução expressiva no tamanho final", "Rápido para compartilhar"],
            Cons: ["Perda perceptível em cenas com muito movimento"],
            QualityScore: 74, SizeScore: 93, CompatibilityScore: 99)
    ];
}
