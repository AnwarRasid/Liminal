using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Liminal.Models;

namespace Liminal.Services;

public class OllamaService
{
    private readonly HttpClient _httpClient;
    private const string BaseUrl = "http://localhost:11434";
    private const string PrimaryModel = "llama3.2";
    private const string FallbackModel = "mistral";

    private const string SystemPrompt =
        "You are a warm, compassionate journaling companion for someone named Anwar — a 21-year-old Singaporean " +
        "who has anxious attachment, is learning about himself for the first time, and is standing at a major life " +
        "threshold. He has just experienced his first real friendship quietly fading after graduation and is processing " +
        "grief, self-discovery, and cautious hope simultaneously. He values honesty and depth over generic positivity. " +
        "He does not want to be handled — he wants to be understood. Keep all responses brief, genuine, human, and never preachy.";

    public OllamaService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(120);
    }

    public async Task<bool> IsAvailableAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tags");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private async Task<string?> ChatAsync(string userPrompt, CancellationToken cancellationToken = default)
    {
        var model = PrimaryModel;

        for (int attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                var requestBody = new
                {
                    model,
                    messages = new[]
                    {
                        new { role = "system", content = SystemPrompt },
                        new { role = "user", content = userPrompt }
                    },
                    stream = false
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/chat", content, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    var responseJson = await response.Content.ReadAsStringAsync(cancellationToken);
                    using var doc = JsonDocument.Parse(responseJson);
                    return doc.RootElement
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();
                }

                // If primary model fails, try fallback
                if (attempt == 0)
                {
                    model = FallbackModel;
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                if (attempt == 0)
                {
                    model = FallbackModel;
                }
            }
        }

        return null;
    }

    public async Task<(string Quote, string Prompt, string Theme)?> GetHomeReflectionAsync(
        string latestEntryContent, CancellationToken cancellationToken = default)
    {
        var prompt =
            $"Based on this journal entry: '{latestEntryContent}'\n\n" +
            "Return ONLY a valid JSON object with no markdown, no explanation, no preamble:\n" +
            "{\n" +
            "  \"quote\": \"a short warm meaningful quote under 20 words that resonates with the emotional themes of this entry\",\n" +
            "  \"prompt\": \"a single gentle reflective question for today under 25 words, grounded in what this person actually wrote\",\n" +
            "  \"theme\": \"one word capturing the core emotional theme\"\n" +
            "}";

        var response = await ChatAsync(prompt, cancellationToken);
        if (response == null) return null;

        try
        {
            // Try to extract JSON from the response in case there's surrounding text
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}');
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonStr = response[jsonStart..(jsonEnd + 1)];
                using var doc = JsonDocument.Parse(jsonStr);
                var root = doc.RootElement;

                return (
                    root.GetProperty("quote").GetString() ?? "Every door that opens changes the shape of the room you stand in.",
                    root.GetProperty("prompt").GetString() ?? "What felt different about today compared to yesterday?",
                    root.GetProperty("theme").GetString() ?? "reflection"
                );
            }
        }
        catch { }

        return null;
    }

    public async Task<string?> GetEntryReflectionAsync(
        string entryContent, CancellationToken cancellationToken = default)
    {
        var prompt =
            "Read this journal entry carefully and write a warm, insightful reflection in 2-3 sentences. " +
            "Notice what is real — growth, patterns, pain, hope. Be specific to what they actually wrote, not generic. " +
            "Be gentle, not clinical.\n\n" +
            $"Entry: '{entryContent}'";

        return await ChatAsync(prompt, cancellationToken);
    }

    public async Task<InsightsResult?> GetInsightsAsync(
        IEnumerable<JournalEntry> entries, CancellationToken cancellationToken = default)
    {
        var formattedEntries = string.Join("\n",
            entries.Select(e =>
                $"{e.Date:yyyy-MM-dd} | {e.Mood} | {(e.Content.Length > 200 ? e.Content[..200] : e.Content)}"));

        var prompt =
            "Analyse these journal entries from someone with anxious attachment who is learning about himself " +
            "for the first time. Return ONLY a valid JSON object with no markdown:\n" +
            "{\n" +
            "  \"growth\": \"2-3 sentences on genuine growth or positive changes you observe across entries\",\n" +
            "  \"patterns\": \"2-3 sentences on recurring emotional themes or behavioural patterns\",\n" +
            "  \"strengths\": [\"strength 1\", \"strength 2\", \"strength 3\"],\n" +
            "  \"focus\": \"one gentle, specific suggestion for what to work on next — framed with compassion not pressure\",\n" +
            "  \"moodTrend\": \"improving OR stable OR mixed\"\n" +
            "}\n\n" +
            $"Entries:\n{formattedEntries}";

        var response = await ChatAsync(prompt, cancellationToken);
        if (response == null) return null;

        try
        {
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}');
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                var jsonStr = response[jsonStart..(jsonEnd + 1)];
                using var doc = JsonDocument.Parse(jsonStr);
                var root = doc.RootElement;

                var strengths = new List<string>();
                if (root.TryGetProperty("strengths", out var strengthsEl))
                {
                    foreach (var s in strengthsEl.EnumerateArray())
                    {
                        strengths.Add(s.GetString() ?? "");
                    }
                }

                return new InsightsResult
                {
                    Growth = root.GetProperty("growth").GetString() ?? "",
                    Patterns = root.GetProperty("patterns").GetString() ?? "",
                    Strengths = strengths,
                    Focus = root.GetProperty("focus").GetString() ?? "",
                    MoodTrend = root.GetProperty("moodTrend").GetString() ?? "stable"
                };
            }
        }
        catch { }

        return null;
    }
}

public class InsightsResult
{
    public string Growth { get; set; } = "";
    public string Patterns { get; set; } = "";
    public List<string> Strengths { get; set; } = new();
    public string Focus { get; set; } = "";
    public string MoodTrend { get; set; } = "stable";
}
