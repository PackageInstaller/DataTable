using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleAccessoryRecommend : UIModule
{
	private const string LLIST_RECOMMENDINFO = "llist_recommendInfo";

	private const string BTN_CLOSE = "btn_close";

	private const string TXT_PLAYERLEVEL = "txt_playerLevel";

	private const string AREA_RECOMMAND_DEFAULT = "Recommand_Default";

	private const string AREA_RECOMMAND_NAV = "Recommand_Nav";

	private LListBinderModuleWrap<CellAccessoryRecommendInfo> m_llistRecommendInfo;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LTextMeshProUGUIBinderWrap<string> m_txtPlayerLevel;

	private ulong selectHeroGuid;

	private int posType;

	private List<TDAccessoryRecommend> recommendList;

	private HeroData heroData;

	private TDAccessoryRecommend accessoryRecommendData;

	private int curRecommendIndex = -1;

	private int lastRecommendIndex = -1;

	private int initialRecommendIndex = -1;

	private Action<List<CellBasicItemParams>, bool, List<int>, int> m_onRecommendFilterChanged;

	private Action m_onClearRecommendFilter;

	private Action m_onPageClose;

	private Action m_onClickClose;

	private string m_pageName;

	private bool m_isOpened;

	public int CurRecommendIndex => curRecommendIndex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_llistRecommendInfo = new LListBinderModuleWrap<CellAccessoryRecommendInfo>("llist_recommendInfo", bind, this);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
		m_txtPlayerLevel = new LTextMeshProUGUIBinderWrap<string>("txt_playerLevel", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_llistRecommendInfo.Dispose();
	}

	public override void Created()
	{
		m_btnClose.Add = OnClosePage;
		m_llistRecommendInfo.SetOnAddAction(RefreshAccessoryCell);
		m_pageName = GetParentPageName();
		UIPageAreaStateMachine.instance.AddKeyListener(m_pageName, "Recommand_Default", EInputKeyType.EGamepadUI_R3, OnGamepadR3);
	}

	public void Open()
	{
		ClearData();
		if (options is ModuleAccessoryRecommendParams moduleAccessoryRecommendParams)
		{
			selectHeroGuid = moduleAccessoryRecommendParams.heroGuid;
			posType = moduleAccessoryRecommendParams.accessoryType;
			m_onRecommendFilterChanged = moduleAccessoryRecommendParams.onRecommendFilterChanged;
			m_onClearRecommendFilter = moduleAccessoryRecommendParams.onClearRecommendFilter;
			m_onPageClose = moduleAccessoryRecommendParams.onPageClose;
			m_onClickClose = moduleAccessoryRecommendParams.onClickClose;
			if (moduleAccessoryRecommendParams.initialRecommendIndex >= 0)
			{
				initialRecommendIndex = moduleAccessoryRecommendParams.initialRecommendIndex;
			}
		}
		m_isOpened = true;
		m_llistRecommendInfo.Count = 0;
		RefreshData(posType);
	}

	public void Close()
	{
		if (m_isOpened)
		{
			m_isOpened = false;
			m_onPageClose?.Invoke();
			ClearData();
		}
	}

	private void ClearData()
	{
		curRecommendIndex = -1;
		lastRecommendIndex = -1;
		initialRecommendIndex = -1;
		m_onRecommendFilterChanged = null;
		m_onClearRecommendFilter = null;
		m_onPageClose = null;
		m_onClickClose = null;
	}

	public override void OnClose()
	{
		Close();
	}

	public override void Destroy()
	{
		UIPageAreaStateMachine.instance.RemoveKeyListener(m_pageName, "Recommand_Default", EInputKeyType.EGamepadUI_R3, OnGamepadR3);
		base.Destroy();
		m_llistRecommendInfo.SetOnDeleteAction(RefreshAccessoryCell);
	}

	public void RefreshData(int _posType)
	{
		posType = _posType;
		InitModule();
	}

	public void InitModule()
	{
		InitRecommendList();
		m_txtPlayerLevel.Value = string.Format("{0}{1}", TDWordsTable.GetData("ui_accessory_recommend_text_1").words.value, AzurWorld.playerMgr.myPlayerData.baseInfoData.level);
		accessoryRecommendData = TDBaseTable<TDAccessoryRecommendTable, TDAccessoryRecommend, int>.GetData(heroData.configId);
		m_llistRecommendInfo.Count = recommendList.Count;
	}

	private void InitRecommendList()
	{
		heroData = AzurWorld.heroMgr.GetHero(selectHeroGuid);
		recommendList = TDAccessoryRecommendTable.GetDataByHeroConfigId(heroData.configId);
	}

	private void RefreshAccessoryCell(GameObject obj, int index, bool flag, CellAccessoryRecommendInfo cell)
	{
		cell.InitCell(recommendList.get_Item(index), posType, heroData, index);
		cell.OnRefreshNodeState(index == curRecommendIndex);
		if (initialRecommendIndex == index)
		{
			RestoreRecommendSelection(initialRecommendIndex);
		}
	}

	public void ClearRecommendSelection()
	{
		curRecommendIndex = -1;
		lastRecommendIndex = -1;
		initialRecommendIndex = -1;
		Dictionary<GameObject, CellAccessoryRecommendInfo> dictionary = m_llistRecommendInfo.ModuleTable?.GetCells();
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, CellAccessoryRecommendInfo> item in dictionary)
		{
			item.Value?.OnRefreshNodeState(active: false);
		}
	}

	public void RestoreRecommendSelection(int index)
	{
		if (index >= 0 && recommendList != null && index < recommendList.Count)
		{
			lastRecommendIndex = -1;
			OnRefreshAccessoryState(index, isRestore: true);
		}
	}

	public void OnRefreshAccessoryState(int index, bool isRestore = false)
	{
		if (lastRecommendIndex != -1)
		{
			m_llistRecommendInfo.ModuleTable.GetCellByIndex(lastRecommendIndex)?.OnRefreshNodeState(active: false);
		}
		else if (!isRestore)
		{
			m_onClearRecommendFilter?.Invoke();
		}
		bool flag = index != lastRecommendIndex;
		curRecommendIndex = index;
		CellAccessoryRecommendInfo cellByIndex = m_llistRecommendInfo.ModuleTable.GetCellByIndex(curRecommendIndex);
		cellByIndex?.OnRefreshNodeState(flag);
		if (!isRestore)
		{
			NotifyRecommendFilterChanged(cellByIndex, flag);
		}
		if (!flag)
		{
			curRecommendIndex = -1;
		}
		lastRecommendIndex = curRecommendIndex;
	}

	private void NotifyRecommendFilterChanged(CellAccessoryRecommendInfo cell, bool isActive)
	{
		if (m_onRecommendFilterChanged == null)
		{
			return;
		}
		if (cell == null)
		{
			m_onRecommendFilterChanged(null, arg2: false, null, -1);
			return;
		}
		cell.GetRecommendFilterData(out var accessoryItems, out var setIds);
		int arg = (isActive ? curRecommendIndex : (-1));
		m_onRecommendFilterChanged(accessoryItems, isActive, setIds, arg);
		StaticPointRecommendActType actType = (isActive ? StaticPointRecommendActType.Filter : StaticPointRecommendActType.CancelFilter);
		List<int> list = null;
		if (isActive && setIds != null && setIds.Count > 0)
		{
			list = new List<int>(setIds.Count);
			for (int i = 0; i < setIds.Count; i++)
			{
				if (setIds.get_Item(i) > 0)
				{
					list.Add(setIds.get_Item(i));
				}
			}
			if (list.Count == 0)
			{
				list = null;
			}
		}
		AzurWorld.AccessoryMgr.AddWeaponRecommendPoint(selectHeroGuid, (int)actType, 1, AzurWorld.AccessoryMgr.getAccessoryRecommend(selectHeroGuid, posType), list);
	}

	public void ClearAccesoryRecommend()
	{
		m_llistRecommendInfo.Count = 0;
	}

	private void OnClosePage()
	{
		m_onClickClose?.Invoke();
	}

	private void OnGamepadR3(bool _)
	{
		SetupCellsCanbeNav(isNav: true);
		UIPageAreaStateMachine.instance.RequireSwitchArea(m_pageName, "Recommand_Nav", isReplace: false, 0, 0);
	}

	private void SetupCellsCanbeNav(bool isNav, bool ignoreSelected = false)
	{
		foreach (KeyValuePair<GameObject, CellAccessoryRecommendInfo> cell in m_llistRecommendInfo.ModuleTable.GetCells())
		{
			if (cell.Value.IsSelected | ignoreSelected)
			{
				cell.Value.SetupNav(isNav);
			}
		}
	}
}
