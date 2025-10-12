using ConfigToJson;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class ProjectConfigSettingsProvider
{
    private static string _resolvedJson;
    private static Vector2 _scroll;

    [SettingsProvider]
    public static SettingsProvider CreateProvider() =>
        new(Constants.ConfigResourcePath, SettingsScope.Project)
        {
            label = "Configuration",
            guiHandler = _ => OnGUI(),
            keywords = new HashSet<string> { "config", "settings", "json" }
        };

    private static void OnGUI()
    {
        _scroll = EditorGUILayout.BeginScrollView(_scroll);

        ConfigsAsset asset = GetOrCreateAsset();
        if (asset == null)
        {
            EditorGUILayout.HelpBox("Could not create or load ConfigsAsset.", MessageType.Error);
            EditorGUILayout.EndScrollView();
            return;
        }

        EditorGUILayout.LabelField("Project Settings", EditorStyles.boldLabel);
        asset.environment = EditorGUILayout.TextArea(asset.environment, GUILayout.Height(150));

        if (GUILayout.Button("Format JSON", GUILayout.Height(30)) &&
            asset.environment.TryFormatJson(out string json))
        {
            asset.environment = json;
        }

        IConfigurationRoot config = ConfigsLoader.BuildConfig(asset);
        _resolvedJson = config.ToJsonString();

        EditorGUILayout.Space(10);
        EditorGUILayout.LabelField("Configuration Sources", EditorStyles.boldLabel);

        IReadOnlyList<(string description, string content)> sources = ConfigSourceRegistry.RegisteredSources;
        if (sources.Count == 0)
        {
            EditorGUILayout.LabelField("No sources registered.");
        }
        else
        {
            foreach ((string desc, string content) in sources)
            {
                if (desc.Equals("Project settings"))
                {
                    continue;
                }

                EditorGUILayout.LabelField("• " + desc, EditorStyles.miniBoldLabel);
                if (!string.IsNullOrWhiteSpace(content))
                {
                    EditorGUI.BeginDisabledGroup(true);
                    EditorGUILayout.TextArea(content, GUILayout.Height(100));
                    EditorGUI.EndDisabledGroup();
                }
                else
                {
                    EditorGUILayout.LabelField("(no readable content)", EditorStyles.miniLabel);
                }

                EditorGUILayout.Space(5);
            }
        }

        if (!string.IsNullOrEmpty(_resolvedJson))
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Resolved Configuration", EditorStyles.boldLabel);
            EditorGUI.BeginDisabledGroup(true);
            EditorGUILayout.TextArea(_resolvedJson, GUILayout.Height(200));
            EditorGUI.EndDisabledGroup();

        }

        if (GUI.changed)
        {
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
        }

        EditorGUILayout.EndScrollView();
    }

    private static ConfigsAsset GetOrCreateAsset()
    {
        ConfigsAsset asset = AssetDatabase.LoadAssetAtPath<ConfigsAsset>(Constants.ProjectConfigAssetPath);
        if (asset != null)
        {
            return asset;
        }

        string dir = Path.GetDirectoryName(Constants.ProjectConfigAssetPath);
        if (!AssetDatabase.IsValidFolder(dir))
        {
            AssetDatabase.CreateFolder("Assets", "Config");
        }

        asset = ScriptableObject.CreateInstance<ConfigsAsset>();
        AssetDatabase.CreateAsset(asset, Constants.ProjectConfigAssetPath);
        AssetDatabase.SaveAssets();
        return asset;
    }
}
