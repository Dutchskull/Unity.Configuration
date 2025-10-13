using System;
using System.Text.Json;
using UnityEngine;

public static class StringExtensions
{
    private static readonly JsonSerializerOptions defaultJsonSerializerOptions = new()
    {
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    public static string FormatJson(this string json, JsonSerializerOptions options = default) =>
        JsonSerializer.Serialize(JsonSerializer.Deserialize<object>(json ?? "{}")!, options ?? defaultJsonSerializerOptions);

    public static bool TryFormatJson(this string json, out string formatted, JsonSerializerOptions options = default)
    {
        try
        {
            string input = string.IsNullOrWhiteSpace(json) ? "{}" : json!;
            formatted = input.FormatJson();
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Unable to format config: {e.Message}");
            formatted = json;
            return false;
        }
    }

    public static bool IsValidJson(this string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        try
        {
            using JsonDocument doc = JsonDocument.Parse(text);
            return true;
        }
        catch (JsonException)
        {
            return false;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }
}