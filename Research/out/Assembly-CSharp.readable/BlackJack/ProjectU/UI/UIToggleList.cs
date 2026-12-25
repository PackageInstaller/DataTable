using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UIToggleList<T> where T : UIToggleItemBase
{
	public Action<int> m_eventOnToggleSetChanged;

	public int m_toggleFlag;

	public int m_toggleIdx;

	public bool m_isAutoExclusive;

	public int m_defaultToggleIdx;

	public List<T> m_toggleList = new List<T>();

	public Transform m_itemListRoot;

	public void Create(Transform p1, int p2, int p3, bool p4, int p5 = -1)
	{
		m_itemListRoot = p1;
		for (int i = p2; i < m_itemListRoot.childCount; i++)
		{
			if (i >= p3)
			{
				break;
			}
			Transform child = m_itemListRoot.GetChild(i);
			T itemToggleCtrl = GameObjectUtility.AddControllerToGameObject<T>(child.gameObject);
			itemToggleCtrl.m_clickableCheckFunc = () => ToggleClickableCheck(itemToggleCtrl);
			itemToggleCtrl.m_selectionChangeAction = () =>
			{
				OnSelectChanged(itemToggleCtrl);
			};
			m_toggleList.Add(itemToggleCtrl);
		}
		m_isAutoExclusive = p4;
		m_defaultToggleIdx = p5;
		m_toggleFlag = 0;
	}

	public virtual bool ToggleClickableCheck(T p1)
	{
		return true;
	}

	public virtual void OnSelectChanged(T p1)
	{
		if (p1.m_isSelected && m_isAutoExclusive)
		{
			for (int i = 0; i < m_toggleList.Count; i++)
			{
				if (!(m_toggleList.get_Item(i) == p1) && m_toggleList.get_Item(i).m_isSelected)
				{
					m_toggleList.get_Item(i).SetSelected(p1: false, p2: false);
				}
			}
		}
		UpdateToggleFlag();
		if (m_eventOnToggleSetChanged != null)
		{
			m_eventOnToggleSetChanged(m_toggleFlag);
		}
	}

	public void UpdateToggleFlag()
	{
		m_toggleFlag = 0;
		m_toggleIdx = -1;
		for (int i = 0; i < m_toggleList.Count; i++)
		{
			if (m_toggleList.get_Item(i).m_isSelected)
			{
				m_toggleFlag |= 1 << i;
				m_toggleIdx = i;
			}
		}
		if (m_toggleFlag == 0 && m_defaultToggleIdx >= 0)
		{
			m_toggleList.get_Item(m_defaultToggleIdx).SetSelected(p1: true, p2: false);
			m_toggleFlag |= 1 << m_defaultToggleIdx;
			m_toggleIdx = m_defaultToggleIdx;
		}
	}

	public T GetToggle(int p1)
	{
		if (p1 >= 0 && p1 < m_toggleList.Count)
		{
			return m_toggleList.get_Item(p1);
		}
		return null;
	}

	public bool CheckToggleSelect(int p1)
	{
		return (m_toggleFlag & p1) != 0;
	}

	public int ToggleFlagWithMask(int p1)
	{
		return m_toggleFlag & p1;
	}

	public void ResetSelect(int p1)
	{
		m_toggleIdx = -1;
		m_toggleFlag = p1 & ~(-1 << m_toggleList.Count);
		for (int i = 0; i < m_toggleList.Count; i++)
		{
			if (CheckToggleSelect(1 << i))
			{
				m_toggleList.get_Item(i).SetSelected(p1: true, p2: false);
				m_toggleIdx = i;
			}
			else
			{
				m_toggleList.get_Item(i).SetSelected(p1: false, p2: false);
			}
		}
		if (m_eventOnToggleSetChanged != null)
		{
			m_eventOnToggleSetChanged(m_toggleFlag);
		}
	}

	public bool IsSelectAll()
	{
		if (m_isAutoExclusive)
		{
			return false;
		}
		int num = ~(-1 << m_toggleList.Count);
		return (m_toggleFlag & num) == num;
	}
}
