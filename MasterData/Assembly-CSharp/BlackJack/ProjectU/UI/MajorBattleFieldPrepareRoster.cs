using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldPrepareRoster
{
	private readonly int[] m_commanders;

	private readonly int[] m_deputies;

	private bool m_selectedCommander;

	private int m_selectedIndex;

	public bool SelectedCommander => m_selectedCommander;

	public int SelectedIndex => m_selectedIndex;

	public MajorBattleFieldPrepareRoster(int p1, int p2)
	{
		m_commanders = new int[p1];
		m_deputies = new int[p2];
		m_selectedCommander = true;
		RefreshEmptySelection();
	}

	public int GetCharacter(bool p1, int p2)
	{
		return (p1 ? m_commanders : m_deputies)[p2];
	}

	public void SelectEmptyGroup(bool p1)
	{
		if (Array.IndexOf(p1 ? m_commanders : m_deputies, 0) >= 0)
		{
			m_selectedCommander = p1;
			RefreshEmptySelection();
		}
	}

	public bool Toggle(int p1)
	{
		int[] array = (m_selectedCommander ? m_commanders : m_deputies);
		int[] array2 = (m_selectedCommander ? m_deputies : m_commanders);
		if (p1 <= 0)
		{
			return false;
		}
		int num = Array.IndexOf(array, p1);
		if (num >= 0)
		{
			Remove(m_selectedCommander, num);
			return true;
		}
		num = Array.IndexOf(array2, p1);
		if (num >= 0)
		{
			Remove(!m_selectedCommander, num);
			return true;
		}
		num = Array.IndexOf(array, 0);
		if (num < 0)
		{
			return false;
		}
		array[num] = p1;
		RefreshEmptySelection();
		return true;
	}

	public void Remove(bool p1, int p2)
	{
		int[] array = (p1 ? m_commanders : m_deputies);
		if (array[p2] != 0)
		{
			for (int i = p2 + 1; i < array.Length; i++)
			{
				array[i - 1] = array[i];
			}
			array[array.Length - 1] = 0;
			RefreshEmptySelection();
		}
	}

	private void RefreshEmptySelection()
	{
		m_selectedIndex = Array.IndexOf(m_selectedCommander ? m_commanders : m_deputies, 0);
		if (m_selectedIndex < 0)
		{
			int num = Array.IndexOf(m_selectedCommander ? m_deputies : m_commanders, 0);
			if (num >= 0)
			{
				m_selectedCommander = !m_selectedCommander;
				m_selectedIndex = num;
			}
		}
	}

	public void CopyLists(List<int> p1, List<int> p2)
	{
		p1.Clear();
		p2.Clear();
		int[] commanders = m_commanders;
		foreach (int num in commanders)
		{
			if (num != 0)
			{
				p1.Add(num);
			}
		}
		commanders = m_deputies;
		foreach (int num2 in commanders)
		{
			if (num2 != 0)
			{
				p2.Add(num2);
			}
		}
	}
}
