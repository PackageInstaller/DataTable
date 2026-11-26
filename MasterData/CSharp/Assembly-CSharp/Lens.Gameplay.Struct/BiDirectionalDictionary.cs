using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Struct;

public class BiDirectionalDictionary<TKey, TValue>
{
	private readonly Dictionary<TKey, TValue> forwardDictionary;

	private readonly Dictionary<TValue, TKey> reverseDictionary;

	public int Count => forwardDictionary.Count;

	public BiDirectionalDictionary()
	{
		forwardDictionary = new Dictionary<TKey, TValue>();
		reverseDictionary = new Dictionary<TValue, TKey>();
	}

	public void Add(TKey key, TValue value)
	{
		if (forwardDictionary.ContainsKey(key) || reverseDictionary.ContainsKey(value))
		{
			throw new ArgumentException("Key or Value already exists in the dictionary.");
		}
		forwardDictionary.set_Item(key, value);
		reverseDictionary.set_Item(value, key);
	}

	public bool TryGetValueByKey(TKey key, out TValue value)
	{
		return forwardDictionary.TryGetValue(key, out value);
	}

	public bool TryGetKeyByValue(TValue value, out TKey key)
	{
		return reverseDictionary.TryGetValue(value, out key);
	}

	public bool RemoveByKey(TKey key)
	{
		if (forwardDictionary.TryGetValue(key, out var value))
		{
			forwardDictionary.Remove(key);
			reverseDictionary.Remove(value);
			return true;
		}
		return false;
	}

	public bool RemoveByValue(TValue value)
	{
		if (reverseDictionary.TryGetValue(value, out var value2))
		{
			forwardDictionary.Remove(value2);
			reverseDictionary.Remove(value);
			return true;
		}
		return false;
	}

	public void Clear()
	{
		forwardDictionary.Clear();
		reverseDictionary.Clear();
	}
}
