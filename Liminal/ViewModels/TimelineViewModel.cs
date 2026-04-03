using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using Liminal.Models;
using Liminal.Services;

namespace Liminal.ViewModels;

public partial class TimelineViewModel : ObservableObject
{
    private readonly StorageService _storage;

    [ObservableProperty]
    private ObservableCollection<TimelineItem> _items = new();

    [ObservableProperty]
    private bool _hasEntries;

    public TimelineViewModel(StorageService storage)
    {
        _storage = storage;
        LoadTimeline();
    }

    private void LoadTimeline()
    {
        var entries = _storage.Entries.OrderByDescending(e => e.Date).ToList();
        HasEntries = entries.Count > 0;

        var totalCount = entries.Count;
        var items = new ObservableCollection<TimelineItem>();

        for (int i = 0; i < entries.Count; i++)
        {
            var entry = entries[i];
            // Index from the end (oldest = 0) to calculate milestones
            var entryNumber = totalCount - i;

            string? milestone = null;
            if (entryNumber == 1) milestone = "\U0001F331 First entry";
            else if (entryNumber == 5) milestone = "\u2728 5 entries";
            else if (entryNumber == 10) milestone = "\U0001F31F 10 entries";

            items.Add(new TimelineItem
            {
                Entry = entry,
                IsFirst = i == entries.Count - 1,
                IsLast = i == 0,
                Milestone = milestone
            });
        }

        Items = items;
    }
}

public partial class TimelineItem : ObservableObject
{
    public JournalEntry Entry { get; set; } = null!;
    public bool IsFirst { get; set; }
    public bool IsLast { get; set; }
    public string? Milestone { get; set; }
    public bool HasMilestone => !string.IsNullOrEmpty(Milestone);
}
