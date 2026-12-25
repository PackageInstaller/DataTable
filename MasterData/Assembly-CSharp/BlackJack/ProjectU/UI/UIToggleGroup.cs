using System;
using System.Collections;
using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public class UIToggleGroup
{
	public bool canToggleSame;

	public bool autoRefresh = true;

	public Action<int> actionOnSelectionChanged;

	private List<IToggleHandler> m_toggleList = new List<IToggleHandler>();

	private int m_selectedIndex = -1;

	private int m_nextIndex = -1;

	public int selectedIndex => m_selectedIndex;

	public void UpdateToggleList(IList p1)
	{
		m_toggleList.Clear();
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i) is IToggleHandler p2)
			{
				AddToggle(p2);
			}
		}
	}

	public void AddToggle(IToggleHandler p1)
	{
		if (!m_toggleList.Contains(p1))
		{
			p1.SetToggle(p1: false, p2: true);
			p1.toggleGroup = this;
			m_toggleList.Add(p1);
		}
	}

	public void ClearToggle()
	{
		m_toggleList.Clear();
	}

	public void Select(int p1, bool p2 = false)
	{
		SelectInterval(p1, p2, p3: true);
	}

	public void Refresh()
	{
		m_selectedIndex = m_nextIndex;
		for (int i = 0; i < m_toggleList.Count; i++)
		{
			ChangeToggle(i, i == m_selectedIndex);
		}
	}

	public void OnToggleClicked(IToggleHandler p1)
	{
		int p2 = m_toggleList.IndexOf(p1);
		SelectInterval(p2, p2: false, autoRefresh);
	}

	public void SelectInterval(int p1, bool p2, bool p3)
	{
		if (p1 < 0)
		{
			p1 = 0;
		}
		if (p1 >= m_toggleList.Count)
		{
			p1 = m_toggleList.Count - 1;
		}
		if (p1 != m_selectedIndex || canToggleSame || p2)
		{
			m_nextIndex = p1;
			if (actionOnSelectionChanged != null)
			{
				actionOnSelectionChanged(p1);
			}
			if (p3)
			{
				Refresh();
			}
		}
	}

	private void ChangeToggle(int p1, bool p2)
	{
		if (p1 >= 0 && p1 < m_toggleList.Count)
		{
			m_toggleList.get_Item(p1).SetToggle(p2, p2: false);
		}
	}
}
