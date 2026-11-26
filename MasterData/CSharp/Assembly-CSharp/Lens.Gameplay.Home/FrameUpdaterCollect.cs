using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Home;

public class FrameUpdaterCollect<T> where T : IFrameUpdateable
{
	private List<T> m_UpdateItems = new List<T>();

	private int m_CurrentIndex;

	private int m_MaxUpdatesPerFrame;

	public FrameUpdaterCollect(int maxUpdatesPerFrame = 1)
	{
		m_MaxUpdatesPerFrame = Math.Max(1, maxUpdatesPerFrame);
	}

	public void OnResetMaxNum(int maxUpdatesPerFrame)
	{
		m_MaxUpdatesPerFrame = Math.Max(1, maxUpdatesPerFrame);
	}

	public void OnAddItem(T item)
	{
		if (item != null && !m_UpdateItems.Contains(item))
		{
			m_UpdateItems.Add(item);
		}
	}

	public void OnRemoveItem(T item)
	{
		if (item != null)
		{
			m_UpdateItems.Remove(item);
			if (m_CurrentIndex >= m_UpdateItems.Count && m_UpdateItems.Count > 0)
			{
				m_CurrentIndex = 0;
			}
		}
	}

	public void OnClear()
	{
		m_UpdateItems.Clear();
		m_CurrentIndex = 0;
	}

	public void OnResetIndex()
	{
		m_CurrentIndex = 0;
	}

	public List<T> OnGetList()
	{
		return m_UpdateItems;
	}

	public void OnUpdate()
	{
		int count = m_UpdateItems.Count;
		if (count == 0)
		{
			return;
		}
		int num = 0;
		int currentIndex = m_CurrentIndex;
		while (num < m_MaxUpdatesPerFrame && count > 0)
		{
			if (m_CurrentIndex >= count)
			{
				m_CurrentIndex = 0;
			}
			if (m_CurrentIndex < count)
			{
				m_UpdateItems.get_Item(m_CurrentIndex).OnUpdateSingle();
				num++;
			}
			m_CurrentIndex++;
			if (m_CurrentIndex == currentIndex)
			{
				break;
			}
		}
	}
}
