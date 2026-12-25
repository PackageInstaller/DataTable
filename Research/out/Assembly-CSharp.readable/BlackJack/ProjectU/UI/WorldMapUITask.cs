using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.TeamCamp;
using BlackJack.ProjectU.UI.BackFlow;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class WorldMapUITask : UITask
{
	public enum PipeLineStateMaskType
	{
		None,
		WorldMazeChange,
		StrangeAndMapChange,
		OperationalActivityChange
	}

	public enum MapUIActiveType
	{
		Normal,
		GuideSign,
		GuideDialog,
		EnterScenario,
		OpenScene
	}

	public WorldMapUIController m_mapCtrl;

	public static WorldMapUITask Instance;

	private PlayerCurrencyUIController m_playerResourceCtrl;

	private WorldMapChatUIController m_mapChatUICtrl;

	private WorldMapMazeUIController m_mazeCtrl;

	private UISceneLayer m_mazeUILayer;

	private int miRevertAA;

	private float m_totalTime;

	private float m_refreshTime;

	private float m_interval = 1f;

	public List<MapUIActiveType> m_activeTypes = new List<MapUIActiveType>();

	private WorldUIShowState m_curShowState;

	protected UIControllerDesc[] m_ctrlDes = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WorldMapUI",
			m_attachPath = "/",
			m_ctrlName = "WorldMapUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMapUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "WorldMapUI",
			m_attachPath = "./MapRoot/PlayerCurrencyPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController"),
			m_ctrlName = "PlayerCurrencyUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "WorldMapUI",
			m_attachPath = "./MapRoot/ChatSlip",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMapChatUIController"),
			m_ctrlName = "WorldMapChatUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "WorldMapMazeUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMapMazeUIController"),
			m_ctrlName = "WorldMapMazeUIController"
		}
	};

	private LayerDesc[] m_layerDes = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "WorldMapUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/WorldMapUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "WorldMapMazeUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/RuinsMapUIPrefab.prefab"
		}
	};

	private PaidActivityEntry[] m_paidTemplates;

	private readonly List<List<PaidActivityEntry>> m_paidEntries = new List<List<PaidActivityEntry>>();

	private readonly List<ILBOperationalActivityBase> m_paidActivities = new List<ILBOperationalActivityBase>();

	private float m_paidRefreshTime;

	public int CurMapId => m_playerContext.GamePlayer._0024mED();

	public ConfigDataWorldMapInfo CurMapConf
	{
		get
		{
			int p = m_playerContext.GamePlayer._0024mED();
			return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
		}
	}

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDes;

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public static WorldMapUITask StartTask(Action<bool> p1 = null)
	{
		UIIntentCustom p2 = new UIIntentCustom("WorldMapUITask");
		return UIManager.Instance.StartUITask(p2, p2: true, p3: false, null, p1) as WorldMapUITask;
	}

	public void RfcWorldMapUITask()
	{
		UIIntentCustom p = m_currIntent as UIIntentCustom;
		StartUpdatePipeLine(p);
	}

	public void RfcWorldMapChange(PipeLineStateMaskType p1, bool p2 = true)
	{
		EnablePipelineStateMask(p1);
		if ((State == TaskState.Paused) & p2)
		{
			Resume();
			return;
		}
		UIIntentCustom p3 = m_currIntent as UIIntentCustom;
		StartUpdatePipeLine(p3);
	}

	public WorldMapUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		Instance = this;
		m_isInTaskPool = false;
		PlayBgMusic();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		PlayBgMusic();
		CampMapTask.ResumeHudUITask();
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		CampMapTask.PauseHudUITask();
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		PlayBgMusic();
		return base.OnNewIntent(p1, p2);
	}

	private void PlayBgMusic()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
	}

	protected override void PostOnLoadAllResCompleted()
	{
		base.PostOnLoadAllResCompleted();
	}

	protected override void OnStop()
	{
		Instance = null;
		UnRegisterEvent();
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (base.IsNeedUpdateDataCache())
		{
			return true;
		}
		return false;
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void OnTick()
	{
		TickPaidActivityEntries();
		m_refreshTime -= Time.deltaTime;
		if (m_refreshTime <= 0f && m_mapCtrl != null && State == TaskState.Running)
		{
			m_refreshTime = 60f;
			UpdateActivityBtn();
		}
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		m_assets.Add(ConstDefine.m_enterScenarioUIResPath);
		return m_assets;
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom))
		{
			return;
		}
		Singleton<FunctionOpenManager>.Instance.RefreshUI(m_mapCtrl.gameObject.name);
		UpdatePlayerInfo();
		bool p = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mapCtrl.UpdateAllRedPoint(p);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mapChatUICtrl.SetTextActive(p1: false);
			MapChangeUI(m_currPipeLineCtx.m_isInitPipeLine || !CheckCurStateValid());
			m_mapCtrl.OnEnterWorldUIStateEnd();
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.WorldMazeChange) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.StrangeAndMapChange))
		{
			MapChangeUI(p1: true);
		}
		UpdateBtntate();
		if (!m_currPipeLineCtx.m_isTaskResume && !m_currPipeLineCtx.m_isInitPipeLine)
		{
			if (!CampMapTask.IsActive)
			{
				m_mapCtrl.ShowCampTip();
			}
			m_mapCtrl.UpdateUnchartRedPoint();
		}
		m_playerResourceCtrl.UpdatePlayerResource();
		Singleton<EventManager>.Instance._0024BOb(EventID.WorldMap_RunningUpdateView, m_currPipeLineCtx.m_isInitPipeLine);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		m_refreshTime = 60f;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mapCtrl = m_uiCtrlArray[0] as WorldMapUIController;
		InitPaidActivityEntries();
		if (m_mapCtrl != null)
		{
			m_mapCtrl.ActionOnActivityEntryBtnClick = OnActivityIntegrationEntryCb;
		}
		m_playerResourceCtrl = m_uiCtrlArray[1] as PlayerCurrencyUIController;
		if (m_playerResourceCtrl != null)
		{
			m_playerResourceCtrl.InitDefaultCurrencyInfo();
			m_playerResourceCtrl.m_belongTask = this;
		}
		m_mapChatUICtrl = m_uiCtrlArray[2] as WorldMapChatUIController;
		m_mazeCtrl = m_uiCtrlArray[3] as WorldMapMazeUIController;
		if (m_mazeCtrl != null)
		{
			m_mazeCtrl.EventOnSkip += MapMazeUIUIController_EventOnSkip;
			m_mazeCtrl.EventOnPlayerInfo += MapMazeUIUIController_EventOnPlayerInfo;
			m_mazeCtrl.SetBelongUITask(this);
		}
		m_mazeUILayer = m_layerArray[1] as UISceneLayer;
		if (m_mapCtrl != null)
		{
			Singleton<FunctionOpenManager>.Instance.AddTaskToOpenManager(m_mapCtrl.gameObject);
			m_mapCtrl.SetBelongTask(this);
		}
		RegisterEvent();
		RegisterUIEvent();
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_mapCtrl)
		{
			Singleton<FunctionOpenManager>.Instance.DelTaskFromOpenManager(m_mapCtrl.gameObject);
		}
		if (m_mazeCtrl != null)
		{
			m_mazeCtrl.EventOnSkip -= MapMazeUIUIController_EventOnSkip;
			m_mazeCtrl.EventOnPlayerInfo -= MapMazeUIUIController_EventOnPlayerInfo;
		}
		if ((bool)m_playerResourceCtrl)
		{
			m_playerResourceCtrl.EventOnEnergyTip -= OnEnergyTipCb;
		}
		base.ClearAllContextAndRes();
	}

	protected void UpdateBtntate()
	{
		m_mapCtrl.UpdateChangeBtn(m_playerContext.GamePlayer._0024mED() == 1);
		m_mapCtrl.UpdateArrowState();
		m_mapCtrl.UpdateEraState();
		m_mapCtrl.UpdateHomeBtn();
		m_mapCtrl.UpdateArenaBtnState();
		m_mapCtrl.UpdateBagBtnState();
		m_mapCtrl.m_goSprintEntry.SetActiveSafely(p2: false);
		UpdateActivityBtn();
		m_mapCtrl.ShowSurveyButton(GetCurrentSurveyId());
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.OnRefreshUIState();
			int p = 0;
			if (m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_SpringFestival, out p) && OperateActivityUIUtil.IsActivityOpen(OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SpringFestival)))
			{
				m_mapCtrl.m_goSprintEntry.SetActiveSafely(p2: true);
			}
		}
	}

	public void UpdateActivityBtn()
	{
		m_mapCtrl.UpdatePriviledgeBtnState();
		m_mapCtrl.UpdateActivtyCampBtnState();
		m_mapCtrl.UpdateXuanYuanJianBtnState();
		m_mapCtrl.UpdateBattlePassBtnState();
		m_mapCtrl.UpdateXuanYuanSwordBtnState();
		m_mapCtrl.UpdateBuddhaBtnState();
		m_mapCtrl.UpdateFreshLevelBtnState();
		m_mapCtrl.UpdateQuShuiLiuShangBtnState();
		m_mapCtrl.UpdateLostRewardRetrievalButton();
		m_mapCtrl.UpdateSpeedUpBtnState();
		m_mapCtrl.UpdateGoldWeaponBtnState();
		m_mapCtrl.Update3cPreHeatBtnState();
		m_mapCtrl.UpdateShortCutBtn();
		m_mapCtrl.UpdateFestivalState();
		m_mapCtrl.UpdateDouJiangBtnState();
		m_mapCtrl.UpdateSBSectBtnState();
		m_mapCtrl.UpdateYunShanActivityBtnState();
		m_mapCtrl.UpdateXunTianJiBtnState();
		m_mapCtrl.UpdateQuHaiBtnState();
		m_mapCtrl.UpdateSouShenPvPBtnState();
		m_mapCtrl.UpdateSouShenActivityBtnState();
		m_mapCtrl.UpdateShenQueBtnState();
		m_mapCtrl.UpdateXiYouBtnState();
		m_mapCtrl.UpdateYunNiActivityBtnState();
		m_mapCtrl.UpdateJiuRuCompanionActivityBtnState();
		m_mapCtrl.UpdateRiftReviewBtnState();
		m_mapCtrl.UpdateFaBaoLimitOpenBtn();
		m_mapCtrl.UpdateDianCangUnrealSeaBtnState();
		m_mapCtrl.UpdateActivityIntegrationEntryBtnState();
		m_mapCtrl.UpdateDoubleRechargeBtnState();
		m_mapCtrl.UpdateDelegateMissionBtnState();
		m_mapCtrl.UpdateHeroBtnState();
		m_mapCtrl.UpdateShenYunBtnState();
		m_mapCtrl.UpdateBotGameAssistButton();
	}

	public void ShowUIState(WorldUIShowState p1, Action<UIProcess, bool> p2 = null, bool p3 = true, bool p4 = true, bool p5 = false)
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack || State != TaskState.Running)
		{
			return;
		}
		if (p1 == WorldUIShowState.WorldMap || p1 == WorldUIShowState.WorldMapIn || p1 == WorldUIShowState.WorldMapOut)
		{
			m_mapCtrl.OnWorldUIOpenTip();
			m_curShowState = WorldUIShowState.WorldMap;
		}
		else
		{
			m_curShowState = WorldUIShowState.Camp;
		}
		PlayUIProcess(m_mapCtrl.CreateWorldShowState(p1, p5, p3), p4, (UIProcess arg, bool arg2) =>
		{
			m_mapCtrl.OnEnterWorldUIStateEnd();
			if (p2 != null)
			{
				p2(arg, arg2);
			}
		});
	}

	public void SetMapUIActive(MapUIActiveType p1, bool p2)
	{
		if (p2)
		{
			if (m_activeTypes.Contains(p1))
			{
				m_activeTypes.Remove(p1);
			}
		}
		else if (!m_activeTypes.Contains(p1))
		{
			m_activeTypes.Add(p1);
		}
		m_mapCtrl.m_mapRoot.SetActiveSafely(m_activeTypes.Count == 0);
	}

	public void RefreshWithFunctionOpen()
	{
		Singleton<FunctionOpenManager>.Instance.RefreshUI(m_mapCtrl.gameObject.name);
		m_mapCtrl.UpdateArrowState();
	}

	public void MapChangeUI(bool p1 = false)
	{
		if (CurMapConf.Type == WorldMapType.WorldMapType_Maze || CurMapConf.Type == WorldMapType.WorldMapType_Maze2)
		{
			ShowMazeUI(CurMapConf.ID);
			return;
		}
		ReturnToWorldMapUI();
		if (p1)
		{
			ShowUIState(WorldMapTask.IsActive ? WorldUIShowState.WorldMap : WorldUIShowState.Camp);
		}
	}

	private bool CheckCurStateValid()
	{
		if (m_curShowState == WorldUIShowState.Camp && !CampMapTask.IsActive)
		{
			return false;
		}
		if (m_curShowState == WorldUIShowState.WorldMap && (!WorldMapTask.IsActive || m_mapCtrl.WorldUIShowState == WorldUIShowState.WorldMapOut))
		{
			return false;
		}
		return true;
	}

	public void UpdateActiveEvent()
	{
		m_mapCtrl.UpdateWayPointEvent();
		if (CurMapConf.Type == WorldMapType.WorldMapType_Maze || CurMapConf.Type == WorldMapType.WorldMapType_Maze2)
		{
			m_mazeCtrl.UpdateView(CurMapConf.ID);
		}
	}

	public void OnRandomEvtChange()
	{
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ADVEVENT, AdventureEventSweepUtils.UsedRandomEventCnt());
		if (null != m_mapCtrl)
		{
			m_mapCtrl.UpdateAdventureEvtList();
		}
	}

	public void ShowEventTip(int p1, Action p2 = null)
	{
		m_mapCtrl.ShowNewEvent(p1, p2);
	}

	public void ShowCampOpeUnlockEventTip(int p1, Action p2 = null)
	{
		m_mapCtrl.ShowUnlockCampOpe(p1, p2);
	}

	protected void ReturnToWorldMapUI()
	{
		if (m_mazeUILayer != null && m_mazeUILayer.State == SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PopLayer(m_mazeUILayer);
		}
		if (MainLayer != null && MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
	}

	public void ShowOrHideMazeUI(bool p1)
	{
		if (m_mazeUILayer != null && m_mazeCtrl != null)
		{
			m_mazeCtrl.ShowOrHidePanel(p1);
		}
	}

	protected void ShowMazeUI(int p1)
	{
		PopMainLayer();
		if (m_mazeUILayer != null && m_mazeUILayer.State != SceneLayerBase.LayerState.InStack)
		{
			PlayUIProcess(m_mazeCtrl.CreateShowUIProcess(p1));
			SceneManager.Instance.PushLayer(m_mazeUILayer);
		}
		m_mazeCtrl.UpdateView(p1);
	}

	public void ShowOrHideMazeStarangeUI(bool p1)
	{
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024wob(EventID.Player_OnLevelUp, OnPlayerLevelUp);
		Singleton<EventManager>.Instance._0024wob(EventID.WorldMap_OnHeroChg, UpdatePlayerInfo);
		Singleton<EventManager>.Instance._0024wob(EventID.WorldMap_OnRedPointChg, RefreshAllRedPoint);
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024zpd(RedPointOfMissionCompleteWait);
			m_playerContext.GamePlayer._0024qPd(OnCliqueMissionUnlock);
			m_playerContext.EventOnReceiveChatMsg += RedPointOfChatMessage;
			m_playerContext.EventOnMailsChangedNtf += RefreshAllRedPoint;
			m_playerContext.EventOnFriendGetSocialRelationAck += RefreshAllRedPoint;
			m_playerContext.EventOnFriendReceivedReputationNtf += OnFriendReceivedReputationNtf;
			m_playerContext.GamePlayer._0024hPd(OnWayPointEventUnLock);
			m_playerContext.GamePlayer._0024xWd(OnCampOpeUnLock);
			m_playerContext.EventOnCampsiteDialog += OnCampsiteDialogRes;
			m_playerContext.EventOnChangeSurvey += OnSurveyChange;
			m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
			m_playerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
			m_playerContext.EventOnGiftStoreBuyItemBaseNtf += OnGiftStoreBuyNtf;
			m_playerContext.GamePlayer._0024vPd(OnDivineWeaponSkillLevelChange);
			m_playerContext.EventOnAddNewOperationalActivityNtf += OnAddNewOperationalActivity;
			m_playerContext.EventOnOperationalActivityUpdateNtf += OnUpdateOperationalActivity;
			m_playerContext.GamePlayer._0024sPd(OnRemoveOperationalActivity);
		}
		m_playerResourceCtrl.EventOnEnergyTip += OnEnergyTipCb;
	}

	private void RegisterUIEvent()
	{
		m_mapCtrl.SetButtonClickListener("m_dailyTaskButton", OnShowDailyTaskPanel);
		m_mapCtrl.SetButtonClickListener("m_rankingListButton", OnShowRankingListPanel);
		m_mapCtrl.SetButtonClickListener("m_operateActivityButton", OnShowOperateActivityPanel);
		m_mapCtrl.SetButtonClickListener("m_backFlowButton", OnShowBackFlowPanel);
		m_mapCtrl.SetButtonClickListener("m_longTimeBackFlowButton", OnShowLongTimeBackFlowPanel);
		m_mapCtrl.SetButtonClickListener("m_chasmButton", OnShowChasmPanel);
		m_mapCtrl.SetButtonClickListener("m_webInfoButton", OnShowWebInfo);
		m_mapCtrl.SetButtonClickListener("m_guildButton", OnShowGuildPanel);
		m_mapCtrl.SetButtonClickListener("m_guildDynamicSaoBtn", OnGuildDynamicSaoDang);
		m_mapCtrl.SetButtonClickListener("m_chatButton", OnShowChatPanel);
		m_mapCtrl.SetButtonClickListener("m_surveyButton", OnShowSurvey);
		m_mapCtrl.SetButtonClickListener("m_priviledgeButton", OnShowPriviledge);
		m_mapCtrl.SetButtonClickListener("m_xianjianButton", OnQianNv);
		m_mapCtrl.SetButtonClickListener("m_xuanyuanjianButton", OnShowXuanYuanJianActivity);
		m_mapCtrl.SetButtonClickListener("m_battlePassButton", OnShowBattlePass);
		m_mapCtrl.SetButtonClickListener("m_xuanYuanSwordButton", OnShowXuanYuanSword);
		m_mapCtrl.SetButtonClickListener("m_buddhaButton", OnShowBuddha);
		m_mapCtrl.SetButtonClickListener("m_freshLevelButton", OnShowFreshLevel);
		m_mapCtrl.SetButtonClickListener("m_goldweaponButton", OnShowGoldWeapon);
		m_mapCtrl.SetButtonClickListener("m_resetButton", OnResetCamera);
		m_mapCtrl.SetButtonClickListener("m_arrowButton", OnArrowButtonCb);
		m_mapCtrl.SetButtonClickListener("m_playerHeadButton", OnPlayerInfoButtonCb);
		m_mapCtrl.SetButtonClickListener("m_yuanShanActivityButton", OnYunShanActivity);
		m_mapCtrl.SetButtonClickListener("m_souShenActivityButton", OnSouShenActivity);
		m_mapCtrl.SetButtonClickListener("m_yunNiButton", OnYunNiActivity);
		m_mapCtrl.SetButtonClickListener("m_curScenarioButton", OnCurScenarioCb);
		m_mapCtrl.SetButtonClickListener("m_jiuRuCompanionButton", OnJiuruCompanionActivity);
		m_mapCtrl.SetButtonClickListener("m_btn_hero", CharacterButtonCb);
		m_mapCtrl.SetButtonClickListener("m_btn_bag", BagButtonCb);
		m_mapCtrl.SetButtonClickListener("m_btn_summon", SelectCardCb);
		m_mapCtrl.SetButtonClickListener("m_btn_store", OnStoreCb);
		m_mapCtrl.SetButtonClickListener("m_btn_destiny", OnDestinyCb);
		m_mapCtrl.SetButtonClickListener("m_btn_shz", DelegateCb);
		m_mapCtrl.SetButtonClickListener("m_btn_compose", ComposeCb);
		m_mapCtrl.SetButtonClickListener("m_timeRiftBtn", TransferCb);
		m_mapCtrl.SetButtonClickListener("m_unchartedBtn", OnUnchartedCb);
		m_mapCtrl.SetButtonClickListener("m_advevtBtn", AdvEvtCb);
		m_mapCtrl.SetButtonClickListener("m_mailButton", OnMailCb);
		m_mapCtrl.SetButtonClickListener("m_friendButton", OnFriendCb);
		m_mapCtrl.SetButtonClickListener("m_arenaButton", OnArenaCb);
		m_mapCtrl.SetButtonClickListener("m_activityButton", OnOpenActivityCb);
		m_mapCtrl.SetButtonClickListener("m_testButton", OnOpenSceneCb);
		m_mapCtrl.SetButtonClickListener("m_goWorldMapButton", OnCampCb);
		m_mapCtrl.SetButtonClickListener("m_campButton", OnCampCb);
		m_mapCtrl.SetButtonClickListener("m_diaryButton", OnBookCb);
		m_mapCtrl.SetButtonClickListener("m_changeButton", OnChangeCb);
		m_mapCtrl.SetButtonClickListener("m_customerServiceButton", OnServiceCb);
		m_mapCtrl.SetButtonClickListener("m_jianghuButton", OnJianghuCb);
		m_mapCtrl.SetButtonClickListener("m_speedGrowButton", OnSpeedCb);
		m_mapCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
		m_mapCtrl.SetButtonClickListener("m_battleReportButton", OnBattleReport);
		m_mapCtrl.SetButtonClickListener("m_arrowDownButton", OnLeftDownCb);
		m_mapCtrl.SetButtonClickListener("m_arrowUpButton", OnLeftUpCb);
		m_mapCtrl.SetButtonClickListener("m_homeButton", OnHomeCb);
		m_mapCtrl.SetButtonClickListener("m_huaJingXianLingButton", OnHomeXianLinCb);
		m_mapCtrl.SetButtonClickListener("m_eraButton", OnWorldTimeCb);
		m_mapCtrl.SetButtonClickListener("m_bossChallengeButton", OnNewBossChallengeCb);
		m_mapCtrl.SetButtonClickListener("m_3cPreHeatBtn", OnShow3cPreheat);
		m_mapCtrl.SetButtonClickListener("m_douJiangBtn", OnShowDouJiang);
		m_mapCtrl.SetButtonClickListener("m_qingSheButton", OnQingSheCb);
		m_mapCtrl.SetButtonClickListener("m_TianDiZhanJiButton", OnTianDiZhanJiCb);
		m_mapCtrl.SetButtonClickListener("m_QuShuiLiuShangButton", OnQuShuiLiuShangClicked);
		m_mapCtrl.SetButtonClickListener("m_lostRewardRetrievalButton", OnLostRewardRetrievalClicked);
		m_mapCtrl.SetButtonClickListener("m_dunHuangButton", OnDunHuangClicked);
		m_mapCtrl.SetButtonClickListener("m_sbSectBtn", OnSbSectionClicked);
		m_mapCtrl.SetButtonClickListener("m_xunTianJiBtn", OnShowXunTianJi);
		m_mapCtrl.SetButtonClickListener("m_quHaiJiBtn", OnShowQuHai);
		m_mapCtrl.SetButtonClickListener("m_souShenPvPBtn", OnShowSouShenPvP);
		m_mapCtrl.SetButtonClickListener("m_shenQueBtn", OnShowShenQueGift);
		m_mapCtrl.SetButtonClickListener("m_xiyouBtn", OnShowXiYouStory);
		m_mapCtrl.SetButtonClickListener("m_faBaoLimitOpenButton", OnFaBaoLimitOpenBtnClick);
		m_mapCtrl.SetButtonClickListener("m_dianCangUnrealSeaBtn", OnShowDianCangUnrealSea);
		m_mapCtrl.SetButtonClickListener("m_activityDoubleRechargeBtn", OnActivityDoubleRechargeCb);
		m_mapCtrl.SetButtonClickListener("m_shenYunBtn", OnShowShenYun);
		m_mapCtrl.SetButtonClickListener("m_botGameAssistButton", OnBotGameAssistButtonClick);
		m_mapCtrl.SetButtonClickListener("m_botGameAssistLogBtn", OnBotGameAssistLogBtnClick);
		m_mapCtrl.SetButtonClickListener("m_oldWorldButton", OnOldWorldClick);
	}

	private void UnRegisterEvent()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Player_OnLevelUp, OnPlayerLevelUp);
		Singleton<EventManager>.Instance._0024Yob(EventID.WorldMap_OnHeroChg, UpdatePlayerInfo);
		Singleton<EventManager>.Instance._0024Yob(EventID.WorldMap_OnRedPointChg, RefreshAllRedPoint);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024Zpd(RedPointOfMissionCompleteWait);
			m_playerContext.GamePlayer._0024QPd(OnCliqueMissionUnlock);
			m_playerContext.EventOnReceiveChatMsg -= RedPointOfChatMessage;
			m_playerContext.EventOnMailsChangedNtf -= RefreshAllRedPoint;
			m_playerContext.EventOnFriendGetSocialRelationAck -= RefreshAllRedPoint;
			m_playerContext.EventOnFriendReceivedReputationNtf -= OnFriendReceivedReputationNtf;
			m_playerContext.GamePlayer._0024HPd(OnWayPointEventUnLock);
			m_playerContext.GamePlayer._0024XWd(OnCampOpeUnLock);
			m_playerContext.EventOnCampsiteDialog -= OnCampsiteDialogRes;
			m_playerContext.EventOnChangeSurvey -= OnSurveyChange;
			m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
			m_playerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
			m_playerContext.EventOnGiftStoreBuyItemBaseNtf -= OnGiftStoreBuyNtf;
			m_playerContext.GamePlayer._0024VPd(OnDivineWeaponSkillLevelChange);
			m_playerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOperationalActivity;
			m_playerContext.EventOnOperationalActivityUpdateNtf -= OnUpdateOperationalActivity;
			m_playerContext.GamePlayer._0024SPd(OnRemoveOperationalActivity);
		}
	}

	private void OnPlayerLevelUp()
	{
		UpdatePlayerInfo();
		m_mapCtrl.UpdateArenaBtnState();
		m_mapCtrl.UpdateArrowState();
		m_mapCtrl.UpdateHomeBtn();
	}

	private void OnDailyRefreshNtf()
	{
		Debug.Log("WorldMapUITask.OnDailyRefreshNtf");
		if (m_mapCtrl != null)
		{
			m_mapCtrl.UpdateUnchartRedPoint();
			m_mapCtrl.UpdateAllMultiDropMarks();
		}
	}

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"WorldMapUITask.OnAddNewOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			if (m_mapCtrl != null)
			{
				m_mapCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1 != null && p1._0024Fke() != null && p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"WorldMapUITask.OnUpdateOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			if (m_mapCtrl != null)
			{
				m_mapCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"WorldMapUITask.OnRemoveOperationalActivity, id: {p1._0024eke()}, type: MultiDrop");
			if (m_mapCtrl != null)
			{
				m_mapCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnCliqueMissionUnlock(int p1)
	{
		if (m_mapCtrl != null)
		{
			m_mapCtrl.UpdateUnchartRedPoint();
		}
	}

	protected void OnCampsiteDialogRes(int p1, int p2, int p3, int p4, int p5, List<BagItem> p6)
	{
		RefreshWithFunctionOpen();
		m_mapCtrl.UpdateCampDiaryRedPointAndState();
	}

	private void OnPlayerInfoInitEnd()
	{
		CheckOrderReward();
	}

	private void OnGiftStoreBuyNtf(string p1)
	{
		Debug.Log("OnGiftStoreBuyNtf WorldMap");
		CheckOrderReward();
	}

	private void CheckOrderReward()
	{
		GameDoPay.CheckOrderReward();
	}

	private void RefreshAllRedPoint(int p1)
	{
		m_mapCtrl.UpdateAllRedPoint();
	}

	private void RefreshAllRedPoint()
	{
		m_mapCtrl.UpdateAllRedPoint();
	}

	private void OnFriendReceivedReputationNtf(string p1)
	{
		m_mapCtrl.UpdateFriendRedPoint();
	}

	private void OnWayPointEventUnLock(List<int> p1)
	{
		if (p1.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (int item in p1)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(item);
			if (configDataWayPointEventInfo != null && configDataWayPointEventInfo.EventType == WayPointEventType.WayPointEventType_Branch)
			{
				num = item;
			}
		}
		if (CampMapTask.IsActive && num != 0)
		{
			ShowEventTip(num);
		}
	}

	private void OnCampOpeUnLock(int p1)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p1);
		if (configDataOperationInCamp != null && configDataOperationInCamp.IsHiddenEvent && CampMapTask.IsActive)
		{
			ShowCampOpeUnlockEventTip(p1);
		}
	}

	private void OnDivineWeaponSkillLevelChange(int p1, int p2, int p3)
	{
		if (m_playerContext.GamePlayer._0024snD(p1) is StaticActor staticActor && staticActor._0024vOd()._0024wmd().EnhanceGroupInfoDic.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, out var value) && value.Count > 0)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = value.get_Item(0);
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024Vmd(configDataDivineWeaponEnhanceUnitInfo.ID);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = characterDivineWeaponEnhanceUnitInfo.GetLevelConf(p2);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf2 = characterDivineWeaponEnhanceUnitInfo.GetLevelConf(p3);
			if (characterDivineWeaponEnhanceUnitInfo.Config.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_SkillUnit && levelConf != null && levelConf2 != null)
			{
				ArtifactUpgradeTipUITask.StartUITask(levelConf, levelConf2);
			}
		}
	}

	private void UpdatePlayerInfo()
	{
		m_mapCtrl.UpdatePlayerInfo();
		m_mapCtrl.UpdateWayPointEvent();
		UpdateAskState();
	}

	public void UpdateAskState()
	{
		m_mapCtrl.m_customerServiceButton.SetActiveSafely(CommonUITask.Instance.AskStatus > 0);
	}

	private bool CheckFunctionOpen(GameFunctionType p1, bool p2 = true)
	{
		int p3 = 0;
		bool flag = m_playerContext.GamePlayer._0024dVD(p1, out p3);
		if (!flag & p2)
		{
			CommonUtility.ShoGameFunctionOpenMessage(p1);
		}
		return flag;
	}

	private bool CheckNeedStartCampTimeLine()
	{
		int p = m_playerContext.GamePlayer._0024XmD(CampType.CampType_Normal);
		ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(p);
		if (configDataCampInfo == null)
		{
			configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(1);
		}
		if (configDataCampInfo != null && configDataCampInfo.StartTimeLine > 0 && !m_playerContext.GamePlayer._0024dMD(configDataCampInfo.StartTimeLine))
		{
			return true;
		}
		return false;
	}

	private void RedPointOfMissionCompleteWait(ILBGamePlayerProcessingMissionBase p1)
	{
	}

	private void RedPointOfChatMessage(ChatChannelType p1, ChatInfo p2)
	{
		switch (p1)
		{
		case ChatChannelType.Wisper:
			RedPointOfWisperChatMessage(p2);
			break;
		case ChatChannelType.Guild:
			RedPointOfGuildChatMessage(p2);
			break;
		}
	}

	private void RedPointOfWisperChatMessage(ChatInfo p1)
	{
		if (p1.m_playerInfo.UserId != m_playerContext.GamePlayer._0024qkD())
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		}
	}

	private void RedPointOfGuildChatMessage(ChatInfo p1)
	{
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024lVd(ChatChannelType.Guild));
	}

	private void OnSurveyChange()
	{
		if (m_mapCtrl != null)
		{
			m_mapCtrl.ShowSurveyButton(GetCurrentSurveyId());
		}
	}

	private void RemoveSurvey()
	{
		if (m_mapCtrl != null)
		{
			m_mapCtrl.ShowSurveyButton(0);
		}
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}

	private void InitPaidActivityEntries()
	{
		foreach (List<PaidActivityEntry> paidEntry in m_paidEntries)
		{
			foreach (PaidActivityEntry item in paidEntry)
			{
				if (item != null)
				{
					item.gameObject.SetActiveSafely(p2: false);
					UnityEngine.Object.Destroy(item.gameObject);
				}
			}
		}
		m_paidEntries.Clear();
		if (m_mapCtrl == null)
		{
			return;
		}
		List<PaidActivityEntry> list = new List<PaidActivityEntry>();
		PaidActivityEntry[] componentsInChildren = m_mapCtrl.GetComponentsInChildren<PaidActivityEntry>(includeInactive: true);
		foreach (PaidActivityEntry paidActivityEntry in componentsInChildren)
		{
			if (paidActivityEntry.m_instanceId == 0L)
			{
				list.Add(paidActivityEntry);
			}
		}
		m_paidTemplates = list.ToArray();
		componentsInChildren = m_paidTemplates;
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.SetActiveSafely(p2: false);
			m_paidEntries.Add(new List<PaidActivityEntry>());
		}
		m_paidRefreshTime = 0f;
	}

	private void TickPaidActivityEntries()
	{
		if (State == TaskState.Running && m_paidTemplates != null)
		{
			m_paidRefreshTime -= Time.deltaTime;
			if (!(m_paidRefreshTime > 0f))
			{
				m_paidRefreshTime = 1f;
				RefreshPaidActivityEntries();
			}
		}
	}

	private void RefreshPaidActivityEntries()
	{
		if (GameStaticVar.gamePlayer == null)
		{
			return;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		for (int i = 0; i < m_paidTemplates.Length; i++)
		{
			PaidActivityEntry paidActivityEntry = m_paidTemplates[i];
			List<PaidActivityEntry> entries = m_paidEntries.get_Item(i);
			m_paidActivities.Clear();
			foreach (ILBOperationalActivityBase item in GameStaticVar.gamePlayer._0024vZD())
			{
				if (paidActivityEntry.Matches(item) && OperateActivityUIUtil.IsActivityOpen(item) && item._0024ike(currServerTime) && item._0024Fke().ShowPlayerLevel <= GameStaticVar.gamePlayer._0024wjD() && (item._0024fke() != OperationalActivityType.OperationalActivityType_SelectWishJewelry || WishJewelryUIUtil.IsFuncOpen(p1: false, item._0024eke())) && (item._0024fke() != OperationalActivityType.OperationalActivityType_EnchantmentScrollSelect || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EnchantmentScrollSelect, p2: false)))
				{
					m_paidActivities.Add(item);
				}
			}
			m_paidActivities.Sort(ComparePaidActivities);
			int j;
			for (j = entries.Count - 1; j >= 0; j--)
			{
				if (!m_paidActivities.Exists((ILBOperationalActivityBase p1) => p1._0024Eke() == entries.get_Item(j).m_instanceId))
				{
					entries.get_Item(j).gameObject.SetActiveSafely(p2: false);
					UnityEngine.Object.Destroy(entries.get_Item(j).gameObject);
					entries.RemoveAt(j);
				}
			}
			for (int num = 0; num < m_paidActivities.Count; num++)
			{
				ILBOperationalActivityBase activity = m_paidActivities.get_Item(num);
				PaidActivityEntry paidActivityEntry2 = entries.Find((PaidActivityEntry p1) => p1.m_instanceId == activity._0024Eke());
				if (paidActivityEntry2 == null)
				{
					paidActivityEntry2 = UnityEngine.Object.Instantiate(paidActivityEntry, paidActivityEntry.transform.parent);
					paidActivityEntry2.name = paidActivityEntry.name + "_" + activity._0024Eke();
					paidActivityEntry2.Initialize(activity._0024Eke(), OnPaidActivityClicked);
					entries.Add(paidActivityEntry2);
				}
				paidActivityEntry2.m_showRedPoint = paidActivityEntry.m_showRedPoint;
				paidActivityEntry2.RefreshView(activity, currServerTime);
				paidActivityEntry2.transform.SetSiblingIndex(paidActivityEntry.transform.GetSiblingIndex() + num + 1);
				paidActivityEntry2.gameObject.SetActiveSafely(p2: true);
			}
		}
	}

	private static int ComparePaidActivities(ILBOperationalActivityBase p1, ILBOperationalActivityBase p2)
	{
		int num = p1._0024hke().CompareTo(p2._0024hke());
		if (num == 0)
		{
			return p1._0024Eke().CompareTo(p2._0024Eke());
		}
		return num;
	}

	private void OnPaidActivityClicked(ulong p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
		else
		{
			OperateActivityUIUtil.OpenPaidActivity(iLBOperationalActivityBase._0024eke(), CurrentIntent, null, (iLBOperationalActivityBase._0024fke() == OperationalActivityType.OperationalActivityType_FateTurntableActivity) ? null : new Action(Pause), p1);
		}
	}

	public void StartShowFadeOutLoadingFadeIn(Action p1, FadeStyle p2 = FadeStyle.Black)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p1, p2);
	}

	public void HideFadeOutLoadingFadeIn()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
	}

	private void OnShowSurvey(UIControllerBase p1)
	{
		if (!Singleton<SDKProxy>.Instance.IsInit)
		{
			return;
		}
		int currentSurveyId = GetCurrentSurveyId();
		if (currentSurveyId > 0)
		{
			Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
			Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
			Singleton<EventManager>.Instance._0024Wob<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
			Singleton<EventManager>.Instance._0024Wob<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
			Singleton<SDKProxy>.Instance.WebInvestigation(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_WebSurveyIdWorld));
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
			{
				projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_Survey, currentSurveyId);
			}
		}
	}

	private int GetCurrentSurveyId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024cDD() == null)
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024cDD().Id;
	}

	private void OnShowPriviledge(UIControllerBase p1)
	{
		PriviledgeShortCutUITask.StartTask();
	}

	private void OnQianNv(UIControllerBase p1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
		if (activityInfo != null)
		{
			CommonUITask.Instance.EnterActivityCamp(activityInfo._0024eke());
		}
	}

	private void OnShowCampActivity(UIControllerBase p1)
	{
		CommonUITask.Instance.FirstEnterXianJianCamp();
	}

	private void OnShowXuanYuanJianActivity(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask_V2.StartUITask(210502, m_currIntent);
		}
	}

	private void OnShowGoldWeapon(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask_V2.StartUITask(210710, m_currIntent);
		}
	}

	private void OnShow3cPreheat(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask_3CPreHeat.StartUITask(222012, m_currIntent);
		}
	}

	private void OnShowDouJiang(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask_V2.StartUITask(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DouJiangYuReActivityId), m_currIntent);
		}
	}

	private void OnShowShenYun(UIControllerBase p1)
	{
		JianghuCollectLimitInfoTipUITask.StartUITask();
	}

	private void OnShowXunTianJi(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask.StartUITask(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_XunTianJiActivityId), 0, m_currIntent);
		}
	}

	private void OnShowQuHai(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask.StartUITask(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_QuHaiActivityId), 0, m_currIntent);
		}
	}

	private void OnShowDianCangUnrealSea(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			ULRCollectActivityUITask.StartUITaskByActivityId(ULRCollectActivityUITask.GetCurActivityId(), m_currIntent);
		}
	}

	private void OnShowSouShenPvP(UIControllerBase p1)
	{
		if (SouShenPvPUITask.IsPvPFuncOpen())
		{
			SouShenPvPUITask.StartUITask(m_currIntent);
		}
	}

	private void OnShowShenQueGift(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_NewPlayerLimitGift) || !NewPlayerGiftUITask.NeedShowForCurrentUser())
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			NewPlayerGiftUITask.StartUITask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(NewPlayerGiftUITask));
			});
		});
	}

	private void OnShowXiYouStory(UIControllerBase p1)
	{
		if (!XiYouUtils.IsActivityEnd(p1: true))
		{
			XiYouUtils.EnterXiYouEntry(CurrentIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(XiYouEntryUITask));
				Pause();
			});
		}
	}

	private void OnRiftReviewCb(UIControllerBase p1)
	{
		if (!RiftReviewUtils.IsActivityOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			RiftReviewUITask.StartUITask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(RiftReviewUITask));
			});
		});
	}

	private void OnFaBaoLimitOpenBtnClick(UIControllerBase p1)
	{
		if (GameStaticVar.gamePlayer._0024hTD().Any())
		{
			FaBaoLimitOpenTipsUITask.StartUiTask();
		}
	}

	private void OnBotGameAssistButtonClick(UIControllerBase p1)
	{
		if (!BotGameAssistUIUtil.IsFuncOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			BotGameAssistMainUITask.StartUITask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(BotGameAssistMainUITask));
				Pause();
			});
		});
	}

	private void OnBotGameAssistLogBtnClick(UIControllerBase p1)
	{
		BotGameAssistLogUITask.StartTask(null, (bool flag) =>
		{
			if (flag)
			{
				m_mapCtrl.UpdateBotGameAssistLogRedPoint(p1: true);
			}
		});
	}

	private void OnShowBattlePass(UIControllerBase p1)
	{
		BattlePassUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnShowXuanYuanSword(UIControllerBase p1)
	{
		if (XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			Action p2 = () =>
			{
				XuanYuanSwordMainUITask.StartUITask(m_currIntent, p2: true);
			};
			LoadingUITask.StartLoadingUITask(LoadingType.Normal, p2);
		}
	}

	private void OnYunShanActivity(UIControllerBase p1)
	{
		if (YunShanBigMapUIUtil.IsYunShanOpen(p1: true))
		{
			YunShanBigMapUIUtil.EnterYunShanActivity(m_currIntent);
		}
	}

	private void OnSouShenActivity(UIControllerBase p1)
	{
		if (SouShenUIUtility.IsSouShenOpen(p1: true))
		{
			SouShenUIUtility.EnterSouShenMap(m_currIntent, Pause);
		}
	}

	private void OnYunNiActivity(UIControllerBase p1)
	{
		int activityId = MoziRoadUtils.GetActivityId(MoziType.MoziType_YunNi);
		if (activityId != 0 && MoziRoadUtils.IsActivityOpen(activityId))
		{
			MoziRoadUITask.EnterMoziRoad(m_currIntent, Pause, MoziRoadUITask.StartUIType.Default, activityId);
			Pause();
		}
	}

	private void OnJiuruCompanionActivity(UIControllerBase p1)
	{
		if (JiuRuCompanionUtils.IsOpen(p1: true))
		{
			JiuRuCompanionUITask.StartUITask(m_currIntent);
			Pause();
		}
	}

	private void OnShowBuddha(UIControllerBase p1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_Buddha);
		if (!BuddhaUIUtil.CanOpen() || !OperateActivityUIUtil.IsValidActivity(activityInfo))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			BuddhaUITask.StartTaskFromActivity(activityInfo._0024eke(), m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(BuddhaUITask));
			});
		});
	}

	private void OnShowFreshLevel(UIControllerBase p1)
	{
		if (!FreshLevelActivityUITask.IsFreshLevelActivityOpen4Worldmap(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			FreshLevelActivityUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(FreshLevelActivityUITask));
			});
		});
	}

	private void OnSuccessSurvey(string p1)
	{
		Debug.Log("[Survey: Success!]");
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int currentSurveyId = GetCurrentSurveyId();
		obj.SendGetSurveyRewardReq(currentSurveyId);
		m_mapCtrl.ShowSurveyButton(0);
	}

	private void OnFailSurvey(string p1)
	{
		Debug.Log("[Survey: Fail!]" + p1);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024zob<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		m_mapCtrl.ShowSurveyButton(GetCurrentSurveyId());
	}

	private void OnShowDailyTaskPanel(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_DailyMission))
		{
			MissionUITask.StartUITask(m_currIntent, MissionType.MissionType_DailyMission, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(MissionUITask));
			});
		}
	}

	private void OnShowRankingListPanel(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_RankList))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			RankingListUITask.StartTask(RankingListType.RankingListType_ChampionChar, m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(RankingListUITask));
			});
		});
	}

	private void OnShowOperateActivityPanel(UIControllerBase p1)
	{
		OperateActivityUITask.StartTask(m_currIntent, null, () =>
		{
			UITask_OnLoadAllResCompleted(typeof(OperateActivityUITask));
		});
	}

	private void OnShowBackFlowPanel(UIControllerBase p1)
	{
		if (OperateBackFlowUtil.CheckGMTClose())
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OperateBackFlowUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(OperateBackFlowUITask));
			});
		});
	}

	private void OnShowLongTimeBackFlowPanel(UIControllerBase p1)
	{
		if (OperateBackFlowUtil.CheckGMTClose())
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			OperateLongTimeBackFlowUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(OperateLongTimeBackFlowUITask));
			});
		});
	}

	private void OnShowChasmPanel(UIControllerBase p1)
	{
		if (!ChasmUIUtil.CanOpen())
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			ChasmUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(ChasmUITask));
			});
		});
	}

	private void OnShowWebInfo(UIControllerBase p1)
	{
		WebInfoUIUtil.SetRedPoint();
		m_mapCtrl.UpdateWebInfoBtn();
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent();
		windowJumpIntent.PushParam("userInfo");
		WindowJump.JumpTo(WindowJump.JumpType.WebAction, windowJumpIntent);
	}

	public void UpdateWebInfoBtn()
	{
		m_mapCtrl.UpdateWebInfoBtn();
	}

	private void OnShowGuildPanel(UIControllerBase p1)
	{
		if (!GuildUITask.CanOpenGuildPage())
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			GuildUITask.StartTask(GuildPipelineMask.UpdateLayer, m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(GuildUITask));
			});
		});
	}

	private void OnGuildDynamicSaoDang(UIControllerBase p1)
	{
		if (GuildUITask.CanOpenGuildPage())
		{
			GuildUITask.SendOneAssistMsg(GuildUIRedPoint.UpdateDynamic);
		}
	}

	private void OnShowChatPanel(UIControllerBase p1)
	{
		ChatUITask.StartTask();
	}

	private void OnResetCamera(UIControllerBase p1)
	{
		if (WorldMapTask.Instance() != null)
		{
			WorldMapTask.Instance().ResetCamera();
		}
	}

	private void OnArrowButtonCb(UIControllerBase p1)
	{
	}

	private void OnPlayerInfoButtonCb(UIControllerBase p1)
	{
		PlayerInfoUITask.StartTask(m_currIntent);
		Pause();
	}

	private void CharacterButtonCb(UIControllerBase p1)
	{
		StartCharacterUITask();
	}

	private void BagButtonCb(UIControllerBase p1)
	{
		SatrtBagUITask();
	}

	private void TransferCb(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_Rift))
		{
			StartRiftUITask();
		}
	}

	private void DelegateCb(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_DelegateMission))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Menu_ShanHeZhiWindow_Show");
			StartDelegateUITask();
		}
	}

	private void OnUnchartedCb(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionOpen(m_mapCtrl.m_unchartedBtn.gameObject))
		{
			StartUnchartedUITask();
		}
	}

	private void AdvEvtCb(UIControllerBase p1)
	{
		if (!OldWorldClassicUtil.OldWorldClassicOpen)
		{
			ShowAdventureEvtList();
		}
	}

	private void SelectCardCb(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterSelect))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Menu_ZhaoHuanWindow_Show");
			StartSelectCardUITask();
		}
	}

	private void OnEnergyTipCb()
	{
		EnergyDescUITask.StartTask();
	}

	private void OnCurScenarioCb(UIControllerBase p1)
	{
		int num = m_playerContext.GamePlayer._0024MED();
		m_playerContext.GamePlayer._0024NED();
		bool flag = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId1));
		bool flag2 = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId2));
		bool flag3 = m_playerContext.GamePlayer._0024eMD(30);
		bool flag4 = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId1));
		bool flag5 = m_playerContext.GamePlayer._0024fXD(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId2));
		if (WorldMapTask.Instance() == null)
		{
			return;
		}
		if (num <= 0)
		{
			if (!flag || !flag2)
			{
				CurScenarioInternal(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MirrorWayPointId));
			}
			else if (flag3 && (!flag4 || !flag5))
			{
				CurScenarioInternal(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_Mirror2WayPointId));
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_EventReviewTip4);
			}
		}
		else
		{
			CurScenarioInternal(num);
		}
	}

	private void CurScenarioInternal(int p1)
	{
		WayPointInfo p2 = m_playerContext.GamePlayer._0024eXD(p1);
		if (WorldMapUtil.GetWorldMapIdByWayPointId(p1) == CurMapId)
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.WolrdMap_OnRoadPointClick, p2);
			return;
		}
		int worldMapIdByWayPointId = WorldMapUtil.GetWorldMapIdByWayPointId(p1);
		WorldMapTask.Instance().ChangeWorldMap(worldMapIdByWayPointId, WorldMapPipeType.MapChange, p1);
	}

	private void OnMailCb(UIControllerBase p1)
	{
		StartMailUITask();
	}

	private void OnFriendCb(UIControllerBase p1)
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Friend))
		{
			StartFriendUITask();
		}
	}

	private void OnBookCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_Diary))
		{
			return;
		}
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BambooRoom, p2: false) || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShareBook, p2: false) || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_YiJianLu, p2: false))
		{
			StartShowFadeOutLoadingFadeIn(() =>
			{
				CampBookUITask.StartUITask(m_currIntent, GameFunctionType.GameFunctionType_None, () =>
				{
					UITask_OnLoadAllResCompleted(typeof(CampBookUITask));
				});
			});
		}
		else
		{
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Memory))
			{
				return;
			}
			StartShowFadeOutLoadingFadeIn(() =>
			{
				CampDiaryUITask.StartUITask(m_currIntent, DiaryUIMode.Chapter, () =>
				{
					CampBookUITask.StartUITask(m_currIntent, GameFunctionType.GameFunctionType_Diary);
					UITask_OnLoadAllResCompleted(typeof(CampDiaryUITask));
				});
			});
		}
	}

	private void OnChangeCb(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BambooRoom) && WorldMapTask.Instance() != null && WorldMapTask.Instance().State == TaskState.Running)
		{
			WorldMapTask.Instance().WorldAndGhostChange();
		}
	}

	private void OnArenaCb(UIControllerBase p1)
	{
		if (PeakArenaUtils.IsFuncOpen(p1: false))
		{
			ArenaEntryUITask.StartTask(m_currIntent);
		}
		else
		{
			if (!ArenaHelper._0024Neb())
			{
				return;
			}
			StartShowFadeOutLoadingFadeIn(() =>
			{
				ArenaUITask.StartUITask(ArenaPanelType.ArenaMain, () =>
				{
					UITask_OnLoadAllResCompleted(typeof(ArenaUITask));
				}, m_currIntent);
			});
		}
	}

	private void OnOpenActivityCb(UIControllerBase p1)
	{
		if (m_playerContext.GamePlayer._0024sYD())
		{
			CommonUtility.ShowErrorCodeStringInfo(4608);
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			FreshActivityUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(FreshActivityUITask));
			});
		});
	}

	private void OnOpenSceneCb(UIControllerBase p1)
	{
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_QConfirmToOpenOpeningAnimation), () =>
		{
			WorldMapTask.StopTask();
			CampMapTask.StopTask();
			TeamCampSceneTask.StopTask();
			CaveRaidSceneTask.StopTask();
			XuanYuanSwordMainSceneTask.StopTask();
			Singleton<OpenSceneCreator>.Instance.EnterOpenScene(0);
		}, null);
	}

	private void OnJianghuCb(UIControllerBase p1)
	{
		if (JianghuPracticeMainUITask.StartUITask(m_currIntent) != null)
		{
			Pause();
		}
	}

	private void OnServiceCb(UIControllerBase p1)
	{
		Debug.LogWarning("SDKProxy  CallCustomServiceWeb  start ");
		Singleton<SDKProxy>.Instance.CallCustomServiceWeb();
	}

	private void OnCampCb(UIControllerBase p1)
	{
		if (CampMapTask.IsActive)
		{
			if (CampMapTask.Instance.CheckCanLeaveCamp() && CheckFunctionOpen(GameFunctionType.GameFunctionType_CampToWorldMap))
			{
				CommonUITask.Instance.EnterWorldMap();
			}
		}
		else
		{
			CommonUITask.Instance.EnterCamp();
		}
	}

	private void OnDestinyCb(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_CharacterStargazingUI))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Menu_LieXingWindow_Show");
			ShowDestinyUI();
		}
	}

	public void ShowDestinyUI()
	{
		StartShowFadeOutLoadingFadeIn(() =>
		{
			DestinyUITask.StartUITask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(DestinyUITask));
			});
		});
	}

	private void OnStoreCb(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_FixedStore))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Menu_JiaoYiWindow_Show");
			ShowStoreUI();
		}
	}

	public void ShowStoreUI()
	{
		StartShowFadeOutLoadingFadeIn(() =>
		{
			StoreId p = StoreId.StoreId_OldWorldClassic;
			if (StoreUITask.IsStoreUnlock(StoreId.StoreId_RechargeActivity))
			{
				p = StoreId.StoreId_RechargeActivity;
			}
			else
			{
				FixedStore fixedStore = m_playerContext.GamePlayer._0024fvD(28);
				if (fixedStore != null)
				{
					foreach (FixedStoreItem item in fixedStore._0024qIb())
					{
						if (StoreGoldPanel.IsShouldShow(item) && !item._0024cIb())
						{
							p = StoreId.StoreId_SpGift;
							break;
						}
					}
				}
			}
			StoreUITask.StartUITask(p, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(StoreUITask));
			}, m_currIntent);
		});
	}

	private void ComposeCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_ItemDecompose))
		{
			return;
		}
		AudioPlayUtility.PlaySoundIndependently("UI_Menu_WangDingWindow_Show");
		StartShowFadeOutLoadingFadeIn(() =>
		{
			ComposeUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(ComposeUITask));
			});
		});
	}

	public void ShowChatContent(ChatInfo p1, ChatChannelType p2)
	{
		if ((bool)m_mapChatUICtrl && State == TaskState.Running)
		{
			m_mapChatUICtrl.AddChatMsg(p1, p2);
		}
	}

	public void ShowAdventureEvtList()
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapEvent))
		{
			m_mapCtrl.ShowAdventureEvtList();
		}
	}

	public void OnQingSheCb(UIControllerBase p1)
	{
		if (GreenSnakeUtils.IsActivityEnd(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			GreenSnakeEntryUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(GreenSnakeEntryUITask));
			});
		});
	}

	public void OnTianDiZhanJiCb(UIControllerBase p1)
	{
		if (!TianDiZhanJiUtils.IsActivityOpen() || !TianDiZhanJiUtils.IsFuncOpen())
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			TianDiZhanJiUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(TianDiZhanJiUITask));
			});
		});
	}

	public void OnQuShuiLiuShangClicked(UIControllerBase p1)
	{
		if (!QuShuiLiuShangUIHelper.CheckOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			QuShuiLiuShangUITask.StartUITask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(QuShuiLiuShangUITask));
			});
		});
	}

	private void OnLostRewardRetrievalClicked(UIControllerBase p1)
	{
		if (!LostRewardRetrievalUITask.CanRetrieval(out var p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			m_mapCtrl.UpdateLostRewardRetrievalButton();
		}
		else
		{
			LostRewardRetrievalUITask.StartUITask(CurrentIntent);
		}
	}

	public void OnDunHuangClicked(UIControllerBase p1)
	{
		if (!DunHuangHelper.IsActivityOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			DunHuangMainUITask.StartUITask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(DunHuangMainUITask));
			});
		});
	}

	public void OnSbSectionClicked(UIControllerBase p1)
	{
		if (SBSectHomeUIUtil.CheckFunctionIsOff(GameFunctionType.GameFunctionType_SelfBuildSect))
		{
			return;
		}
		SBSectHomeUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnActivityIntegrationEntryCb()
	{
		OperateActivityUIUtil.JumpToActivityIntegrationEntry(GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault(), CurrentIntent, Pause);
	}

	private void OnActivityDoubleRechargeCb(UIControllerBase p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024vZD().LastOrDefault((ILBOperationalActivityBase iLBOperationalActivityBase2) => iLBOperationalActivityBase2._0024Fke().ActivityClientType == OperationalActivityType.OperationalActivityType_DoubleRecharge);
		if (iLBOperationalActivityBase == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
		else if (OperateActivityUIUtil.OperateActivityJump(iLBOperationalActivityBase, iLBOperationalActivityBase._0024Fke().OperationalActivityParms.get_Item(0), CurrentIntent))
		{
			GameStaticVar.gamePlayer._0024ZaD(GameFunctionType.GameFunctionType_DoubleRechargeEntry);
		}
	}

	private void MapMazeUIUIController_EventOnSkip(int p1)
	{
		if (WorldMapTask.Instance() != null)
		{
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
			int p2 = ((configDataWorldMapInfo.ReturnWorldMapId == 0) ? 1 : configDataWorldMapInfo.ReturnWorldMapId);
			WorldMapTask.Instance().ChangeWorldMap(p2, WorldMapPipeType.MazeAndMapChange);
		}
	}

	private void MapMazeUIUIController_EventOnPlayerInfo()
	{
		OnPlayerInfoButtonCb(null);
	}

	private void StrangeMazeUIController_OnEventonClose()
	{
		if (WorldMapTask.Instance() != null)
		{
			StrangeMazeUtil.ReocordStrangeMazeTime();
			WorldMapTask.Instance().ChangeWorldMap(1, WorldMapPipeType.StrangeAndMapChange);
		}
	}

	private void StrangeMazeUIController_OnShop()
	{
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(StrangeMazeUtil.GetStrangeMazeConf().ActivityId);
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("StrangeMazeUIController_OnShop storeId is null !");
			return;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeInfo is null !!!");
			return;
		}
		ActivityStoreExchangeUITask.StartTask(exchangeStore, m_currIntent);
		Pause();
	}

	private void StrangeMazeUIController_OnBoss()
	{
		if (!XianJianChallengeUtils.CheckXianJianChallenge(p1: true))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6");
			return;
		}
		Pause();
		AudioPlayUtility.PlayUISound("UI_XuanYuanJian_ShouLingZhan");
		XianJianChallengeUITask.StartUITask(m_currIntent);
	}

	private void UITask_OnLoadAllResCompleted(Type p1, bool p2 = true)
	{
		HideFadeOutLoadingFadeIn();
		UITaskBase uITaskBase = UIUtility.FindUITaskWithType(p1);
		if (uITaskBase != null)
		{
			if (p2)
			{
				Pause();
			}
			uITaskBase.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		}
	}

	public void SatrtBagUITask()
	{
		StartShowFadeOutLoadingFadeIn(() =>
		{
			BagUITask.StartTask(m_currIntent, BagType.BagType_Item, BagUITask_OnLoadAllResCompleted);
		});
	}

	private void BagUITask_OnLoadAllResCompleted()
	{
		HideFadeOutLoadingFadeIn();
		UITaskBase uITaskBase = UIUtility.FindUITaskWithType(typeof(BagUITask));
		if (uITaskBase != null)
		{
			Pause();
			uITaskBase.ReturnFromRedirectPipLineOnLoadAllResCompleted();
		}
	}

	public void StartCharacterUITask()
	{
		StartShowFadeOutLoadingFadeIn(() =>
		{
			CharacterListUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(CharacterListUITask));
			});
		});
	}

	private void StartRiftUITask()
	{
		RiftUITask.StartTask(m_currIntent, () =>
		{
			UITask_OnLoadAllResCompleted(typeof(RiftUITask));
		});
	}

	public void StartDelegateUITask()
	{
		StartShowFadeOutLoadingFadeIn(() =>
		{
			DelegateUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(DelegateUITask));
			});
		});
	}

	private void StartUnchartedUITask()
	{
		UnchartedUITask.StartTask(m_currIntent, SecretsTopType.SecretsTopType_Unknow, () =>
		{
			UITask_OnLoadAllResCompleted(typeof(UnchartedUITask));
		});
	}

	public void StartSelectCardUITask()
	{
		StartShowFadeOutLoadingFadeIn(() =>
		{
			SelectCardUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(SelectCardUITask));
			});
		});
	}

	private void StartMailUITask()
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Mail))
		{
			MailUITask.StartTask(m_currIntent);
		}
	}

	private void StartFriendUITask()
	{
		StartShowFadeOutLoadingFadeIn(() =>
		{
			FriendUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(FriendUITask));
			});
		});
	}

	private void OnSpeedCb(UIControllerBase p1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NoviceSpeed))
		{
			if (m_playerContext.GamePlayer._0024KkD() == null)
			{
				Debug.LogError("On OnSpeedCb, GetNoviceSpeedBuffInfo is null !");
			}
			else
			{
				GrowingFastUITask.StartUITask();
			}
		}
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnBattleReport(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_BattleReportWall))
		{
			BattleReportWallUITask.StartUITask(m_currIntent);
		}
	}

	private void OnLeftUpCb(UIControllerBase p1)
	{
		m_mapCtrl.m_isArrDown = false;
		m_mapCtrl.UpdateArrowState();
		m_mapCtrl.UpdateFestivalState();
		m_mapCtrl.UpdateUpAndDownBtnRedPoint();
	}

	private void OnLeftDownCb(UIControllerBase p1)
	{
		m_mapCtrl.m_isArrDown = true;
		m_mapCtrl.UpdateArrowState();
		m_mapCtrl.UpdateFestivalState();
		m_mapCtrl.UpdateUpAndDownBtnRedPoint();
	}

	private void OnOldWorldClick(UIControllerBase p1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_OldWorldClassicTruly))
		{
			OldWorldClassicMainUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(OldWorldClassicMainUITask));
			});
		}
	}

	private void OnHomeCb(UIControllerBase p1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_Home) || UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Home))
		{
			return;
		}
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
		{
			WorldMapTask.StopTask();
			CampMapTask.StopTask();
			CommonUITask.Instance.StartUnLoadUnUseAssetWithoutBundle(() =>
			{
				HomeMainUITask.StartUITask(() =>
				{
					LoadingUITask.StopLoadingUITask();
					UIUtility.UITaskLoadAllResCompleted(typeof(HomeMainUITask));
				});
			});
		});
	}

	private void OnHomeXianLinCb(UIControllerBase p1)
	{
		HomeXianLinMainUITask.StartUITask(m_currIntent);
		Pause();
	}

	private void OnWorldTimeCb(UIControllerBase p1)
	{
		WorldMapTimeUITask.StartTask(m_currIntent);
	}

	private void OnBaoQingTianCb(UIControllerBase p1)
	{
		_ = m_playerContext.GamePlayer;
		if (!BaoQTUtilty.IsActivityOpen())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
		else if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BaoQingTian))
		{
			Pause();
			CommonUITask.Instance.EnterBaoQT(m_currIntent);
		}
	}

	private void OnMidAutomnCb(UIControllerBase p1)
	{
		if (MidAutumnActivityUtils.IsActivityOpen(p1: true))
		{
			Pause();
			MidAutumnActivityUtils.EnterMidAutomn(MidAutumnActivityVersion.OB33, MidAutumnActivityUtils.GetActivityId(), m_currIntent);
		}
	}

	private void OnNewBossChallengeCb(UIControllerBase p1)
	{
		if (!NewBossChallengeUtils.IsNewBossChallengeOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			NewBossChallengeUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(NewBossChallengeUITask));
				Pause();
			});
		});
	}

	private void OnFuYunZhaoLuCb(UIControllerBase p1)
	{
		if (!GaoHuangJunUtils.IsActivityOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			GaoHuangJunMainUITask.StartUITask(m_currIntent, GaoHuangJunUtils.GetActivityId(), () =>
			{
				UITask_OnLoadAllResCompleted(typeof(GaoHuangJunMainUITask));
			});
		});
	}
}
