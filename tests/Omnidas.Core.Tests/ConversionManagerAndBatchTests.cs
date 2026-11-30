using ImageMagick;
using Omnidas.Core.Engines;
using Omnidas.Core.Models;
using Omnidas.Core.Services;

namespace Omnidas.Core.Tests;

public class ConversionManagerAndBatchTests : IDisposable
{
    private readonly string _tempDir;

    public ConversionManagerAndBatchTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"omnidas-batch-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public void FindAdapter_SelectsMagickForImages()
    {
        var manager = new ConversionManager();
        var adapter = manager.FindAdapter("png", "webp");

        Assert.NotNull(adapter);
        Assert.IsType<MagickImageEngineAdapter>(adapter);
    }

    [Fact]
    public async Task ConvertBatchAsync_ConvertsMultiplePngsToWebp()
    {
        var files = new List<string>();
        for (int i = 0; i < 3; i++)
        {
            var path = Path.Combine(_tempDir, $"img_{i}.png");
            using var img = new MagickImage(MagickColors.MediumPurple, 64, 64);
            img.Write(path, MagickFormat.Png);
            files.Add(path);
        }

        var batch = new BatchConversionManager();
        var preset = PresetCatalog.FindPreset("webp", QualityProfile.Balanced);
        var result = await batch.ConvertBatchAsync(files, "webp", maxConcurrency: 2, preset: preset);

        Assert.Equal(3, result.SuccessCount);
        Assert.Equal(0, result.FailureCount);
        foreach (var src in files)
        {
            var expected = Path.ChangeExtension(src, ".webp");
            Assert.True(File.Exists(expected));
        }
    }

    [Fact]
    public void PresetCatalog_ReturnsExpectedPresetsPerCategory()
    {
        Assert.NotEmpty(PresetCatalog.GetForTarget("webp", MediaCategory.Image));
        Assert.NotEmpty(PresetCatalog.GetForTarget("mp3", MediaCategory.Audio));
        Assert.NotEmpty(PresetCatalog.GetForTarget("mp4", MediaCategory.Video));
        Assert.NotNull(PresetCatalog.FindById("img-avif-compact"));
    }
}
