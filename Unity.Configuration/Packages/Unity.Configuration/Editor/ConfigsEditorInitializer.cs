using UnityEditor;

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
        ConfigsAsset asset = AssetFactory.GetOrCreateAsset<ConfigsAsset>(Constants.ProjectConfigAssetPath, Constants.ResourcePath);

        ConfigsLoader.LoadAndApply(asset, null);
    }
}
#endif