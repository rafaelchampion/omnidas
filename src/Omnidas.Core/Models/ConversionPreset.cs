namespace Omnidas.Core.Models;

/// <summary>
/// Preset nomeado com parâmetros prontos para um perfil de qualidade e objetivo de uso.
/// </summary>
public record ConversionPreset(
    string Id,
    string Name,
    string Description,
    MediaCategory Category,
    string TargetExtension,
    QualityProfile Profile,
    IReadOnlyDictionary<string, string> EngineParameters,
    IReadOnlyList<string>? Pros = null,
    IReadOnlyList<string>? Cons = null,
    int QualityScore = 80,
    int SizeScore = 80,
    int CompatibilityScore = 85
);

public enum QualityProfile
{
    BestQuality,
    Balanced,
    SmallestSize,
    WhatsAppWeb,
    Lossless
}
