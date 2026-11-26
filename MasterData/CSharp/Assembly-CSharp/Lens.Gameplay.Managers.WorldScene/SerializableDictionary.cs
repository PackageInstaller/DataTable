using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class SerializableDictionary<TKey, TValue>
{
	public List<TKey> keys;

	public List<TValue> values;

	public SerializableDictionary(Dictionary<TKey, TValue> dictionary)
	{
		keys = new List<TKey>();
		values = new List<TValue>();
		foreach (KeyValuePair<TKey, TValue> item in dictionary)
		{
			keys.Add(item.Key);
			values.Add(item.Value);
		}
	}

	public static implicit operator SerializableDictionary<TKey, TValue>(Dictionary<TKey, TValue> dictionary)
	{
		return new SerializableDictionary<TKey, TValue>(dictionary);
	}

	public Dictionary<TKey, TValue> ToDictionary()
	{
		Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
		for (int i = 0; i < keys.Count; i++)
		{
			dictionary.Add(keys.get_Item(i), values.get_Item(i));
		}
		return dictionary;
	}
}
