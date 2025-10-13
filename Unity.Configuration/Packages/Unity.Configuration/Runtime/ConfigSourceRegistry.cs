#if UNITY_EDITOR
using UnityEditor;
#endif
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using ConfigToJson;

#if UNITY_EDITOR
[InitializeOnLoad]
#endif
public static class ConfigSourceRegistry
{
    private static ConfigSourcesAsset _persistentSources;

    private static readonly List<Action<IConfigurationBuilder>> _registeredSourceBuilders = new();
    private static readonly List<(string description, string content)> _registeredSources = new();
    private static readonly List<(string description, string content)> _builtInSources = new();

    public static IReadOnlyList<(string description, string content)> RegisteredSources
    {
        get
        {
            List<(string, string)> combined = new(_builtInSources);
            combined.AddRange(_registeredSources);
            return combined;
        }
    }

    static ConfigSourceRegistry()
    {
#if UNITY_EDITOR
        EnsurePersistentAssetExists();
#endif
        LoadPersistentSources();
    }

#if UNITY_EDITOR
    private static void EnsurePersistentAssetExists()
    {
        AssetFactory.GetOrCreateAsset<ConfigSourcesAsset>(Constants.PersistentAssetPath, Constants.ResourcePath);
    }
#endif

    private static void LoadPersistentSources()
    {
        _persistentSources = Resources.Load<ConfigSourcesAsset>("ConfigSources");
        if (_persistentSources == null)
        {
            return;
        }

        foreach (ConfigSourcesAsset.JsonSource src in _persistentSources.jsonSources)
        {
            if (!string.IsNullOrWhiteSpace(src.json))
            {
                RegisterSource(b => b.AddJson(src.json), $"Persistent JSON: {src.name}");
            }
        }
    }

    public static void RegisterSource(Action<IConfigurationBuilder> sourceBuilder, string description = null, string content = null)
    {
        if (sourceBuilder == null)
        {
            throw new ArgumentNullException(nameof(sourceBuilder));
        }

        _registeredSourceBuilders.Add(sourceBuilder);

        ConfigurationBuilder builder = new();
        sourceBuilder(builder);
        _registeredSources.Add((description ?? sourceBuilder.Method.Name ?? "Unnamed Source", builder.Build().ToJsonString()));
    }

    public static void ClearCustomSources()
    {
        _registeredSourceBuilders.Clear();
        _registeredSources.Clear();
    }

    public static IConfigurationRoot Build(ConfigsAsset asset, string[] commandLineArgs = null)
    {
        IConfigurationBuilder builder = new ConfigurationBuilder();

        _builtInSources.Clear();

        foreach (Action<IConfigurationBuilder> src in _registeredSourceBuilders)
        {
            src(builder);
        }

        if (asset.environment.IsValidJson())
        {
            _builtInSources.Add(("Project settings", asset.environment));
            builder.AddJson(asset.environment);
        }

        if (commandLineArgs?.Length > 0)
        {
            _builtInSources.Add(("Command Line Arguments", string.Join(" ", commandLineArgs)));
            builder.AddCommandLine(commandLineArgs);
        }

        return builder.Build();
    }

    public static IConfigurationBuilder AddJson(this IConfigurationBuilder builder, string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return builder;
        }

        MemoryStream memoryStream = new(Encoding.UTF8.GetBytes(json));
        return builder.AddJsonStream(memoryStream);
    }
}
