using System.Globalization;
using ImageMagick;
using Omnidas.Core.Interfaces;
using Omnidas.Core.Models;

namespace Omnidas.Core.Engines;

/// <summary>
/// Adaptador de conversão de imagens baseado em Magick.NET (ImageMagick).
/// Suporta conversão em memória/arquivo sem dependência de binários externos.
/// </summary>
public class MagickImageEngineAdapter : IEngineAdapter
{
    private static readonly HashSet<string> SupportedReadExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        "png", "jpg", "jpeg", "webp", "bmp", "gif", "tiff", "tif", "avif", "heic", "heif"
    };

    private static readonly HashSet<string> SupportedWriteExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        "png", "jpg", "jpeg", "webp", "bmp", "gif", "tiff", "tif", "avif"
    };

    public string EngineName => "Magick.NET (ImageMagick)";

    public bool IsAvailable() => true;

    public bool CanHandle(string sourceExtension, string targetExtension)
    {
        var src = NormalizeExt(sourceExtension);
        var dst = NormalizeExt(targetExtension);
        return SupportedReadExtensions.Contains(src) && SupportedWriteExtensions.Contains(dst);
    }

    public async Task ConvertAsync(
        ConversionJob job,
        IProgress<ConversionProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(job);

        if (!File.Exists(job.SourceFilePath))
            throw new FileNotFoundException("Arquivo de origem não encontrado.", job.SourceFilePath);

        var targetDir = Path.GetDirectoryName(job.TargetFilePath);
        if (!string.IsNullOrWhiteSpace(targetDir) && !Directory.Exists(targetDir))
            Directory.CreateDirectory(targetDir);

        progress?.Report(new ConversionProgress(10, null, "Carregando imagem..."));

        await Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            using var image = new MagickImage(job.SourceFilePath);
            image.AutoOrient();

            progress?.Report(new ConversionProgress(45, null, "Aplicando perfil e otimizações..."));
            ApplyPresetAndFormat(image, job);

            cancellationToken.ThrowIfCancellationRequested();
            progress?.Report(new ConversionProgress(80, null, "Gravando imagem convertida..."));

            image.Write(job.TargetFilePath);
        }, cancellationToken).ConfigureAwait(false);

        progress?.Report(new ConversionProgress(100, null, "Concluído"));
    }

    private static void ApplyPresetAndFormat(MagickImage image, ConversionJob job)
    {
        var ext = NormalizeExt(job.TargetExtension);
        var parameters = job.Preset?.EngineParameters;

        image.Format = ext switch
        {
            "png" => MagickFormat.Png,
            "jpg" or "jpeg" => MagickFormat.Jpg,
            "webp" => MagickFormat.WebP,
            "bmp" => MagickFormat.Bmp,
            "gif" => MagickFormat.Gif,
            "tiff" or "tif" => MagickFormat.Tiff,
            "avif" => MagickFormat.Avif,
            _ => throw new NotSupportedException($"Formato de saída de imagem não suportado: {ext}")
        };

        // Flatten alpha when targeting formats that do not support transparency (JPEG/BMP).
        if (ext is "jpg" or "jpeg" or "bmp")
        {
            image.BackgroundColor = MagickColors.White;
            image.Alpha(AlphaAction.Remove);
        }

        if (parameters is not null &&
            parameters.TryGetValue("max_dimension", out var maxDimRaw) &&
            uint.TryParse(maxDimRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var maxDim) &&
            maxDim > 0 &&
            (image.Width > maxDim || image.Height > maxDim))
        {
            var geometry = new MagickGeometry(maxDim, maxDim)
            {
                IgnoreAspectRatio = false
            };
            image.Resize(geometry);
        }

        if (parameters is not null &&
            parameters.TryGetValue("strip_metadata", out var stripRaw) &&
            bool.TryParse(stripRaw, out var strip) &&
            strip)
        {
            image.Strip();
        }

        if (parameters is not null &&
            parameters.TryGetValue("lossless", out var losslessRaw) &&
            bool.TryParse(losslessRaw, out var lossless) &&
            lossless)
        {
            if (ext == "webp")
            {
                image.Settings.SetDefine(MagickFormat.WebP, "lossless", "true");
            }
            image.Quality = 100;
            return;
        }

        if (parameters is not null &&
            parameters.TryGetValue("quality", out var qualityRaw) &&
            uint.TryParse(qualityRaw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var quality))
        {
            image.Quality = Math.Clamp(quality, 1u, 100u);
        }
        else
        {
            image.Quality = job.Preset?.Profile switch
            {
                QualityProfile.BestQuality => 95u,
                QualityProfile.Lossless => 100u,
                QualityProfile.SmallestSize => 68u,
                QualityProfile.WhatsAppWeb => 80u,
                _ => 86u
            };
        }
    }

    private static string NormalizeExt(string ext) =>
        (ext ?? string.Empty).Trim().TrimStart('.').ToLowerInvariant();
}
