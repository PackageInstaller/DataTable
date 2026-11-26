using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Shop;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeShop")]
public class PageHomeShop : Page, ICheckable, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected const string MODULE_GOODS_LIST = "module_goods_list";

	protected UIBindingBinderWrap<ModuleHomeShopGoodsList> m_moduleGoodsList;

	protected const string MOUDLE_TAB = "moudle_tab";

	protected const string TAB_SCROLL_VIEW = "tab_scrollView";

	protected const string TAB_LIST = "tab_list";

	protected RectTransform m_moudleTab;

	protected LScrollView m_tabScrollView;

	protected LList m_tabList;

	private ModuleTabListVertical m_groupTabModule;

	private Dictionary<int, int> m_tabShopDict;

	private int m_currentTabId;

	private int m_pendingLocateItemId;

	private int m_pendingLocateItemType;

	private int m_pendingShopId;

	private const string GAMEPAD_AREA_GOODS_LIST = "goodsList";

	private const int GAMEPAD_FOCUS_MAX_RETRY = 100;

	private int m_pendingFocusGoodsId;

	private int m_gamepadFocusRetryCount;

	private bool m_focusFirstGoodsOnEnter;

	private bool? m_goodsListAutoScrollBeforeEnter;

	private int m_goodsListAutoScrollRestoreVersion;

	private bool m_syncingGroupTab;

	private bool m_reqListShopRefresh;

	private int m_dayReqTimerId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moudleTab = bind.GetComponent<RectTransform>("moudle_tab");
		m_tabScrollView = bind.GetComponent<LScrollView>("tab_scrollView");
		m_tabList = bind.GetComponent<LList>("tab_list");
		m_moduleGoodsList = new UIBindingBinderWrap<ModuleHomeShopGoodsList>("module_goods_list", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleGoodsList.Dispose();
	}

	public override void Created()
	{
		m_groupTabModule = AddModule<ModuleTabListVertical, GameObject>(this, m_moudleTab.gameObject);
		AzurWorld.JumpMgr.LockJump(lockState: true, "common_jump_ban_tips");
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.ScGetListShopItems, OnScGetGoodsList);
		EventAdapter<EShopEvent>.instance.RegisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (navigationBinding != null)
		{
			navigationBinding.OnNavAreaChangeDelegate -= OnNavAreaChange;
			navigationBinding.OnNavAreaChangeDelegate += OnNavAreaChange;
			navigationBinding.OnNavAreaChangeDelegate -= ScheduleRestoreGoodsListAutoScroll;
			navigationBinding.OnNavAreaChangeDelegate += ScheduleRestoreGoodsListAutoScroll;
		}
		UIPageAreaStateMachine.instance.OnPreStateChange += OnAreaStatePreChange;
		UIPageAreaStateMachine.instance.OnPostStateChange += OnAreaStatePostChange;
		ParseLocateOptions();
		_InitShopData();
		RefreshGroupTab();
	}

	private void OnNavAreaChange(string areaName)
	{
		if (!m_focusFirstGoodsOnEnter || areaName != "goodsList")
		{
			return;
		}
		m_focusFirstGoodsOnEnter = false;
		if (!InputManager.IsEnableGamePad)
		{
			return;
		}
		Selectable groupFirstGoodsSelectable = m_moduleGoodsList.Value.GetGroupFirstGoodsSelectable(m_currentTabId);
		UINavigationBinding.NavigationArea navigationArea = navigationBinding.FindAreaByName("goodsList");
		if (groupFirstGoodsSelectable == null || navigationArea?.bindingConfigs == null)
		{
			return;
		}
		for (int i = 0; i < navigationArea.bindingConfigs.Length; i++)
		{
			int num = navigationArea.bindingConfigs[i].cachedSelectables?.IndexOf(groupFirstGoodsSelectable) ?? (-1);
			if (num >= 0)
			{
				navigationBinding.SetSelectedIndex(i, num);
				break;
			}
		}
	}

	private void SuppressGoodsListAutoScrollOnEnter()
	{
		if (!InputManager.IsEnableGamePad || navigationBinding == null)
		{
			return;
		}
		m_goodsListAutoScrollRestoreVersion++;
		if (!m_goodsListAutoScrollBeforeEnter.HasValue)
		{
			UINavigationBinding.NavigationArea navigationArea = navigationBinding.FindAreaByName("goodsList");
			if (navigationArea != null)
			{
				m_goodsListAutoScrollBeforeEnter = navigationArea.shouldAutoScroll;
				navigationArea.shouldAutoScroll = false;
			}
		}
	}

	private void OnAreaStatePreChange(TransitionReason _)
	{
		SuppressGoodsListAutoScrollOnEnter();
	}

	private void OnAreaStatePostChange(TransitionReason _)
	{
		ScheduleRestoreGoodsListAutoScroll();
	}

	private void ScheduleRestoreGoodsListAutoScroll(string areaName = null)
	{
		if ((areaName != null && areaName != "goodsList") || !m_goodsListAutoScrollBeforeEnter.HasValue)
		{
			return;
		}
		int restoreVersion = ++m_goodsListAutoScrollRestoreVersion;
		TimerMgr.instance.Once((float _) =>
		{
			if (restoreVersion == m_goodsListAutoScrollRestoreVersion)
			{
				RestoreGoodsListAutoScroll();
			}
		}, 0f);
	}

	private void RestoreGoodsListAutoScroll()
	{
		if (m_goodsListAutoScrollBeforeEnter.HasValue)
		{
			UINavigationBinding.NavigationArea navigationArea = navigationBinding?.FindAreaByName("goodsList");
			if (navigationArea != null)
			{
				navigationArea.shouldAutoScroll = m_goodsListAutoScrollBeforeEnter.Value;
			}
			m_goodsListAutoScrollBeforeEnter = null;
		}
	}

	private void ParseLocateOptions()
	{
		m_pendingLocateItemId = 0;
		m_pendingLocateItemType = 0;
		m_pendingShopId = 0;
		if (options is LuaUIOptions { table: not null } luaUIOptions)
		{
			m_pendingLocateItemId = luaUIOptions.Get<int>("itemId");
			m_pendingLocateItemType = luaUIOptions.Get<int>("itemType");
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null && luaTable.ContainsKey(1))
			{
				m_pendingShopId = luaTable.Get<int>(1);
			}
		}
	}

	private void _InitShopData()
	{
		ShopStore store = StoreManager.GetStore<ShopStore>();
		List<int> homeShopGroupIds = TDShopGroupTable.GetHomeShopGroupIds();
		List<int> list = new List<int>();
		for (int i = 0; i < homeShopGroupIds.Count; i++)
		{
			List<int> canEnterShopIdsByGroupId = store.GetCanEnterShopIdsByGroupId(homeShopGroupIds.get_Item(i));
			if (canEnterShopIdsByGroupId.Count > 0)
			{
				list.AddRange(canEnterShopIdsByGroupId);
			}
		}
		uint[] array = new uint[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			array[j] = (uint)list.get_Item(j);
		}
		m_reqListShopRefresh = true;
		store.ReqListShopArrayItems(array, _OnShopArrayItemsFinished);
		_InitShopTabData(list);
	}

	private void _InitShopTabData(List<int> shopIdList)
	{
		m_tabShopDict = new Dictionary<int, int>();
		for (int i = 0; i < shopIdList.Count; i++)
		{
			int commonTabId = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopIdList.get_Item(i)).commonTabId;
			if (commonTabId > 0 && !m_tabShopDict.ContainsKey(commonTabId))
			{
				m_tabShopDict.Add(commonTabId, shopIdList.get_Item(i));
			}
		}
	}

	private void _OnShopArrayItemsFinished()
	{
		m_reqListShopRefresh = false;
		RefreshModuleGoodsList();
		TryLocateJumpGoods();
	}

	private void TryLocateJumpGoods()
	{
		int pendingLocateItemId = m_pendingLocateItemId;
		int pendingLocateItemType = m_pendingLocateItemType;
		int pendingShopId = m_pendingShopId;
		m_pendingLocateItemId = 0;
		m_pendingLocateItemType = 0;
		m_pendingShopId = 0;
		if (pendingLocateItemId > 0 && pendingLocateItemType > 0 && m_moduleGoodsList.Value.TryLocateGoods(pendingLocateItemType, pendingLocateItemId, out var tabId, out var locatedGoodsId))
		{
			SelectGroupTab(tabId);
			m_moduleGoodsList.Value.SetSelectGroup(tabId, scrollToGroup: false);
			TryGamepadFocusLocatedGoods(locatedGoodsId);
		}
		else
		{
			TrySelectTabByShopId(pendingShopId);
		}
	}

	private void TryGamepadFocusLocatedGoods(int goodsId)
	{
		if (InputManager.IsEnableGamePad && goodsId > 0)
		{
			m_pendingFocusGoodsId = goodsId;
			m_gamepadFocusRetryCount = 0;
			GamepadFocusLocatedGoodsInternal();
		}
	}

	private void GamepadFocusLocatedGoodsInternal()
	{
		if (m_pendingFocusGoodsId <= 0)
		{
			return;
		}
		EUIStatus pageStatus = UIManager.GetPageStatus(name);
		if (pageStatus == EUIStatus.None || pageStatus == EUIStatus.Closed || pageStatus == EUIStatus.Hide || pageStatus == EUIStatus.ReqClose)
		{
			m_pendingFocusGoodsId = 0;
			return;
		}
		if (TrySelectGoodsInNavArea(m_pendingFocusGoodsId))
		{
			m_pendingFocusGoodsId = 0;
			return;
		}
		if (++m_gamepadFocusRetryCount > 100)
		{
			m_pendingFocusGoodsId = 0;
			return;
		}
		TimerMgr.instance.Once((float _) =>
		{
			GamepadFocusLocatedGoodsInternal();
		}, 0.1f);
	}

	private bool TrySelectGoodsInNavArea(int goodsId)
	{
		if (navigationBinding == null)
		{
			return false;
		}
		if (navigationBinding.currentAreaName != "goodsList")
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "goodsList", isReplace: true);
			if (navigationBinding.currentAreaName != "goodsList")
			{
				return false;
			}
		}
		UINavigationBinding.NavigationArea navigationArea = navigationBinding.FindAreaByName("goodsList");
		if (navigationArea?.bindingConfigs == null)
		{
			return false;
		}
		if (!m_moduleGoodsList.Value.TryGetGoodsCellObject(goodsId, out var cellObj))
		{
			return false;
		}
		for (int i = 0; i < navigationArea.bindingConfigs.Length; i++)
		{
			List<Selectable> cachedSelectables = navigationArea.bindingConfigs[i].cachedSelectables;
			if (cachedSelectables == null)
			{
				continue;
			}
			for (int j = 0; j < cachedSelectables.Count; j++)
			{
				Selectable selectable = cachedSelectables.get_Item(j);
				if (selectable != null && selectable.transform.IsChildOf(cellObj.transform))
				{
					navigationBinding.SetSelectedIndex(i, j);
					return true;
				}
			}
		}
		return false;
	}

	private bool TrySelectTabByShopId(int shopId)
	{
		if (shopId <= 0)
		{
			return false;
		}
		TDShop data = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopId, showErrorTips: false);
		if (data == null)
		{
			return false;
		}
		int commonTabId = data.commonTabId;
		if (commonTabId <= 0 || !m_tabShopDict.ContainsKey(commonTabId))
		{
			return false;
		}
		SelectGroupTab(commonTabId);
		m_moduleGoodsList.Value.SetSelectGroup(commonTabId);
		return true;
	}

	private void SelectGroupTab(int tabId)
	{
		if (tabId > 0 && tabId != m_currentTabId)
		{
			m_currentTabId = tabId;
			m_syncingGroupTab = true;
			m_groupTabModule.scriptObject.DoAction("setSelectTabId", tabId);
			m_syncingGroupTab = false;
		}
	}

	public bool Check(UIOptions options)
	{
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(706))
		{
			return false;
		}
		return true;
	}

	public void OnEsc()
	{
		ClosePage();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (m_dayReqTimerId > 0)
		{
			TimerMgr.instance.Stop(m_dayReqTimerId);
		}
		AzurWorld.IntegrateMgr.TopBarModule?.SetResourceNumString(isNumString: false);
		m_pendingFocusGoodsId = 0;
		m_focusFirstGoodsOnEnter = false;
		m_goodsListAutoScrollRestoreVersion++;
		UIPageAreaStateMachine.instance.OnPreStateChange -= OnAreaStatePreChange;
		UIPageAreaStateMachine.instance.OnPostStateChange -= OnAreaStatePostChange;
		if (navigationBinding != null)
		{
			RestoreGoodsListAutoScroll();
			navigationBinding.OnNavAreaChangeDelegate -= OnNavAreaChange;
			navigationBinding.OnNavAreaChangeDelegate -= ScheduleRestoreGoodsListAutoScroll;
		}
		AzurWorld.JumpMgr.LockJump(lockState: false, "common_jump_ban_tips");
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetGoodsList, OnScGetGoodsList);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.ScGetListShopItems, OnScGetGoodsList);
		EventAdapter<EShopEvent>.instance.UnregisterEvent(EShopEvent.BuyGoods, OnBuyGoods);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, OnDayChange);
	}

	private void RefreshModuleGoodsList()
	{
		m_moduleGoodsList.Value.SetOnActiveGroupChanged(OnGoodsListActiveGroupChanged);
		m_moduleGoodsList.Value.SetModuleData(m_tabShopDict);
	}

	private void OnGoodsListActiveGroupChanged(int tabId)
	{
		SelectGroupTab(tabId);
		int num = 0;
		using (Dictionary<int, int>.Enumerator enumerator = m_tabShopDict.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current.Key != tabId)
			{
				num++;
			}
		}
		TabListScrollToIndex(num);
	}

	private void TabListScrollToIndex(int index)
	{
		Transform itemByIndex = m_tabList.GetItemByIndex(index);
		if (!(itemByIndex == null))
		{
			m_tabScrollView.ScrollTo(itemByIndex.gameObject.transform as RectTransform);
		}
	}

	private void RefreshGroupTab()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
		int num = 0;
		foreach (KeyValuePair<int, int> item in m_tabShopDict)
		{
			luaTable.Set(num + 1, item.Key);
			LuaTable value = LuaManager.GetLuaEnv().NewTable();
			luaTable2.Set(num + 1, value);
			num++;
		}
		int num2 = 0;
		m_groupTabModule.scriptObject.DoAction<LuaTable, Action<int>, int, object, LuaTable, LuaTable>("setData", luaTable, (int tabId) =>
		{
			OnTabClicked(tabId);
		}, num2 + 1, null, null, luaTable2);
	}

	private void OnTabClicked(int tabId)
	{
		if (m_syncingGroupTab)
		{
			return;
		}
		if (m_currentTabId == tabId)
		{
			SuppressGoodsListAutoScrollOnEnter();
			return;
		}
		m_currentTabId = tabId;
		if (m_tabShopDict.TryGetValue(tabId, out var _))
		{
			m_moduleGoodsList.Value.SetSelectGroup(tabId);
		}
		navigationBinding?.ClearSelectableObj("goodsList");
		UIPageAreaStateMachine.instance.ClearPrevSelectable(name, "goodsList");
		m_focusFirstGoodsOnEnter = true;
		SuppressGoodsListAutoScrollOnEnter();
	}

	public void ClosePage()
	{
		UIManager.Close(name);
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule?.SetResourceNumString(isNumString: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		AzurWorld.IntegrateMgr.TopBarModule?.SetResourceNumString(isNumString: false);
	}

	public override void OnShow()
	{
		base.OnShow();
		AzurWorld.IntegrateMgr.TopBarModule?.SetResourceNumString(isNumString: true);
	}

	public override bool CheckCanFindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (!CheckGuideParamValid(guideSerializeId, guideParam))
		{
			return false;
		}
		StoreManager.GetStore<ShopStore>();
		if (TryGetShopIdByGoodsId(guideParam, out var _))
		{
			return true;
		}
		return false;
	}

	public override GameObject FindTargetCellItem(int guideSerializeId, int guideParam)
	{
		if (!CheckGuideParamValid(guideSerializeId, guideParam))
		{
			return null;
		}
		if (TryGetShopIdByGoodsId(guideParam, out var shopId))
		{
			SetGoodsListRefreshType(isRefreshType: true);
			if (TrySelectTabByShopId(shopId))
			{
				if (m_moduleGoodsList.Value.TryTableGoodsFocusItemIndex(guideParam, out var cellObj))
				{
					SetGoodsListRefreshType(isRefreshType: false);
					return cellObj;
				}
				SetGoodsListRefreshType(isRefreshType: false);
				return null;
			}
			SetGoodsListRefreshType(isRefreshType: false);
		}
		return null;
	}

	private bool CheckGuideParamValid(int guideSerializeId, int guideParam)
	{
		if (guideSerializeId != 13 || guideParam <= 0)
		{
			return false;
		}
		return true;
	}

	private bool TryGetShopIdByGoodsId(int goodsId, out int shopId)
	{
		shopId = 0;
		if (m_tabShopDict == null)
		{
			return false;
		}
		ShopStore store = StoreManager.GetStore<ShopStore>();
		foreach (KeyValuePair<int, int> item in m_tabShopDict)
		{
			foreach (int homeShopShowGoods in store.GetHomeShopShowGoodsList(item.Value))
			{
				if (homeShopShowGoods == goodsId)
				{
					shopId = item.Value;
					return true;
				}
			}
		}
		return false;
	}

	public void SetGoodsListRefreshType(bool isRefreshType)
	{
		m_moduleGoodsList.Value.SetRefreshType(isRefreshType);
	}

	private void OnScGetGoodsList(EShopEvent id, VarList args)
	{
		if (args != null && m_tabShopDict != null && !m_reqListShopRefresh)
		{
			int shopId = args.GetInt(0);
			int goodsId = args.GetInt(1);
			m_moduleGoodsList.Value.OnScGetGoodsList(shopId, goodsId);
		}
	}

	protected void OnBuyGoods(EShopEvent id, VarList args)
	{
		int shopId = args.GetInt(0);
		int goodsId = args.GetInt(1);
		m_moduleGoodsList.Value.OnBuyGoods(shopId, goodsId);
	}

	private void OnDayChange(EPlayerEvent id, VarList args)
	{
		TimerMgr.instance.Stop(m_dayReqTimerId);
		float interval = 1.5f;
		m_dayReqTimerId = TimerMgr.instance.Once((float _) =>
		{
			OnDayReqRefresh();
		}, interval);
	}

	private void OnDayReqRefresh()
	{
		if (m_moduleGoodsList.Value == null || m_tabShopDict == null || m_tabShopDict.Count == 0)
		{
			return;
		}
		uint[] array = new uint[m_tabShopDict.Count];
		int num = 0;
		foreach (KeyValuePair<int, int> item in m_tabShopDict)
		{
			array[num] = (uint)item.Value;
			num++;
		}
		m_reqListShopRefresh = true;
		StoreManager.GetStore<ShopStore>().ReqListShopArrayItems(array, () =>
		{
			m_reqListShopRefresh = false;
			if (m_moduleGoodsList.Value != null)
			{
				m_moduleGoodsList.Value.OnDayChange();
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_common_refresh"));
			}
		});
	}
}
