using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Liminal.Services;

namespace Liminal.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly StorageService _storage;
    private readonly OllamaService _ollama;
    private CancellationTokenSource? _cts;

    [ObservableProperty]
    private string _greeting = "";

    [ObservableProperty]
    private string _todayDate = "";

    [ObservableProperty]
    private bool _hasEntries;

    [ObservableProperty]
    private string _quote = "";

    [ObservableProperty]
    private string _prompt = "";

    [ObservableProperty]
    private int _totalEntries;

    [ObservableProperty]
    private string _lastMood = "";

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _aiAvailable;

    [ObservableProperty]
    private string _welcomeMessage = "";

    public HomeViewModel(StorageService storage, OllamaService ollama)
    {
        _storage = storage;
        _ollama = ollama;

        var hour = DateTime.Now.Hour;
        var timeGreeting = hour switch
        {
            < 12 => "Good morning",
            < 17 => "Good afternoon",
            _ => "Good evening"
        };
        Greeting = $"{timeGreeting}, Anwar";
        TodayDate = DateTime.Now.ToString("dddd, d MMMM yyyy");

        LoadData();
    }

    private async void LoadData()
    {
        HasEntries = _storage.Entries.Count > 0;
        TotalEntries = _storage.Entries.Count;

        if (HasEntries)
        {
            var latest = _storage.Entries.First();
            LastMood = latest.MoodEmoji;

            AiAvailable = await _ollama.IsAvailableAsync();
            if (AiAvailable)
            {
                await GenerateReflectionAsync();
            }
        }
        else
        {
            WelcomeMessage = "This is your space, Anwar. A quiet place to write, reflect, and understand yourself a little more each day. No rules, no pressure \u2014 just you and your thoughts.";
        }
    }

    [RelayCommand]
    private async Task RefreshReflection()
    {
        await GenerateReflectionAsync();
    }

    private async Task GenerateReflectionAsync()
    {
        if (!HasEntries) return;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        IsLoading = true;
        try
        {
            var latest = _storage.Entries.First();
            var result = await _ollama.GetHomeReflectionAsync(latest.Content, _cts.Token);

            if (result.HasValue)
            {
                Quote = $"\u201C{result.Value.Quote}\u201D";
                Prompt = result.Value.Prompt;
            }
            else
            {
                Quote = "\u201CEvery door that opens changes the shape of the room you stand in.\u201D";
                Prompt = "What felt different about today compared to yesterday?";
            }
        }
        catch (OperationCanceledException) { }
        catch
        {
            Quote = "\u201CEvery door that opens changes the shape of the room you stand in.\u201D";
            Prompt = "What felt different about today compared to yesterday?";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
