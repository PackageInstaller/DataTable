using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Gameplay.Modules.Integrate;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageActivityNDaySign")]
public class PageActivityNDaySign : Page, IEscSystem, IUISystem, ITopBarRefreshable
{
	protected class Const
	{
		public static string text_time = "text_time";

		public static string text_name = "text_name";

		public static string text_desc = "text_desc";

		public static string list_itemSign = "list_itemSign";

		public static string onClick_close = "onClick_close";

		public static string onClick_help = "onClick_help";

		public static string anim_Title_In_CN = "Anim_Title_In_CN";

		public static string anim_Title_Idle = "Anim_Title_Idle";

		public static string icon_time = "icon_time";

		public static string animation = "animation";
	}

	private readonly string SCENE_PATH = "Program/UIScene/Attendance/pre_attendance_ui_02.prefab";

	private LuaTable m_gameEventStore = LuaShitManager.GetTable("L_GameEventStore");

	private int m_introGroupId;

	private int m_gameEventType;

	private int m_gameId;

	private TDGameEventsDayAttendanceGroup m_tdGameEventsDayAttendanceGroup;

	private float m_endTime;

	private LuaTable m_gameEventCls;

	private LuaTable m_gameEventData;

	private int m_hadReceiveCount = -1;

	private int m_curPlayInAnimationCellIndex;

	private List<int> m_cachedReceiveRewardCellIndexList = new List<int>();

	private int m_hidenCellCount;

	private bool m_isNeedHideCellForCellInAnim = true;

	private bool m_isSceneLoaded;

	private int m_sceneLoadVersion;

	private List<int> m_eventTplIds;

	private bool m_isHasWaiteForScroll;

	private TimerComponent m_timer;

	private WaitComponent m_wait;

	protected SevenDayUIScene uiScene;

	private LImage m_closeBtnBgImg;

	private RectTransform m_seaListRectTrans;

	private LScrollView m_seaListScrollView;

	private LList m_cellItemSignList;

	private TableComponent<CellItemSign> m_cellItemSignListTableComponent;

	private RectTransform m_animTitleInCN;

	private RectTransform m_objTitleIdle;

	private RectTransform m_iconTime;

	public LTextMeshProUGUI disclaimerText;

	private Animation animation;

	private int m_initCellCount;

	private bool m_isFirstInitList = true;

	private int m_rewardFlowVersion;

	private TimerComponent m_timerComponent;

	private CinemachineBlendDefinition.Style m_lastCameraBlendStyle;

	public bool reqRewardFlowComplete { get; private set; } = true;

	public override void Created()
	{
		m_cellItemSignListTableComponent = AddComponent<TableComponent<CellItemSign>>();
		m_timer = AddComponent<TimerComponent>();
		m_timerComponent = AddComponent<TimerComponent>();
		uiScene = AddModule<SevenDayUIScene>(this);
		m_wait = AddComponent<WaitComponent>();
		m_closeBtnBgImg = bind.GetComponent<LImage>("closeBtnBgImg");
		m_seaListRectTrans = bind.GetComponent<RectTransform>("rectTrans_seaList");
		m_seaListScrollView = bind.GetComponent<LScrollView>("scrollView_seaList");
		m_cellItemSignList = bind.Get<LList>(Const.list_itemSign);
		m_animTitleInCN = bind.GetComponent<RectTransform>(Const.anim_Title_In_CN);
		m_objTitleIdle = bind.GetComponent<RectTransform>(Const.anim_Title_Idle);
		m_iconTime = bind.GetComponent<RectTransform>(Const.icon_time);
		disclaimerText = bind.GetComponent<LTextMeshProUGUI>("disclaimerText");
		animation = bind.GetComponent<Animation>(Const.animation);
		bind.SetAction(Const.onClick_close, OnClick_Close);
		bind.SetAction(Const.onClick_help, OnClick_Help);
		bind.Get<LList>(Const.list_itemSign).onAddHandler = OnList_AddCell;
		if (options is LuaUIOptions luaUIOptions)
		{
			m_gameEventType = luaUIOptions.table.Get<int>("gameEventType");
			m_gameId = m_gameEventStore.DoFunc<int, int>("getIdByType", m_gameEventType);
		}
		if (m_gameId == 0)
		{
			UIManager.Close(name);
			MJLog.LogError("没有此活动类型 {0} 的数据", m_gameEventType);
			return;
		}
		m_tdGameEventsDayAttendanceGroup = TDBaseTable<TDGameEventsDayAttendanceGroupTable, TDGameEventsDayAttendanceGroup, int>.GetData(m_gameId);
		if (m_tdGameEventsDayAttendanceGroup == null)
		{
			UIManager.Close(name);
			MJLog.LogError("没有此活动id {0} 的game_events_day_attendance_group配置", m_gameId);
			return;
		}
		m_gameEventStore.DoStoreListenCallFunc("gameEventSync", OnGameEventSync);
		EventAdapter<EPageActivityNDaySignEvent>.GetInstance().RegisterEvent(EPageActivityNDaySignEvent.ClickCellItemSign, OnClickCellItemSign);
		EventAdapter<EPageActivityNDaySignEvent>.GetInstance().RegisterEvent(EPageActivityNDaySignEvent.ClickCellItemSignReward, OnClickCellItemSignReward);
		InitScene();
	}

	public override void OnPreOpen()
	{
		InitPage();
		UISceneManager.SetUISceneEntryType(EUISceneType.SevenDaySign);
		UIManager.audioMiddleware.PlayAudio("panelOpenAudio", "Play_SFX_System_UI_Activity_SingInGift_Open");
	}

	private void TryCloseCutinAfterLoad()
	{
		uiScene.OnShow();
		UIManager.CloseCutin();
	}

	public override void OnOpen()
	{
	}

	public override void OnShow()
	{
		base.OnShow();
		InitLoadDynamicAnim();
		UISceneManager.SetUISceneEntryType(EUISceneType.SevenDaySign);
		m_lastCameraBlendStyle = CameraManager.GetMainCameraBrain().m_DefaultBlend.m_Style;
		CameraManager.SetBrainBlendStyle(CinemachineBlendDefinition.Style.Cut);
	}

	public override void OnHide()
	{
		base.OnHide();
		CameraManager.SetBrainBlendStyle(m_lastCameraBlendStyle);
	}

	public override void OnClose()
	{
		m_sceneLoadVersion++;
		m_rewardFlowVersion++;
		m_gameEventStore.DoStoreUnListenCallFunc("gameEventSync", OnGameEventSync);
		EventAdapter<EPageActivityNDaySignEvent>.GetInstance().UnregisterEvent(EPageActivityNDaySignEvent.ClickCellItemSign, OnClickCellItemSign);
		EventAdapter<EPageActivityNDaySignEvent>.GetInstance().UnregisterEvent(EPageActivityNDaySignEvent.ClickCellItemSignReward, OnClickCellItemSignReward);
		m_closeBtnBgImg = null;
		m_cachedReceiveRewardCellIndexList.Clear();
		m_cachedReceiveRewardCellIndexList = null;
		m_cellItemSignListTableComponent.Clear();
		m_cellItemSignListTableComponent = null;
		m_cellItemSignList = null;
		m_seaListScrollView = null;
		m_seaListRectTrans = null;
		m_timer.ClearTimer();
		m_timerComponent.RemoveTimer("NdaySign");
		EventAdapter<EPageActivityNDaySignEvent>.GetInstance().Dispose();
		OnCloseCallback();
	}

	public void OnEsc()
	{
		OnClick_Close();
	}

	private void OnClick_Close()
	{
		HomeUtil.LogDebug("sxy onclickClose");
		if (UIManager.CheckPriorityQueueClean() && reqRewardFlowComplete)
		{
			AzurWorld.ActivityManager.OnPageActivityNDaySignClose();
			m_timer.AddTimerOnce("closePage", (float deltaTime) =>
			{
				UIManager.Close(name);
			}, 0.15f);
		}
	}

	private void OnClick_Help()
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("groupId", m_introGroupId);
		UIManager.Open("PageCommonIntroductionNew", luaOptions);
	}

	private void OnClickCellItemSign(EPageActivityNDaySignEvent ePageActivityNDaySignEvent, VarList varList)
	{
		if (varList.GetObject(0) is ClickCellItemSignParams { IsCanReceiveReward: not false } clickCellItemSignParams)
		{
			m_cellItemSignListTableComponent.GetCellByIndex(clickCellItemSignParams.ClickedCellItemSignIndex).PlayCellAnimation("anim_signin_click");
			float animClipLength = m_cellItemSignListTableComponent.GetCellByIndex(0).GetAnimClipLength("anim_signin_click");
			reqRewardFlowComplete = false;
			m_timer.AddTimerOnce("ReqReceiveRewards", (float deltaTime) =>
			{
				ReqReceiveRewards();
			}, animClipLength);
		}
	}

	private void OnClickCellItemSignReward(EPageActivityNDaySignEvent ePageActivityNDaySignEvent, VarList varList)
	{
		if (!(varList.GetObject(0) is ClickCellItemSignRewardParams clickCellItemSignRewardParams))
		{
			return;
		}
		if (clickCellItemSignRewardParams.IsCanReceiveReward)
		{
			m_cellItemSignListTableComponent.GetCellByIndex(clickCellItemSignRewardParams.ClickedCellItemSignIndex).PlayCellAnimation("anim_signin_click");
			float animClipLength = m_cellItemSignListTableComponent.GetCellByIndex(0).GetAnimClipLength("anim_signin_click");
			reqRewardFlowComplete = false;
			m_timer.AddTimerOnce("ReqReceiveRewards", (float deltaTime) =>
			{
				ReqReceiveRewards();
			}, animClipLength);
		}
		else
		{
			int itemType = clickCellItemSignRewardParams.ItemType;
			int itemId = clickCellItemSignRewardParams.ItemId;
			LuaShitManager.GetTable("L_ItemTplManager").DoAction("showInfoTip", itemType, itemId);
		}
	}

	private void OnGameEventSync()
	{
		GetGameEventData();
		if (m_cellItemSignList.totalCount != m_eventTplIds.Count)
		{
			m_cellItemSignList.totalCount = m_eventTplIds.Count;
			m_cellItemSignList.ReloadData();
			return;
		}
		foreach (CellItemSign item in m_cellItemSignListTableComponent)
		{
			RefreshCellOnGameEventSync(item, m_cellItemSignListTableComponent.IndexOf(item));
		}
	}

	private void OnModelLoadWaitOver(int sceneLoadVersion, bool result = true)
	{
		if (sceneLoadVersion == m_sceneLoadVersion)
		{
			m_wait.WaitOver(result);
			TryCloseCutinAfterLoad();
		}
	}

	private void InitScene()
	{
		int sceneLoadVersion = ++m_sceneLoadVersion;
		UISceneManager.SetSceneVisible();
		string path = SCENE_PATH.Replace("UIScene", AppConfigManager.IsMobilePlatformForUI ? "UIScene/Mobile" : "UIScene/Standlone");
		int hero = m_tdGameEventsDayAttendanceGroup.hero;
		uiScene.SetData(hero);
		uiScene.Generate(path).ToSyncAction((bool result) =>
		{
			OnModelLoadWaitOver(sceneLoadVersion, result);
		});
		bind.SetString(Const.text_name, TDBaseTable<TDHeroTable, TDHero, int>.GetData(hero).name.value);
		bind.SetString(Const.text_desc, m_tdGameEventsDayAttendanceGroup.desc.value);
	}

	private void InitPage()
	{
		InitGameEventConfigData();
		GetGameEventData();
		InitTimer();
		RefreshCloseBtnBg();
		InitSignItems();
		InitDisclaimerText();
	}

	private void InitDisclaimerText()
	{
		disclaimerText.text = TDWordsTable.Get("ui_game_events_testreward_text");
	}

	private void InitLoadDynamicAnim()
	{
		m_timer.RemoveTimer("InitLoadDynamicAnim");
		m_timer.RemoveTimer("anim_ndaysign_idlein");
		m_animTitleInCN.gameObject.SetActive(value: true);
		m_timer.AddTimerOnce("InitLoadDynamicAnim", OnPlayAnimaIdlein, 2.5f);
	}

	private void OnPlayAnimaIdlein(float deltaTime)
	{
		animation.Play("anim_ndaysign_idlein");
		m_iconTime.gameObject.SetActive(value: true);
		m_objTitleIdle.gameObject.SetActive(value: true);
		m_timer.AddTimerOnce("anim_ndaysign_idlein", UnLoadDynamicAnimPrefab, 1f);
	}

	private void UnLoadDynamicAnimPrefab(float deltaTime)
	{
		m_animTitleInCN.gameObject.SetActive(value: false);
	}

	private void InitGameEventConfigData()
	{
		m_eventTplIds = TDGameEventsDayAttendanceTable.GetEventTplIdsByEventIdSorted(m_gameId);
		TDGameEvents data = TDBaseTable<TDGameEventsTable, TDGameEvents, int>.GetData(m_gameId, showErrorTips: false);
		m_introGroupId = ((data.rowOffset != 0) ? data.help : 0);
	}

	private LuaTable BuildRewardSortLuaTable(int attendanceTplId)
	{
		List<List<int>> rewardEntries = TDGameEventsDayAttendanceTable.GetRewardEntries(attendanceTplId);
		LuaEnv luaEnv = LuaManager.GetLuaEnv();
		LuaTable luaTable = luaEnv.NewTable();
		for (int i = 0; i < rewardEntries.Count; i++)
		{
			List<int> list = rewardEntries.get_Item(i);
			LuaTable luaTable2 = luaEnv.NewTable();
			luaTable2.Set(1, list.get_Item(0));
			luaTable2.Set(2, list.get_Item(1));
			luaTable2.Set(3, list.get_Item(2));
			luaTable.Set(i + 1, luaTable2);
		}
		return luaTable;
	}

	private bool GetGameEventData()
	{
		LuaTable luaTable = m_gameEventStore.DoFunc<int, LuaTable>("getGameEventData", m_gameId);
		if (luaTable == null)
		{
			return false;
		}
		if (!luaTable.DoFunc<bool>("canParticipateIn"))
		{
			return false;
		}
		m_endTime = luaTable.DoFunc<float>("getEndTime");
		m_gameEventCls = luaTable.DoFunc<LuaTable>("getGameEvent");
		string val = TDWordsTable.Get("ui_game_events_end_time");
		bind.SetString(Const.text_time, val);
		m_timerComponent.AddTimer("NdaySign", ShowTime, 1f);
		m_gameEventData = m_gameEventCls.DoFunc<LuaTable>("getData");
		int num = m_gameEventData.Get<int>("rewardCount");
		if (m_hadReceiveCount != -1 && m_hadReceiveCount != num)
		{
			m_cachedReceiveRewardCellIndexList.Clear();
			for (int i = m_hadReceiveCount + 1; i <= num; i++)
			{
				m_cachedReceiveRewardCellIndexList.Add(i - 1);
			}
		}
		m_hadReceiveCount = num;
		return true;
	}

	private void InitTimer()
	{
		SetTime(0f);
		m_timer.AddTimer("PageActivityNDaySign", SetTime, 1f);
	}

	private void SetTime(float deltaTime)
	{
		double nowServer = TimeUtility.NowServer;
		if ((double)m_endTime - nowServer <= 0.0)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_game_events_day_attendance_end"));
			UIManager.Close(name);
		}
	}

	private void RefreshCloseBtnBg()
	{
		float num = GameTime.GetVirMinute() / 60f;
		string path = ((!(6f <= num) || !(num < 18f)) ? "UI/Atlas/ActivitySevenDaySign/tex_attendance_btn_1.png" : "UI/Atlas/ActivitySevenDaySign/tex_attendance_btn_2.png");
		m_closeBtnBgImg.LoadSprite(path);
	}

	private void InitSignItems()
	{
		if (m_eventTplIds.Count <= 7)
		{
			m_seaListRectTrans.pivot = new Vector2(0.5f, 1f);
		}
		else
		{
			m_seaListRectTrans.pivot = new Vector2(0f, 1f);
		}
		m_cellItemSignList.totalCount = m_eventTplIds.Count;
		m_cellItemSignList.ReloadData();
		m_timer.AddTimer("PlayCellInAnim", PlayCellInAnim, 0.25f);
	}

	private void PlayCellInAnim(float deltaTime)
	{
		_ = m_cellItemSignListTableComponent;
	}

	private void OnList_AddCell(GameObject go, int index, bool isAnim)
	{
		if (m_cellItemSignListTableComponent == null)
		{
			return;
		}
		int eventTplId = m_eventTplIds.get_Item(index);
		int num = m_gameEventData.Get<int>("rewardCount");
		int num2 = m_gameEventData.Get<int>("count");
		bool isCanReceive = index + 1 <= num2 && index + 1 > num;
		bool isLocked = index + 1 <= num;
		CellItemSign cellItemSign = m_cellItemSignListTableComponent.Spawn(go, index);
		cellItemSign.gameObject.name = $"cellItemSign_{index}";
		cellItemSign.OnRewardButtonsInteractableChanged = () =>
		{
			navigationBinding?.ResetCurrentArea();
		};
		cellItemSign.SetIsCurNeedPlayFinishAnim(m_cachedReceiveRewardCellIndexList.Contains(index));
		cellItemSign.Refresh(eventTplId, isCanReceive, isLocked, index);
		cellItemSign.PlayCellStatusAnim();
		m_initCellCount++;
		if (m_initCellCount == m_eventTplIds.Count)
		{
			m_isFirstInitList = false;
			m_initCellCount = 0;
			m_cellItemSignList.itemsPerFrame = 0;
			m_cellItemSignList.frameDelay = 0f;
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_seaListRectTrans);
			if (!m_isHasWaiteForScroll)
			{
				m_timer.AddTimer("WaiteForScroll2TargetCellOnOpenPage", WaiteForScroll2TargetCellOnOpenPage, 0.2f);
				m_isHasWaiteForScroll = true;
			}
		}
	}

	private void RefreshCellOnGameEventSync(CellItemSign cellItemSign, int index)
	{
		int eventTplId = m_eventTplIds.get_Item(index);
		int num = m_gameEventData.Get<int>("rewardCount");
		int num2 = m_gameEventData.Get<int>("count");
		bool isCanReceive = index + 1 <= num2 && index + 1 > num;
		bool isLocked = index + 1 <= num;
		cellItemSign.SetIsCurNeedPlayFinishAnim(m_cachedReceiveRewardCellIndexList.Contains(index));
		cellItemSign.Refresh(eventTplId, isCanReceive, isLocked, index);
	}

	private void WaiteForScroll2TargetCellOnOpenPage(float deltaTime)
	{
		int count = m_eventTplIds.Count;
		if (m_cellItemSignListTableComponent.Count() != count)
		{
			return;
		}
		for (int i = 0; i < m_cellItemSignListTableComponent.Count(); i++)
		{
			if (m_cellItemSignListTableComponent.GetCellByIndex(i).IsPlayingAnim())
			{
				return;
			}
		}
		int num = m_gameEventData.Get<int>("rewardCount");
		int num2 = m_gameEventData.Get<int>("count");
		int index = ((num != num2) ? num : (num - 1));
		RectTransform component = m_cellItemSignListTableComponent.GetCellByIndex(index).gameObject.GetComponent<RectTransform>();
		m_seaListScrollView.Scroll2TargetCell(component);
		m_timer.RemoveTimer("WaiteForScroll2TargetCellOnOpenPage");
	}

	private void ReqReceiveRewards()
	{
		int rewardFlowVersion = ++m_rewardFlowVersion;
		LuaTable rewardSortConfig = null;
		int num = m_gameEventData.Get<int>("rewardCount");
		if (0 <= num && num < m_eventTplIds.Count)
		{
			rewardSortConfig = BuildRewardSortLuaTable(m_eventTplIds.get_Item(num));
		}
		m_gameEventCls.DoAction<Action<LuaTable>>("req_activityDailySign", (LuaTable luaRewards) =>
		{
			if (rewardFlowVersion == m_rewardFlowVersion)
			{
				AudioManager.Play("Play_SFX_System_UI_Activity_SingInGift_GainGift");
				PlayCellReceiveAnim();
				m_gameEventCls.DoAction("sortActivityDailySignReward", luaRewards, rewardSortConfig);
				luaRewards.Set("ignoreQueueCheck", value: true);
				luaRewards.Set("forceShow", value: true);
				LuaTable luaRewardManager = LuaShitManager.GetTable("L_RewardManager");
				uiScene.PlayCharacterAnimationWithComplete("Sign_Reward", (bool isCompleted) =>
				{
					if (rewardFlowVersion == m_rewardFlowVersion)
					{
						luaRewardManager.DoAction("ShowReward", luaRewards);
						reqRewardFlowComplete = true;
					}
				});
			}
		});
	}

	private void PlayCellReceiveAnim()
	{
		for (int i = 0; i < m_cachedReceiveRewardCellIndexList.Count; i++)
		{
			int index = m_cachedReceiveRewardCellIndexList.get_Item(i);
			CellItemSign cellByIndex = m_cellItemSignListTableComponent.GetCellByIndex(index);
			cellByIndex.SetLockImgActiveForFinishAnim();
			cellByIndex.PlayCellAnimation("anim_act_cellitemsign_finish");
		}
		float animClipLength = m_cellItemSignListTableComponent.GetCellByIndex(0).GetAnimClipLength("anim_act_cellitemsign_finish");
		m_timer.AddTimerOnce("waiteFinishAnimEnd", (float deltaTime) =>
		{
			for (int j = 0; j < m_cachedReceiveRewardCellIndexList.Count; j++)
			{
				int index2 = m_cachedReceiveRewardCellIndexList.get_Item(j);
				m_cellItemSignListTableComponent.GetCellByIndex(index2).SetIsCurNeedPlayFinishAnim(isCurNeedPlayFinishAnim: false);
			}
			m_cachedReceiveRewardCellIndexList.Clear();
		}, animClipLength);
	}

	private void ShowTime(float deltaTime)
	{
		LuaTable luaTable = LuaShitManager.TimeUtil.DoFunc<long, int, LuaTable>("tryGetLeftTimeFormatTable", (long)m_endTime, 1, LuaCallMode.Direct);
		bool flag = luaTable.Get<bool>("res");
		string text = luaTable.Get<string>("str");
		if (flag)
		{
			text = TDWordsTable.Get("ui_game_events_end_time");
			bind.SetString(Const.text_time, text);
		}
	}

	public void OnRefreshTopBar()
	{
		AzurWorld.IntegrateMgr.TopBarModule.setTopBarCloseFunc(OnClick_Close);
	}
}
