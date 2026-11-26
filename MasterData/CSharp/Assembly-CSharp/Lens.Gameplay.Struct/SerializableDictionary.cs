using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Struct;

[Serializable]
public class SerializableDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable, ISerializationCallbackReceiver
{
	[SerializeField]
	public List<TKey> m_Keys = new List<TKey>();

	[SerializeField]
	public List<TValue> m_Values = new List<TValue>();

	private Dictionary<TKey, TValue> m_Dict = new Dictionary<TKey, TValue>();

	public TValue this[TKey key]
	{
		get
		{
			return m_Dict.get_Item(key);
		}
		set
		{
			if (m_Dict.ContainsKey(key))
			{
				m_Dict.set_Item(key, value);
				int num = m_Keys.IndexOf(key);
				if (num >= 0)
				{
					m_Values.set_Item(num, value);
				}
			}
			else
			{
				m_Dict.set_Item(key, value);
				m_Keys.Add(key);
				m_Values.Add(value);
			}
		}
	}

	public int Count => m_Dict.Count;

	public bool IsReadOnly => false;

	public ICollection<TKey> Keys => m_Dict.Keys;

	public ICollection<TValue> Values => m_Dict.Values;

	public void Add(TKey key, TValue value)
	{
		m_Dict.Add(key, value);
		m_Keys.Add(key);
		m_Values.Add(value);
	}

	public void Add(KeyValuePair<TKey, TValue> item)
	{
		Add(item.Key, item.Value);
	}

	public bool ContainsKey(TKey key)
	{
		return m_Dict.ContainsKey(key);
	}

	public bool Remove(TKey key)
	{
		if (m_Dict.ContainsKey(key))
		{
			m_Dict.get_Item(key);
			bool flag = m_Dict.Remove(key);
			if (flag)
			{
				int num = m_Keys.IndexOf(key);
				if (num >= 0)
				{
					m_Keys.RemoveAt(num);
					m_Values.RemoveAt(num);
				}
			}
			return flag;
		}
		return false;
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return m_Dict.TryGetValue(key, out value);
	}

	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		if (m_Dict.TryGetValue(item.Key, out var value))
		{
			return EqualityComparer<TValue>.Default.Equals(value, item.Value);
		}
		return false;
	}

	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
	{
		foreach (KeyValuePair<TKey, TValue> item in m_Dict)
		{
			array[arrayIndex++] = item;
		}
	}

	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		if (m_Dict.ContainsKey(item.Key) && m_Dict.TryGetValue(item.Key, out var value) && EqualityComparer<TValue>.Default.Equals(value, item.Value))
		{
			return Remove(item.Key);
		}
		return false;
	}

	public void Clear()
	{
		m_Dict.Clear();
		m_Keys.Clear();
		m_Values.Clear();
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return m_Dict.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public void OnBeforeSerialize()
	{
		if (m_Keys.Count == m_Values.Count && m_Keys.Count == m_Dict.Count)
		{
			return;
		}
		m_Keys.Clear();
		m_Values.Clear();
		foreach (KeyValuePair<TKey, TValue> item in m_Dict)
		{
			m_Keys.Add(item.Key);
			m_Values.Add(item.Value);
		}
	}

	public void OnAfterDeserialize()
	{
		m_Dict.Clear();
		int num = Mathf.Min(m_Keys.Count, m_Values.Count);
		for (int i = 0; i < num; i++)
		{
			try
			{
				m_Dict.set_Item(m_Keys.get_Item(i), m_Values.get_Item(i));
			}
			catch (Exception)
			{
				Debug.LogError("Key 和 Value 数量不匹配或存在重复键，序列化可能出错了。");
			}
		}
	}
}
