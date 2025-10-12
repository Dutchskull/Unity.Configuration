using System;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration;

namespace ConfigToJson
{
    public static class ConfigurationExtensions
    {
        public static string ToJsonString(this IConfigurationRoot config)
        {
            JsonNode node = config.ToJsonNode();
            JsonSerializerOptions options = new() { WriteIndented = true };
            return JsonSerializer.Serialize(node, options);
        }

        public static JsonNode ToJsonNode(this IConfiguration config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            return config switch
            {
                IConfigurationRoot root => BuildFromRoot(root),
                IConfigurationSection section => BuildFromSection(section),
                _ => throw new ArgumentException($"Unknown configuration type: {config.GetType().FullName}", nameof(config)),
            };
        }

        private static JsonObject BuildFromRoot(IConfigurationRoot root)
        {
            JsonObject obj = new();
            foreach (IConfigurationSection section in root.GetChildren())
            {
                obj[section.Key] = section.ToJsonNode();
            }
            return obj;
        }

        private static JsonNode BuildFromSection(IConfigurationSection section)
        {
            if (section.Value != null)
            {
                return BuildValue(section.Value);
            }

            if (section.IsArray())
            {
                return BuildArray(section);
            }

            return BuildObject(section);
        }

        private static JsonNode BuildObject(IConfigurationSection section)
        {
            JsonObject obj = new();
            foreach (IConfigurationSection sub in section.GetChildren())
            {
                obj[sub.Key] = sub.ToJsonNode();
            }
            return obj;
        }

        private static JsonNode BuildArray(IConfigurationSection section)
        {
            JsonArray arr = new();
            foreach (IConfigurationSection sub in section.GetChildren().OrderBy(s => int.Parse(s.Key)))
            {
                arr.Add(sub.ToJsonNode());
            }
            return arr;
        }

        private static JsonNode BuildValue(string value)
        {
            if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase))
            {
                return JsonValue.Create(true);
            }

            if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase))
            {
                return JsonValue.Create(false);
            }

            if (long.TryParse(value, out long l))
            {
                return JsonValue.Create(l);
            }

            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
            {
                return JsonValue.Create(d);
            }

            return JsonValue.Create(value);
        }

        private static bool IsArray(this IConfigurationSection section)
        {
            return section.GetChildren().All(sub => int.TryParse(sub.Key, out _));
        }
    }
}
