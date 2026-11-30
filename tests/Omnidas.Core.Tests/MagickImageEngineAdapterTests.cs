using ImageMagick;
using Omnidas.Core.Engines;
using Omnidas.Core.Interfaces;
using Omnidas.Core.Models;
using Omnidas.Core.Services;

namespace Omnidas.Core.Tests;

public class MagickImageEngineAdapterTests : IDisposable
{
    private readonly string _tempDir;

    public MagickImageEngineAdapterTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"omnidas-img-test-{Guid.NewGuid():N}");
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
    public void CanHandle_SupportsCommonAndModernImageFormats()
    {
        var adapter = new MagickImageEngineAdapter();

        Assert.True(adapter.IsAvailable());
        Assert.True(adapter.CanHandle("png", "webp"));
        Assert.True(adapter.CanHandle(".heic", ".jpg"));
        Assert.False(adapter.CanHandle("png", "mp3"));
        Assert.False(adapter.CanHandle("png", "heic"));
    }

    [Theory]
    [InlineData("webp", MagickFormat.WebP)]
    [InlineData("jpg", MagickFormat.Jpeg)]
    [InlineData("bmp", MagickFormat.Bmp)]
    public async Task ConvertAsync_RealPngToTargetFormat_ProducesValidImage(string targetExt, MagickFormat expectedFormat)
    {
        var srcPath = Path.Combine(_tempDir, "sample.png");
        var dstPath = Path.Combine(_tempDir, $"sample.{targetExt}");

        using (var img = new MagickImage(MagickColors.CornflowerBlue, 128, 96))
        {
            img.Write(srcPath, MagickFormat.Png);
        }

        var adapter = new MagickImageEngineAdapter();
        var preset = PresetCatalog.GetForTarget(targetExt, MediaCategory.Image).FirstOrDefault();
        await adapter.ConvertAsync(new ConversionJob(srcPath, dstPath, targetExt, preset));

        Assert.True(File.Exists(dstPath));
        using var converted = new MagickImage(dstPath);
        Assert.Equal(expectedFormat, converted.Format);
        Assert.Equal(128u, converted.Width);
        Assert.Equal(96u, converted.Height);
    }

    [Fact]
    public async Task ConvertAsync_WithWhatsAppPreset_ResizesLargeImageBelowMaxDimension()
    {
        var srcPath = Path.Combine(_tempDir, "large.png");
        var dstPath = Path.Combine(_tempDir, "large_wa.jpg");

        using (var img = new MagickImage(MagickColors.DarkSlateGray, 3000, 1500))
        {
            img.Write(srcPath, MagickFormat.Png);
        }

        var preset = PresetCatalog.FindPreset("jpg", QualityProfile.WhatsAppWeb);
        Assert.NotNull(preset);

        var adapter = new MagickImageEngineAdapter();
        await adapter.ConvertAsync(new ConversionJob(srcPath, dstPath, "jpg", preset));

        using var converted = new MagickImage(dstPath);
        Assert.Equal(MagickFormat.Jpeg, converted.Format);
        Assert.True(converted.Width <= 2048);
        Assert.Equal(1024u, converted.Height);
    }
}
