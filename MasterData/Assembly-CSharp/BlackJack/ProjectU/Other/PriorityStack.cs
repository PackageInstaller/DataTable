using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Other;

public class PriorityStack<T>
{
	public delegate void DelegateOnTopChanged(PriorityStack<T> _1);

	private static readonly List<int> m_tempIntList = new List<int>();

	private Dictionary<int, T> m_cachedInfoMap = new Dictionary<int, T>();

	private int m_topPriority;

	private int m_defaultPriority;

	private bool m_isInitialized;

	public string name;

	private DelegateOnTopChanged m_actionOnTopChanged;

	public T topValue => m_cachedInfoMap.get_Item(m_topPriority);

	public T defaultValue => m_cachedInfoMap.get_Item(m_defaultPriority);

	public int TopKey => m_topPriority;

	public bool isEmpty => m_cachedInfoMap.Count == 0;

	public void Init(int _1, T _1, DelegateOnTopChanged _1)
	{
		if (!m_isInitialized)
		{
			m_isInitialized = true;
			m_defaultPriority = _1;
			m_actionOnTopChanged = _1;
			AddItem(_1, _1);
		}
	}

	public void Uninit()
	{
		m_isInitialized = false;
		m_cachedInfoMap.Clear();
		m_topPriority = 0;
		m_defaultPriority = 0;
	}

	public bool IsTop(int _1)
	{
		return _1 >= m_topPriority;
	}

	public void AddItem(int _1, T _1)
	{
		if (!m_isInitialized)
		{
			return;
		}
		if (_1 < m_defaultPriority)
		{
			UnityEngine.Debug.LogError("Cannot Add Priority Less Than Default");
			return;
		}
		m_cachedInfoMap.set_Item(_1, _1);
		if (IsTop(_1))
		{
			ChangeTop(_1);
		}
	}

	public void Remove(int _1)
	{
		if (!m_isInitialized)
		{
			return;
		}
		if (_1 == m_defaultPriority)
		{
			UnityEngine.Debug.LogError("Cannot Remove Default Priority");
		}
		else if (m_cachedInfoMap.ContainsKey(_1))
		{
			T val = topValue;
			m_cachedInfoMap.Remove(_1);
			if (IsTop(_1))
			{
				RefreshTop(val);
			}
		}
	}

	public void RemoveAll(params int[] _1)
	{
		if (!m_isInitialized)
		{
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<int, T> item in m_cachedInfoMap)
		{
			bool flag2 = item.Key != m_defaultPriority;
			if (flag2)
			{
				foreach (int num in _1)
				{
					if (item.Key == num)
					{
						flag2 = false;
						break;
					}
				}
			}
			if (flag2)
			{
				if (IsTop(item.Key))
				{
					flag = true;
				}
				m_tempIntList.Add(item.Key);
			}
		}
		T val = topValue;
		for (int j = 0; j < m_tempIntList.Count; j++)
		{
			m_cachedInfoMap.Remove(m_tempIntList.get_Item(j));
		}
		m_tempIntList.Clear();
		if (flag)
		{
			RefreshTop(val);
		}
	}

	private void RefreshTop(T _1)
	{
		int num = int.MinValue;
		foreach (KeyValuePair<int, T> item in m_cachedInfoMap)
		{
			if (item.Key > num)
			{
				num = item.Key;
			}
		}
		ChangeTop(num);
	}

	private void ChangeTop(int _1)
	{
		m_topPriority = _1;
		if (m_actionOnTopChanged != null)
		{
			m_actionOnTopChanged(this);
		}
	}
}
