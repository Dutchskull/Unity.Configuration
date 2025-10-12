using System.IO;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
[InitializeOnLoad]
internal static class ConfigsEditorInitializer
{
    static ConfigsEditorInitializer()
    {
        BuildFromAsset();
        EditorApplication.projectChanged += BuildFromAsset;
    }

    private static void BuildFromAsset()
    {
        ConfigsAsset asset = AssetDatabase.LoadAssetAtPath<ConfigsAsset>(Constants.ProjectConfigAssetPath);

        if (asset == null && !File.Exists(Constants.ProjectConfigAssetPath))
        {
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<ConfigsAsset>(), Constants.ProjectConfigAssetPath);
        }

        ConfigsLoader.LoadAndApply(asset, null);
    }
}
#endif