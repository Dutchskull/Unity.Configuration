using Microsoft.Extensions.Configuration;
using System;
using UnityEngine.Events;

[Serializable]
public class StringUnityEventPair
{
    public string key;
    public UnityEvent<IConfigurationBuilder> value;
}