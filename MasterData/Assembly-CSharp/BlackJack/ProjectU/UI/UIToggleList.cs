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

	public void Create(Transform _1, int _1, int _1, bool _1, int _1 = -1)
	{
		m_itemListRoot = _1;
		for (int i = _1; i < m_itemListRoot.childCount; i++)
		{
			if (i >= _1)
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
		m_isAutoExclusive = _1;
		m_defaultToggleIdx = _1;
		m_toggleFlag = 0;
	}

	public virtual bool ToggleClickableCheck(T _1)
	{
		return true;
	}

	public virtual void OnSelectChanged(T _1)
	{
		if (_1.m_isSelected && m_isAutoExclusive)
		{
			for (int i = 0; i < m_toggleList.Count; i++)
			{
				if (!(m_toggleList.get_Item(i) == _1) && m_toggleList.get_Item(i).m_isSelected)
				{
					m_toggleList.get_Item(i).SetSelected(false, false);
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
			m_toggleList.get_Item(m_defaultToggleIdx).SetSelected(true, false);
			m_toggleFlag |= 1 << m_defaultToggleIdx;
			m_toggleIdx = m_defaultToggleIdx;
		}
	}

	public T GetToggle(int _1)
	{
		if (_1 >= 0 && _1 < m_toggleList.Count)
		{
			return m_toggleList.get_Item(_1);
		}
		return null;
	}

	public bool CheckToggleSelect(int _1)
	{
		return (m_toggleFlag & _1) != 0;
	}

	public int ToggleFlagWithMask(int _1)
	{
		return m_toggleFlag & _1;
	}

	public void ResetSelect(int _1)
	{
		m_toggleIdx = -1;
		m_toggleFlag = _1 & ~(-1 << m_toggleList.Count);
		for (int i = 0; i < m_toggleList.Count; i++)
		{
			if (CheckToggleSelect(1 << i))
			{
				m_toggleList.get_Item(i).SetSelected(true, false);
				m_toggleIdx = i;
			}
			else
			{
				m_toggleList.get_Item(i).SetSelected(false, false);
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
