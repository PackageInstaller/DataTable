using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageGameAct")]
public class PageGameAct : Page, ICheckable
{
	protected const string ACTIVE_SIGN_BTN = "active_signBtn";

	protected const string TEXT_SIGN_EVENT_DATE = "text_signEventDate";

	protected const string ACTIVE_MODULE_PT_SHOP = "active_modulePTShop";

	protected const string MODULE_NAME = "module_name";

	protected const string ON_CLICK_SIGN_EVENT_DATE = "on_click_signEventDate";

	protected const string ON_CLICK_SHARE = "on_click_share";

	protected const string GO_SHARE_BTN = "go_shareBtn";

	protected const string ACTIVE_MASK_FORCE = "active_mask_force";

	protected const string ALPHA_BG = "alpha_bg";

	protected const string ALPHA_LIST = "alpha_list";

	protected const string ACTIVE_SHARE_GROUP = "active_shareGroup";

	protected GameObjectBinderWrapBool m_activeSignBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_textSignEventDate;

	protected GameObjectBinderWrapBool m_activeModulePtshop;

	protected LDynamicModuleBinderWrap<string> m_moduleName;

	protected LButtonBinderWrap<UnityAction> m_onClickSignEventDate;

	protected LButtonBinderWrap<UnityAction> m_onClickShare;

	protected GameObjectBinderWrapBool m_goShareBtn;

	protected GameObjectBinderWrapBool m_activeMaskForce;

	protected CanvasGroupBinderWrapFloat m_alphaBg;

	protected CanvasGroupBinderWrapFloat m_alphaList;

	protected GameObjectBinderWrapBool m_activeShareGroup;

	protected const string TRANS_SIGN_EVENT_RED_DOT = "trans_signEventRedDot";

	protected const string DYNAMIC_MULTIPLE = "dynamic_multiple";

	protected const string LIST_ACTIVITY = "list_activity";

	protected const string RECT_MODULE_PTSHOP_BTN = "rect_module_ptshopBtn";

	protected const string RECT_SHARE_GROUP = "rect_shareGroup";

	protected RectTransform m_transSignEventRedDot;

	protected LDynamicModule m_dynamicMultiple;

	protected LTableView m_listActivity;

	protected RectTransform m_rectModulePtshopBtn;

	protected RectTransform m_rectShareGroup;

	private Dictionary<int, string> Type2TextColor = new Dictionary<int, string>
	{
		[40] = "#fffefb",
		[30] = "#fff7f8",
		[20] = "#f9fdff",
		[998] = "#FFF7EC",
		[50] = "#fffefb",
		[90] = "#fffefb",
		[70] = "#fff7f8",
		[7] = "#fffefb",
		[110] = "#ffffff",
		[120] = "#fff7f8",
		[60] = "#fff7f8",
		[100] = "#fff7f8",
		[150] = "#fff7f8"
	};

	private Dictionary<int, string> Type2TextOutlineColor = new Dictionary<int, string>
	{
		[40] = "#d2962cb3",
		[30] = "#b55b5b80",
		[20] = "#393c6b48",
		[998] = "#7B634F80",
		[50] = "#505f8b80",
		[90] = "#505f8b80",
		[70] = "#38554d7f",
		[7] = "#2b68c3b2",
		[110] = "#9b5e6c80",
		[120] = "#68473e80",
		[60] = "#b55b5b80",
		[100] = "#68473e80"
	};

	private Dictionary<int, string> Type2DecorateImgColor = new Dictionary<int, string> { [150] = "#efd58e" };

	private TableComponent<CellGameActivityItem> m_cellActivity;

	private Dictionary<int, CellGameActivityItem> m_actCellDict;

	private ModulePTShopButton m_modulePTShopButton;

	private ModuleActShareGroup m_moduleActShareGroup;

	private TimerComponent m_Timer;

	private Dictionary<int, ModuleGameEvent_LuaBase> m_actModuleDict;

	private List<int> m_activityIdList;

	private List<int> m_tempActivityIdList;

	private Dictionary<int, GameEventData> m_gameEventDatasDic = new Dictionary<int, GameEventData>();

	private Dictionary<int, int> m_actSortDic = new Dictionary<int, int>();

	private Dictionary<int, bool> m_actSorCompletedDic = new Dictionary<int, bool>();

	private bool m_isShow;

	private bool m_isFirstPlaySound;

	private int m_curActId;

	private ActivityType m_curActType;

	private int m_gameEventParam;

	private int m_initEventId;

	private UIModule m_curActModule;

	private const int GAMEPAD_JUMP_GUARD_FRAMES = 15;

	private int m_jumpOpenGuardUntilFrame = -1;

	private string subRootRedDotName;

	public override void BindComponent()
	{
		base.BindComponent();
		m_transSignEventRedDot = bind.GetComponent<RectTransform>("trans_signEventRedDot");
		m_dynamicMultiple = bind.GetComponent<LDynamicModule>("dynamic_multiple");
		m_listActivity = bind.GetComponent<LTableView>("list_activity");
		m_rectModulePtshopBtn = bind.GetComponent<RectTransform>("rect_module_ptshopBtn");
		m_rectShareGroup = bind.GetComponent<RectTransform>("rect_shareGroup");
		m_activeSignBtn = new GameObjectBinderWrapBool("active_signBtn", bind);
		m_textSignEventDate = new LTextMeshProUGUIBinderWrap<string>("text_signEventDate", bind);
		m_activeModulePtshop = new GameObjectBinderWrapBool("active_modulePTShop", bind);
		m_moduleName = new LDynamicModuleBinderWrap<string>("module_name", bind);
		m_onClickSignEventDate = new LButtonBinderWrap<UnityAction>("on_click_signEventDate", bind);
		m_onClickShare = new LButtonBinderWrap<UnityAction>("on_click_share", bind);
		m_goShareBtn = new GameObjectBinderWrapBool("go_shareBtn", bind);
		m_activeMaskForce = new GameObjectBinderWrapBool("active_mask_force", bind);
		m_alphaBg = new CanvasGroupBinderWrapFloat("alpha_bg", bind);
		m_alphaList = new CanvasGroupBinderWrapFloat("alpha_list", bind);
		m_activeShareGroup = new GameObjectBinderWrapBool("active_shareGroup", bind);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (BattleManager.IsInBossBattle())
		{
			return false;
		}
		if (!AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(34))
		{
			return false;
		}
		return true;
	}

	public override void Created()
	{
		m_actModuleDict = new Dictionary<int, ModuleGameEvent_LuaBase>();
		m_actCellDict = new Dictionary<int, CellGameActivityItem>();
		m_cellActivity = AddComponent<TableComponent<CellGameActivityItem>>();
		LTableView listActivity = m_listActivity;
		listActivity.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(listActivity.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellActivity));
		LTableView listActivity2 = m_listActivity;
		listActivity2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(listActivity2.refreshCellsFinish, new RefreshCellsFinish(OnListView_RefreshFinish));
		m_modulePTShopButton = AddModule<ModulePTShopButton, GameObject>(this, m_rectModulePtshopBtn.gameObject);
		m_moduleActShareGroup = AddModule<ModuleActShareGroup, GameObject>(this, m_rectShareGroup.gameObject);
		m_onClickSignEventDate.Add = OnClickSignEventDate;
		m_onClickShare.Add = ShareActivity;
		m_dynamicMultiple.forceUseUnload = true;
		m_Timer = AddComponent<TimerComponent>();
		m_activityIdList = new List<int>(10);
		m_tempActivityIdList = new List<int>(10);
		LuaShitManager.L_GameEventStore.DoStoreListenCallFunc("gameEventRedDot", OnUpdatePageLua);
		LuaShitManager.L_GameEventStore.DoStoreListenCallFunc<int>("gameEventEnd", OnEndActivityLua);
		LuaShitManager.L_GameEventStore.DoStoreListenCallFunc("gameEventReward", OnUpdatePageLua);
		LuaShitManager.L_PlayerStore.DoStoreListenCallFunc("syncActAttrInfoComplete", OnUpdatePtShopButton);
		LuaShitManager.L_GameEventStore.DoStoreListenCallFunc("gameEventMaskOpen", OnGameEventMaskOpen);
		LuaShitManager.L_GameEventStore.DoStoreListenCallFunc("gameEventMaskClose", OnGameEventMaskClose);
		LuaShitManager.L_GameEventStore.DoStoreListenCallFunc<int>("gameEventRefreshTabs", OnRefreshEventTabs);
		LuaShitManager.L_GameEventStore.DoStoreListenCallFunc("gameEventOnGetShareReward", OnGetActShareReward);
		EventAdapter<EGameEventEvent>.GetInstance().RegisterEvent(EGameEventEvent.gameEventSync, OnUpdatePage);
		EventAdapter<EGameEventEvent>.GetInstance().RegisterEvent(EGameEventEvent.gameEventReward, OnUpdateActivityList);
		EventAdapter<EGameEventEvent>.GetInstance().RegisterEvent(EGameEventEvent.gameEventEnd, OnEndActivity);
		EventAdapter<EGameEventEvent>.GetInstance().RegisterEvent(EGameEventEvent.refreshEventTabs, OnEventRefreshEventTabs);
		AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.ERefreshPlayerLevelEvent, OnPlayerLevelRefresh);
	}

	public override void OnClose()
	{
		LuaShitManager.L_GameEventStore.DoStoreUnListenCallFunc("gameEventRedDot", OnUpdatePageLua);
		LuaShitManager.L_GameEventStore.DoStoreUnListenCallFunc<int>("gameEventEnd", OnEndActivityLua);
		LuaShitManager.L_GameEventStore.DoStoreUnListenCallFunc("gameEventReward", OnUpdatePageLua);
		LuaShitManager.L_PlayerStore.DoStoreUnListenCallFunc("syncActAttrInfoComplete", OnUpdatePtShopButton);
		LuaShitManager.L_GameEventStore.DoStoreUnListenCallFunc("gameEventMaskOpen", OnGameEventMaskOpen);
		LuaShitManager.L_GameEventStore.DoStoreUnListenCallFunc("gameEventMaskClose", OnGameEventMaskClose);
		LuaShitManager.L_GameEventStore.DoStoreUnListenCallFunc<int>("gameEventRefreshTabs", OnRefreshEventTabs);
		LuaShitManager.L_GameEventStore.DoStoreUnListenCallFunc("gameEventOnGetShareReward", OnGetActShareReward);
		EventAdapter<EGameEventEvent>.GetInstance().UnregisterEvent(EGameEventEvent.gameEventSync, OnUpdatePage);
		EventAdapter<EGameEventEvent>.GetInstance().UnregisterEvent(EGameEventEvent.gameEventReward, OnUpdateActivityList);
		EventAdapter<EGameEventEvent>.GetInstance().UnregisterEvent(EGameEventEvent.gameEventEnd, OnEndActivity);
		EventAdapter<EGameEventEvent>.GetInstance().UnregisterEvent(EGameEventEvent.refreshEventTabs, OnEventRefreshEventTabs);
		AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ERefreshPlayerLevelEvent, OnPlayerLevelRefresh);
		LTableView listActivity = m_listActivity;
		listActivity.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(listActivity.cellOnUseDelegate, new CellOnUseDelegate(OnTableViewAddCellActivity));
		LTableView listActivity2 = m_listActivity;
		listActivity2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(listActivity2.refreshCellsFinish, new RefreshCellsFinish(OnListView_RefreshFinish));
		m_onClickSignEventDate.Remove = OnClickSignEventDate;
		m_onClickShare.Remove = ShareActivity;
		m_activityIdList.Clear();
		m_actCellDict.Clear();
		m_actModuleDict.Clear();
		m_actSortDic.Clear();
		m_actSorCompletedDic.Clear();
		m_gameEventDatasDic.Clear();
		if (subRootRedDotName != null)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(subRootRedDotName);
		}
		m_curActModule = null;
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		m_isShow = true;
		InitData();
		InitPage();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (!m_isShow)
		{
			m_isShow = true;
			InitPage(isUpdatePage: true);
			PlaySoundWhenShowDynamicModule();
		}
		m_activeMaskForce.Value = false;
		m_Timer.AddTimer("timer", OnRepeatCountDown, 1f);
	}

	public override void OnHide()
	{
		base.OnHide();
		m_isShow = false;
		m_Timer.RemoveTimer("timer");
	}

	public override void RefreshPagePanel()
	{
		int curActId = m_curActId;
		InitData();
		if (m_initEventId > 0 && m_initEventId != curActId)
		{
			InitPage();
			if (InputManager.IsEnableGamePad && m_curActId != curActId)
			{
				UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: false, -1, -1, isPop: true, ignoreSwitchCheck: false, popTargetArea: false);
			}
		}
	}

	private void InitData()
	{
		m_initEventId = 0;
		if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.Get<LuaTable>("jumpParams");
			if (luaTable != null)
			{
				if (luaTable.ContainsKey(1))
				{
					m_initEventId = luaTable.Get<int>(1);
				}
			}
			else if (luaUIOptions.table != null && luaUIOptions.table.ContainsKey("gameEventId"))
			{
				m_initEventId = luaUIOptions.Get<int>("gameEventId");
			}
			if (luaUIOptions.table != null && luaUIOptions.table.ContainsKey("gameEventParam"))
			{
				m_gameEventParam = luaUIOptions.Get<int>("gameEventParam");
			}
		}
		else if (options is PageGameActParams pageGameActParams && pageGameActParams != null)
		{
			m_initEventId = pageGameActParams.initEventId;
		}
	}

	private bool IsActivityListChanged(List<int> oldList, List<int> newList)
	{
		if (oldList.Count != newList.Count)
		{
			return true;
		}
		for (int i = 0; i < oldList.Count; i++)
		{
			if (oldList.get_Item(i) != newList.get_Item(i))
			{
				return true;
			}
		}
		return false;
	}

	private void InitPage(bool isUpdatePage = false)
	{
		if (!m_isShow)
		{
			return;
		}
		m_tempActivityIdList.Clear();
		m_tempActivityIdList.AddRange(m_activityIdList);
		m_activityIdList.Clear();
		m_gameEventDatasDic.Clear();
		m_actSorCompletedDic.Clear();
		m_actSortDic.Clear();
		GameEventStore store = StoreManager.GetStore<GameEventStore>();
		foreach (KeyValuePair<int, GameEventData> item in store.GetGameEventDataAll())
		{
			GameEventData value = item.Value;
			if (value.IsShow())
			{
				m_activityIdList.Add(value.ID);
				TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(value.ID);
				m_actSortDic.set_Item(value.ID, data.sort);
				bool value2 = true;
				if (store.TryGetGameEventData(value.ID, out var gameEventData))
				{
					value2 = gameEventData.IsActivityCompleted();
					m_gameEventDatasDic.set_Item(value.ID, gameEventData);
				}
				m_actSorCompletedDic.set_Item(value.ID, value2);
			}
		}
		m_activityIdList.Sort((int a, int b) =>
		{
			bool flag2 = m_actSorCompletedDic.get_Item(a);
			bool flag3 = m_actSorCompletedDic.get_Item(b);
			if (flag2 != flag3)
			{
				if (!flag2)
				{
					return -1;
				}
				return 1;
			}
			int num = m_actSortDic.get_Item(a);
			int value3 = m_actSortDic.get_Item(b);
			return num.CompareTo(value3);
		});
		if (m_activityIdList.Count > 0)
		{
			if (!isUpdatePage)
			{
				m_curActId = ((m_initEventId > 0 && m_activityIdList.Contains(m_initEventId)) ? m_initEventId : m_activityIdList.get_Item(0));
			}
			else if (!m_activityIdList.Contains(m_curActId))
			{
				m_curActId = m_activityIdList.get_Item(0);
			}
		}
		else
		{
			m_curActId = 0;
			ClearCurrentActivityModule();
		}
		m_jumpOpenGuardUntilFrame = ((!isUpdatePage && m_initEventId > 0 && InputManager.IsEnableGamePad) ? (Time.frameCount + 15) : (-1));
		m_initEventId = m_curActId;
		bool flag = IsActivityListChanged(m_tempActivityIdList, m_activityIdList);
		if (!isUpdatePage | flag)
		{
			UpdateActiveList();
		}
		else
		{
			RefreshPageInfo();
		}
		m_activeSignBtn.Value = false;
		GameEventData gameEventDataByType = store.GetGameEventDataByType(3);
		if (gameEventDataByType != null && gameEventDataByType.CanParticipateIn())
		{
			m_activeSignBtn.Value = true;
			m_textSignEventDate.Value = TDWordsTable.GetValue("ui_game_events_end_time");
			int actId = gameEventDataByType.GetActId();
			subRootRedDotName = $"GameAct_Events_{actId}";
			AzurWorld.RedDotMgr.BindRedDotRenderer(subRootRedDotName, m_transSignEventRedDot.gameObject);
			AzurWorld.RedDotMgr.MarkDirty(subRootRedDotName);
		}
	}

	private void UpdateActiveList()
	{
		m_actCellDict.Clear();
		m_listActivity.totalCount = m_activityIdList.Count;
		m_listActivity.ReloadData();
		if (m_initEventId <= 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < m_activityIdList.Count; i++)
		{
			if (m_activityIdList.get_Item(i) == m_initEventId)
			{
				num = i;
				break;
			}
		}
		m_listActivity.ScrollToCellImmediate(num, LScrollRect.SnapAlign.End);
		if (InputManager.IsEnableGamePad)
		{
			UINavigationBinding component = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
			if (component != null)
			{
				component.TrySetConfigDefaultSelectedIndex("Default", 0, num);
			}
		}
	}

	private void RefreshPageInfo()
	{
		RefreshActivityListInfo(m_curActId);
		if (m_curActModule != null)
		{
			SetCurrentActUIModule(m_curActModule, isRefresh: true);
		}
	}

	private void RefreshActivityList(int actId, bool withSound, bool isClicked = false)
	{
		InitModulePage(actId, isClicked);
		RefreshActivityListInfo(actId, isClearNew: true);
		if (actId > 0)
		{
			TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(actId);
			JsonData jsonData = new JsonData();
			jsonData.set_Item("activity_type", (JsonData)data.type);
			jsonData.set_Item("activity_id", (JsonData)actId);
			GameUtil.LogEvent("activity_page_center", jsonData);
		}
		if (withSound)
		{
			PlaySoundWhenShowDynamicModule();
		}
	}

	private void RefreshActivityListInfo(int actId, bool isClearNew = false)
	{
		StoreManager.GetStore<GameEventStore>();
		IReadOnlyList<LTableViewCell> usingCells = m_listActivity.usingCells;
		for (int i = 0; i < usingCells.Count; i++)
		{
			int id = usingCells.get_Item(i).id;
			if (m_actCellDict.ContainsKey(id))
			{
				CellGameActivityItem cellGameActivityItem = m_actCellDict.get_Item(id);
				int actId2 = cellGameActivityItem.GetActId();
				if (isClearNew && actId2 == actId && !AzurWorld.RedDotMgr.HaveNew($"GameAct_New_{actId2}"))
				{
					AzurWorld.RedDotMgr.MarkNew($"GameAct_New_{actId2}");
					AzurWorld.RedDotMgr.MarkDirty($"GameAct_New_{actId2}");
				}
				cellGameActivityItem.OnChange(actId2 == actId);
			}
		}
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
	}

	private void InitModulePage(int id, bool isClicked)
	{
		if (id == 0)
		{
			m_activeModulePtshop.Value = false;
			return;
		}
		m_curActType = (ActivityType)TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(id).type;
		SetCurrentEventModule(m_curActType, id, (UIModule uiModule) =>
		{
			if (isClicked)
			{
				OnCurrentActUIModuleClicked(uiModule);
			}
			SetCurrentActUIModule(uiModule, m_curActModule == uiModule);
			m_curActModule = uiModule;
		});
	}

	private void OnCurrentActUIModuleClicked(UIModule uiModule)
	{
		if (uiModule is InterfaceModuleGameEvent interfaceModuleGameEvent)
		{
			interfaceModuleGameEvent.OnActClicked();
		}
	}

	private void SetCurrentActUIModule(UIModule uiModule, bool isRefresh = false)
	{
		if (!(uiModule is InterfaceModuleGameEvent interfaceModuleGameEvent))
		{
			return;
		}
		interfaceModuleGameEvent.SetActId(m_curActId, isRefresh);
		if (m_gameEventParam > 0)
		{
			interfaceModuleGameEvent.SetActParam(m_gameEventParam);
			m_gameEventParam = 0;
		}
		AzurWorld.StatisticPointMgr.DispatchMainPage2(uiModule.gameObject.name, 2, string.Empty);
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_curActId);
		if (data.ptShopId > 0 && data.ptCurrencyId > 0)
		{
			if (interfaceModuleGameEvent.SetPtShopButton(m_curActId, data.ptShopId, data.ptCurrencyId))
			{
				if (uiModule is ModuleGameEvent_Base moduleGameEvent_Base)
				{
					List<int> shopIdsByGroupId = TDShopGroupTable.GetShopIdsByGroupId(data.ptShopId);
					if (shopIdsByGroupId.Count > 0)
					{
						TDShop data2 = TDBaseTable<TDShopTable, TDShop, int>.GetData(shopIdsByGroupId.get_Item(0));
						if (data2.timelimit > 0 && AzurWorld.CommonTimeManager.TryGetStartTime(data2.timelimit, out var startTime) && AzurWorld.CommonTimeManager.TryGetEndTime(data2.timelimit, out var endTime))
						{
							moduleGameEvent_Base.SetPtShopButtonTime(startTime, endTime);
						}
					}
				}
				m_activeModulePtshop.Value = false;
			}
			else
			{
				m_activeModulePtshop.Value = true;
				m_modulePTShopButton.OnRefreshData(m_curActId);
			}
		}
		else
		{
			m_activeModulePtshop.Value = false;
		}
		if (data.eventKV != null && data.eventKV.Length != 0)
		{
			interfaceModuleGameEvent.SetImageKvBg(data.eventKV[0]);
		}
		if (data.eventTittle != null && data.eventTittle.Length != 0)
		{
			interfaceModuleGameEvent.SetImageTitle(data.eventTittle[0]);
		}
		m_curActModule = uiModule;
		OnRefreshModuleReddot(uiModule);
		_ = m_curActType;
		_ = 30;
		m_activeShareGroup.Value = false;
		if (data.eventShare)
		{
			m_activeShareGroup.Value = true;
			interfaceModuleGameEvent.SetShareFunc(ShareActivity);
			InitShareGroupContent(m_curActId);
		}
	}

	private void ClearCurrentActivityModule()
	{
		m_curActModule = null;
		m_activeModulePtshop.Value = false;
		m_dynamicMultiple.SetCurrentModule(null);
	}

	private void OnRefreshModuleReddot(UIModule uiModule)
	{
		if ((m_curActType == ActivityType.AtRepeatEvent || m_curActType == ActivityType.AtGrowup) && uiModule != null && uiModule is ModuleGameEvent_Base moduleGameEvent_Base)
		{
			moduleGameEvent_Base.UpdateReddotState(m_curActId);
		}
	}

	private void OnTableViewAddCellActivity(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		GameObject go = cell.gameObject;
		CellGameActivityItem cellGameActivityItem = m_cellActivity.Spawn(go, id);
		if (id >= 0 && id < m_activityIdList.Count)
		{
			int num = m_activityIdList.get_Item(id);
			int type = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(num).type;
			if (!Type2TextColor.TryGetValue(type, out var value))
			{
				value = "#FFF7EC";
			}
			if (!Type2TextOutlineColor.TryGetValue(type, out var value2))
			{
				value2 = "#7B634F80";
			}
			if (!Type2DecorateImgColor.TryGetValue(type, out var value3))
			{
				value3 = "#FFFFFF";
			}
			m_actCellDict.set_Item(cell.id, cellGameActivityItem);
			cellGameActivityItem.OnRefresh(num, id, m_curActId == num, value, value2, value3, OnClickActivity);
		}
	}

	private void OnListView_RefreshFinish()
	{
		RefreshActivityList(m_curActId, !m_isFirstPlaySound);
	}

	private void OnUpdatePageLua()
	{
		RefreshPageInfo();
	}

	private void OnUpdatePage(EGameEventEvent id, VarList args)
	{
		bool flag = false;
		foreach (KeyValuePair<int, GameEventData> item in StoreManager.GetStore<GameEventStore>().GetGameEventDataAll())
		{
			GameEventData value = item.Value;
			if (!m_activityIdList.Contains(value.ID) && value.IsShow())
			{
				m_activityIdList.Add(value.ID);
				m_gameEventDatasDic.set_Item(value.ID, value);
				m_actSortDic.set_Item(value.ID, TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(value.ID).sort);
				m_actSorCompletedDic.set_Item(value.ID, value.IsActivityCompleted());
				flag = true;
			}
		}
		for (int num = m_activityIdList.Count - 1; num >= 0; num--)
		{
			int key = m_activityIdList.get_Item(num);
			if (m_gameEventDatasDic.ContainsKey(key) && !m_gameEventDatasDic.get_Item(key).IsTimeValid())
			{
				m_activityIdList.RemoveAt(num);
				m_gameEventDatasDic.Remove(key);
				flag = true;
			}
		}
		if (flag)
		{
			if (m_activityIdList.Count > 0)
			{
				if (!m_activityIdList.Contains(m_curActId))
				{
					m_curActId = m_activityIdList.get_Item(0);
				}
			}
			else
			{
				m_curActId = 0;
				ClearCurrentActivityModule();
			}
			m_initEventId = m_curActId;
			UpdateActiveList();
		}
		else
		{
			RefreshPageInfo();
		}
	}

	private void OnUpdateActivityList(EGameEventEvent id, VarList args)
	{
		RefreshActivityListInfo(m_curActId);
	}

	private void PlaySoundWhenShowDynamicModule()
	{
		if (m_curActType == ActivityType.AtSubmitItemTask)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_BigPlan");
		}
		else if (m_curActType == ActivityType.AtDoubleDrop)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_DoubleReward");
		}
		else if (m_curActType == ActivityType.AtKiboDuel)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_Championship");
		}
		else if (m_curActType == ActivityType.ATOnlyShow)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_ChanceUP");
		}
		else if (m_curActType == ActivityType.ATCompanion)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_DoubleReward");
		}
		else if (m_curActType == ActivityType.AtJadegameWeb)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_TuShanXiaoYu");
		}
		else if (m_curActType == ActivityType.AtGrowup)
		{
			if (m_curActId == 60001)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_Cul_101010");
			}
			else if (m_curActId == 60002)
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_Cul_104001");
			}
		}
		else if (m_curActType == ActivityType.ATTeachingUp)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_CharacterTrial_Open");
		}
		else if (m_curActType == ActivityType.AtRepeatEvent)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_RepeatEvent_Open");
		}
		else if (m_curActType == ActivityType.ATLevel)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_StarLevel_Open");
		}
		else if (m_curActType == ActivityType.AtFollow)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_SocialMedia_Open");
		}
		else if (m_curActType == ActivityType.ATMain)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_MainReward");
		}
		else if (m_curActType == ActivityType.AtJourney)
		{
			if (UIManager.IsPageInStackTop(name))
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Event_Journey_Open");
			}
		}
		else if (m_curActType == ActivityType.AtKiboSurvey)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_QiboScoutTeam_Open");
		}
		else if (m_curActType == ActivityType.ATLinkVehicle)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_Vehicle_Open");
		}
		else if (m_curActType == ActivityType.AtSimpleSign)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_DefensiveCheckIn_Open");
		}
		else if (m_curActType == ActivityType.ATRewardsGuide)
		{
			GameAudioManager.PlaySound("Play_SFX_System_UI_Activity_WelfareGuide_Open");
		}
		m_isFirstPlaySound = true;
	}

	private void OnEndActivityLua(int activityId)
	{
		if (activityId == 8)
		{
			UIManager.Close("PageGameActkiboDispatchSet");
		}
	}

	private void OnEndActivity(EGameEventEvent id, VarList args)
	{
		if (args.GetInt(0) == 8)
		{
			UIManager.Close("PageGameActkiboDispatchSet");
		}
	}

	private void OnPlayerLevelRefresh(EPlayerEvent id, VarList args)
	{
		CheckGameEventEnd();
	}

	private void CheckGameEventEnd()
	{
		bool flag = false;
		GameEventStore store = StoreManager.GetStore<GameEventStore>();
		foreach (int activityId in m_activityIdList)
		{
			if (store.TryGetGameEventData(activityId, out var gameEventData) && !gameEventData.IsShow())
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			m_initEventId = 0;
			InitPage();
		}
	}

	private void OnUpdatePtShopButton()
	{
	}

	private void OnClickActivity(int actId)
	{
		if (m_jumpOpenGuardUntilFrame >= 0)
		{
			if (Time.frameCount <= m_jumpOpenGuardUntilFrame && actId != m_curActId)
			{
				return;
			}
			m_jumpOpenGuardUntilFrame = -1;
		}
		if (actId != m_curActId)
		{
			m_curActId = actId;
			m_initEventId = actId;
			RefreshActivityList(actId, withSound: true, isClicked: true);
			PlaySoundWhenShowDynamicModule();
		}
	}

	private void OnClickSignEventDate()
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("gameEventType", 3);
		UIManager.Open<PageActivityNDaySign>(ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
	}

	private void OnEventRefreshEventTabs(EGameEventEvent id, VarList args)
	{
		int activityId = args.GetInt(0);
		OnRefreshEventTabs(activityId);
	}

	private void OnRefreshEventTabs(int activityId)
	{
		GameEventStore store = StoreManager.GetStore<GameEventStore>();
		if (store.TryGetGameEventData(activityId, out var gameEventData) && gameEventData.IsShow())
		{
			RefreshActivityListInfo(m_curActId);
			return;
		}
		foreach (int activityId2 in m_activityIdList)
		{
			TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(activityId2);
			m_actSortDic.set_Item(activityId2, data.sort);
			bool value = true;
			if (store.TryGetGameEventData(activityId2, out var gameEventData2))
			{
				value = gameEventData2.IsActivityCompleted();
			}
			m_actSorCompletedDic.set_Item(activityId2, value);
		}
		m_activityIdList.Sort((int a, int b) =>
		{
			bool flag = m_actSorCompletedDic.get_Item(a);
			bool flag2 = m_actSorCompletedDic.get_Item(b);
			if (flag != flag2)
			{
				if (!flag)
				{
					return -1;
				}
				return 1;
			}
			int num3 = m_actSortDic.get_Item(a);
			int value2 = m_actSortDic.get_Item(b);
			return num3.CompareTo(value2);
		});
		m_actCellDict.Clear();
		m_listActivity.totalCount = m_activityIdList.Count;
		m_listActivity.ReloadData();
		int num = 0;
		if (m_activityIdList.Count <= 0)
		{
			return;
		}
		for (int num2 = 0; num2 < m_activityIdList.Count; num2++)
		{
			if (m_activityIdList.get_Item(num2) == m_curActId)
			{
				num = num2;
				break;
			}
		}
		m_curActId = m_activityIdList.get_Item(num);
		m_listActivity.FocusItemIndex(num);
		RefreshSingleTab(m_curActId);
	}

	private void RefreshSingleTab(int actId)
	{
		GameEventStore store = StoreManager.GetStore<GameEventStore>();
		IReadOnlyList<LTableViewCell> usingCells = m_listActivity.usingCells;
		for (int i = 0; i < usingCells.Count; i++)
		{
			int id = usingCells.get_Item(i).id;
			if (!m_actCellDict.ContainsKey(id))
			{
				continue;
			}
			CellGameActivityItem cellGameActivityItem = m_actCellDict.get_Item(id);
			int actId2 = cellGameActivityItem.GetActId();
			if (actId2 == actId)
			{
				bool flag = false;
				if (store.TryGetGameEventData(actId2, out var gameEventData))
				{
					flag = gameEventData.GetRedState() || gameEventData.GetPtShopRedState();
				}
				if (!flag)
				{
					AzurWorld.RedDotMgr.MarkNew($"GameAct_New_{actId2}");
					AzurWorld.RedDotMgr.MarkDirty($"GameAct_New_{actId2}");
				}
			}
			cellGameActivityItem.OnChange(actId2 == actId);
		}
		AzurWorld.RedDotMgr.MarkDirty("GameAct");
	}

	private void OnGameEventMaskOpen()
	{
		m_activeMaskForce.Value = true;
	}

	private void OnGameEventMaskClose()
	{
		m_activeMaskForce.Value = false;
	}

	private void ShareActivity()
	{
		TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_curActId);
		if (m_curActModule is InterfaceModuleGameEvent interfaceModuleGameEvent)
		{
			int width = Screen.width;
			int height = Screen.height;
			List<GameObject> needHideGroupsOnShare = interfaceModuleGameEvent.GetNeedHideGroupsOnShare();
			UIUtil.CaptureAndOpenPhotoPreviewForActivity(m_curActId, width, height, needHideGroupsOnShare, () =>
			{
				ToggleShowStuffOnCapture(toggle: false);
			}, () =>
			{
				ToggleShowStuffOnCapture(toggle: true);
			});
		}
	}

	private void ToggleShowStuffOnCapture(bool toggle)
	{
		float num = 1f;
		num = ((!toggle) ? 0f : 1f);
		m_alphaBg.Value = num;
		m_alphaList.Value = num;
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarVisible(toggle);
		m_activeShareGroup.Value = toggle;
	}

	private void InitShareGroupContent(int actId)
	{
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(actId);
		if (!(data == null))
		{
			int eventShareDrop = data.eventShareDrop;
			List<RewardData> list = new List<RewardData>();
			list = DataUtil.ParseDropRewardConfig(eventShareDrop, applyMaxItemNum: true);
			bool hasGetReward = false;
			if (StoreManager.GetStore<GameEventStore>().TryGetGameEventData(actId, out var gameEventData))
			{
				hasGetReward = gameEventData.CheckHasGetShareReward();
			}
			m_moduleActShareGroup.InitContent(list, hasGetReward);
		}
	}

	private void OnGetActShareReward()
	{
		m_moduleActShareGroup.ToggleShowRewardContent(toggle: false);
	}

	private void OnRepeatCountDown(float deltaTime)
	{
		bool flag = false;
		for (int num = m_activityIdList.Count - 1; num >= 0; num--)
		{
			int key = m_activityIdList.get_Item(num);
			if (m_gameEventDatasDic.ContainsKey(key) && !m_gameEventDatasDic.get_Item(key).IsTimeValid())
			{
				m_activityIdList.RemoveAt(num);
				m_gameEventDatasDic.Remove(key);
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		if (m_activityIdList.Count > 0)
		{
			if (!m_activityIdList.Contains(m_curActId))
			{
				m_curActId = m_activityIdList.get_Item(0);
			}
		}
		else
		{
			m_curActId = 0;
			ClearCurrentActivityModule();
		}
		m_initEventId = m_curActId;
		UpdateActiveList();
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		if (InputManager.WasEnableGamePad && !InputManager.IsEnableGamePad)
		{
			UIPageAreaStateMachine.instance.RequireSwitchArea(name, "Default", isReplace: false, -1, -1, isPop: true, ignoreSwitchCheck: false, popTargetArea: false);
		}
	}

	public void SetCurrentEventModule(ActivityType actType, int actId, Action<UIModule> uiModule)
	{
		switch (actType)
		{
		case ActivityType.AtSign:
			SetGameEventAttendance(actId, uiModule);
			break;
		case ActivityType.ATMain:
			SetGameEventMainTaskReward(actId, uiModule);
			break;
		case ActivityType.ATLevel:
			SetGameEventStarLevel(actId, uiModule);
			break;
		case ActivityType.ATKiboTourGroup:
			SetGameEventKiboTravel(actId, uiModule);
			break;
		case ActivityType.AtKiboDuel:
			SetGameEventKiboBattle(actId, uiModule);
			break;
		case ActivityType.AtSubmitItemTask:
			SetGameEventCommit(actId, uiModule);
			break;
		case ActivityType.AtDoubleDrop:
			SetGameEventDoubleReward(actId, uiModule);
			break;
		case ActivityType.AtParty:
			SetGameEventParty(actId, uiModule);
			break;
		case ActivityType.AtGrowup:
			SetGameEventScenario(actId, uiModule);
			break;
		case ActivityType.AtNday:
			SetGameEventNDays(actId, uiModule);
			break;
		case ActivityType.AtJadegameWeb:
			SetGameEventXiaoYuEntrance(actId, uiModule);
			break;
		case ActivityType.ATCompanion:
			SetGameEventBondsMission(actId, uiModule);
			break;
		case ActivityType.AtRepeatEvent:
			SetGameEventRedungeon(actId, uiModule);
			break;
		case ActivityType.ATTeachingUp:
			SetGameEventHeroTrial(actId, uiModule);
			break;
		case ActivityType.AtJourney:
			SetGameEventTravelLog(actId, uiModule);
			break;
		case ActivityType.AtSunset:
			SetGameEventSunset(actId, uiModule);
			break;
		case ActivityType.ATOnlyShow:
			SetGameEventSpecialProbabilityBoost(actId, uiModule);
			break;
		case ActivityType.AtDailyTask:
			SetGameEventTask(actId, uiModule);
			break;
		case ActivityType.AtVersionSign:
			SetGameEventVersionSign(actId, uiModule);
			break;
		case ActivityType.AtFollow:
			SetGameEventFollow(actId, uiModule);
			break;
		case ActivityType.AtAppShare:
			SetGameEventCrossIndustry(actId, uiModule);
			break;
		case ActivityType.AtKiboSurvey:
			SetGameEventKiboSurvey(actId, uiModule);
			break;
		case ActivityType.ATRewardsGuide:
			SetGameEventRewardsGuide(actId, uiModule);
			break;
		case ActivityType.ATLinkVehicle:
			SetGameEventGetVehicle(actId, uiModule);
			break;
		case ActivityType.AtSimpleSign:
			SetGameEventSimpleSign(actId, uiModule);
			break;
		default:
			SetGameEventCommon(actId, uiModule);
			break;
		case ActivityType.AtDailySign:
			break;
		}
	}

	public void SetGameEventCommon(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivityCommonPreview.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_Common>)uiModule, true, (Action<ModuleGameEvent_Common>)null);
	}

	public void SetGameEventAttendance(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleAttendance.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_Attendance>)uiModule, true, (Action<ModuleGameEvent_Attendance>)null);
	}

	public void SetGameEventTask(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleGameActivityTask.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_Task>)uiModule, true, (Action<ModuleGameEvent_Task>)null);
	}

	public void SetGameEventCommit(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivityCommit.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_Commit>)uiModule, true, (Action<ModuleGameEvent_Commit>)null);
	}

	public void SetGameEventKiboBattle(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleGameActivityKiboBattle.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_KiboBattle>)uiModule, true, (Action<ModuleGameEvent_KiboBattle>)null);
	}

	public void SetGameEventDoubleReward(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleGameActivityDoubleReward.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_DoubleReward>)uiModule, true, (Action<ModuleGameEvent_DoubleReward>)null);
	}

	public void SetGameEventLimitedTime(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleLimitedTimeActivity.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_LimitedTime>)uiModule, true, (Action<ModuleGameEvent_LimitedTime>)null);
	}

	public void SetGameEventSpecialProbabilityBoost(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleGameActivitySpecialProbabilityBoost.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_SpecialProbabilityBoost>)uiModule, true, (Action<ModuleGameEvent_SpecialProbabilityBoost>)null);
	}

	public void SetGameEventKiboTravel(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleGameActivityKiboTravel.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_KiboTravel>)uiModule, true, (Action<ModuleGameEvent_KiboTravel>)null);
	}

	public void SetGameEventXiaoYuEntrance(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivityEvent8001Entrance.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_XiaoYuEntrance>)uiModule, true, (Action<ModuleGameEvent_XiaoYuEntrance>)null);
	}

	public void SetGameEventParty(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivityParty.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_Party>)uiModule, true, (Action<ModuleGameEvent_Party>)null);
	}

	public void SetGameEventKiboSurvey(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivitySurvey.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_Kibo_Survey>)uiModule, true, (Action<ModuleGameEvent_Kibo_Survey>)null);
	}

	public void SetGameEventScenario(int actId, Action<UIModule> uiModule)
	{
		string assetName;
		switch (actId)
		{
		case 60001:
			assetName = "UI/Pages/GameAct/Modules/moduleActivityScenario.prefab";
			break;
		case 60002:
			assetName = "UI/Pages/GameAct/Modules/moduleActivityScenario_104001.prefab";
			break;
		default:
			return;
		}
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), assetName, ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_Scenario>)uiModule, true, (Action<ModuleGameEvent_Scenario>)null);
	}

	public void SetGameEventBondsMission(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivityBondsMission.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_BondsMission>)uiModule, true, (Action<ModuleGameEvent_BondsMission>)null);
	}

	public void SetGameEventRedungeon(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleGameActivityReDungeon.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_Redungeon>)uiModule, true, (Action<ModuleGameEvent_Redungeon>)null);
	}

	public void SetGameEventMainTaskReward(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleGameActivityMainTaskReward.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_MainTaskReward>)uiModule, true, (Action<ModuleGameEvent_MainTaskReward>)null);
	}

	public void SetGameEventNDays(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleNDaysActivity.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_NDays>)uiModule, true, (Action<ModuleGameEvent_NDays>)null);
	}

	public void SetGameEventStarLevel(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleGameActivityStarLevel.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_StarLevel>)uiModule, true, (Action<ModuleGameEvent_StarLevel>)null);
	}

	public void SetGameEventHeroTrial(int actId, Action<UIModule> uiModule)
	{
		string assetName = "";
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(actId);
		if (data != null)
		{
			TDGameEventsHeroTrial data2 = TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetData(data.systemId);
			if (data2 != null && !string.IsNullOrEmpty(data2.prefab))
			{
				assetName = "UI/Pages/GameAct/Modules/" + data2.prefab;
			}
		}
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), assetName, ELPrefabLoadType.ForceSync, (Action<ModuleActivityHeroTrial>)uiModule, true, (Action<ModuleActivityHeroTrial>)null);
	}

	public void SetGameEventTravelLog(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivityTravelLog.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_TravelLog>)uiModule, true, (Action<ModuleGameEvent_TravelLog>)null);
	}

	public void SetGameEventSunset(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivitySunSet.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleActivitySunSet>)uiModule, true, (Action<ModuleActivitySunSet>)null);
	}

	public void SetGameEventVersionSign(int actId, Action<UIModule> uiModule)
	{
		string text = "";
		TDGameEventsDayAttendanceGroup2d data = TDBaseTable<TDGameEventsDayAttendanceGroup2dTable, TDGameEventsDayAttendanceGroup2d, int>.GetData(actId);
		text = ((!(data != null) || data.prefabPath.Length == 0) ? "UI/Pages/GameAct/Modules/ActivityVersionSign/moduleActivityVersionSign_1" : data.prefabPath[0]);
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), text, ELPrefabLoadType.ForceSync, (Action<ModuleActivityVersionSign>)uiModule, true, (Action<ModuleActivityVersionSign>)null);
	}

	public void SetGameEventCrossIndustry(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivityCrossIndustry.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleActivityCrossIndustry>)uiModule, true, (Action<ModuleActivityCrossIndustry>)null);
	}

	private void SetGameEventFollow(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivityFollow.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleActivityFollow>)uiModule, true, (Action<ModuleActivityFollow>)null);
	}

	public void SetGameEventRewardsGuide(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleActivityRewardsGuide.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_RewardsGuide>)uiModule, true, (Action<ModuleGameEvent_RewardsGuide>)null);
	}

	public void SetGameEventGetVehicle(int actId, Action<UIModule> uiModule)
	{
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), "UI/Pages/GameAct/Modules/moduleGameActivityLinkVehicle.prefab", ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_LinkVehicle>)uiModule, true, (Action<ModuleGameEvent_LinkVehicle>)null);
	}

	public void SetGameEventSimpleSign(int actId, Action<UIModule> uiModule)
	{
		string assetName = "UI/Pages/GameAct/Modules/moduleGameActivitySimpleSign";
		m_dynamicMultiple.SetCurrentModule((UIEntity)this, actId.ToString(), assetName, ELPrefabLoadType.ForceSync, (Action<ModuleGameEvent_SimpleSign>)uiModule, true, (Action<ModuleGameEvent_SimpleSign>)null);
	}
}
