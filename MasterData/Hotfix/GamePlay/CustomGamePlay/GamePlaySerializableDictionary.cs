using System;
using System.Collections.Generic;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class GamePlaySerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<TKey> _keys;

	[SerializeField]
	private List<TValue> _values;

	public GamePlaySerializableDictionary()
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
			Add(_keys[i], _values[i]);
		}
	}
}
