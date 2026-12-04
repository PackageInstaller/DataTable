using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<TKey> _keys;

	[SerializeField]
	private List<TValue> _values;

	public SerializableDictionary()
	{
		_keys = new List<TKey>();
		_values = new List<TValue>();
	}

	public void OnBeforeSerialize()
	{
	}

	public void AddKeyAndValue(TKey key, TValue value)
	{
		_keys.Add(key);
		_values.Add(value);
		Add(key, value);
	}

	public void OnAfterDeserialize()
	{
		Clear();
		int num = Mathf.Min(_keys.Count, _values.Count);
		for (int i = 0; i < num; i++)
		{
			if (ContainsKey(_keys.get_Item(i)))
			{
				Remove(_keys.get_Item(i));
			}
			Add(_keys.get_Item(i), _values.get_Item(i));
		}
	}
}
