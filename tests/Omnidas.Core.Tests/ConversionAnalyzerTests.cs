using Omnidas.Core.Models;
using Omnidas.Core.Services;

namespace Omnidas.Core.Tests;

public class ConversionAnalyzerTests
{
    private readonly ConversionAnalyzer _analyzer = new();

    [Fact]
    public void Analyze_PngToJpg_WarnsAboutAlphaFlattening()
    {
        var insight = _analyzer.Analyze("png", "jpg", 1);

        Assert.NotEmpty(insight.Pros);
        Assert.Contains(insight.Cons, c => c.Contains("Transparência", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(100, insight.CompatibilityScore);
    }

    [Fact]
    public void Analyze_WithPreset_UsesPresetScoresAndProsCons()
    {
        var preset = PresetCatalog.FindPreset("webp", QualityProfile.Balanced);
        Assert.NotNull(preset);

        var insight = _analyzer.Analyze("png", "webp", 5, preset);

        Assert.Contains(preset.Name, insight.Summary);
        Assert.Equal(preset.QualityScore, insight.QualityScore);
        Assert.Equal(preset.SizeScore, insight.SizeScore);
        Assert.Equal(preset.Pros!, insight.Pros);
    }

    [Fact]
    public void Analyze_LossyAudioToFlac_WarnsThatQualityIsNotRestored()
    {
        var insight = _analyzer.Analyze("mp3", "flac", 3);

        Assert.Contains("não recupera", insight.Explanation, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(insight.Cons, c => c.Contains("Não restaura", StringComparison.OrdinalIgnoreCase));
    }
}
