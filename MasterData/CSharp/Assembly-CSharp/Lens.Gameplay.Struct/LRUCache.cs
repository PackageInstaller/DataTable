using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Struct;

public class LRUCache<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	private readonly Dictionary<TKey, TValue> m_dic = new Dictionary<TKey, TValue>();

	private readonly LinkedList<TKey> m_link = new LinkedList<TKey>();

	private const float FACTOR = 1.2f;

	private int m_maxCount;

	private int m_limit;

	public Func<TKey, TValue, bool> removeCall;

	public int Count => m_link.Count;

	public TKey FirstKey => m_link.First.Value;

	public TValue FirstValue => m_dic.get_Item(m_link.First.Value);

	public LRUCache(int maxCount = 50, Func<TKey, TValue, bool> removeCall = null)
	{
		this.removeCall = removeCall;
		SetMaxCount(maxCount);
	}

	public void SetMaxCount(int maxCount)
	{
		m_maxCount = Mathf.Max(maxCount, 1);
		m_limit = Mathf.CeilToInt(1.2f * (float)maxCount);
	}

	public TValue Get(TKey key)
	{
		if (m_dic.TryGetValue(key, out var value))
		{
			m_link.Remove(key);
			m_link.AddFirst(key);
			return value;
		}
		return default;
	}

	public bool Contains(TKey key)
	{
		return m_dic.ContainsKey(key);
	}

	public void Dispose()
	{
		if (removeCall != null)
		{
			foreach (KeyValuePair<TKey, TValue> item in m_dic)
			{
				removeCall(item.Key, item.Value);
			}
		}
		Reset();
	}

	private void Reset()
	{
		m_dic.Clear();
		m_link.Clear();
	}

	public bool Add(TKey key, TValue value)
	{
		bool flag = !m_dic.ContainsKey(key);
		if (flag)
		{
			int num = Count - m_limit;
			if (num >= 0)
			{
				TriggerGarbage(num);
			}
			m_link.AddFirst(key);
		}
		else
		{
			m_link.Remove(key);
			m_link.AddFirst(key);
		}
		m_dic.set_Item(key, value);
		return flag;
	}

	public bool Remove(TKey key)
	{
		bool flag = m_dic.ContainsKey(key);
		if (flag)
		{
			m_dic.Remove(key);
			m_link.Remove(key);
		}
		return flag;
	}

	private void TriggerGarbage(int minus)
	{
		int num = minus;
		LinkedListNode<TKey> linkedListNode = m_link.Last;
		while (minus > 0 && linkedListNode != null)
		{
			TKey value = linkedListNode.Value;
			if (removeCall == null || removeCall(value, m_dic.get_Item(value)))
			{
				Remove(value);
				minus--;
			}
			linkedListNode = linkedListNode.Previous ?? m_link.First;
		}
		if (num == minus)
		{
			int maxCount = (int)Math.Ceiling((double)m_maxCount * 1.5);
			SetMaxCount(maxCount);
		}
	}

	public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
	{
		return m_dic.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
