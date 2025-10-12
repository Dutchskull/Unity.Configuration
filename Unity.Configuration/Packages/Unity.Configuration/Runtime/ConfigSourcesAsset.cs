using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ConfigSources", menuName = "Configs/Config Sources")]
public class ConfigSourcesAsset : ScriptableObject
{
    [Serializable]
    public class JsonSource
    {
        public string name;

        [TextArea(4, 20)]
        public string json;
    }

    public List<JsonSource> jsonSources = new();
}