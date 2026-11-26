using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class MapLvTabGroup : UIModule
{
	private const string L_LIST_TAB = "lList_tab";

	private LList m_listTab;

	private RectTransform m_tabListMoveRoot;

	private const string RECT_TAB_LIST_MOVE_ROOT = "rect_mapLvTabMoveRoot";

	private const float CenterMoveDuration = 0.3f;

	private TableComponent<MapLvTabGroupItem> m_tableTabCells;

	private LTabGroup m_tabGroup;

	private readonly List<MapLvTabData> m_tabDataList = new List<MapLvTabData>();

	private Tweener m_contentMoveTween;

	private bool m_centerNextScrollWithoutTween;

	private bool m_selectChangeHandled;

	public int SelectedDifficultLv
	{
		get
		{
			if (!(m_tabGroup != null))
			{
				return -1;
			}
			return m_tabGroup.SelectedId;
		}
	}

	public int TabCount => m_tabDataList.Count;

	public event Action<int> OnSelectedTabIdChanged;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listTab = bind.GetComponent<LList>("lList_tab");
		m_tabListMoveRoot = bind.GetComponent<RectTransform>("rect_mapLvTabMoveRoot");
		m_tableTabCells = AddComponent<TableComponent<MapLvTabGroupItem>>();
		if (m_listTab != null)
		{
			LList listTab = m_listTab;
			listTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTab.onAddHandler, new Action<GameObject, int, bool>(OnAddTabCell));
		}
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		if (m_tabGroup != null)
		{
			m_tabGroup.onSelectTabId.RemoveListener(OnTabGroupSelectId);
		}
		if (m_listTab != null)
		{
			LList listTab = m_listTab;
			listTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTab.onAddHandler, new Action<GameObject, int, bool>(OnAddTabCell));
		}
	}

	public override void Created()
	{
		m_tabGroup = gameObject.GetComponentInChildren<LTabGroup>(includeInactive: true);
		if (m_tabGroup != null)
		{
			m_tabGroup.onSelectTabId.AddListener(OnTabGroupSelectId);
		}
	}

	public int GetCurrentListIndex()
	{
		if (m_tabDataList.Count == 0)
		{
			return 0;
		}
		int num = ((m_tabGroup != null) ? m_tabGroup.SelectedId : (-1));
		for (int i = 0; i < m_tabDataList.Count; i++)
		{
			if (m_tabDataList.get_Item(i).index == num)
			{
				return i;
			}
		}
		return 0;
	}

	public bool TrySelectListIndex(int listIndex)
	{
		if (m_tabGroup == null || listIndex < 0 || listIndex >= m_tabDataList.Count)
		{
			return false;
		}
		int index = m_tabDataList.get_Item(listIndex).index;
		m_selectChangeHandled = false;
		m_tabGroup.SelectItemById(index);
		if (!m_selectChangeHandled)
		{
			RefreshVisualAndScrollToTab(index, animated: true);
		}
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

	public override void OnClose()
	{
		m_contentMoveTween?.Kill();
		m_contentMoveTween = null;
		base.OnClose();
	}

	public void SetData(List<MapLvTabData> tabs, int selectIndex = 0, bool centerSelectedWithoutTween = false)
	{
		m_tabDataList.Clear();
		if (tabs != null)
		{
			m_tabDataList.AddRange(tabs);
		}
		if (m_listTab == null)
		{
			return;
		}
		m_listTab.totalCount = m_tabDataList.Count;
		m_listTab.ReloadData();
		if (m_tabDataList.Count == 0)
		{
			return;
		}
		int index = Mathf.Clamp(selectIndex, 0, m_tabDataList.Count - 1);
		int index2 = m_tabDataList.get_Item(index).index;
		m_centerNextScrollWithoutTween = centerSelectedWithoutTween;
		if (m_tabGroup != null)
		{
			m_selectChangeHandled = false;
			m_tabGroup.SelectItemById(index2);
			if (!m_selectChangeHandled)
			{
				RefreshVisualAndScrollToTab(index2, !centerSelectedWithoutTween);
			}
		}
		else
		{
			RefreshVisualAndScrollToTab(index2, !centerSelectedWithoutTween);
		}
		m_centerNextScrollWithoutTween = false;
	}

	private void OnAddTabCell(GameObject go, int index, bool isAnim)
	{
		if (!(go == null) && m_tableTabCells != null && index >= 0 && index < m_tabDataList.Count)
		{
			MapLvTabGroupItem mapLvTabGroupItem = m_tableTabCells.Spawn(go, index);
			mapLvTabGroupItem.InitData(m_tabDataList.get_Item(index));
			mapLvTabGroupItem.SetTabGroup(m_tabGroup);
			mapLvTabGroupItem.RefreshSelectState();
		}
	}

	private void OnTabGroupSelectId(int tabItemId)
	{
		m_selectChangeHandled = true;
		RefreshVisualAndScrollToTab(tabItemId, !m_centerNextScrollWithoutTween);
		OnSelectedTabIdChanged?.Invoke(tabItemId);
	}

	private void RefreshVisualAndScrollToTab(int tabItemId, bool animated)
	{
		RefreshAllCellsSelectVisual();
		ScrollContentToTabId(tabItemId, animated);
	}

	private void RefreshAllCellsSelectVisual()
	{
		if (m_tableTabCells == null)
		{
			return;
		}
		foreach (MapLvTabGroupItem tableTabCell in m_tableTabCells)
		{
			tableTabCell.RefreshSelectState();
		}
	}

	private bool TryGetCellForTabId(int tabItemId, out MapLvTabGroupItem cell)
	{
		cell = null;
		for (int i = 0; i < m_tabDataList.Count; i++)
		{
			if (m_tabDataList.get_Item(i).index == tabItemId)
			{
				return m_tableTabCells.TryGetCell(i, out cell);
			}
		}
		return false;
	}

	private void ScrollContentToTabId(int tabItemId, bool animated)
	{
		if (m_tabListMoveRoot == null || !TryGetCellForTabId(tabItemId, out var cell) || cell.RectTrans == null)
		{
			return;
		}
		RectTransform rectTransform = m_tabListMoveRoot.parent as RectTransform;
		if (!(rectTransform == null))
		{
			EnsureTabBarLayout();
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, cell.RectTrans);
			float num = rectTransform.rect.center.x - bounds.center.x;
			Vector2 anchoredPosition = m_tabListMoveRoot.anchoredPosition;
			anchoredPosition.x += num;
			m_contentMoveTween?.Kill();
			m_contentMoveTween = null;
			if (!animated || Mathf.Abs(num) < 0.5f)
			{
				m_tabListMoveRoot.anchoredPosition = anchoredPosition;
			}
			else
			{
				m_contentMoveTween = m_tabListMoveRoot.DOAnchorPos(anchoredPosition, 0.3f).SetEase(Ease.OutCubic).SetUpdate(isIndependentUpdate: true);
			}
		}
	}

	private void EnsureTabBarLayout()
	{
		Canvas.ForceUpdateCanvases();
		if (m_listTab != null)
		{
			RectTransform component = m_listTab.GetComponent<RectTransform>();
			if (component != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(component);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_tabListMoveRoot);
	}
}
