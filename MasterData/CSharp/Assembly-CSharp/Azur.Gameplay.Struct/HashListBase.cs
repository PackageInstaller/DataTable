using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Core.Collection;
using UnityEngine;

namespace Azur.Gameplay.Struct;

[Serializable]
public abstract class HashListBase<TKey, TValue> : IEnumerable<System.Collections.Generic.KeyValuePair<TKey, TValue>>, IEnumerable
{
	[SerializeField]
	private List<TValue> m_entries = new List<TValue>();

	private Dictionary<TKey, TValue> m_dictionary;

	public List<TValue> luaList => m_entries;

	protected Dictionary<TKey, TValue> dictionary
	{
		get
		{
			if (m_dictionary == null)
			{
				RebuildDictionary();
			}
			return m_dictionary;
		}
	}

	public int Count => m_entries.Count;

	public IEnumerable<TKey> Keys
	{
		get
		{
			for (int i = 0; i < m_entries.Count; i++)
			{
				yield return ToKey(m_entries.get_Item(i));
			}
		}
	}

	public ReadOnlyList0GC<TValue> Values => m_entries;

	public TValue this[TKey key]
	{
		get
		{
			return dictionary.get_Item(key);
		}
		set
		{
			TKey val = ToKey(value);
			if (!EqualityComparer<TKey>.Default.Equals(key, val))
			{
				throw new ArgumentException($"值中提取的键 '{val}' 与指定键 '{key}' 不匹配");
			}
			if (dictionary.TryGetValue(val, out var _))
			{
				Remove(val);
			}
			Add(value);
		}
	}

	public void Add(TValue value)
	{
		TKey key = ToKey(value);
		dictionary.Add(key, value);
		m_entries.Add(value);
	}

	public bool TryAdd(TValue value)
	{
		TKey key = ToKey(value);
		if (dictionary.ContainsKey(key))
		{
			return false;
		}
		Add(value);
		return true;
	}

	public bool Remove(TKey key)
	{
		int num = FindIndexByKey(key);
		if (num < 0)
		{
			return false;
		}
		m_entries.RemoveAt(num);
		dictionary.Remove(key);
		return true;
	}

	public bool Remove(TValue value)
	{
		TKey key = ToKey(value);
		return Remove(key);
	}

	public bool ContainsKey(TKey key)
	{
		return dictionary.ContainsKey(key);
	}

	public bool ContainsValue(TValue value)
	{
		return m_entries.Contains(value);
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return dictionary.TryGetValue(key, out value);
	}

	public void Clear()
	{
		m_entries.Clear();
		dictionary.Clear();
	}

	public int FindIndexByKey(TKey key)
	{
		for (int i = 0; i < m_entries.Count; i++)
		{
			if (EqualityComparer<TKey>.Default.Equals(ToKey(m_entries.get_Item(i)), key))
			{
				return i;
			}
		}
		return -1;
	}

	public bool TryGetValueByIndex(int index, out TValue value)
	{
		int num;
		if (index >= 0)
		{
			num = ((index < m_entries.Count) ? 1 : 0);
			if (num != 0)
			{
				value = m_entries.get_Item(index);
				return (byte)num != 0;
			}
		}
		else
		{
			num = 0;
		}
		value = default;
		return (byte)num != 0;
	}

	public void RebuildDictionary()
	{
		if (m_dictionary == null)
		{
			m_dictionary = new Dictionary<TKey, TValue>(m_entries.Count);
		}
		else
		{
			m_dictionary.Clear();
		}
		for (int i = 0; i < m_entries.Count; i++)
		{
			TValue val = m_entries.get_Item(i);
			if (val != null)
			{
				TKey key = ToKey(val);
				if (!m_dictionary.TryAdd(key, val))
				{
					m_entries.RemoveAt(i);
					i--;
				}
			}
		}
	}

	public IEnumerator<System.Collections.Generic.KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		for (int i = 0; i < m_entries.Count; i++)
		{
			TValue value = m_entries.get_Item(i);
			TKey key = ToKey(value);
			yield return new System.Collections.Generic.KeyValuePair<TKey, TValue>(key, value);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public Dictionary<TKey, TValue> ToDictionary()
	{
		return new Dictionary<TKey, TValue>(dictionary);
	}

	public abstract TKey ToKey(TValue value);

	public void AddRange(IEnumerable<TValue> values)
	{
		if (values == null)
		{
			return;
		}
		foreach (TValue value in values)
		{
			Add(value);
		}
	}
}
