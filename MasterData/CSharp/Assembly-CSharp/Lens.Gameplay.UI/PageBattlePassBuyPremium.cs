using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Shop;
using Lens.Gameplay.Utility;
using MJUnionSDK;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePassBuyPremium")]
public class PageBattlePassBuyPremium : Page
{
	protected const string TXT_REMAIN_BUY_TIME = "txtRemainBuyTime";

	protected const string ACTIVE_BUY_NORMAL_BTN = "activeBuyNormalBtn";

	protected const string ACTIVE_BUY_PRO_BTN = "activeBuyProBtn";

	protected const string ON_CLICK_BUY_NORMAL = "onClickBuyNormal";

	protected const string ON_CLICK_BUY = "onClickBuy";

	protected const string TXT_NORMAL_NAME = "txtNormalName";

	protected const string TXT_NORMAL_GAIN_RIGHT_NOW = "txtNormalGainRightNow";

	protected const string TXT_NORMAL_GAIN_LEVEL_UPGRADE = "txtNormalGainLevelUpgrade";

	protected const string TXT_NORMAL_BUY_PRICE = "txtNormalBuyPrice";

	protected const string TXT_PRO_DESC = "txtProDesc";

	protected const string TXT_PRO_NAME = "txtProName";

	protected const string TXT_PRO_GAIN_RIGHT_NOW = "txtProGainRightNow";

	protected const string TXT_PRO_BUY_PRICE = "txtProBuyPrice";

	protected const string TXT_PRO_GAIN_LEVEL_UPGRADE = "txtProGainLevelUpgrade";

	protected const string ON_SELECTED_SOUL_ESSENCE_TAB_ID = "onSelectedSoulEssenceTabId";

	protected const string NORMAL_BG1 = "normalBg1";

	protected const string SELECTED_SOUL_ESSENCE_TAB_ID = "selectedSoulEssenceTabId";

	protected const string TXT_PRO_LEFT = "txtProLeft";

	protected const string TXT_PRO_MID = "txtProMid";

	protected const string TXT_PRO_RIGHT = "txtProRight";

	protected const string ON_CLICK_PLAY_SOUL_ESSENCE_ANIM = "onClickPlaySoulEssenceAnim";

	protected const string ACTIVE_HAS_NORMAL_BTN = "activeHasNormalBtn";

	protected const string ACTIVE_BUY_PRO_HAS_BTN = "activeBuyProHasBtn";

	protected const string TXT_NORMAL_STATE_HAS = "txtNormalStateHas";

	protected const string TXT_PRO_STATE_HAS = "txtProStateHas";

	protected const string ACTIVE_PRO_UP = "activeProUp";

	protected const string TXT_PRO_DISCOUNT = "txtProDiscount";

	protected const string ACTIVE_PRO_DISCOUNT = "activeProDiscount";

	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string ULTRA_WIDE_BG1 = "ultraWideBg1";

	protected const string ACTIVE_NORMAL_BG = "active_normalBg";

	protected const string ACTIVE_ULTRA_WIDTH_BG = "active_ultraWidthBg";

	protected const string NORMAL_BG2 = "normalBg2";

	protected const string ULTRA_WIDE_BG2 = "ultraWideBg2";

	protected const string ACTIVE_CLOUD_LEFT = "active_cloudLeft";

	protected const string TXT_CLOUD_LEFT = "txt_cloudLeft";

	protected const string ACTIVE_CLOUD_RIGHT = "active_cloudRight";

	protected const string TXT_CLOUD_RIGHT = "txt_cloudRight";

	protected LTextMeshProUGUIBinderWrap<string> m_txtRemainBuyTime;

	protected GameObjectBinderWrapBool m_activeBuyNormalBtn;

	protected GameObjectBinderWrapBool m_activeBuyProBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickBuyNormal;

	protected LButtonBinderWrap<UnityAction> m_onClickBuy;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNormalName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNormalGainRightNow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNormalGainLevelUpgrade;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNormalBuyPrice;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProGainRightNow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProBuyPrice;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProGainLevelUpgrade;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onSelectedSoulEssenceTabId;

	protected LImageBinderWrap<string> m_normalBg1;

	protected LTabGroupBinderWrapInt m_selectedSoulEssenceTabId;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProLeft;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProMid;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProRight;

	protected LButtonBinderWrap<UnityAction> m_onClickPlaySoulEssenceAnim;

	protected GameObjectBinderWrapBool m_activeHasNormalBtn;

	protected GameObjectBinderWrapBool m_activeBuyProHasBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNormalStateHas;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProStateHas;

	protected GameObjectBinderWrapBool m_activeProUp;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProDiscount;

	protected GameObjectBinderWrapBool m_activeProDiscount;

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LImageBinderWrap<string> m_ultraWideBg1;

	protected GameObjectBinderWrapBool m_activeNormalBg;

	protected GameObjectBinderWrapBool m_activeUltraWidthBg;

	protected LImageBinderWrap<string> m_normalBg2;

	protected LImageBinderWrap<string> m_ultraWideBg2;

	protected GameObjectBinderWrapBool m_activeCloudLeft;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCloudLeft;

	protected GameObjectBinderWrapBool m_activeCloudRight;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCloudRight;

	protected const string ULTRA_WIDE_BG_ANIM = "ultraWideBgAnim";

	protected const string NORMAL_BG_ANIM = "normalBgAnim";

	protected const string LIST_SOUL_ESSENCE_TAB_GROUP = "listSoulEssenceTabGroup";

	protected const string TABLE_VIEW_PRO_LEVEL_UP_REWARD = "tableViewProLevelUpReward";

	protected const string TABLE_VIEW_NORMAL_LEVEL_UP_REWARD = "tableViewNormalLevelUpReward";

	protected const string TABLE_VIEW_PRO_REWARD = "tableViewProReward";

	protected const string TABLE_VIEW_NORMAL_REWARD = "tableViewNormalReward";

	protected const string SAFE_LAYOUT = "safeLayout";

	protected Animation m_ultraWideBgAnim;

	protected Animation m_normalBgAnim;

	protected LList m_listSoulEssenceTabGroup;

	protected LGridView m_tableViewProLevelUpReward;

	protected LGridView m_tableViewNormalLevelUpReward;

	protected LTableView m_tableViewProReward;

	protected LTableView m_tableViewNormalReward;

	protected LSafeLayout m_safeLayout;

	private MJSDKProductInfo m_advancedProductInfo;

	private MJSDKProductInfo m_luxuryProductInfo;

	private MJSDKProductInfo m_upProductInfo;

	private TableComponent<CellBattlePassIconBag> m_normalRewardComp;

	private TableComponent<CellBattlePassIconBag> m_normalLevelUpRewardComp;

	private TableComponent<CellBattlePassIconBag> m_proRewardComp;

	private TableComponent<CellBattlePassIconBag> m_proLevelUpRewardComp;

	private List<List<int>> m_cacheNormalRewards = new List<List<int>>();

	private List<List<int>> m_cacheNormalLevelUpRewards = new List<List<int>>();

	private List<List<int>> m_cacheProRewards = new List<List<int>>();

	private TimerComponent timerComp;

	private TableComponent<CellBattlePassBgSoulEssenceTab> m_tableSoulEssenceTab;

	private List<int> cacheSoulEssenceIdList;

	private int m_curSoulEssenceIndex = -1;

	private float cacheAutoChangeTimer;

	private float changeTime = 3f;

	private bool bPriceInited;

	private int buyTimeLimitHandler = -1;

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	private ShopStore shopStore => StoreManager.GetStore<ShopStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_ultraWideBgAnim = bind.GetComponent<Animation>("ultraWideBgAnim");
		m_normalBgAnim = bind.GetComponent<Animation>("normalBgAnim");
		m_listSoulEssenceTabGroup = bind.GetComponent<LList>("listSoulEssenceTabGroup");
		m_tableViewProLevelUpReward = bind.GetComponent<LGridView>("tableViewProLevelUpReward");
		m_tableViewNormalLevelUpReward = bind.GetComponent<LGridView>("tableViewNormalLevelUpReward");
		m_tableViewProReward = bind.GetComponent<LTableView>("tableViewProReward");
		m_tableViewNormalReward = bind.GetComponent<LTableView>("tableViewNormalReward");
		m_safeLayout = bind.GetComponent<LSafeLayout>("safeLayout");
		m_txtRemainBuyTime = new LTextMeshProUGUIBinderWrap<string>("txtRemainBuyTime", bind);
		m_activeBuyNormalBtn = new GameObjectBinderWrapBool("activeBuyNormalBtn", bind);
		m_activeBuyProBtn = new GameObjectBinderWrapBool("activeBuyProBtn", bind);
		m_onClickBuyNormal = new LButtonBinderWrap<UnityAction>("onClickBuyNormal", bind);
		m_onClickBuy = new LButtonBinderWrap<UnityAction>("onClickBuy", bind);
		m_txtNormalName = new LTextMeshProUGUIBinderWrap<string>("txtNormalName", bind);
		m_txtNormalGainRightNow = new LTextMeshProUGUIBinderWrap<string>("txtNormalGainRightNow", bind);
		m_txtNormalGainLevelUpgrade = new LTextMeshProUGUIBinderWrap<string>("txtNormalGainLevelUpgrade", bind);
		m_txtNormalBuyPrice = new LTextMeshProUGUIBinderWrap<string>("txtNormalBuyPrice", bind);
		m_txtProDesc = new LTextMeshProUGUIBinderWrap<string>("txtProDesc", bind);
		m_txtProName = new LTextMeshProUGUIBinderWrap<string>("txtProName", bind);
		m_txtProGainRightNow = new LTextMeshProUGUIBinderWrap<string>("txtProGainRightNow", bind);
		m_txtProBuyPrice = new LTextMeshProUGUIBinderWrap<string>("txtProBuyPrice", bind);
		m_txtProGainLevelUpgrade = new LTextMeshProUGUIBinderWrap<string>("txtProGainLevelUpgrade", bind);
		m_onSelectedSoulEssenceTabId = new LTabGroupBinderWrap<UnityAction<int>>("onSelectedSoulEssenceTabId", bind);
		m_normalBg1 = new LImageBinderWrap<string>("normalBg1", bind);
		m_selectedSoulEssenceTabId = new LTabGroupBinderWrapInt("selectedSoulEssenceTabId", bind);
		m_txtProLeft = new LTextMeshProUGUIBinderWrap<string>("txtProLeft", bind);
		m_txtProMid = new LTextMeshProUGUIBinderWrap<string>("txtProMid", bind);
		m_txtProRight = new LTextMeshProUGUIBinderWrap<string>("txtProRight", bind);
		m_onClickPlaySoulEssenceAnim = new LButtonBinderWrap<UnityAction>("onClickPlaySoulEssenceAnim", bind);
		m_activeHasNormalBtn = new GameObjectBinderWrapBool("activeHasNormalBtn", bind);
		m_activeBuyProHasBtn = new GameObjectBinderWrapBool("activeBuyProHasBtn", bind);
		m_txtNormalStateHas = new LTextMeshProUGUIBinderWrap<string>("txtNormalStateHas", bind);
		m_txtProStateHas = new LTextMeshProUGUIBinderWrap<string>("txtProStateHas", bind);
		m_activeProUp = new GameObjectBinderWrapBool("activeProUp", bind);
		m_txtProDiscount = new LTextMeshProUGUIBinderWrap<string>("txtProDiscount", bind);
		m_activeProDiscount = new GameObjectBinderWrapBool("activeProDiscount", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_ultraWideBg1 = new LImageBinderWrap<string>("ultraWideBg1", bind);
		m_activeNormalBg = new GameObjectBinderWrapBool("active_normalBg", bind);
		m_activeUltraWidthBg = new GameObjectBinderWrapBool("active_ultraWidthBg", bind);
		m_normalBg2 = new LImageBinderWrap<string>("normalBg2", bind);
		m_ultraWideBg2 = new LImageBinderWrap<string>("ultraWideBg2", bind);
		m_activeCloudLeft = new GameObjectBinderWrapBool("active_cloudLeft", bind);
		m_txtCloudLeft = new LTextMeshProUGUIBinderWrap<string>("txt_cloudLeft", bind);
		m_activeCloudRight = new GameObjectBinderWrapBool("active_cloudRight", bind);
		m_txtCloudRight = new LTextMeshProUGUIBinderWrap<string>("txt_cloudRight", bind);
	}

	public override void Created()
	{
		m_normalRewardComp = AddComponent<TableComponent<CellBattlePassIconBag>>();
		m_normalLevelUpRewardComp = AddComponent<TableComponent<CellBattlePassIconBag>>();
		m_proRewardComp = AddComponent<TableComponent<CellBattlePassIconBag>>();
		m_proLevelUpRewardComp = AddComponent<TableComponent<CellBattlePassIconBag>>();
		LTableView tableViewNormalReward = m_tableViewNormalReward;
		tableViewNormalReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableViewNormalReward.cellOnUseDelegate, new CellOnUseDelegate(OnListView_GenerateNormalReward));
		LTableView tableViewNormalReward2 = m_tableViewNormalReward;
		tableViewNormalReward2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(tableViewNormalReward2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListView_ReleaseNormalReward));
		LGridView tableViewNormalLevelUpReward = m_tableViewNormalLevelUpReward;
		tableViewNormalLevelUpReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableViewNormalLevelUpReward.cellOnUseDelegate, new CellOnUseDelegate(OnListView_GenerateNormalLevelUpReward));
		LGridView tableViewNormalLevelUpReward2 = m_tableViewNormalLevelUpReward;
		tableViewNormalLevelUpReward2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(tableViewNormalLevelUpReward2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListView_ReleaseNormalLevelUpReward));
		LTableView tableViewProReward = m_tableViewProReward;
		tableViewProReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableViewProReward.cellOnUseDelegate, new CellOnUseDelegate(OnListView_GenerateProReward));
		LTableView tableViewProReward2 = m_tableViewProReward;
		tableViewProReward2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(tableViewProReward2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListView_ReleaseProReward));
		LGridView tableViewProLevelUpReward = m_tableViewProLevelUpReward;
		tableViewProLevelUpReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(tableViewProLevelUpReward.cellOnUseDelegate, new CellOnUseDelegate(OnListView_GenerateProLevelUpReward));
		LGridView tableViewProLevelUpReward2 = m_tableViewProLevelUpReward;
		tableViewProLevelUpReward2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(tableViewProLevelUpReward2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListView_ReleaseProLevelUpReward));
		m_onClickBuyNormal.Add = OnClickBuyNormal;
		m_onClickBuy.Add = OnClickBuyPro;
		timerComp = AddComponent<TimerComponent>();
		m_txtNormalGainRightNow.Value = TDWordsTable.GetValue("ui_battlepass_purchase_reward");
		m_txtProGainRightNow.Value = TDWordsTable.GetValue("ui_battlepass_purchase_reward");
		m_txtNormalGainLevelUpgrade.Value = TDWordsTable.GetValue("ui_battlepass_purchase_levelup_reward");
		m_txtProGainLevelUpgrade.Value = TDWordsTable.GetValue("ui_battlepass_purchase_levelup_reward");
		string value = TDWordsTable.GetValue("ui_battlepass_alreadyheld");
		m_txtNormalStateHas.Value = value;
		m_txtProStateHas.Value = value;
		m_tableSoulEssenceTab = AddComponent<TableComponent<CellBattlePassBgSoulEssenceTab>>();
		LList listSoulEssenceTabGroup = m_listSoulEssenceTabGroup;
		listSoulEssenceTabGroup.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listSoulEssenceTabGroup.onAddHandler, new Action<GameObject, int, bool>(OnList_AddSoulEssenceTab));
		m_onSelectedSoulEssenceTabId.Add = OnSelectSoulEssenceTab;
		m_onClickPlaySoulEssenceAnim.Add = OnClickPlaySoulEssenceAnim;
		m_onClickClose.Add = OnClickClose;
		changeTime = TDMallGameTable.GetData("BATTLEPASS_AUTO_TIME_2").intVal;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitReqPrice();
		RefreshSuperWidthScreenVisible();
		cacheSoulEssenceIdList = store.GetSoulEssenceIdList();
		RefreshSoulEssenceTabList(cacheSoulEssenceIdList.Count);
		int soulEssenceIndex = GetSoulEssenceIndex();
		if (soulEssenceIndex != -1)
		{
			m_selectedSoulEssenceTabId.Value = soulEssenceIndex;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		timerComp.AddTimer("BuyPremiumTimer", OnTimerCallback, 1f);
		RefreshView();
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		timerComp.ClearTimer();
		LList listSoulEssenceTabGroup = m_listSoulEssenceTabGroup;
		listSoulEssenceTabGroup.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listSoulEssenceTabGroup.onAddHandler, new Action<GameObject, int, bool>(OnList_AddSoulEssenceTab));
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.PremiumStateUpdate, OnPremiumStateUpdate);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.BattlePassClose, OnBattlePassClose);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.PremiumStateUpdate, OnPremiumStateUpdate);
	}

	public void RefreshView()
	{
		TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(store.GetCurBattlePassId());
		m_txtNormalName.Value = data.advancedName.value;
		m_txtProName.Value = data.luxuryName.value;
		m_txtProDesc.Value = data.luxuryDesc.value;
		m_txtProLeft.Value = TDWordsTable.GetValue("ui_battlepass_purchase_reward_level_01");
		m_txtProRight.Value = TDWordsTable.GetValue("ui_battlepass_purchase_reward_level_03");
		bool value = MJSDKManager.GetChannelCode() != "C001";
		m_activeCloudLeft.Value = value;
		m_activeCloudRight.Value = value;
		m_txtCloudLeft.Value = TDWordsTable.GetValue("monetization_Cloud_Gaming_03");
		m_txtCloudRight.Value = TDWordsTable.GetValue("monetization_Cloud_Gaming_04");
		int luxuryLevelReward = data.luxuryLevelReward;
		m_txtProMid.Value = TDWordsTable.Get("ui_battlepass_purchase_reward_level_02", luxuryLevelReward);
		ParseRewards(data);
		RefreshNormalRewardList();
		RefreshNormalLevelUpRewardList();
		RefreshProRewardList();
		RefreshProLevelUpRewardList();
		RefreshBuyState();
		UpdateRemainBuyTime(0f);
	}

	private void ParseRewards(TDBattlePass battlePassInfo)
	{
		m_cacheNormalRewards.Clear();
		m_cacheProRewards.Clear();
		m_cacheNormalLevelUpRewards.Clear();
		battlePassInfo.advancedReward.ToListList(ref m_cacheNormalRewards);
		battlePassInfo.luxuryReward.ToListList(ref m_cacheProRewards);
		battlePassInfo.advancedRewardShow.ToListList(ref m_cacheNormalLevelUpRewards);
		m_cacheNormalRewards.Sort(store.SortReward);
		m_cacheProRewards.Sort(store.SortReward);
		m_cacheNormalLevelUpRewards.Sort(store.SortReward);
	}

	private void RefreshNormalRewardList()
	{
		int count = m_cacheNormalRewards.Count;
		m_tableViewNormalReward.disableScroll = count <= 4;
		m_tableViewNormalReward.totalCount = count;
		m_tableViewNormalReward.ReloadData();
	}

	private void RefreshNormalLevelUpRewardList()
	{
		m_tableViewNormalLevelUpReward.totalCount = m_cacheNormalLevelUpRewards.Count;
		m_tableViewNormalLevelUpReward.ReloadData();
	}

	private void RefreshProRewardList()
	{
		int count = m_cacheProRewards.Count;
		m_tableViewProReward.disableScroll = count <= 4;
		m_tableViewProReward.totalCount = count;
		m_tableViewProReward.ReloadData();
	}

	private void RefreshProLevelUpRewardList()
	{
		m_tableViewProLevelUpReward.totalCount = m_cacheNormalLevelUpRewards.Count;
		m_tableViewProLevelUpReward.ReloadData();
	}

	private void RefreshBuyState()
	{
		UpdateBuyPriceInfos();
		bool flag = store.HasBuyPremium();
		bool flag2 = store.HasBuyPremiumPro();
		m_activeBuyNormalBtn.Value = !flag;
		m_activeHasNormalBtn.Value = flag;
		m_activeBuyProBtn.Value = !flag2;
		m_activeBuyProHasBtn.Value = flag2;
		if (flag && !flag2)
		{
			m_txtCloudRight.Value = TDWordsTable.GetValue("monetization_Cloud_Gaming_05");
		}
		else
		{
			m_txtCloudRight.Value = TDWordsTable.GetValue("monetization_Cloud_Gaming_04");
		}
	}

	private void RefreshSuperWidthScreenVisible()
	{
		if (AppConfigManager.IsPcPlatformForUI && ResolutionUtility.CheckSuperWidthScreen())
		{
			m_safeLayout.CustomNotchFit = 20f;
		}
	}

	private void OnListView_GenerateNormalReward(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellBattlePassIconBag cellBattlePassIconBag = m_normalRewardComp.Spawn(cell.gameObject);
		List<int> list = m_cacheNormalRewards.get_Item(cell.id);
		cellBattlePassIconBag.SetData(list.get_Item(0), list.get_Item(1), list.get_Item(2), showAccess: false);
		m_tableViewNormalReward.SetTableComponent(bAdd: true, cell.id, cellBattlePassIconBag);
	}

	private void OnListView_GenerateNormalLevelUpReward(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellBattlePassIconBag cellBattlePassIconBag = m_normalLevelUpRewardComp.Spawn(cell.gameObject);
		if (m_cacheNormalLevelUpRewards.Count > cell.id)
		{
			List<int> list = m_cacheNormalLevelUpRewards.get_Item(cell.id);
			cellBattlePassIconBag.SetData(list.get_Item(0), list.get_Item(1), list.get_Item(2), showAccess: false);
		}
		m_tableViewNormalLevelUpReward.SetTableComponent(bAdd: true, cell.id, cellBattlePassIconBag);
	}

	private void OnListView_GenerateProReward(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellBattlePassIconBag cellBattlePassIconBag = m_proRewardComp.Spawn(cell.gameObject);
		List<int> list = m_cacheProRewards.get_Item(cell.id);
		cellBattlePassIconBag.SetData(list.get_Item(0), list.get_Item(1), list.get_Item(2), showAccess: false);
		m_tableViewProReward.SetTableComponent(bAdd: true, cell.id, cellBattlePassIconBag);
	}

	private void OnListView_GenerateProLevelUpReward(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellBattlePassIconBag cellBattlePassIconBag = m_proLevelUpRewardComp.Spawn(cell.gameObject);
		if (m_cacheNormalLevelUpRewards.Count > cell.id)
		{
			List<int> list = m_cacheNormalLevelUpRewards.get_Item(cell.id);
			cellBattlePassIconBag.SetData(list.get_Item(0), list.get_Item(1), list.get_Item(2), showAccess: false);
		}
		m_tableViewProLevelUpReward.SetTableComponent(bAdd: true, cell.id, cellBattlePassIconBag);
	}

	private void OnListView_ReleaseNormalReward(LTableViewCell cell)
	{
	}

	private void OnListView_ReleaseNormalLevelUpReward(LTableViewCell cell)
	{
	}

	private void OnListView_ReleaseProReward(LTableViewCell cell)
	{
	}

	private void OnListView_ReleaseProLevelUpReward(LTableViewCell cell)
	{
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnTimerCallback(float delta)
	{
		UpdateRemainBuyTime(delta);
		OnAutoSwitchSoulEssenceBgTimer(delta);
	}

	private void UpdateRemainBuyTime(float delta)
	{
		double nowServer = TimeUtility.NowServer;
		int num = (int)math.floor(store.GetBuyPremiumTimeLimit() - nowServer);
		if (num < 0)
		{
			m_txtRemainBuyTime.Value = TDWordsTable.GetValue("ui_battlepass_purchasetime_02");
			WorldAdapter.ShowFlyMsg("tips_battlepass_close", isWordsKey: true);
			UIManager.Close(name);
		}
		else
		{
			string value = store.FormatTimeStr(num);
			m_txtRemainBuyTime.Value = value;
		}
	}

	private void OnClickBuyNormal()
	{
		if (store.GetIsRefund())
		{
			WorldAdapter.ShowFlyMsg("prompt_battlepass_refund_againbuy_notice", isWordsKey: true);
		}
		else if (!store.HasBuyPremium())
		{
			if (!CheckAbleToBuy())
			{
				WorldAdapter.ShowFlyMsg("tips_battlepass_purchasetime_01", isWordsKey: true);
				return;
			}
			TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(store.GetCurBattlePassId());
			int advancedSdkId = data.advancedSdkId;
			shopStore.BuyNoneMallPurchaseGoods(advancedSdkId, data.advancedName.value);
		}
	}

	private void OnClickBuyPro()
	{
		if (store.GetIsRefund())
		{
			WorldAdapter.ShowFlyMsg("prompt_battlepass_refund_againbuy_notice", isWordsKey: true);
		}
		else
		{
			if (store.HasBuyPremiumPro())
			{
				return;
			}
			if (!CheckAbleToBuy())
			{
				WorldAdapter.ShowFlyMsg("tips_battlepass_purchasetime_01", isWordsKey: true);
				return;
			}
			TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(store.GetCurBattlePassId());
			if (store.HasBuyPremium())
			{
				int upgradeSdkId = data.upgradeSdkId;
				shopStore.BuyNoneMallPurchaseGoods(upgradeSdkId, data.upgradeName.value);
			}
			else
			{
				int luxurySdkId = data.luxurySdkId;
				shopStore.BuyNoneMallPurchaseGoods(luxurySdkId, data.luxuryName.value);
			}
		}
	}

	private void InitReqPrice()
	{
		bPriceInited = false;
		SetPriceToDefault();
		List<int> list = new List<int>();
		TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(store.GetCurBattlePassId());
		int advancedChargeId = data.advancedSdkId;
		int luxuryChargeId = data.luxurySdkId;
		int upChargeId = data.upgradeSdkId;
		list.Add(advancedChargeId);
		list.Add(luxuryChargeId);
		list.Add(upChargeId);
		if (list.Count == 0)
		{
			return;
		}
		shopStore.GetNoneMallSDKProductInfo(list, (List<MJSDKProductInfo> sdkData) =>
		{
			TDPurchaseSdk data2 = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(advancedChargeId);
			TDPurchaseSdk data3 = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(luxuryChargeId);
			TDPurchaseSdk data4 = TDBaseTable<TDPurchaseSdkTable, TDPurchaseSdk, int>.GetData(upChargeId);
			foreach (MJSDKProductInfo sdkDatum in sdkData)
			{
				string itemId = sdkDatum.itemId;
				if (data2 != null && itemId == data2.itemId)
				{
					m_advancedProductInfo = sdkDatum;
				}
				if (data3 != null && itemId == data3.itemId)
				{
					m_luxuryProductInfo = sdkDatum;
				}
				if (data4 != null && itemId == data4.itemId)
				{
					m_upProductInfo = sdkDatum;
				}
			}
			OnPriceInfoSync();
		});
	}

	private void SetPriceToDefault()
	{
		m_txtNormalBuyPrice.Value = string.Empty;
		m_txtProBuyPrice.Value = string.Empty;
	}

	private void OnPriceInfoSync()
	{
		bPriceInited = true;
		UpdateBuyPriceInfos();
	}

	private void UpdateBuyPriceInfos()
	{
		SetPriceToDefault();
		string value = TDWordsTable.GetValue("ui_mallshop_not_sdk_btntext");
		bool flag = store.HasBuyPremium();
		TDBattlePass data = TDBaseTable<TDBattlePassTable, TDBattlePass, int>.GetData(store.GetCurBattlePassId());
		MJSDKProductInfo mJSDKProductInfo = m_advancedProductInfo ?? shopStore.GetNonMallGoodsSDKProductInfo(data.advancedSdkId);
		MJSDKProductInfo mJSDKProductInfo2 = m_luxuryProductInfo ?? shopStore.GetNonMallGoodsSDKProductInfo(data.luxurySdkId);
		MJSDKProductInfo mJSDKProductInfo3 = m_upProductInfo ?? shopStore.GetNonMallGoodsSDKProductInfo(data.upgradeSdkId);
		m_txtNormalBuyPrice.Value = mJSDKProductInfo?.priceDisplay ?? value;
		float floatVal = TDMallGameTable.GetData("BATTLEPASS_PURCHASE_LUXURY_DISCOUNT").floatVal;
		bool flag2 = !flag && floatVal != 0f && !Mathf.Approximately(floatVal, 1f) && mJSDKProductInfo?.priceDisplay != null;
		if (flag2 && mJSDKProductInfo2 != null)
		{
			float x = mJSDKProductInfo2.GetPriceFloatValue() / floatVal;
			m_txtProDiscount.Value = $"{math.ceil(x)}";
		}
		m_activeProDiscount.Value = flag2;
		m_activeProUp.Value = flag;
		m_txtProBuyPrice.Value = (flag ? mJSDKProductInfo3 : mJSDKProductInfo2)?.priceDisplay ?? value;
	}

	private void OnBattlePassClose(EBattlePassStoreEvent id, VarList args)
	{
		UIManager.Close(name);
	}

	private void OnPremiumStateUpdate(EBattlePassStoreEvent id, VarList args)
	{
		RefreshBuyState();
	}

	private bool CheckAbleToBuy()
	{
		return store.IsBuyPremiumTimeBeforeLimit();
	}

	private void RefreshSoulEssenceTabList(int count)
	{
		m_listSoulEssenceTabGroup.totalCount = count;
		m_listSoulEssenceTabGroup.ReloadData();
	}

	private void OnList_AddSoulEssenceTab(GameObject go, int index, bool isAnim)
	{
		CellBattlePassBgSoulEssenceTab cellBattlePassBgSoulEssenceTab = m_tableSoulEssenceTab.Spawn(go, index);
		m_listSoulEssenceTabGroup.SetTableComponent(bAdd: true, index, cellBattlePassBgSoulEssenceTab);
		if (cacheSoulEssenceIdList != null)
		{
			int soulEssenceId = cacheSoulEssenceIdList.get_Item(index);
			cellBattlePassBgSoulEssenceTab.InitData(index, soulEssenceId);
		}
	}

	private void OnSelectSoulEssenceTab(int index)
	{
		cacheAutoChangeTimer = 0f;
		int curSoulEssenceIndex = m_curSoulEssenceIndex;
		m_curSoulEssenceIndex = index;
		UpdateCurSoulEssenceBg(curSoulEssenceIndex, index);
	}

	private void UpdateCurSoulEssenceBg(int oldIndex, int newIndex)
	{
		if (m_curSoulEssenceIndex < 0 || m_curSoulEssenceIndex >= cacheSoulEssenceIdList.Count)
		{
			return;
		}
		int num = cacheSoulEssenceIdList.get_Item(newIndex);
		int resIdBySoulEssenceId = BattlePassStore.GetResIdBySoulEssenceId(num);
		if (resIdBySoulEssenceId != 0)
		{
			int resIdBySoulEssenceId2 = BattlePassStore.GetResIdBySoulEssenceId((oldIndex == -1) ? num : cacheSoulEssenceIdList.get_Item(oldIndex));
			TDBattlePassResource data = TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetData(resIdBySoulEssenceId);
			TDBattlePassResource data2 = TDBaseTable<TDBattlePassResourceTable, TDBattlePassResource, int>.GetData(resIdBySoulEssenceId2);
			bool flag = false;
			LImageBinderWrap<string> lImageBinderWrap = (flag ? m_ultraWideBg1 : m_normalBg1);
			LImageBinderWrap<string> lImageBinderWrap2 = (flag ? m_ultraWideBg2 : m_normalBg2);
			Animation animation = (flag ? m_ultraWideBgAnim : m_normalBgAnim);
			int index = (flag ? 1 : 0);
			string valueOrDefault = data.backgroundSPPic.GetValueOrDefault(index);
			string valueOrDefault2 = data2.backgroundSPPic.GetValueOrDefault(index);
			lImageBinderWrap.Value = valueOrDefault2;
			lImageBinderWrap2.Value = valueOrDefault;
			animation.Stop();
			if (oldIndex != -1)
			{
				animation.Play("anim_battlepass_main_bg_change");
			}
			m_activeNormalBg.Value = !flag;
			m_activeUltraWidthBg.Value = flag;
		}
	}

	private int GetSoulEssenceIndex()
	{
		if (cacheSoulEssenceIdList == null || cacheSoulEssenceIdList.Count == 0)
		{
			return -1;
		}
		return 0;
	}

	private void AutoSwitchSoulEssenceBg()
	{
		if (m_curSoulEssenceIndex != -1 && cacheSoulEssenceIdList != null)
		{
			int value = (m_curSoulEssenceIndex + 1) % cacheSoulEssenceIdList.Count;
			m_selectedSoulEssenceTabId.Value = value;
		}
	}

	private void OnAutoSwitchSoulEssenceBgTimer(float delta)
	{
		if (isShowed)
		{
			cacheAutoChangeTimer += delta;
			if (cacheAutoChangeTimer > changeTime)
			{
				cacheAutoChangeTimer = 0f;
				AutoSwitchSoulEssenceBg();
			}
		}
	}

	private void OnClickPlaySoulEssenceAnim()
	{
	}
}
