using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ConfigsAsset", menuName = "Configs/ConfigsAsset")]
public class ConfigsAsset : ScriptableObject
{
    [TextArea(4, 20)]
    public string environment = "{}";

    public List<StringUnityEventPair> registeredSourceBuilders = new();
}
