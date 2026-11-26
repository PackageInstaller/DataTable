using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Shop;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleShopTabGroup : UIModule
{
	private const string L_TAB_GROUP = "lTabGroup";

	private const string L_LIST_TAB = "lList_tab";

	private const string L_SCROLL_VIEW = "lScrollView";

	private LTabGroup m_tabGroup;

	private LList m_listTab;

	private LScrollView m_scrollView;

	private TableComponent<ShopTabGroupItem> m_tableComponent;

	private List<int> m_tabDataList = new List<int>();

	private Action<int, int> m_onTabSelected;

	private int m_defaultSelectIndex;

	private int m_targetSelectSumId;

	private bool m_isInternalSwitch;

	public int CurrentSelectedTabId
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

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabGroup = bind.GetComponent<LTabGroup>("lTabGroup");
		m_listTab = bind.GetComponent<LList>("lList_tab");
		m_scrollView = bind.GetComponent<LScrollView>("lScrollView");
		if (m_tabGroup == null || m_listTab == null)
		{
			MJLog.LogError("ModuleShopTabGroup: 未找到 LTabGroup 或 LList，请检查预制体 UIBinding 配置 (lTabGroup, lList_tab)", ELogModule.UIMgr);
			return;
		}
		m_tableComponent = AddComponent<TableComponent<ShopTabGroupItem>>();
		LList listTab = m_listTab;
		listTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTab.onAddHandler, new Action<GameObject, int, bool>(OnAddTabCell));
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		if (m_listTab != null)
		{
			LList listTab = m_listTab;
			listTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listTab.onAddHandler, new Action<GameObject, int, bool>(OnAddTabCell));
		}
		if (m_tabGroup != null)
		{
			m_tabGroup.onSelectTabId?.RemoveAllListeners();
		}
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.InsideTabChange, OnInsideCallMainTabChanged);
	}

	public override void Created()
	{
		if (m_tabGroup != null)
		{
			m_tabGroup.onSelectTabId.AddListener(OnTabSelected);
		}
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.InsideTabChange, OnInsideCallMainTabChanged);
	}

	public void SetData(List<int> tabIds, Action<int, int> onTabSelected = null, int defaultSelectIndex = 0, int defaultSelectTabId = -1, int targetSumTabId = 0)
	{
		m_tabDataList.Clear();
		if (tabIds != null)
		{
			m_tabDataList.AddRange(tabIds);
		}
		m_onTabSelected = onTabSelected;
		m_targetSelectSumId = targetSumTabId;
		if (defaultSelectTabId >= 0)
		{
			int num = m_tabDataList.IndexOf(defaultSelectTabId);
			m_defaultSelectIndex = ((num >= 0) ? num : 0);
		}
		else
		{
			m_defaultSelectIndex = ((defaultSelectIndex >= 0) ? Mathf.Clamp(defaultSelectIndex, 0, Mathf.Max(0, m_tabDataList.Count - 1)) : 0);
		}
		if (m_listTab == null)
		{
			return;
		}
		m_listTab.totalCount = m_tabDataList.Count;
		m_listTab.ReloadData();
		if (!(m_tabGroup != null) || m_tabDataList.Count <= 0)
		{
			return;
		}
		int defaultId = m_tabDataList.get_Item(m_defaultSelectIndex);
		TimerMgr.instance.Once((float _) =>
		{
			m_tabGroup.SelectItemById(defaultId);
			foreach (KeyValuePair<GameObject, ShopTabGroupItem> cell in m_tableComponent.GetCells())
			{
				if (cell.Value.ShopGroupId == defaultId)
				{
					m_scrollView.ScrollTo(cell.Key.transform as RectTransform);
				}
			}
		}, 0.2f);
	}

	public void SetSelectTabId(int tabId)
	{
		m_tabGroup?.SelectItemById(tabId);
	}

	private void OnAddTabCell(GameObject go, int index, bool isAnim)
	{
		ShopTabGroupItem shopTabGroupItem = m_tableComponent.Spawn(go, index);
		shopTabGroupItem.SetTabGroup(m_tabGroup);
		if (index < m_tabDataList.Count)
		{
			shopTabGroupItem.InitData(m_tabDataList.get_Item(index), index, index == m_tabDataList.Count - 1);
		}
		m_listTab.SetTableComponent(bAdd: true, index, shopTabGroupItem);
	}

	public void OnInsideCallMainTabChanged(EShopEvent id, VarList args)
	{
		OnTabSelected(args.GetInt(0), args.GetInt(1));
	}

	private void OnTabSelected(int tabId)
	{
		if (!m_isInternalSwitch)
		{
			RefreshAllCellsSelectState();
			AudioManager.Play("Play_SFX_System_UI_MonthlyPass_Tab_Click");
			m_onTabSelected?.Invoke(tabId, (m_targetSelectSumId != 0) ? m_targetSelectSumId : (-1));
			m_targetSelectSumId = 0;
			StoreManager.GetStore<ShopStore>().SetMainTabIdNow(tabId);
		}
	}

	private void OnTabSelected(int tabId, int sumTabId)
	{
		m_isInternalSwitch = true;
		m_tabGroup?.SelectItemById(tabId);
		m_isInternalSwitch = false;
		RefreshAllCellsSelectState();
		m_onTabSelected?.Invoke(tabId, sumTabId);
		m_targetSelectSumId = 0;
		StoreManager.GetStore<ShopStore>().SetMainTabIdNow(tabId);
	}

	private void RefreshAllCellsSelectState()
	{
		if (!(m_listTab == null))
		{
			for (int i = 0; i < m_listTab.totalCount; i++)
			{
				(m_listTab.GetCSharpItemById(i) as ShopTabGroupItem)?.RefreshSelectState(forceUpdate: true);
			}
		}
	}
}
