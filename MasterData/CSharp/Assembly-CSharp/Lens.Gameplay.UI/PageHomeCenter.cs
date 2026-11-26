using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Home;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("pageHomeCenterNew")]
public class PageHomeCenter : CheckBattleStatePageBase
{
	protected const string ACTIVE_PET_STATIONED_MANAGE_BTN_PART = "active_petStationedManageBtnPart";

	protected const string ON_CLICK_BTN_PET_STATIONED_MANAGE = "onClick_btn_petStationedManage";

	protected const string ACTIVE_LIST_CELL_PET_STATIONED = "active_listCellPetStationed";

	protected const string ON_CLICK_PAGE_HOME_BUILDING_MGR_BTN = "onClick_pageHomeBuildingMgrBtn";

	protected const string ON_CLICK_PAGE_HOME_RANCH_BTN = "onClick_pageHomeRanchBtn";

	protected const string ON_CLICK_PAGE_SATIETY_BTN = "onClick_pageSatietyBtn";

	protected const string TXT_SATIETY = "txt_satiety";

	protected const string ON_CLICK_RANCH_ICON_TIP_BTN = "onClick_ranchIconTipBtn";

	protected const string ACTIVE_RANCH_ICON_TIP_BTN = "active_ranchIconTipBtn";

	protected const string ACTIVE_ICON_SATIETY = "active_IconSatiety";

	protected const string STATUS_PAGE_BAG_BTN = "status_pageBagBtn";

	protected const string STATUS_PAGE_HOME_BUILDING_MGR_BTN = "status_pageHomeBuildingMgrBtn";

	protected const string STATUS_PAGE_SHOP_BTN = "status_pageShopBtn";

	protected const string LIST_CELL_PET_STATIONED = "list_cellPetStationed";

	protected const string ON_CLICK_PAGE_BAG_BTN = "onClick_pageBagBtn";

	protected const string ON_CLICK_PAGE_SHOP_BTN = "onClick_pageShopBtn";

	protected const string ON_CLICK_PAGE_ORDER_BTN = "onClick_pageOrderBtn";

	protected const string TXT_SHOP_NAME = "txt_shop_name";

	protected const string ACTIVE_SATIETY_BTN = "active_satietyBtn";

	protected const string ACTIVE_SATIETY_BTN02 = "active_satietyBtn02";

	protected const string ON_CLICK_PAGE_SATIETY_BTN02 = "onClick_pageSatietyBtn02";

	protected const string TXT_SATIETY02 = "txt_satiety02";

	protected const string TXT_FARMLAND_NUM = "txt_farmland_num";

	protected const string ACTIVE_FARMLAND_NUM_LOCK = "active_farmland_num_lock";

	protected const string TXT_RANCH_NUM = "txt_ranch_num";

	protected const string ACTIVE_RANCH_NUM_LOCK = "active_ranch_num_lock";

	protected const string TXT_PET_NUM = "txt_pet_num";

	protected const string ACTIVE_PET_NUM_LOCK = "active_pet_num_lock";

	protected const string ON_CLICK_PLANT_BTN = "onClick_plantBtn";

	protected const string ON_CLICK_FARMLAND = "onClick_farmland";

	protected const string ON_CLICK_RANCH = "onClick_ranch";

	protected const string ON_CLICK_PET = "onClick_pet";

	protected GameObjectBinderWrapBool m_activePetStationedManageBtnPart;

	protected LButtonBinderWrap<UnityAction> m_onClickBtnPetStationedManage;

	protected GameObjectBinderWrapBool m_activeListCellPetStationed;

	protected LButtonBinderWrap<UnityAction> m_onClickPageHomeBuildingMgrBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickPageHomeRanchBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickPageSatietyBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSatiety;

	protected LButtonBinderWrap<UnityAction> m_onClickRanchIconTipBtn;

	protected GameObjectBinderWrapBool m_activeRanchIconTipBtn;

	protected GameObjectBinderWrapBool m_activeIconSatiety;

	protected UIBindingBinderWrap<CellHomeCenterBtnState> m_statusPageBagBtn;

	protected UIBindingBinderWrap<CellHomeCenterBtnState> m_statusPageHomeBuildingMgrBtn;

	protected UIBindingBinderWrap<CellHomeCenterBtnState> m_statusPageShopBtn;

	protected LListBinderModuleWrap<CellPetStationedInModuleHomeCenter> m_listCellPetStationed;

	protected LButtonBinderWrap<UnityAction> m_onClickPageBagBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickPageShopBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickPageOrderBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtShopName;

	protected GameObjectBinderWrapBool m_activeSatietyBtn;

	protected GameObjectBinderWrapBool m_activeSatietyBtn02;

	protected LButtonBinderWrap<UnityAction> m_onClickPageSatietyBtn02;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSatiety02;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFarmlandNum;

	protected GameObjectBinderWrapBool m_activeFarmlandNumLock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRanchNum;

	protected GameObjectBinderWrapBool m_activeRanchNumLock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetNum;

	protected GameObjectBinderWrapBool m_activePetNumLock;

	protected LButtonBinderWrap<UnityAction> m_onClickPlantBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickFarmland;

	protected LButtonBinderWrap<UnityAction> m_onClickRanch;

	protected LButtonBinderWrap<UnityAction> m_onClickPet;

	protected const string STATE_PLANT_BTN = "state_plantBtn";

	protected const string ANIM_SATIETY_BTN = "anim_satietyBtn";

	protected const string STATE_PET_MGR_BTN = "state_petMgrBtn";

	protected const string STATE_RANCH_BTN = "state_ranchBtn";

	protected const string STATE_SATIETY_BTN = "state_satietyBtn";

	protected const string STATE_ORDER_BTN = "state_orderBtn";

	protected const string MODULE_PET_LABOR_TRANS = "modulePetLaborTrans";

	protected const string CELL_HOME_CENTER_REWARD_TIP_BUILDING = "cellHomeCenterRewardTipBuilding";

	protected LUIStateController m_statePlantBtn;

	protected Animator m_animSatietyBtn;

	protected LUIStateController m_statePetMgrBtn;

	protected LUIStateController m_stateRanchBtn;

	protected LUIStateController m_stateSatietyBtn;

	protected LUIStateController m_stateOrderBtn;

	protected RectTransform m_modulePetLaborTrans;

	protected RectTransform m_cellHomeCenterRewardTipBuilding;

	private TableComponent<CellPetStationedInModuleHomeCenter> m_CellPetStationedTableComponent;

	private ModulePetLabor m_ModulePetLabor;

	private PageHOmeCenterData m_UIData;

	private CellHomeCenterRewardTip m_cellBuildingRewardTip;

	protected UINavigationBinding m_navBindingHomeCenter;

	public override void BindComponent()
	{
		base.BindComponent();
		m_statePlantBtn = bind.GetComponent<LUIStateController>("state_plantBtn");
		m_animSatietyBtn = bind.GetComponent<Animator>("anim_satietyBtn");
		m_statePetMgrBtn = bind.GetComponent<LUIStateController>("state_petMgrBtn");
		m_stateRanchBtn = bind.GetComponent<LUIStateController>("state_ranchBtn");
		m_stateSatietyBtn = bind.GetComponent<LUIStateController>("state_satietyBtn");
		m_stateOrderBtn = bind.GetComponent<LUIStateController>("state_orderBtn");
		m_modulePetLaborTrans = bind.GetComponent<RectTransform>("modulePetLaborTrans");
		m_cellHomeCenterRewardTipBuilding = bind.GetComponent<RectTransform>("cellHomeCenterRewardTipBuilding");
		m_activePetStationedManageBtnPart = new GameObjectBinderWrapBool("active_petStationedManageBtnPart", bind);
		m_onClickBtnPetStationedManage = new LButtonBinderWrap<UnityAction>("onClick_btn_petStationedManage", bind);
		m_activeListCellPetStationed = new GameObjectBinderWrapBool("active_listCellPetStationed", bind);
		m_onClickPageHomeBuildingMgrBtn = new LButtonBinderWrap<UnityAction>("onClick_pageHomeBuildingMgrBtn", bind);
		m_onClickPageHomeRanchBtn = new LButtonBinderWrap<UnityAction>("onClick_pageHomeRanchBtn", bind);
		m_onClickPageSatietyBtn = new LButtonBinderWrap<UnityAction>("onClick_pageSatietyBtn", bind);
		m_txtSatiety = new LTextMeshProUGUIBinderWrap<string>("txt_satiety", bind);
		m_onClickRanchIconTipBtn = new LButtonBinderWrap<UnityAction>("onClick_ranchIconTipBtn", bind);
		m_activeRanchIconTipBtn = new GameObjectBinderWrapBool("active_ranchIconTipBtn", bind);
		m_activeIconSatiety = new GameObjectBinderWrapBool("active_IconSatiety", bind);
		m_statusPageBagBtn = new UIBindingBinderWrap<CellHomeCenterBtnState>("status_pageBagBtn", bind, this);
		m_statusPageHomeBuildingMgrBtn = new UIBindingBinderWrap<CellHomeCenterBtnState>("status_pageHomeBuildingMgrBtn", bind, this);
		m_statusPageShopBtn = new UIBindingBinderWrap<CellHomeCenterBtnState>("status_pageShopBtn", bind, this);
		m_listCellPetStationed = new LListBinderModuleWrap<CellPetStationedInModuleHomeCenter>("list_cellPetStationed", bind, this);
		m_onClickPageBagBtn = new LButtonBinderWrap<UnityAction>("onClick_pageBagBtn", bind);
		m_onClickPageShopBtn = new LButtonBinderWrap<UnityAction>("onClick_pageShopBtn", bind);
		m_onClickPageOrderBtn = new LButtonBinderWrap<UnityAction>("onClick_pageOrderBtn", bind);
		m_txtShopName = new LTextMeshProUGUIBinderWrap<string>("txt_shop_name", bind);
		m_activeSatietyBtn = new GameObjectBinderWrapBool("active_satietyBtn", bind);
		m_activeSatietyBtn02 = new GameObjectBinderWrapBool("active_satietyBtn02", bind);
		m_onClickPageSatietyBtn02 = new LButtonBinderWrap<UnityAction>("onClick_pageSatietyBtn02", bind);
		m_txtSatiety02 = new LTextMeshProUGUIBinderWrap<string>("txt_satiety02", bind);
		m_txtFarmlandNum = new LTextMeshProUGUIBinderWrap<string>("txt_farmland_num", bind);
		m_activeFarmlandNumLock = new GameObjectBinderWrapBool("active_farmland_num_lock", bind);
		m_txtRanchNum = new LTextMeshProUGUIBinderWrap<string>("txt_ranch_num", bind);
		m_activeRanchNumLock = new GameObjectBinderWrapBool("active_ranch_num_lock", bind);
		m_txtPetNum = new LTextMeshProUGUIBinderWrap<string>("txt_pet_num", bind);
		m_activePetNumLock = new GameObjectBinderWrapBool("active_pet_num_lock", bind);
		m_onClickPlantBtn = new LButtonBinderWrap<UnityAction>("onClick_plantBtn", bind);
		m_onClickFarmland = new LButtonBinderWrap<UnityAction>("onClick_farmland", bind);
		m_onClickRanch = new LButtonBinderWrap<UnityAction>("onClick_ranch", bind);
		m_onClickPet = new LButtonBinderWrap<UnityAction>("onClick_pet", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_statusPageBagBtn.Dispose();
		m_statusPageHomeBuildingMgrBtn.Dispose();
		m_statusPageShopBtn.Dispose();
		m_listCellPetStationed.Dispose();
	}

	public override void Created()
	{
		m_ModulePetLabor = AddModule<ModulePetLabor, GameObject>(this, m_modulePetLaborTrans.gameObject);
		m_cellBuildingRewardTip = AddModuleMulti<CellHomeCenterRewardTip, GameObject>(this, m_cellHomeCenterRewardTipBuilding.gameObject);
		m_CellPetStationedTableComponent = AddComponent<TableComponent<CellPetStationedInModuleHomeCenter>>();
		m_listCellPetStationed.SetOnAddAction(OnCellPetStationedAdd);
		m_onClickBtnPetStationedManage.Add = OnEventPetStationedManageBtn;
		m_onClickPageSatietyBtn.Add = OnEventBtnPageSatiety;
		m_onClickPageSatietyBtn02.Add = OnEventBtnPageSatiety;
		m_onClickPageHomeBuildingMgrBtn.Add = OnEventBtnBuildingMgr;
		m_onClickPageBagBtn.Add = OnEventBtnBag;
		m_onClickPageOrderBtn.Add = OnEventBtnOrder;
		m_onClickPageShopBtn.Add = OnEventBtnShop;
		m_onClickPageHomeRanchBtn.Add = OnEventBtnHomeRanch;
		m_onClickRanchIconTipBtn.Add = OnEventRanchIconTipBtn;
		m_onClickPlantBtn.Add = OnEventPlantBtn;
		m_onClickFarmland.Add = OnEventFarmlandCountClick;
		m_onClickRanch.Add = OnEventRanchCountClick;
		m_onClickPet.Add = OnEventPetCountClick;
		m_UIData.RanchBlockId = TDHomeBlockTable.GetIdsByBlockType(2).get_Item(0);
		m_cellBuildingRewardTip.SetData(OnClickReceiveAllBuildingReward);
	}

	public override void OnPreOpen()
	{
		StoreManager.GetStore<HomeStore>().RegisterEvent(EHomeStoreEvent.HomeHubSync, OnEventHomeStoreSync);
		StoreManager.GetStore<HomeStore>().RegisterEvent(EHomeStoreEvent.HomeSatietyRefresh, OnEventHomeStoreSync);
		StoreManager.GetStore<HomeStore>().RegisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventHomeBuildSync);
		AzurWorld.petMgr.RegisterEvent(EPetEvent.refreshPet, OnEventPetRefresh);
		_InitFreeWorkPosId2UnlockCondition();
		_CalcMaxFreeWorkNum();
		m_statusPageHomeBuildingMgrBtn.Value.SetActive(!StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(166));
		m_stateSatietyBtn.SetToUIState(StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(704) ? "unlock" : "locked");
		m_stateRanchBtn.SetToUIState(StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(171) ? "unlock" : "locked");
		m_statePetMgrBtn.SetToUIState(StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(165) ? "unlock" : "locked");
		m_stateOrderBtn.SetToUIState(StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(1301) ? "unlock" : "locked");
		m_statusPageBagBtn.Value.SetActive(!StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(1301));
		m_statusPageShopBtn.Value.SetActive(!StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(706));
		m_statePlantBtn.SetToUIState(StoreManager.GetStore<SystemUnlockStore>().GetOnlySystemUnlock(167) ? "unlock" : "locked");
		RefreshData();
		RefreshSatietyPart(playAnimation: true);
		RefreshRanchDropReward();
		RefreshCenterCountUI();
		ReportLog(isOpen: true);
		InitBtnName();
		m_ModulePetLabor.RefreshUI(HomePetMgrOpenSource.BUILD_STATIONED);
	}

	public override void OnOpen()
	{
	}

	private void InitBtnName()
	{
		if (TDUiTopBarTable.TryGetDataByPageName("PageHomeShop", out var cfgData) && cfgData != null)
		{
			List<LangString> backTxt = cfgData.backTxt;
			if (backTxt != null && backTxt.Count > 0)
			{
				m_txtShopName.Value = cfgData.backTxt.get_Item(0).value;
			}
		}
	}

	private void ReportLog(bool isOpen)
	{
		LuaManager.GetLuaEnv().NewTable();
		if (isOpen)
		{
			m_UIData.OpenTime = TimeUtility.NowServer;
		}
		JsonData jsonData = new JsonData();
		jsonData.set_Item("act_type", (JsonData)(isOpen ? 1 : 2));
		jsonData.set_Item("duration", (JsonData)Mathf.FloorToInt((float)(TimeUtility.NowServer - m_UIData.OpenTime)));
		GameUtil.LogEvent("client_home_center", jsonData);
	}

	public override void OnShow()
	{
		RefreshData();
		RefreshUI();
		InputManager.SetGamepadUIInputMap("PageHomeCenterNew", isEnable: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		InputManager.SetGamepadUIInputMap("PageHomeCenterNew", isEnable: false);
	}

	public override void OnClose()
	{
		m_listCellPetStationed.SetOnAddAction(null);
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeHubSync, OnEventHomeStoreSync);
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeSatietyRefresh, OnEventHomeStoreSync);
		StoreManager.GetStore<HomeStore>().UnregisterEvent(EHomeStoreEvent.HomeBuildSync, OnEventHomeBuildSync);
		AzurWorld.petMgr.UnregisterEvent(EPetEvent.refreshPet, OnEventPetRefresh);
		AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(m_UIData.FreeWorkPosId2UnlockCondition);
		ReportLog(isOpen: false);
	}

	private void OnEventHomeStoreSync(EHomeStoreEvent id, VarList args = null)
	{
		RefreshData();
		if (isOnTop)
		{
			RefreshUI();
			RemapSatietyButtonFocus();
		}
	}

	private void OnEventHomeBuildSync(EHomeStoreEvent id, VarList args = null)
	{
		RefreshBuildingRewardTip();
		RefreshCenterCountData();
		if (isOnTop)
		{
			RefreshCenterCountUI();
		}
	}

	private void OnEventPetRefresh(EPetEvent id, VarList args = null)
	{
		RefreshData();
		if (isOnTop)
		{
			RefreshUI();
		}
	}

	private void OnEventRanchIconTipBtn()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		store.HomeRanchDataDic.TryGetValue(m_UIData.RanchBlockId, out var value);
		HomeUtil.ConfirmIfCurrencyExceed(HomeUtil.CheckCurrencyExceed(value?.storeItems), () =>
		{
			uint oldLevel = store.LevelModule.GetCurHomeLevel();
			uint oldExp = store.LevelModule.GetCurHomeLevelExp();
			store.ReqRanchStoredRewards(m_UIData.RanchBlockId, (int _, object msg) =>
			{
				HomeUtil.OnHandleShowReapRewardsPanel(oldLevel, oldExp, msg, WorldMapBuildType.WmbtRanch);
				RefreshRanchDropReward();
			});
		});
	}

	private void OnClickReceiveAllBuildingReward()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		if (store.QueryCanReceiveAnyRewardInHomeCenter())
		{
			store.ReqReceiveAllBuildingDataInHomeCenter();
		}
	}

	private void OnEventPetStationedManageBtn()
	{
		UIManager.Open("pageHomeLaborManage", new HomePetMgrOption
		{
			OpenSource = HomePetMgrOpenSource.BUILD_STATIONED
		});
	}

	private void OnEventBtnShop()
	{
		UIManager.Open<PageHomeShop>();
	}

	private void OnEventBtnOrder()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1301))
		{
			UIManager.Open("PageHomeExchangeSellAndOrderContent", new PageHomeExchangeSellAndOrderOption
			{
				pageType = PageHomeExchangeSellAndOrderContent.PageType.Order
			});
		}
	}

	private void OnEventBtnBag()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(1301))
		{
			UIManager.Open("PageHomeExchangeSellAndOrderContent", new PageHomeExchangeSellAndOrderOption
			{
				pageType = PageHomeExchangeSellAndOrderContent.PageType.Exchange
			});
		}
	}

	private void OnEventBtnHomeRanch()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(171))
		{
			UIManager.Open("pageHomeRanchNew");
		}
	}

	private void OnEventBtnBuildingMgr()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(166))
		{
			UIManager.Open("PageHomeBuildingManager");
		}
	}

	private void OnEventPlantBtn()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(167))
		{
			List<int> allBuildGuidByGroupId = HomeUtil.GetAllBuildGuidByGroupId(2017);
			if (allBuildGuidByGroupId == null || allBuildGuidByGroupId.Count <= 0)
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_home_center_farmbuilding_not_build_tips"));
				return;
			}
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("buildingGuid", allBuildGuidByGroupId.get_Item(0));
			luaOptions.Set("buildType", 16);
			UIManager.Open("pageHomeCropPet", luaOptions);
		}
	}

	private void OnEventBtnPageHomeLevel()
	{
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.Get("home_center_feature_incomplete");
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnEventBtnPageSatiety()
	{
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(704))
		{
			List<int> allBuildGuidByGroupId = StoreManager.GetStore<HomeStore>().GetAllBuildGuidByGroupId(1001);
			if (allBuildGuidByGroupId.Count <= 0)
			{
				AzurWorld.PriorityQueueManager.AddNormalMsg(TDWordsTable.GetValue("ui_home_center_resturant_not_build_tips"));
				return;
			}
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.table.Set("buildingGuid", allBuildGuidByGroupId.get_Item(0));
			UIManager.Open("pageSatiety", luaOptions);
		}
	}

	private void OnEventBtnForge()
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<int> allBuildGuidByGroupId = store.GetAllBuildGuidByGroupId(2024);
		if (allBuildGuidByGroupId != null && allBuildGuidByGroupId.Count > 0)
		{
			int num = allBuildGuidByGroupId.get_Item(0);
			HomeBuildData buildData = store.GetBuildData((uint)num);
			if (buildData != null && buildData.buildId != 0)
			{
				LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
				luaOptions.table.Set("buildingGuid", num);
				luaOptions.table.Set("buildingId", (int)buildData.buildId);
				UIManager.Open("pageProductAccessoryNew", luaOptions);
			}
		}
	}

	private void OnEventBtnClose()
	{
		UIManager.Close(name);
	}

	private void OnCellPetStationedAdd(GameObject go, int index, bool isAdd, CellPetStationedInModuleHomeCenter cell)
	{
		if (index >= m_UIData.PetStationedDataList.Count)
		{
			cell.ClearTimer();
			go.SetActive(value: false);
		}
		else
		{
			CellPetStationedInModuleHomeCenterData data = m_UIData.PetStationedDataList.get_Item(index);
			cell.RefreshData(data);
			cell.RefreshView();
		}
	}

	private void OnCellPetStationedDelete(GameObject go, int index, bool isAdd)
	{
		m_CellPetStationedTableComponent.Spawn(go, index).ClearTimer();
		go.SetActive(value: false);
	}

	private void RefreshData()
	{
		m_UIData.CurPetStationedNum = StoreManager.GetStore<HomeStore>().GetHomeHubStationedPetGuidList().Count;
		m_UIData.PetStationedDataList = GetPetStationedDataList();
		m_UIData.UnlockedPetStationedNum = GetUnlockedPetStationedNum();
		RefreshCenterCountData();
	}

	private void RefreshUI()
	{
		RefreshPetStionedPart();
		RefreshSatietyPart(playAnimation: true);
		m_ModulePetLabor.RefreshUI(HomePetMgrOpenSource.BUILD_STATIONED);
		RefreshRanchDropReward();
		RefreshBuildingRewardTip();
		RefreshCenterCountUI();
	}

	private void RefreshCenterCountData()
	{
		int num = HomeUtil.GetBuildingCount(EHomeBuildGroupType.DRY_FARMLAND) + HomeUtil.GetBuildingCount(EHomeBuildGroupType.FERTILE_FARMLAND);
		int num2 = 0;
		foreach (KeyValuePair<uint, HomeBuildData> buildData in StoreManager.GetStore<HomeStore>().GetBuildDatas())
		{
			HomeBuildData value = buildData.Value;
			if (value != null && value.IsFieldBuild())
			{
				num2++;
			}
		}
		m_UIData.FarmlandTotalNum = num;
		m_UIData.FarmlandUncultivatedNum = Mathf.Max(0, num - num2);
		int ranchPetNum = 0;
		int ranchCapacityNum = 0;
		if (StoreManager.GetStore<HomeStore>().HomeRanchDataDic.TryGetValue(m_UIData.RanchBlockId, out var value2) && value2 != null)
		{
			ranchPetNum = value2.productPets.Count;
			ranchCapacityNum = TDBaseTable<TDHomeRanchTable, TDHomeRanch, int>.GetData((int)value2.lv).petLimit + HomeUtil.GetBasicCountByHomeLevel(EHomeLevelPropertyType.PastureWokerMax);
		}
		m_UIData.RanchPetNum = ranchPetNum;
		m_UIData.RanchCapacityNum = ranchCapacityNum;
		m_UIData.PetStationedNum = StoreManager.GetStore<HomeStore>().GetHomeHubStationedPetGuidList().Count;
		m_UIData.PetManageCapacityNum = TDGameTable.QueryInt(ConstType.HOME_KIBO_WORK_MANAGE_POSITION) + HomeUtil.GetBasicCountByHomeLevel(EHomeLevelPropertyType.WorkerMax);
	}

	private void RefreshCenterCountUI()
	{
		bool systemIsOpen = AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(167);
		int farmlandUncultivatedNum = m_UIData.FarmlandUncultivatedNum;
		bool flag = systemIsOpen && farmlandUncultivatedNum > 0;
		m_activeFarmlandNumLock.Value = flag;
		if (flag)
		{
			m_txtFarmlandNum.Value = TDWordsTable.Get("ui_home_center_free_farmland", farmlandUncultivatedNum);
		}
		bool systemIsOpen2 = AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(171);
		int num = m_UIData.RanchCapacityNum - m_UIData.RanchPetNum;
		bool flag2 = systemIsOpen2 && num > 0;
		m_activeRanchNumLock.Value = flag2;
		if (flag2)
		{
			m_txtRanchNum.Value = TDWordsTable.Get("ui_home_center_free_ranch_qibo", num);
		}
		bool systemIsOpen3 = AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(170);
		int num2 = m_UIData.PetManageCapacityNum - m_UIData.PetStationedNum;
		bool flag3 = systemIsOpen3 && num2 > 0;
		m_activePetNumLock.Value = flag3;
		if (flag3)
		{
			m_txtPetNum.Value = TDWordsTable.Get("ui_home_center_free_qibo", num2);
		}
	}

	private void OnEventFarmlandCountClick()
	{
		FlymsgNormalParam flymsgNormalParam = ClassManager.Get<FlymsgNormalParam>();
		flymsgNormalParam.duration = 3f;
		flymsgNormalParam.str = TDWordsTable.GetValue("ui_home_center_tips_farmland");
		AzurWorld.FlymsgManager.ShowNormalMsg(flymsgNormalParam);
	}

	private void OnEventRanchCountClick()
	{
		UIManager.Open("pageHomePastureManage", new HomePetMgrOption
		{
			OpenSource = HomePetMgrOpenSource.RANCH,
			RanchBlockId = m_UIData.RanchBlockId
		});
	}

	private void OnEventPetCountClick()
	{
		UIManager.Open("pageHomeLaborManage", new HomePetMgrOption
		{
			OpenSource = HomePetMgrOpenSource.BUILD_STATIONED
		});
	}

	private void RefreshSatietyPart(bool playAnimation)
	{
		HomeStore store = StoreManager.GetStore<HomeStore>();
		List<int> allBuildGuidByGroupId = store.GetAllBuildGuidByGroupId(1001);
		bool flag = false;
		if (allBuildGuidByGroupId.Count > 0)
		{
			long cur = 0L;
			long max = 0L;
			store.satietyModule.GetBuildingSatiety(allBuildGuidByGroupId.get_Item(0), ref cur, ref max);
			TDWords data = TDWordsTable.GetData("ui_home_center_resturant_satiety");
			m_txtSatiety.Value = StringTool.Format(data.words.value, cur, max);
			m_txtSatiety02.Value = m_txtSatiety.Value;
			m_activeIconSatiety.Value = true;
			int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("HOME_CENTER_RESTURANT_WARING_RATE", 1000);
			flag = cur < max * dataByDefaultInt / 10000;
			if (playAnimation)
			{
				if (flag)
				{
					m_animSatietyBtn.SetTrigger("Hungry");
				}
				else
				{
					m_activeSatietyBtn.Value = true;
					m_animSatietyBtn.SetTrigger("Normal");
				}
			}
		}
		else
		{
			m_txtSatiety.Value = TDWordsTable.GetValue("ui_home_center_resturant_not_build");
			m_txtSatiety02.Value = m_txtSatiety.Value;
			m_activeIconSatiety.Value = false;
		}
		m_activeSatietyBtn.Value = !flag;
		m_activeSatietyBtn02.Value = flag;
		RemapSatietyButtonFocus();
	}

	private void RemapSatietyButtonFocus()
	{
		if (InputManager.IsEnableGamePad)
		{
			GameObject hiddenGo = (m_activeSatietyBtn.Value ? GetSatietyButtonGameObject(m_activeSatietyBtn02) : GetSatietyButtonGameObject(m_activeSatietyBtn));
			GameObject shownGo = (m_activeSatietyBtn.Value ? GetSatietyButtonGameObject(m_activeSatietyBtn) : GetSatietyButtonGameObject(m_activeSatietyBtn02));
			RemapSatietyButtonFocus(hiddenGo, shownGo);
		}
	}

	private void RemapSatietyButtonFocus(GameObject hiddenGo, GameObject shownGo)
	{
		if (!InputManager.IsEnableGamePad || hiddenGo == null || shownGo == null)
		{
			return;
		}
		if (m_navBindingHomeCenter == null)
		{
			m_navBindingHomeCenter = ((navigationBinding != null) ? navigationBinding : gameObject.GetComponentInChildren<UINavigationBinding>(includeInactive: true));
		}
		if (!(m_navBindingHomeCenter == null))
		{
			Selectable selectable = FindSatietyNavSelectable(hiddenGo);
			Selectable selectable2 = FindSatietyNavSelectable(shownGo);
			if (selectable != null && selectable2 != null)
			{
				m_navBindingHomeCenter.RemapCurrentSelectable(selectable, selectable2);
			}
		}
	}

	private Selectable FindSatietyNavSelectable(GameObject container)
	{
		if (container == null)
		{
			return null;
		}
		UINavigationBinding.NavigationArea navigationArea = m_navBindingHomeCenter?.FindAreaByName("Default");
		if (navigationArea == null || navigationArea.bindingConfigs == null)
		{
			return null;
		}
		UINavigationBinding.NavigationBindingConfig[] bindingConfigs = navigationArea.bindingConfigs;
		foreach (UINavigationBinding.NavigationBindingConfig navigationBindingConfig in bindingConfigs)
		{
			if (navigationBindingConfig.objectType == ENavigationObjectType.Selectable && navigationBindingConfig.bindObject is Selectable selectable && selectable.transform.IsChildOf(container.transform))
			{
				return selectable;
			}
		}
		return null;
	}

	private static GameObject GetSatietyButtonGameObject(GameObjectBinderWrapBool wrap)
	{
		UnityEngine.Object obj = wrap.bindData.obj;
		object obj2 = obj as GameObject;
		if (obj2 == null)
		{
			Component obj3 = obj as Component;
			if ((object)obj3 == null)
			{
				return null;
			}
			obj2 = obj3.gameObject;
		}
		return (GameObject)obj2;
	}

	private void RefreshRanchDropReward()
	{
		uint key = TDHomeBlockTable.GetIdsByBlockType(2).get_Item(0);
		List<CommonItem> storeItems = StoreManager.GetStore<HomeStore>().HomeRanchDataDic.get_Item(key).storeItems;
		m_activeRanchIconTipBtn.Value = storeItems != null && storeItems.Count > 0;
	}

	private void RefreshBuildingRewardTip()
	{
		bool active = StoreManager.GetStore<HomeStore>().QueryCanReceiveAnyRewardInHomeCenter();
		m_cellHomeCenterRewardTipBuilding.gameObject.SetActive(active);
	}

	private void RefreshPetStionedPart()
	{
		int count = Math.Min(25, m_UIData.MaxPetStationedNum);
		m_listCellPetStationed.Count = count;
	}

	private List<CellPetStationedInModuleHomeCenterData> GetPetStationedDataList()
	{
		List<CellPetStationedInModuleHomeCenterData> list = new List<CellPetStationedInModuleHomeCenterData>();
		List<ulong> homeHubStationedPetGuidList = StoreManager.GetStore<HomeStore>().GetHomeHubStationedPetGuidList();
		PetStore store = StoreManager.GetStore<PetStore>();
		CellPetStationedInModuleHomeCenterData item = default;
		for (int i = 0; i < homeHubStationedPetGuidList.Count; i++)
		{
			item.PetGuid = homeHubStationedPetGuidList.get_Item(i);
			PetData petData = store.petDic.get_Item(homeHubStationedPetGuidList.get_Item(i));
			if (petData != null)
			{
				item.PetId = petData.configId;
				list.Add(item);
			}
		}
		return list;
	}

	private int GetUnlockedPetStationedNum()
	{
		return TDGameTable.QueryInt(ConstType.HOME_KIBO_WORK_MANAGE_POSITION) + HomeUtil.GetBasicCountByHomeLevel(EHomeLevelPropertyType.WorkerMax);
	}

	private void _InitFreeWorkPosId2UnlockCondition()
	{
		m_UIData.FreeWorkPosId2UnlockCondition = AzurCollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
	}

	private void _CalcMaxFreeWorkNum()
	{
		m_UIData.MaxPetStationedNum = TDGameTable.QueryInt(ConstType.HOME_KIBO_WORK_MANAGE_POSITION);
		m_UIData.MaxPetStationedNum += HomeUtil.GetBasicCountByHomeLevel(EHomeLevelPropertyType.WorkerMax);
	}
}
