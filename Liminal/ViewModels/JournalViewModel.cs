using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Liminal.Models;
using Liminal.Services;

namespace Liminal.ViewModels;

public partial class JournalViewModel : ObservableObject
{
    private readonly StorageService _storage;
    private readonly OllamaService _ollama;
    private CancellationTokenSource? _cts;

    [ObservableProperty]
    private ObservableCollection<JournalEntry> _entries = new();

    [ObservableProperty]
    private bool _isWriting;

    [ObservableProperty]
    private string _newContent = "";

    [ObservableProperty]
    private string _selectedMood = "Okay";

    [ObservableProperty]
    private JournalEntry? _expandedEntry;

    [ObservableProperty]
    private bool _isGeneratingReflection;

    [ObservableProperty]
    private bool _aiAvailable;

    public string TodayDate => DateTime.Now.ToString("dddd, d MMMM yyyy");

    public JournalViewModel(StorageService storage, OllamaService ollama)
    {
        _storage = storage;
        _ollama = ollama;

        RefreshEntries();
        CheckAi();
    }

    private async void CheckAi()
    {
        AiAvailable = await _ollama.IsAvailableAsync();
    }

    private void RefreshEntries()
    {
        Entries = new ObservableCollection<JournalEntry>(
            _storage.Entries.OrderByDescending(e => e.Date));
    }

    [RelayCommand]
    private void StartNewEntry()
    {
        IsWriting = true;
        NewContent = "";
        SelectedMood = "Okay";
        ExpandedEntry = null;
    }

    [RelayCommand]
    private void CancelEntry()
    {
        IsWriting = false;
        NewContent = "";
        SelectedMood = "Okay";
    }

    [RelayCommand]
    private async Task SaveEntry()
    {
        if (string.IsNullOrWhiteSpace(NewContent)) return;

        var entry = new JournalEntry
        {
            Content = NewContent.Trim(),
            Mood = SelectedMood,
            Date = DateTime.Now
        };

        await _storage.AddEntryAsync(entry);

        IsWriting = false;
        NewContent = "";
        SelectedMood = "Okay";
        RefreshEntries();
    }

    [RelayCommand]
    private void SelectMood(string mood)
    {
        SelectedMood = mood;
    }

    [RelayCommand]
    private void ToggleExpand(JournalEntry entry)
    {
        ExpandedEntry = ExpandedEntry?.Id == entry.Id ? null : entry;
    }

    [RelayCommand]
    private async Task GenerateReflection(JournalEntry entry)
    {
        if (string.IsNullOrWhiteSpace(entry.Content)) return;

        _cts?.Cancel();
        _cts = new CancellationTokenSource();

        IsGeneratingReflection = true;
        try
        {
            var reflection = await _ollama.GetEntryReflectionAsync(entry.Content, _cts.Token);
            if (reflection != null)
            {
                entry.AiReflection = reflection;
                await _storage.UpdateEntryAsync(entry);
                RefreshEntries();

                // Re-expand the entry to show the new reflection
                ExpandedEntry = Entries.FirstOrDefault(e => e.Id == entry.Id);
            }
        }
        catch (OperationCanceledException) { }
        catch { }
        finally
        {
            IsGeneratingReflection = false;
        }
    }
}
