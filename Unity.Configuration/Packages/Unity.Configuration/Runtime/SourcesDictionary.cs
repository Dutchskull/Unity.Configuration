using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;

public static class SourcesDictionary
{
    public static void Add(this List<StringUnityEventPair> list, string key, UnityEvent<IConfigurationBuilder> @event)
    {
        StringUnityEventPair existing = list.Where(e => e.key == key).SingleOrDefault();
        if (existing != null)
        {
            list.Remove(existing);
            list.Add(new()
            {
                key = key,
                value = @event
            });
            return;
        }

        list.Add(new()
        {
            key = key,
            value = @event
        });
    }
}
