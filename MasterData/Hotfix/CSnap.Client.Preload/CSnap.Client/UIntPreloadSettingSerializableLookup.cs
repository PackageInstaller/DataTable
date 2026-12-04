using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class UIntPreloadSettingSerializableLookup : IEnumerable<KeyValuePair<uint, PreloadSetting>>, IEnumerable
{
	[SerializeField]
	private List<uint> keys = new List<uint>();

	[SerializeField]
	private List<PreloadSetting> values = new List<PreloadSetting>();

	public PreloadSetting this[uint key]
	{
		get
		{
			int num = keys.IndexOf(key);
			if (num < 0)
			{
				return null;
			}
			return values.get_Item(num);
		}
		set
		{
			int num = keys.IndexOf(key);
			if (num >= 0)
			{
				values.set_Item(num, value);
			}
			else
			{
				Add(key, value);
			}
		}
	}

	public void Add(uint key, PreloadSetting value)
	{
		keys.Add(key);
		values.Add(value);
	}

	public bool Remove(uint key)
	{
		int num = keys.IndexOf(key);
		if (num < 0)
		{
			return false;
		}
		keys.RemoveAt(num);
		values.RemoveAt(num);
		return true;
	}

	public void Clear()
	{
		keys.Clear();
		values.Clear();
	}

	public IEnumerator<KeyValuePair<uint, PreloadSetting>> GetEnumerator()
	{
		for (int i = 0; i < keys.Count; i++)
		{
			yield return new KeyValuePair<uint, PreloadSetting>(keys.get_Item(i), values.get_Item(i));
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public bool ContainsKey(uint key)
	{
		return keys.Contains(key);
	}

	public bool TryGetValue(uint key, out PreloadSetting value)
	{
		int num = keys.IndexOf(key);
		if (num >= 0)
		{
			value = values.get_Item(num);
			return true;
		}
		value = null;
		return false;
	}
}
