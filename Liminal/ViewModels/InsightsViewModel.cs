using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Liminal.Services;

namespace Liminal.ViewModels;

public partial class InsightsViewModel : ObservableObject
{
    private readonly StorageService _storage;
    private readonly OllamaService _ollama;
    private CancellationTokenSource? _cts;

    [ObservableProperty]
    private bool _hasEntries;

    [ObservableProperty]
    private bool _hasInsights;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _aiAvailable;

    [ObservableProperty]
    private string _growth = "";

    [ObservableProperty]
    private string _patterns = "";

    [ObservableProperty]
    private List<string> _strengths = new();

    [ObservableProperty]
    private string _focus = "";

    [ObservableProperty]
    private string _moodTrend = "";

    [ObservableProperty]
    private string _moodTrendLabel = "";

    public InsightsViewModel(StorageService storage, OllamaService ollama)
    {
        _storage = storage;
        _ollama = ollama;

        HasEntries = _storage.Entries.Count > 0;
        CheckAi();
    }

    private async void CheckAi()
    {
        AiAvailable = await _ollama.IsAvailableAsync();
    }

    [RelayCommand]
    private async Task GenerateInsights()
    {
        if (!HasEntries) return;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        IsLoading = true;
        HasInsights = false;

        try
        {
            var entries = _storage.Entries.Take(10);
            var result = await _ollama.GetInsightsAsync(entries, _cts.Token);

            if (result != null)
            {
                Growth = result.Growth;
                Patterns = result.Patterns;
                Strengths = result.Strengths;
                Focus = result.Focus;
                MoodTrend = result.MoodTrend;
                MoodTrendLabel = result.MoodTrend switch
                {
                    "improving" => "\u2197\uFE0F Improving",
                    "stable" => "\u2192 Stable",
                    "mixed" => "\u2195\uFE0F Mixed",
                    _ => result.MoodTrend
                };
                HasInsights = true;
            }
        }
        catch (OperationCanceledException) { }
        catch { }
        finally
        {
            IsLoading = false;
        }
    }
}
