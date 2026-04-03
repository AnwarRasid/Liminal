using System;
using System.Text.Json.Serialization;

namespace Liminal.Models;

public class JournalEntry
{
    [JsonPropertyName("Id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonPropertyName("Date")]
    public DateTime Date { get; set; } = DateTime.Now;

    [JsonPropertyName("Content")]
    public string Content { get; set; } = string.Empty;

    [JsonPropertyName("Mood")]
    public string Mood { get; set; } = "Okay";

    [JsonPropertyName("AiReflection")]
    public string? AiReflection { get; set; }

    [JsonIgnore]
    public string MoodEmoji => Mood switch
    {
        "Heavy" => "\U0001F614",
        "Low" => "\U0001F615",
        "Okay" => "\U0001F610",
        "Good" => "\U0001F642",
        "Great" => "\U0001F60A",
        _ => "\U0001F610"
    };

    [JsonIgnore]
    public string Preview
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Content)) return string.Empty;
            var lines = Content.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var preview = string.Join(" ", lines.Take(2));
            return preview.Length > 120 ? preview[..117] + "..." : preview;
        }
    }

    [JsonIgnore]
    public string FormattedDate => Date.ToString("dddd, d MMMM yyyy");

    [JsonIgnore]
    public string ShortDate => Date.ToString("d MMM yyyy");
}
