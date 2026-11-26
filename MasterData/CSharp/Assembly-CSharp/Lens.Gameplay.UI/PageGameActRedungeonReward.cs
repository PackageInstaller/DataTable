using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageGameActRedungeonReward")]
public class PageGameActRedungeonReward : Page, ITopBarRefreshable
{
	private const string GO_UP_LEFT = "go_up_left";

	private const string GO_LEFT_TIMES = "go_leftTimes";

	private const string TXT_LEFT_TIMES = "txt_leftTimes";

	private const string TXT_TITLE = "txt_title";

	private const string GO_DROP_CLICK_MASK = "go_dropClickMask";

	private const string GO_MODULE_MORE_REWARD = "go_moduleMoreReward";

	private const string BTN_CHANGE_DROPDOWN = "onClick_changeDropdown";

	private const string GO_TITLE_LINE = "go_title_line";

	private const string GO_TITLE_COST = "go_title_cost";

	private const string TXT_EXTRA_TIMES = "txt_extraTimes";

	private GameObjectBinderWrapBool m_goUpLeft;

	private GameObjectBinderWrapBool m_goLeftTimes;

	private LTextMeshProUGUIBinderWrap<string> m_txtLeftTimes;

	private LRichTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private GameObjectBinderWrapBool m_goDropClickMask;

	private GameObjectBinderWrapBool m_goModuleMoreReward;

	private LButtonBinderWrap<UnityAction> m_btnChangeDropdown;

	private GameObjectBinderWrapBool m_goTitleLine;

	private GameObjectBinderWrapBool m_goTitleCost;

	private LTextMeshProUGUIBinderWrap<string> m_txtExtraTimes;

	private const string RECT_LIST_ICON = "rect_list_icon";

	private const string RECT_DETAILED_INFO_LIST = "rect_detailedInfoList1";

	private const string RECT_MODULE_COMMON_TIP_MEDIUM = "rect_module_commonTipMedium";

	private LTableView m_listIcon;

	private RectTransform m_rectDetailedInfoList1;

	private RectTransform m_rectModuleCommonTipMedium;

	private ModuleRewardTimesItemOption m_moduleDetailedInfoList;

	private ModuleGameActRedungeonExtraReward m_moduleExtraRewardTop;

	private ModuleCommonTipBase m_moduleCommonTipMedium;

	public TableComponent<CellGameActReDungeonReward> m_cellReward;

	private Dictionary<int, CellGameActReDungeonReward> m_cellRewardDic;

	private List<RangeRewardData> m_rewardList;

	private List<int> staminaReward;

	private int m_extraRewardCount;

	private int m_levelId;

	private int m_dungeonId;

	private int m_staminaChestId;

	private Action m_callBack;

	private int m_rewardTimes = 1;

	private int m_rewardExtraTimes = 1;

	private double m_pauseTimeStart;

	private int m_lastExtraDropNum;

	private const string AREA_REWARD = "RewardArea";

	private const string AREA_TIMES_REWARD = "TimesRewardArea";

	public override void BindComponent()
	{
		base.BindComponent();
		m_goUpLeft = new GameObjectBinderWrapBool("go_up_left", bind);
		m_goLeftTimes = new GameObjectBinderWrapBool("go_leftTimes", bind);
		m_txtLeftTimes = new LTextMeshProUGUIBinderWrap<string>("txt_leftTimes", bind);
		m_txtTitle = new LRichTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_goDropClickMask = new GameObjectBinderWrapBool("go_dropClickMask", bind);
		m_goModuleMoreReward = new GameObjectBinderWrapBool("go_moduleMoreReward", bind);
		m_btnChangeDropdown = new LButtonBinderWrap<UnityAction>("onClick_changeDropdown", bind);
		m_goTitleLine = new GameObjectBinderWrapBool("go_title_line", bind);
		m_goTitleCost = new GameObjectBinderWrapBool("go_title_cost", bind);
		m_txtExtraTimes = new LTextMeshProUGUIBinderWrap<string>("txt_extraTimes", bind);
		m_listIcon = bind.GetComponent<LTableView>("rect_list_icon");
		m_rectDetailedInfoList1 = bind.GetComponent<RectTransform>("rect_detailedInfoList1");
		m_rectModuleCommonTipMedium = bind.GetComponent<RectTransform>("rect_module_commonTipMedium");
	}

	public override void Created()
	{
		m_cellRewardDic = new Dictionary<int, CellGameActReDungeonReward>();
		m_cellReward = AddComponent<TableComponent<CellGameActReDungeonReward>>();
		LTableView listIcon = m_listIcon;
		listIcon.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listIcon.cellOnUseDelegate, new CellOnUseDelegate(OnList_AddCell));
		m_btnChangeDropdown.Add = OnClickChangeDropdown;
		m_moduleDetailedInfoList = AddModule<ModuleRewardTimesItemOption, GameObject>(this, m_rectDetailedInfoList1.gameObject);
		m_moduleDetailedInfoList.SetChangeCallBack(OnDropdownChange, OnChangeDropdownState);
		m_moduleCommonTipMedium = AddModule<ModuleCommonTipBase, GameObject>(this, m_rectModuleCommonTipMedium.gameObject);
		InitCommonTipModule();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshDayChange, _OnEventDayChange);
	}

	public override void OnClose()
	{
		if (navigationBinding != null)
		{
			navigationBinding.OnNavAreaChangeDelegate -= OnNavAreaChange;
		}
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "RewardArea", EInputKeyType.EGamepadUI_L3, OnRewardAreaL3);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "TimesRewardArea", EInputKeyType.EBack, OnTimesAreaBack);
		LTableView listIcon = m_listIcon;
		listIcon.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listIcon.cellOnUseDelegate, new CellOnUseDelegate(OnList_AddCell));
		m_btnChangeDropdown.Remove = OnClickChangeDropdown;
		if (m_moduleExtraRewardTop != null)
		{
			AzurWorld.IntegrateMgr.TopBarModule.UnRegisterCustomModule<ModuleGameActRedungeonExtraReward>(m_moduleExtraRewardTop.gameObject);
			m_moduleExtraRewardTop = null;
		}
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshDayChange, _OnEventDayChange);
		m_callBack?.Invoke();
		m_callBack = null;
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitData();
		RefreshPage(isInit: true);
		if (navigationBinding != null)
		{
			navigationBinding.OnNavAreaChangeDelegate += OnNavAreaChange;
		}
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "RewardArea", EInputKeyType.EGamepadUI_L3, OnRewardAreaL3);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "TimesRewardArea", EInputKeyType.EBack, OnTimesAreaBack);
	}

	public override void OnShow()
	{
		base.OnShow();
		InitCurrencyList();
	}

	public void OnRefreshTopBar()
	{
		InitCurrencyList();
	}

	private void InitCommonTipModule()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = new ModuleCommonTipBase.ModuleCommonTipBaseParams();
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetData("ui_stamina_chest_01").words.value;
		moduleCommonTipBaseParams.txtCancel = TDWordsTable.GetData("dungeon_entrust_stamina_no_get").words.value;
		moduleCommonTipBaseParams.txtConfirm = TDWordsTable.GetData("dungeon_entrust_stamina_get").words.value;
		moduleCommonTipBaseParams.hideConfirm = false;
		moduleCommonTipBaseParams.hideCancel = false;
		m_moduleCommonTipMedium.SetInitModule(moduleCommonTipBaseParams);
		m_moduleCommonTipMedium.SetGeneralCallBack(OnClickClose, OnClickConfirm, OnClickClose, OnClickCancel);
	}

	private void InitData()
	{
		m_pauseTimeStart = TimeUtility.Now;
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		m_levelId = store.GetCurChallengeLevelId();
		m_dungeonId = 0;
		m_staminaChestId = 0;
		if (options is PageGameActRedungeonRewardParams pageGameActRedungeonRewardParams)
		{
			m_dungeonId = pageGameActRedungeonRewardParams.dungeonId;
			m_staminaChestId = pageGameActRedungeonRewardParams.staminaChestId;
			_ = pageGameActRedungeonRewardParams.openFromType;
			m_callBack = pageGameActRedungeonRewardParams.callback;
		}
		UpdateExtraRewardData();
		staminaReward = new List<int>(3);
		staminaReward.Add(1);
		foreach (int item in TDGameTable.QueryList(ConstType.DUNGEON_ENTRUST_STAMINA_REWARD).ToList())
		{
			staminaReward.Add(item);
		}
	}

	private void UpdateExtraRewardData()
	{
		m_extraRewardCount = 0;
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		RepeatEventLevelMode levelModel = store.GetLevelModel(m_levelId);
		m_lastExtraDropNum = store.GetLastExtraDropNum();
		TDRepeatEventLevel data = TDBaseTable<TDRepeatEventLevelTable, TDRepeatEventLevel, int>.GetData(m_levelId);
		string text = ((levelModel != RepeatEventLevelMode.Normal) ? data.hardExtraDropShow : data.normalExtraDropShow);
		m_rewardList = DataUtil.ParseRangeRewardConfig(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(m_staminaChestId).rewardDisplay);
		if (m_lastExtraDropNum > 0 && !string.IsNullOrEmpty(text))
		{
			List<RangeRewardData> list = DataUtil.ParseRangeRewardConfig(text);
			m_extraRewardCount = list.Count;
			list.AddRange(m_rewardList);
			m_rewardList = list;
		}
	}

	private void RefreshPage(bool isInit)
	{
		m_listIcon.totalCount = m_rewardList.Count;
		m_listIcon.ReloadData();
		if (isInit)
		{
			m_goDropClickMask.Value = false;
			m_moduleDetailedInfoList.OnRefreshData(staminaReward);
		}
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		RepeatEventLevelMode levelModel = store.GetLevelModel(m_levelId);
		int extraDropNumMax = store.GetExtraDropNumMax();
		if (!store.IsLevelFreeStaminaFetched(m_levelId, levelModel))
		{
			m_txtTitle.Value = TDWordsTable.GetValue("ui_pageStaminaReward_04");
			m_goTitleLine.Value = false;
			m_goTitleCost.Value = false;
			m_goModuleMoreReward.Value = extraDropNumMax > 0;
		}
		else
		{
			m_goTitleLine.Value = true;
			m_goTitleCost.Value = true;
			OnRefreshCostTitle();
			int num = 0;
			if (extraDropNumMax > 0)
			{
				num = store.GetLastExtraDropNum();
			}
			m_goModuleMoreReward.Value = num > 0;
		}
		OnRefreshExtraDropTitle();
	}

	private void InitCurrencyList()
	{
		int itemId = DataUtil.ParseRewardConfig(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(m_staminaChestId).need).get_Item(0).itemId;
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(store.GetEventId());
		List<int> list = new List<int>();
		int resourceIdByItemId = GameUtil.GetResourceIdByItemId(itemId);
		if (resourceIdByItemId > 0)
		{
			list.Add(resourceIdByItemId);
		}
		int resourceIdByItemId2 = GameUtil.GetResourceIdByItemId(data.ptCurrencyId);
		if (resourceIdByItemId2 > 0)
		{
			list.Add(resourceIdByItemId2);
		}
		AzurWorld.IntegrateMgr.TopBarModule.SetResourcesByResList(list);
		store.GetLevelModel(m_levelId);
		if (store.GetExtraDropNumMax() <= 0)
		{
			if (m_moduleExtraRewardTop != null)
			{
				AzurWorld.IntegrateMgr.TopBarModule.UnRegisterCustomModule<ModuleGameActRedungeonExtraReward>(m_moduleExtraRewardTop.gameObject);
				m_moduleExtraRewardTop = null;
			}
		}
		else
		{
			if (m_moduleExtraRewardTop == null)
			{
				m_moduleExtraRewardTop = AzurWorld.IntegrateMgr.TopBarModule.RegisterCustomModule<ModuleGameActRedungeonExtraReward>(ModuleCommonTopBar.ModuleInsertPosition.First);
			}
			m_moduleExtraRewardTop.RefreshLevelTimes();
		}
	}

	private string GetRewardRangeText(RangeRewardData rewardData, bool isExtra)
	{
		int num = m_rewardTimes;
		if (isExtra)
		{
			num = m_rewardTimes;
			if (num > m_lastExtraDropNum)
			{
				num = m_lastExtraDropNum;
			}
		}
		if (rewardData.itemNum1 == -1)
		{
			TDDungeonEntrustRewardchance data = TDBaseTable<TDDungeonEntrustRewardchanceTable, TDDungeonEntrustRewardchance, int>.GetData(rewardData.itemNum2);
			if (data != null)
			{
				return data.name.value;
			}
			return "ErrConfig";
		}
		if (rewardData.itemNum1 == rewardData.itemNum2)
		{
			return $"{rewardData.itemNum1 * num}";
		}
		return $"{rewardData.itemNum1 * num}~{rewardData.itemNum2 * num}";
	}

	private void OnRefreshCostTitle()
	{
		RewardData rewardData = DataUtil.ParseRewardConfig(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(m_staminaChestId).need).get_Item(0);
		ItemManager.ItemConfigData currencyItem = AzurWorld.ItemMgr.getCurrencyItem(rewardData.itemId);
		string arg = $"<p={currencyItem.icon} w=45 h=45/><color=#3266b4>{rewardData.itemNum * m_rewardTimes}</color>";
		m_txtTitle.Value = TDWordsTable.Get("ui_pageStaminaReward_03", arg);
	}

	private void OnRefreshExtraDropTitle()
	{
		int num = m_rewardTimes;
		if (num > m_lastExtraDropNum)
		{
			num = m_lastExtraDropNum;
		}
		m_txtExtraTimes.Value = TDWordsTable.Get("ui_repeat_event_extrareward_notice", num);
	}

	private void OnList_AddCell(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		RangeRewardData rewardData = m_rewardList.get_Item(id);
		CellGameActReDungeonReward cellGameActReDungeonReward = m_cellReward.Spawn(go, id);
		cellGameActReDungeonReward.Refresh((uint)rewardData.itemId, (uint)rewardData.itemType, GetRewardRangeText(rewardData, id < m_extraRewardCount), isFinish: false, playFx: false);
		cellGameActReDungeonReward.activeExtra = id < m_extraRewardCount;
		m_cellRewardDic.set_Item(id, cellGameActReDungeonReward);
	}

	private void OnDropdownChange(int index)
	{
		m_goDropClickMask.Value = false;
		m_moduleDetailedInfoList?.RefreshDropdown(isShow: false);
		m_rewardTimes = staminaReward.get_Item(index);
		OnRefreshCostTitle();
		foreach (KeyValuePair<int, CellGameActReDungeonReward> item in m_cellRewardDic)
		{
			RangeRewardData rewardData = m_rewardList.get_Item(item.Key);
			item.Value.Refresh((uint)rewardData.itemId, (uint)rewardData.itemType, GetRewardRangeText(rewardData, item.Key < m_extraRewardCount), isFinish: false, playFx: false);
		}
		OnRefreshExtraDropTitle();
	}

	private void OnChangeDropdownState()
	{
		m_goDropClickMask.Value = true;
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private void OnClickChangeDropdown()
	{
		m_goDropClickMask.Value = false;
		m_moduleDetailedInfoList?.RefreshDropdown(isShow: false);
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: false, -1, -1, isPop: true, ignoreSwitchCheck: false, popTargetArea: false);
	}

	private void OnClickConfirm()
	{
		if (!CheckActivityEnd())
		{
			CheckGetReward();
		}
	}

	private void OnClickCancel()
	{
		if (!CheckActivityEnd())
		{
			CancelReward();
		}
	}

	private void CheckGetReward()
	{
		TDStaminaChestDrop data = TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetData(m_staminaChestId);
		int time = data.time;
		StaminaChestData staminaChestData = AzurWorld.StaminaChestMgr.GetStaminaChestData((uint)m_staminaChestId);
		double num = TimeUtility.Now - m_pauseTimeStart;
		double num2 = (double)staminaChestData.totalPauseTime + num;
		int num3 = data.worldFilter.get_Item(0);
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode || num3 == 3)
		{
			num2 = 0.0;
		}
		if (TimeUtility.Now >= (double)staminaChestData.finishTime + num2 + (double)time)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("ui_pageStaminaReward_02"));
			UIManager.Close(name);
			return;
		}
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		if (store.IsLevelFreeStaminaFetched(model: store.GetLevelModel(m_levelId), levelId: m_levelId))
		{
			RewardData rewardData = DataUtil.ParseRewardConfig(data.need).get_Item(0);
			if (AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(rewardData.itemId) < rewardData.itemNum * m_rewardTimes)
			{
				if (rewardData.itemId == 3)
				{
					AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", TDWordsTable.GetValue("notice_dungeon_lackenergy"));
					UIManager.Open("pageStamina");
				}
				else if (rewardData.itemId == 411 || rewardData.itemId == 412)
				{
					string data2 = (AzurWorld.ItemMgr?.getCurrencyItem(rewardData.itemId)).name + TDWordsTable.GetValue("notice_pageMultiDungeonMatching_03");
					AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", data2);
				}
				return;
			}
		}
		UIManager.Close(name);
		VarList varList = VarList.Get();
		varList.AddInt(m_rewardTimes);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnOpenChestStart, varList);
	}

	private void _OnEventDayChange(EPlayerEvent id, VarList args)
	{
		UpdateExtraRewardData();
		RefreshPage(isInit: false);
	}

	private void CancelReward()
	{
		UIManager.Close(name);
		VarList varList = VarList.Get();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnDungeonEntrustChestAcquire, varList);
	}

	private bool CheckActivityEnd()
	{
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		GameEventStore store2 = StoreManager.GetStore<GameEventStore>();
		bool flag = false;
		if (store2.TryGetGameEventData(store.GetEventId(), out var gameEventData))
		{
			flag = gameEventData.IsTimeValid();
		}
		if (!flag)
		{
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.hideCancel = true;
			pageCommonTipParams.hideConfirm = true;
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_game_events_day_attendance_end");
			pageCommonTipParams.closeCallback = () =>
			{
				OnQuitBtnClick();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
			return true;
		}
		return false;
	}

	private void OnQuitBtnClick()
	{
		UIManager.Close(name);
		AzurWorld.DungeonMgr.ReqExitDungeon();
	}

	private void OnNavAreaChange(string areaName)
	{
		if (UIPageAreaStateMachine.instance.isPopping && areaName == "Default")
		{
			m_goDropClickMask.Value = false;
			m_moduleDetailedInfoList.RefreshDropdown(isShow: false);
		}
	}

	private void OnRewardAreaL3(bool isPress)
	{
		if (!isPress)
		{
			return;
		}
		UINavigationBinding.NavigationArea navigationArea = navigationBinding?.FindAreaByName("RewardArea");
		if (navigationArea == null)
		{
			return;
		}
		UINavigationBinding.NavigationBindingConfig[] bindingConfigs = navigationArea.bindingConfigs;
		foreach (UINavigationBinding.NavigationBindingConfig navigationBindingConfig in bindingConfigs)
		{
			if (navigationBindingConfig.objectType != ENavigationObjectType.Container)
			{
				continue;
			}
			List<Selectable> cachedSelectables = navigationBindingConfig.cachedSelectables;
			if (cachedSelectables == null || cachedSelectables.Count == 0)
			{
				continue;
			}
			int num = -1;
			GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
			for (int j = 0; j < cachedSelectables.Count; j++)
			{
				if (cachedSelectables.get_Item(j) != null && cachedSelectables.get_Item(j).gameObject == gameObject)
				{
					num = j;
					break;
				}
			}
			int idx = (num + 1) % cachedSelectables.Count;
			navigationBindingConfig.SelectChildInContainer(idx, skipAutoSubmit: true);
			break;
		}
	}

	private void OnTimesAreaBack(bool isPress)
	{
		if (isPress)
		{
			m_goDropClickMask.Value = false;
			m_moduleDetailedInfoList?.RefreshDropdown(isShow: false);
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: false, -1, -1, isPop: true, ignoreSwitchCheck: false, popTargetArea: false);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs _)
	{
		if (!InputManager.IsEnableGamePad)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: false, -1, -1, isPop: true, ignoreSwitchCheck: false, popTargetArea: false);
		}
	}
}
