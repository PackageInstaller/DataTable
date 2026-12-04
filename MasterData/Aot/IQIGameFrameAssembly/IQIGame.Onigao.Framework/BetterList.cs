using System.Collections;
using System.Collections.Generic;

namespace IQIGame.Onigao.Framework;

public class BetterList<TKey, TValue> : IEnumerable<TValue>, IEnumerable
{
	private List<TValue> m_betterList;

	private Dictionary<TKey, TValue> m_internalDic;

	public int Count => m_betterList.Count;

	public Dictionary<TKey, TValue>.KeyCollection keys => m_internalDic.Keys;

	public BetterList(int cap)
	{
		m_betterList = new List<TValue>(cap);
		m_internalDic = new Dictionary<TKey, TValue>(cap);
	}

	public BetterList()
	{
		m_betterList = new List<TValue>();
		m_internalDic = new Dictionary<TKey, TValue>();
	}

	public bool TryGetValue(TKey key, out TValue value)
	{
		return m_internalDic.TryGetValue(key, out value);
	}

	public bool ContainsKey(TKey key)
	{
		return m_internalDic.ContainsKey(key);
	}

	public void Add(TKey key, TValue value)
	{
		m_internalDic.Add(key, value);
		m_betterList.Add(value);
	}

	public bool Remove(TKey key)
	{
		bool flag = false;
		if (m_internalDic.TryGetValue(key, out var value))
		{
			flag = m_internalDic.Remove(key);
			if (flag)
			{
				m_betterList.Remove(value);
			}
		}
		return flag;
	}

	public void Clear()
	{
		m_betterList.Clear();
		m_internalDic.Clear();
	}

	public List<TValue>.Enumerator GetEnumerator()
	{
		return m_betterList.GetEnumerator();
	}

	IEnumerator<TValue> IEnumerable<TValue>.GetEnumerator()
	{
		return m_betterList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return m_betterList.GetEnumerator();
	}
}
