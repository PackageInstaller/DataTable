using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class MapLvTabGroup_New : UIModule
{
	protected const string SCROLL_LEVEL = "scrollLevel";

	protected const string SELECT_INDEX = "selectIndex";

	protected const string INIT_INDEX = "initIndex";

	protected const string NEED_UPDATE_SCROLL_LIST_DATA = "needUpdateScrollListData";

	protected const string ON_SELECT_CALLBACK = "onSelectCallback";

	protected LListBinderModuleWrap<CellWorldLevel> m_scrollLevel;

	protected LScrollListViewSampleAnimBinderWrapInt m_selectIndex;

	protected LScrollListViewSampleAnimBinderWrapInt m_initIndex;

	protected LScrollListViewSampleAnimBinderWrapBool m_needUpdateScrollListData;

	protected LScrollListViewSampleAnimBinderWrap<UnityAction<int>> m_onSelectCallback;

	protected const string LOOP_LIST_VIEW_ROOT = "LoopListViewRoot";

	protected RectTransform m_loopListViewRoot;

	private const string SfxLevelTurn = "Play_SFX_System_UI_Bond_LeveleTurn";

	private readonly List<MapLvTabData> m_tabDataList = new List<MapLvTabData>();

	private int m_currentListIndex = -1;

	public int SelectedDifficultLv
	{
		get
		{
			if (m_currentListIndex < 0 || m_currentListIndex >= m_tabDataList.Count)
			{
				return -1;
			}
			return m_tabDataList.get_Item(m_currentListIndex).difficultLv;
		}
	}

	public int TabCount => m_tabDataList.Count;

	public event Action<int> OnSelectedTabIdChanged;

	public override void BindComponent()
	{
		base.BindComponent();
		m_loopListViewRoot = bind.GetComponent<RectTransform>("LoopListViewRoot");
		m_scrollLevel = new LListBinderModuleWrap<CellWorldLevel>("scrollLevel", bind, this);
		m_selectIndex = new LScrollListViewSampleAnimBinderWrapInt("selectIndex", bind);
		m_initIndex = new LScrollListViewSampleAnimBinderWrapInt("initIndex", bind);
		m_needUpdateScrollListData = new LScrollListViewSampleAnimBinderWrapBool("needUpdateScrollListData", bind);
		m_onSelectCallback = new LScrollListViewSampleAnimBinderWrap<UnityAction<int>>("onSelectCallback", bind);
	}

	public override void UnBindComponent()
	{
		m_onSelectCallback.Remove = OnAnimSelectIndex;
		m_scrollLevel.Dispose();
		base.UnBindComponent();
	}

	public int GetCurrentListIndex()
	{
		if (m_currentListIndex < 0)
		{
			return 0;
		}
		return m_currentListIndex;
	}

	public override void Created()
	{
		m_scrollLevel.SetOnAddAction(OnAddCell);
		m_onSelectCallback.Add = OnAnimSelectIndex;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_tabDataList.Count != 0)
		{
			m_currentListIndex = Mathf.Clamp(m_currentListIndex, 0, m_tabDataList.Count - 1);
			m_initIndex.Value = m_currentListIndex;
			RefreshLevelSign();
		}
	}

	public void SetData(List<MapLvTabData> tabs, int selectIndex = 0, bool centerSelectedWithoutTween = false)
	{
		m_tabDataList.Clear();
		if (tabs != null)
		{
			m_tabDataList.AddRange(tabs);
		}
		m_scrollLevel.Count = m_tabDataList.Count;
		if (m_tabDataList.Count == 0)
		{
			m_currentListIndex = -1;
			return;
		}
		int num = Mathf.Clamp(selectIndex, 0, m_tabDataList.Count - 1);
		m_needUpdateScrollListData.Value = true;
		if (centerSelectedWithoutTween)
		{
			m_initIndex.Value = num;
		}
		else
		{
			m_selectIndex.Value = num;
		}
		m_currentListIndex = num;
		NotifySelectedDifficultLv(m_tabDataList.get_Item(num).difficultLv);
	}

	public bool TrySelectListIndex(int listIndex)
	{
		if (listIndex < 0 || listIndex >= m_tabDataList.Count)
		{
			return false;
		}
		if (m_currentListIndex == listIndex)
		{
			return true;
		}
		m_selectIndex.Value = listIndex;
		return true;
	}

	public bool TrySelectPreviousTab()
	{
		int currentListIndex = GetCurrentListIndex();
		if (currentListIndex <= 0)
		{
			return false;
		}
		return TrySelectListIndex(currentListIndex - 1);
	}

	public bool TrySelectNextTab()
	{
		int currentListIndex = GetCurrentListIndex();
		if (currentListIndex >= m_tabDataList.Count - 1)
		{
			return false;
		}
		return TrySelectListIndex(currentListIndex + 1);
	}

	private void OnAddCell(GameObject go, int index, bool isReload, CellWorldLevel cell)
	{
		if (index >= 0 && index < m_tabDataList.Count && cell != null)
		{
			cell.SetData(m_tabDataList.get_Item(index), index, OnCellClick);
			cell.SetSelected(index == m_currentListIndex);
		}
	}

	private void OnCellClick(int listIndex)
	{
		TrySelectListIndex(listIndex);
	}

	private void OnAnimSelectIndex(int listIndex)
	{
		if (listIndex >= 0 && listIndex < m_tabDataList.Count && m_currentListIndex != listIndex)
		{
			m_currentListIndex = listIndex;
			GameAudioManager.PlaySound("Play_SFX_System_UI_Bond_LeveleTurn");
			NotifySelectedDifficultLv(m_tabDataList.get_Item(listIndex).difficultLv);
		}
	}

	private void RefreshLevelSign()
	{
		TableComponent<CellWorldLevel> moduleTable = m_scrollLevel.ModuleTable;
		if (moduleTable == null)
		{
			return;
		}
		for (int i = 0; i < m_tabDataList.Count; i++)
		{
			if (moduleTable.TryGetCell(i, out var cell))
			{
				cell.SetSelected(i == m_currentListIndex);
			}
		}
	}

	private void NotifySelectedDifficultLv(int difficultLv)
	{
		RefreshLevelSign();
		OnSelectedTabIdChanged?.Invoke(difficultLv);
	}
}
