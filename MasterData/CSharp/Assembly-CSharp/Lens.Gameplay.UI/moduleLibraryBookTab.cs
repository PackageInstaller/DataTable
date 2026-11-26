using System;
using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class moduleLibraryBookTab : UIModule
{
	protected const string SELECT_TAB = "selectTab";

	protected const string LIST_TAB = "list_tab";

	protected const string ON_TAB_ID = "onTabId";

	protected LTabGroupBinderWrapInt m_selectTab;

	protected LListBinderModuleWrap<cellLibraryTabItem> m_listTab;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onTabId;

	protected const string ROOT = "root";

	protected RectTransform m_root;

	private readonly List<int> m_idList = new List<int>();

	private Action<cellLibraryTabItem> m_callback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_root = bind.GetComponent<RectTransform>("root");
		m_selectTab = new LTabGroupBinderWrapInt("selectTab", bind);
		m_listTab = new LListBinderModuleWrap<cellLibraryTabItem>("list_tab", bind, this);
		m_onTabId = new LTabGroupBinderWrap<UnityAction<int>>("onTabId", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTab.Dispose();
	}

	public override void Created()
	{
		m_listTab.SetOnAddAction(OnAddTabCell);
		bind.SetActionInt("onTabId", OnTabId);
	}

	public void SetData(List<int> idList, Action<cellLibraryTabItem> callback, int selectId)
	{
		m_listTab.Count = 0;
		m_callback = null;
		m_idList.Clear();
		if (idList != null && idList.Count != 0)
		{
			m_idList.AddRange(idList);
			m_listTab.Count = m_idList.Count;
			m_callback = callback;
			int num = ((selectId < 1 || selectId > m_idList.Count) ? 1 : selectId);
			bind.SetInt("selectTab", m_idList.get_Item(num - 1));
			ForceRebuildLayout();
		}
	}

	private void OnAddTabCell(GameObject go, int index, bool isReload, cellLibraryTabItem cell)
	{
		cell.SetData(m_idList.get_Item(index), index == 0, index == m_idList.Count - 1, OnCellClick);
	}

	private void OnTabId(int id)
	{
		if (m_callback != null)
		{
			cellLibraryTabItem cellLibraryTabItem2 = FindCellById(id);
			if (cellLibraryTabItem2 != null)
			{
				m_callback(cellLibraryTabItem2);
			}
		}
		ForceRebuildLayout();
	}

	private void OnCellClick(cellLibraryTabItem cell)
	{
		if (cell != null)
		{
			m_callback?.Invoke(cell);
		}
	}

	public void SetSelected(int id)
	{
		TableComponent<cellLibraryTabItem> moduleTable = m_listTab.ModuleTable;
		if (moduleTable == null)
		{
			return;
		}
		for (int i = 0; i < m_idList.Count; i++)
		{
			if (moduleTable.TryGetCell(i, out var cell))
			{
				cell.SetSelected(id == cell.Id);
			}
		}
	}

	private cellLibraryTabItem FindCellById(int id)
	{
		TableComponent<cellLibraryTabItem> moduleTable = m_listTab.ModuleTable;
		if (moduleTable == null)
		{
			return null;
		}
		for (int i = 0; i < m_idList.Count; i++)
		{
			if (moduleTable.TryGetCell(i, out var cell) && cell.Id == id)
			{
				return cell;
			}
		}
		return null;
	}

	private void ForceRebuildLayout()
	{
		if (m_root != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_root);
		}
	}
}
