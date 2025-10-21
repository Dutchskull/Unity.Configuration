#if UNITY_EDITOR
using UnityEditor;
#endif
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ConfigToJson;
using UnityEngine.Events;

#if UNITY_EDITOR
[InitializeOnLoad]
#endif
public static class ConfigSourceRegistry
{
    private static ConfigsAsset _persistentSources;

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
    }

#if UNITY_EDITOR
    private static void EnsurePersistentAssetExists()
    {
        _persistentSources = AssetFactory.GetOrCreateAsset<ConfigsAsset>(Constants.ProjectConfigAssetPath, Constants.ResourcePath);
    }
#endif

    public static void RegisterSource(UnityAction<IConfigurationBuilder> sourceBuilder, string key)
    {
        if (sourceBuilder == null)
        {
            throw new ArgumentNullException(nameof(sourceBuilder));
        }

        UnityEvent<IConfigurationBuilder> unityEvent = new();
        unityEvent.AddListener(sourceBuilder);
        _persistentSources.registeredSourceBuilders.Add(key, unityEvent);

        ConfigurationBuilder builder = new();
        sourceBuilder.Invoke(builder);
        _registeredSources.Add((key, builder.Build().ToJsonString()));
    }

    public static void ClearCustomSources()
    {
        _persistentSources.registeredSourceBuilders.Clear();
        _registeredSources.Clear();
    }

    public static IConfigurationRoot Build(ConfigsAsset asset, string[] commandLineArgs = null)
    {
        IConfigurationBuilder builder = new ConfigurationBuilder();

        _builtInSources.Clear();

        foreach (StringUnityEventPair src in _persistentSources.registeredSourceBuilders)
        {
            src.value.Invoke(builder);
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
