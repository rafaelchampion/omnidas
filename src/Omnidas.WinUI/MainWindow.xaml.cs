using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Omnidas.Core.Interfaces;
using Omnidas.Core.Models;
using Omnidas.Core.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Windows.Graphics;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Omnidas.WinUI;

public sealed partial class MainWindow : Window
{
    private const int WindowWidth = 480;
    private const int WindowHeight = 680;

    private string? _targetPath;
    private string _sourceExtension = string.Empty;
    private readonly ConversionManager _conversionManager = new();
    private readonly BatchConversionManager _batchManager;
    private string? _selectedExtension;
    private ConversionPreset? _selectedPreset;
    private string? _lastOutputPath;
    private IReadOnlyList<ConversionPreset> _availablePresets = [];
    private AppWindow? _appWindow;

    public MainWindow(string? targetPath)
    {
        InitializeComponent();
        _targetPath = targetPath;
        _batchManager = new BatchConversionManager(_conversionManager);

        ConfigureCompactWindow();
        LoadSourceInfo();
    }

    private void ConfigureCompactWindow()
    {
        var hWnd = WindowNative.GetWindowHandle(this);
        var windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
        _appWindow = AppWindow.GetFromWindowId(windowId);

        if (_appWindow != null)
        {
            var iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "AppIcon.ico");
            if (File.Exists(iconPath))
            {
                _appWindow.SetIcon(iconPath);
            }

            _appWindow.Resize(new SizeInt32(WindowWidth, WindowHeight));

            var displayArea = DisplayArea.GetFromWindowId(windowId, DisplayAreaFallback.Primary);
            if (displayArea != null)
            {
                var centeredX = (displayArea.WorkArea.Width - WindowWidth) / 2;
                var centeredY = (displayArea.WorkArea.Height - WindowHeight) / 2;
                _appWindow.Move(new PointInt32(centeredX, centeredY));
            }
        }
    }

    private void LoadSourceInfo()
    {
        BtnOpenResult.Visibility = Visibility.Collapsed;
        TxtProgressStatus.Visibility = Visibility.Collapsed;
        ConversionProgressBar.Visibility = Visibility.Collapsed;
        BtnConvert.Content = "Converter Agora";

        if (string.IsNullOrWhiteSpace(_targetPath))
        {
            TxtSourceItem.Text = "Nenhum arquivo selecionado";
            TxtSourceMeta.Text = "Escolha um arquivo ou pasta acima, ou use o Explorer";
            FormatsPanel.Children.Clear();
            CmbPreset.Items.Clear();
            CmbPreset.IsEnabled = false;
            BtnConvert.IsEnabled = false;
            return;
        }

        bool isDir = Directory.Exists(_targetPath);
        bool isFile = File.Exists(_targetPath);

        if (!isDir && !isFile)
        {
            TxtSourceItem.Text = "Item não encontrado";
            TxtSourceMeta.Text = _targetPath;
            BtnConvert.IsEnabled = false;
            return;
        }

        _sourceExtension = string.Empty;
        if (isDir)
        {
            IconItemType.Glyph = "\uE8B7";
            var files = Directory.GetFiles(_targetPath, "*.*");
            TxtSourceItem.Text = Path.GetFileName(_targetPath);
            TxtSourceMeta.Text = $"Pasta com {files.Length} arquivo(s)";

            var firstSupported = files.FirstOrDefault(f =>
                _conversionManager.Registry.GetFormat(Path.GetExtension(f)) != null);
            if (firstSupported != null)
            {
                _sourceExtension = Path.GetExtension(firstSupported).TrimStart('.');
            }
        }
        else
        {
            IconItemType.Glyph = "\uE8A5";
            var fi = new FileInfo(_targetPath);
            TxtSourceItem.Text = fi.Name;
            var fmt = _conversionManager.Registry.GetFormat(fi.Extension);
            if (fmt?.Category == MediaCategory.Image)
                IconItemType.Glyph = "\uEB9F";
            else if (fmt?.Category == MediaCategory.Audio)
                IconItemType.Glyph = "\uE8D6";
            else if (fmt?.Category == MediaCategory.Video)
                IconItemType.Glyph = "\uE714";

            TxtSourceMeta.Text = $"{fmt?.Name ?? "Arquivo"} • {Math.Max(1, fi.Length / 1024):N0} KB";
            _sourceExtension = fi.Extension.TrimStart('.');
        }

        PopulatePills(_sourceExtension);
    }

    private void PopulatePills(string sourceExtension)
    {
        FormatsPanel.Children.Clear();
        var targets = _conversionManager.Registry.GetSupportedTargets(sourceExtension).ToList();

        if (!targets.Any())
        {
            targets = new List<FormatDefinition?>
            {
                _conversionManager.Registry.GetFormat("webp"),
                _conversionManager.Registry.GetFormat("png"),
                _conversionManager.Registry.GetFormat("jpg"),
                _conversionManager.Registry.GetFormat("mp3"),
                _conversionManager.Registry.GetFormat("mp4")
            }.Where(f => f != null).Cast<FormatDefinition>().ToList();
        }

        RadioButton? first = null;
        foreach (var t in targets)
        {
            var radio = new RadioButton
            {
                Content = $".{t.Extension.ToUpperInvariant()}",
                GroupName = "Formats",
                Margin = new Thickness(0, 0, 8, 4),
                MinWidth = 76,
                Tag = t
            };

            radio.Checked += (_, _) =>
            {
                _selectedExtension = t.Extension;
                BtnConvert.IsEnabled = !string.IsNullOrWhiteSpace(_targetPath);
                BtnOpenResult.Visibility = Visibility.Collapsed;
                PopulatePresets(t);
            };

            FormatsPanel.Children.Add(radio);
            first ??= radio;
        }

        if (first != null) first.IsChecked = true;
    }

    private void PopulatePresets(FormatDefinition targetFormat)
    {
        _availablePresets = PresetCatalog.GetForTarget(targetFormat.Extension, targetFormat.Category);
        CmbPreset.Items.Clear();
        CmbPreset.Items.Add("Padrão do formato");

        foreach (var preset in _availablePresets)
        {
            CmbPreset.Items.Add(preset.Name);
        }

        CmbPreset.IsEnabled = true;
        CmbPreset.SelectedIndex = _availablePresets.Count > 0 ? 1 : 0;
    }

    private void CmbPreset_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_selectedExtension))
            return;

        int idx = CmbPreset.SelectedIndex;
        _selectedPreset = idx > 0 && idx - 1 < _availablePresets.Count
            ? _availablePresets[idx - 1]
            : null;

        UpdateDiagnostic(_sourceExtension, _selectedExtension, _selectedPreset);
    }

    private void UpdateDiagnostic(string sourceExt, string targetExt, ConversionPreset? preset)
    {
        int count = !string.IsNullOrWhiteSpace(_targetPath) && Directory.Exists(_targetPath)
            ? Directory.GetFiles(_targetPath, "*.*").Length
            : 1;

        var insight = _batchManager.Analyzer.Analyze(sourceExt, targetExt, Math.Max(1, count), preset);
        TxtInsightTitle.Text = insight.Summary;
        TxtInsightBody.Text = insight.Explanation;

        ListPros.ItemsSource = insight.Pros.Select(p => $"• {p}").ToList();
        ListCons.ItemsSource = insight.Cons.Select(c => $"• {c}").ToList();

        BarQuality.Value = insight.QualityScore;
        BarSize.Value = insight.SizeScore;
        BarCompat.Value = insight.CompatibilityScore;
    }

    private async void BtnPickFile_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        var hwnd = WindowNative.GetWindowHandle(this);
        InitializeWithWindow.Initialize(picker, hwnd);
        picker.ViewMode = PickerViewMode.Thumbnail;
        picker.SuggestedStartLocation = PickerLocationId.PicturesLibrary;
        picker.FileTypeFilter.Add("*");

        var file = await picker.PickSingleFileAsync();
        if (file != null)
        {
            _targetPath = file.Path;
            LoadSourceInfo();
        }
    }

    private async void BtnPickFolder_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FolderPicker();
        var hwnd = WindowNative.GetWindowHandle(this);
        InitializeWithWindow.Initialize(picker, hwnd);
        picker.SuggestedStartLocation = PickerLocationId.PicturesLibrary;
        picker.FileTypeFilter.Add("*");

        var folder = await picker.PickSingleFolderAsync();
        if (folder != null)
        {
            _targetPath = folder.Path;
            LoadSourceInfo();
        }
    }

    private async void BtnConvert_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_targetPath) || string.IsNullOrWhiteSpace(_selectedExtension))
            return;

        BtnConvert.IsEnabled = false;
        BtnPickFile.IsEnabled = false;
        BtnPickFolder.IsEnabled = false;
        BtnOpenResult.Visibility = Visibility.Collapsed;
        ConversionProgressBar.Visibility = Visibility.Visible;
        TxtProgressStatus.Visibility = Visibility.Visible;
        TxtProgressStatus.Text = "Iniciando conversão...";

        try
        {
            if (Directory.Exists(_targetPath))
            {
                var files = Directory.GetFiles(_targetPath, "*.*");
                var convertible = files
                    .Where(f => !Path.GetExtension(f).TrimStart('.').Equals(_selectedExtension, StringComparison.OrdinalIgnoreCase))
                    .Where(f => _conversionManager.FindAdapter(Path.GetExtension(f).TrimStart('.'), _selectedExtension) != null)
                    .ToList();

                var progress = new Progress<BatchProgressItem>(p =>
                {
                    DispatcherQueue.TryEnqueue(() =>
                    {
                        var done = p.CompletedFiles + p.FailedFiles;
                        TxtProgressStatus.Text = $"Convertendo [{done}/{p.TotalFiles}] • {p.CurrentFile}";
                    });
                });

                var result = await _batchManager.ConvertBatchAsync(
                    convertible,
                    _selectedExtension,
                    progress: progress,
                    preset: _selectedPreset);

                ConversionProgressBar.Visibility = Visibility.Collapsed;
                TxtProgressStatus.Text = $"✓ Concluído! {result.SuccessCount} arquivo(s) em {result.TotalTime.TotalSeconds:F1}s";
                _lastOutputPath = _targetPath;
                BtnOpenResult.Visibility = Visibility.Visible;
                BtnConvert.IsEnabled = true;
            }
            else
            {
                var progress = new Progress<ConversionProgress>(p =>
                {
                    DispatcherQueue.TryEnqueue(() =>
                    {
                        if (p.TimeProcessed.HasValue)
                            TxtProgressStatus.Text = $"Processando: {p.TimeProcessed.Value:mm\\:ss}";
                        else if (!string.IsNullOrWhiteSpace(p.CurrentStep))
                            TxtProgressStatus.Text = p.CurrentStep;
                    });
                });

                var result = await _conversionManager.ConvertAsync(
                    _targetPath,
                    _selectedExtension,
                    preset: _selectedPreset,
                    progress: progress);

                ConversionProgressBar.Visibility = Visibility.Collapsed;
                TxtProgressStatus.Text = $"✓ Gerado: {Path.GetFileName(result)}";
                _lastOutputPath = result;
                BtnOpenResult.Visibility = Visibility.Visible;
                BtnConvert.IsEnabled = true;
            }
        }
        catch (Exception ex)
        {
            ConversionProgressBar.Visibility = Visibility.Collapsed;
            TxtProgressStatus.Text = $"Erro: {ex.Message}";
            BtnConvert.IsEnabled = true;
        }
        finally
        {
            BtnPickFile.IsEnabled = true;
            BtnPickFolder.IsEnabled = true;
        }
    }

    private void BtnOpenResult_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_lastOutputPath)) return;

        var args = Directory.Exists(_lastOutputPath)
            ? $"\"{_lastOutputPath}\""
            : $"/select,\"{_lastOutputPath}\"";

        System.Diagnostics.Process.Start("explorer.exe", args);
    }
}
