using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Liminal.Models;

namespace Liminal.Services;

public class StorageService
{
    private static readonly string AppDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Liminal");

    private static readonly string FilePath = Path.Combine(AppDirectory, "entries.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private List<JournalEntry> _entries = new();

    public IReadOnlyList<JournalEntry> Entries => _entries.AsReadOnly();

    public async Task LoadAsync()
    {
        try
        {
            if (!Directory.Exists(AppDirectory))
            {
                Directory.CreateDirectory(AppDirectory);
            }

            if (File.Exists(FilePath))
            {
                var json = await File.ReadAllTextAsync(FilePath);
                _entries = JsonSerializer.Deserialize<List<JournalEntry>>(json, JsonOptions) ?? new List<JournalEntry>();
            }
        }
        catch
        {
            _entries = new List<JournalEntry>();
        }
    }

    public async Task SaveAsync()
    {
        try
        {
            if (!Directory.Exists(AppDirectory))
            {
                Directory.CreateDirectory(AppDirectory);
            }

            var json = JsonSerializer.Serialize(_entries, JsonOptions);
            await File.WriteAllTextAsync(FilePath, json);
        }
        catch
        {
            // Silently handle — the app should never crash over storage
        }
    }

    public async Task AddEntryAsync(JournalEntry entry)
    {
        _entries.Insert(0, entry);
        await SaveAsync();
    }

    public async Task UpdateEntryAsync(JournalEntry entry)
    {
        var index = _entries.FindIndex(e => e.Id == entry.Id);
        if (index >= 0)
        {
            _entries[index] = entry;
            await SaveAsync();
        }
    }

    public async Task DeleteEntryAsync(string id)
    {
        _entries.RemoveAll(e => e.Id == id);
        await SaveAsync();
    }
}
