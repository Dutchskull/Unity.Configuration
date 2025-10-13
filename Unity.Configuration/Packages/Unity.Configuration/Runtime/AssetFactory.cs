using System.IO;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
public class AssetFactory
{
    public static T GetOrCreateAsset<T>(string assetPath, string resourcePath) where T : ScriptableObject
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
        if (asset != null) return asset;

        string dir = Path.GetDirectoryName(assetPath);
        if (!AssetDatabase.IsValidFolder(dir))
        {
            AssetDatabase.CreateFolder("Assets", resourcePath);
        }

        asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, assetPath);
        AssetDatabase.SaveAssets();
        return asset;
    }
}
#endif