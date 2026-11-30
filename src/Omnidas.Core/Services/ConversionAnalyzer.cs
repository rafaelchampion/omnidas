using Omnidas.Core.Models;

namespace Omnidas.Core.Services;

public record ConversionInsight(
    string Summary,
    string Explanation,
    bool IsHeavyReencoding,
    int RecommendedConcurrency,
    IReadOnlyList<string> Pros,
    IReadOnlyList<string> Cons,
    int QualityScore,
    int SizeScore,
    int CompatibilityScore
);

public class ConversionAnalyzer
{
    public ConversionInsight Analyze(
        string sourceExtension,
        string targetExtension,
        int fileCount,
        ConversionPreset? preset = null)
    {
        var src = NormalizeExt(sourceExtension);
        var dst = NormalizeExt(targetExtension);

        var cpuCount = Environment.ProcessorCount;
        var defaultConcurrency = Math.Clamp(cpuCount > 4 ? cpuCount - 2 : cpuCount - 1, 2, 8);

        if (preset is not null && preset.Pros is { Count: > 0 })
        {
            var isHeavy = dst is "mp4" or "webm" or "mkv" or "mov" or "avif" or "mp3";
            return new ConversionInsight(
                Summary: $"{preset.Name} (.{src} → .{dst})",
                Explanation: $"{preset.Description} Lote configurado para {fileCount} arquivo(s) usando até {defaultConcurrency} núcleos.",
                IsHeavyReencoding: isHeavy,
                RecommendedConcurrency: defaultConcurrency,
                Pros: preset.Pros,
                Cons: preset.Cons ?? [],
                QualityScore: preset.QualityScore,
                SizeScore: preset.SizeScore,
                CompatibilityScore: preset.CompatibilityScore
            );
        }

        // Imagens
        if (dst is "webp" or "avif" or "png" or "jpg" or "bmp" or "gif" or "tiff")
        {
            return AnalyzeImage(src, dst, defaultConcurrency);
        }

        // Áudio
        if (dst is "mp3" or "opus" or "m4a" or "flac" or "wav" or "ogg" or "wma")
        {
            return AnalyzeAudio(src, dst, defaultConcurrency);
        }

        // Vídeo
        if (dst is "mp4" or "mkv" or "webm" or "mov")
        {
            return AnalyzeVideo(src, dst, defaultConcurrency);
        }

        return new ConversionInsight(
            Summary: $"Conversão padrão de .{src} para .{dst}",
            Explanation: $"Processamento paralelo otimizado para {fileCount} arquivo(s) ({defaultConcurrency} tarefas simultâneas).",
            IsHeavyReencoding: false,
            RecommendedConcurrency: defaultConcurrency,
            Pros: ["Execução 100% local e offline", "Nome de saída seguro sem sobrescrever o original"],
            Cons: ["Perfil padrão aplicado sem ajustes específicos"],
            QualityScore: 80,
            SizeScore: 75,
            CompatibilityScore: 85
        );
    }

    private static ConversionInsight AnalyzeImage(string src, string dst, int concurrency)
    {
        var losesAlpha = src is "png" or "webp" or "gif" or "avif" && dst is "jpg" or "bmp";
        var cons = new List<string>();
        if (losesAlpha)
            cons.Add("Transparência será achatada para fundo branco sólido");

        return dst switch
        {
            "webp" => new ConversionInsight(
                Summary: $"Otimização WebP de .{src} com alta eficiência",
                Explanation: "Imagem processada nativamente via Magick.NET com preservação de transparência e orientação EXIF.",
                IsHeavyReencoding: false,
                RecommendedConcurrency: concurrency,
                Pros: ["Redução expressiva de tamanho mantendo nitidez", "Preserva transparência alpha", "Ideal para web e apps modernos"],
                Cons: cons.Count > 0 ? cons : ["Compressão com perdas sutis no perfil padrão"],
                QualityScore: 88, SizeScore: 90, CompatibilityScore: 90),

            "avif" => new ConversionInsight(
                Summary: $"Compressão AVIF AV1 de .{src}",
                Explanation: "Codificação moderna AV1 de imagem estática para máxima economia de armazenamento.",
                IsHeavyReencoding: true,
                RecommendedConcurrency: Math.Clamp(concurrency, 2, 4),
                Pros: ["Menor arquivo entre todos os formatos modernos", "Suporta transparência e alta profundidade"],
                Cons: [..cons, "Codificação ligeiramente mais lenta", "Compatibilidade menor em visualizadores antigos"],
                QualityScore: 87, SizeScore: 98, CompatibilityScore: 72),

            "png" => new ConversionInsight(
                Summary: $"Preservação Lossless PNG de .{src}",
                Explanation: "Recodificação sem perdas ideal para interfaces, documentos escaneados e transparência.",
                IsHeavyReencoding: false,
                RecommendedConcurrency: concurrency,
                Pros: ["Zero perda de qualidade visual", "Preserva transparência completa", "Compatibilidade universal"],
                Cons: ["Arquivo consideravelmente maior para fotografias"],
                QualityScore: 100, SizeScore: 48, CompatibilityScore: 100),

            "jpg" => new ConversionInsight(
                Summary: $"Conversão JPEG Universal de .{src}",
                Explanation: "Gera arquivo JPEG padrão altamente compatível para compartilhamento, fotos e impressão.",
                IsHeavyReencoding: false,
                RecommendedConcurrency: concurrency,
                Pros: ["Compatibilidade praticamente total (100%)", "Bom compromisso de peso em fotografias"],
                Cons: cons.Count > 0 ? cons : ["Não suporta transparência", "Compressão com perdas em re-edições"],
                QualityScore: 85, SizeScore: 80, CompatibilityScore: 100),

            _ => new ConversionInsight(
                Summary: $"Conversão de Imagem (.{src} → .{dst})",
                Explanation: $"Processamento direto em memória via Magick.NET usando até {concurrency} núcleos.",
                IsHeavyReencoding: false,
                RecommendedConcurrency: concurrency,
                Pros: ["Processamento local imediato sem FFmpeg externo", "Preserva orientação automática EXIF"],
                Cons: cons.Count > 0 ? cons : ["Formato específico para fluxos dedicados"],
                QualityScore: 85, SizeScore: 65, CompatibilityScore: 82)
        };
    }

    private static ConversionInsight AnalyzeAudio(string src, string dst, int concurrency)
    {
        var lossyToLossless = src is "mp3" or "ogg" or "wma" or "m4a" && dst is "flac" or "wav";
        return dst switch
        {
            "mp3" => new ConversionInsight(
                Summary: "Re-encoding acústico de alta fidelidade (LAME MP3 192kbps)",
                Explanation: $"Decodifica .{src} e aplica modelo psicoacústico MP3 quadro a quadro em até {concurrency} threads simultâneas.",
                IsHeavyReencoding: true,
                RecommendedConcurrency: concurrency,
                Pros: ["Reprodução garantida em qualquer aparelho ou carro", "Taxa de 192 kbps equilibrada para uso diário"],
                Cons: ["Perda irreversível de frequências descartadas", "Menos eficiente que Opus na mesma taxa"],
                QualityScore: 82, SizeScore: 76, CompatibilityScore: 100),

            "opus" => new ConversionInsight(
                Summary: $"Transcodificação Opus eficiente de .{src}",
                Explanation: "Codec aberto moderno otimizado para baixa taxa de bits mantendo clareza acústica.",
                IsHeavyReencoding: true,
                RecommendedConcurrency: concurrency,
                Pros: ["Qualidade superior por kilobyte frente ao MP3", "Ótimo para voz, podcasts e acervos compactos"],
                Cons: ["Menor suporte nativo em aparelhos automotivos antigos"],
                QualityScore: 89, SizeScore: 95, CompatibilityScore: 78),

            "flac" or "wav" => new ConversionInsight(
                Summary: $"Saída sem perdas (.{dst.ToUpperInvariant()})",
                Explanation: lossyToLossless
                    ? $"Atenção: converter de .{src} (com perdas) para .{dst} não recupera áudio já descartado, apenas preserva o estado atual sem novas perdas."
                    : "Preserva 100% da forma de onda original para edição ou arquivamento.",
                IsHeavyReencoding: false,
                RecommendedConcurrency: concurrency,
                Pros: ["Nenhuma perda adicional na decodificação", "Ideal para edição e arquivamento mestre"],
                Cons: lossyToLossless
                    ? ["Não restaura qualidade de origem com perdas", "Aumento expressivo de espaço em disco"]
                    : ["Arquivos grandes em comparação com MP3/Opus"],
                QualityScore: lossyToLossless ? 78 : 100, SizeScore: 40, CompatibilityScore: 88),

            _ => new ConversionInsight(
                Summary: $"Conversão de Áudio (.{src} → .{dst})",
                Explanation: $"Transcodificação local via FFmpeg usando {concurrency} núcleos.",
                IsHeavyReencoding: true,
                RecommendedConcurrency: concurrency,
                Pros: ["Execução paralela em lote", "Preserva faixas e taxa de amostragem padrão"],
                Cons: ["Re-encoding com perdas dependente do bitrate escolhido"],
                QualityScore: 84, SizeScore: 80, CompatibilityScore: 86)
        };
    }

    private static ConversionInsight AnalyzeVideo(string src, string dst, int concurrency)
    {
        return dst switch
        {
            "mp4" => new ConversionInsight(
                Summary: $"Empacotamento / Re-encoding Universal MP4 de .{src}",
                Explanation: "Gera vídeo compatível com navegadores, celulares e editores.",
                IsHeavyReencoding: true,
                RecommendedConcurrency: Math.Clamp(concurrency, 1, 3),
                Pros: ["Compatibilidade universal (H.264/AAC)", "Streaming rápido em players web"],
                Cons: ["Uso intenso de CPU durante recodificação de vídeo"],
                QualityScore: 88, SizeScore: 78, CompatibilityScore: 99),

            "webm" => new ConversionInsight(
                Summary: $"Conversão WebM aberta de .{src}",
                Explanation: "Focado em publicação web livre de royalties.",
                IsHeavyReencoding: true,
                RecommendedConcurrency: Math.Clamp(concurrency, 1, 2),
                Pros: ["Formato aberto para web moderna", "Boa compressão em cenas estáticas"],
                Cons: ["Codificação mais lenta", "Suporte reduzido em players legados"],
                QualityScore: 85, SizeScore: 86, CompatibilityScore: 80),

            _ => new ConversionInsight(
                Summary: $"Conversão de Vídeo (.{src} → .{dst})",
                Explanation: "Processamento paralelo limitado para preservar responsividade da GPU/CPU.",
                IsHeavyReencoding: true,
                RecommendedConcurrency: Math.Clamp(concurrency, 1, 3),
                Pros: ["Mantém flexibilidade de faixas no contêiner"],
                Cons: ["Consumo elevado de CPU/memória para vídeos longos"],
                QualityScore: 86, SizeScore: 74, CompatibilityScore: 85)
        };
    }

    private static string NormalizeExt(string ext)
    {
        var clean = (ext ?? string.Empty).Trim().TrimStart('.').ToLowerInvariant();
        return clean switch
        {
            "jpeg" => "jpg",
            "tif" => "tiff",
            "heif" => "heic",
            _ => clean
        };
    }
}
