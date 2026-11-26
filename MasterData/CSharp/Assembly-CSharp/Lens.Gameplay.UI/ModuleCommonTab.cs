using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleCommonTab : UIModule
{
	private const string SELECT_TAB = "selectTab";

	private const string LIST_TAB = "list_tab";

	private const string ON_SELECT_TAB_ID = "onSelectTabId";

	private LTabGroupBinderWrapInt m_selectTab;

	private LListBinderModuleWrap<CellCommonTabItem> m_listTab;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectTabId;

	private UnityAction<int> m_onSelectTabCB;

	private List<CellCommonTabData> m_cellCommonTabDataList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_selectTab = new LTabGroupBinderWrapInt("selectTab", bind);
		m_listTab = new LListBinderModuleWrap<CellCommonTabItem>("list_tab", bind, this);
		m_onSelectTabId = new LTabGroupBinderWrap<UnityAction<int>>("onSelectTabId", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listTab.Dispose();
	}

	public override void Created()
	{
		m_onSelectTabId.Add = OnSelectedTab;
		m_listTab.SetOnAddAction(OnRefreshTabList);
	}

	public void InitTabListData(List<CellCommonTabData> m_listTabData)
	{
		m_cellCommonTabDataList = m_listTabData;
		m_listTab.Count = m_listTabData.Count;
	}

	public void SetSelectTabId(int tabId)
	{
		m_selectTab.Value = tabId;
	}

	public void AddSelectTabListener(UnityAction<int> callback)
	{
		m_onSelectTabCB = callback;
	}

	private void OnSelectedTab(int tabId)
	{
		if (m_onSelectTabCB != null)
		{
			m_onSelectTabCB(tabId);
		}
	}

	private void OnRefreshTabList(GameObject go, int index, bool isAnim, CellCommonTabItem cell)
	{
		if (m_cellCommonTabDataList != null && index < m_cellCommonTabDataList.Count)
		{
			cell.InitCell(m_cellCommonTabDataList.get_Item(index));
		}
	}
}
