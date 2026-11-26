using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools.CustomBoneEffect;

[Serializable]
public class CustomDictionary<T1, T2>
{
	[NonReorderable]
	[SerializeField]
	private List<T1> m_keys = new List<T1>();

	[NonReorderable]
	[SerializeField]
	private List<T2> m_values = new List<T2>();

	public int Count => m_keys.Count;

	public List<T1> Keys => m_keys;

	public List<T2> Values => m_values;

	public T2 this[T1 key]
	{
		get
		{
			int index = GetIndex(key);
			if (index == -1)
			{
				T1 val = key;
				Debug.LogError("不存在Key" + val);
				return default;
			}
			return m_values.get_Item(index);
		}
		set
		{
			int num = GetIndex(key);
			if (num == -1)
			{
				num = Count;
				Add(key, value);
			}
			m_keys.set_Item(num, key);
			m_values.set_Item(num, value);
		}
	}

	private int GetIndex(T1 key)
	{
		for (int i = 0; i < Count; i++)
		{
			if (m_keys.get_Item(i).Equals(key))
			{
				return i;
			}
		}
		return -1;
	}

	private int GetIndex(T2 value)
	{
		for (int i = 0; i < Count; i++)
		{
			if (m_values.get_Item(i).Equals(value))
			{
				return i;
			}
		}
		return -1;
	}

	public bool ContainsKey(T1 key)
	{
		return GetIndex(key) >= 0;
	}

	public bool TryGetValue(T1 key, out T2 value)
	{
		int index = GetIndex(key);
		if (index >= 0)
		{
			value = m_values.get_Item(index);
			return true;
		}
		value = default;
		return false;
	}

	public bool ContainsValue(T2 value)
	{
		return GetIndex(value) >= 0;
	}

	public bool Add(T1 key, T2 value)
	{
		if (ContainsKey(key))
		{
			T1 val = key;
			Debug.LogError("错误,有重复key" + val);
			return false;
		}
		m_keys.Add(key);
		m_values.Add(value);
		return true;
	}

	public void Remove(T1 key)
	{
		RemoveByKey(key);
	}

	public void RemoveByKey(T1 key)
	{
		int index = GetIndex(key);
		if (index != -1)
		{
			m_keys.RemoveAt(index);
			m_values.RemoveAt(index);
		}
	}

	public void RemoveByValue(T2 value)
	{
		int index = GetIndex(value);
		if (index != -1)
		{
			m_keys.RemoveAt(index);
			m_values.RemoveAt(index);
		}
	}

	public void Clear()
	{
		m_keys.Clear();
		m_values.Clear();
	}

	public List<T1> GetKeys()
	{
		return m_keys;
	}

	public List<T2> GetValues()
	{
		return m_values;
	}
}
