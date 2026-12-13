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

	public void UpdateToggleList(IList _1)
	{
		m_toggleList.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) is IToggleHandler toggleHandler)
			{
				AddToggle(toggleHandler);
			}
		}
	}

	public void AddToggle(IToggleHandler _1)
	{
		if (!m_toggleList.Contains(_1))
		{
			_1.SetToggle(false, true);
			_1.toggleGroup = this;
			m_toggleList.Add(_1);
		}
	}

	public void ClearToggle()
	{
		m_toggleList.Clear();
	}

	public void Select(int _1, bool _1 = false)
	{
		SelectInterval(_1, _1, _1: true);
	}

	public void Refresh()
	{
		m_selectedIndex = m_nextIndex;
		for (int i = 0; i < m_toggleList.Count; i++)
		{
			ChangeToggle(i, i == m_selectedIndex);
		}
	}

	public void OnToggleClicked(IToggleHandler _1)
	{
		int num = m_toggleList.IndexOf(_1);
		SelectInterval(num, _1: false, autoRefresh);
	}

	public void SelectInterval(int _1, bool _1, bool _1)
	{
		if (_1 < 0)
		{
			_1 = 0;
		}
		if (_1 >= m_toggleList.Count)
		{
			_1 = m_toggleList.Count - 1;
		}
		if (_1 != m_selectedIndex || canToggleSame || _1)
		{
			m_nextIndex = _1;
			if (actionOnSelectionChanged != null)
			{
				actionOnSelectionChanged(_1);
			}
			if (_1)
			{
				Refresh();
			}
		}
	}

	private void ChangeToggle(int _1, bool _1)
	{
		if (_1 >= 0 && _1 < m_toggleList.Count)
		{
			m_toggleList.get_Item(_1).SetToggle(_1, _1: false);
		}
	}
}
