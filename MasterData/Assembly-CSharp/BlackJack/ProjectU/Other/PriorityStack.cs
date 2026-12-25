using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Other;

public class PriorityStack<T>
{
	public delegate void DelegateOnTopChanged(PriorityStack<T> p1);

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

	public void Init(int p1, T p2, DelegateOnTopChanged p3)
	{
		if (!m_isInitialized)
		{
			m_isInitialized = true;
			m_defaultPriority = p1;
			m_actionOnTopChanged = p3;
			AddItem(p1, p2);
		}
	}

	public void Uninit()
	{
		m_isInitialized = false;
		m_cachedInfoMap.Clear();
		m_topPriority = 0;
		m_defaultPriority = 0;
	}

	public bool IsTop(int p1)
	{
		return p1 >= m_topPriority;
	}

	public void AddItem(int p1, T p2)
	{
		if (!m_isInitialized)
		{
			return;
		}
		if (p1 < m_defaultPriority)
		{
			UnityEngine.Debug.LogError("Cannot Add Priority Less Than Default");
			return;
		}
		m_cachedInfoMap.set_Item(p1, p2);
		if (IsTop(p1))
		{
			ChangeTop(p1);
		}
	}

	public void Remove(int p1)
	{
		if (!m_isInitialized)
		{
			return;
		}
		if (p1 == m_defaultPriority)
		{
			UnityEngine.Debug.LogError("Cannot Remove Default Priority");
		}
		else if (m_cachedInfoMap.ContainsKey(p1))
		{
			T p2 = topValue;
			m_cachedInfoMap.Remove(p1);
			if (IsTop(p1))
			{
				RefreshTop(p2);
			}
		}
	}

	public void RemoveAll(params int[] p1)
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
				foreach (int num in p1)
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
		T p2 = topValue;
		for (int j = 0; j < m_tempIntList.Count; j++)
		{
			m_cachedInfoMap.Remove(m_tempIntList.get_Item(j));
		}
		m_tempIntList.Clear();
		if (flag)
		{
			RefreshTop(p2);
		}
	}

	private void RefreshTop(T p1)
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

	private void ChangeTop(int p1)
	{
		m_topPriority = p1;
		if (m_actionOnTopChanged != null)
		{
			m_actionOnTopChanged(this);
		}
	}
}
