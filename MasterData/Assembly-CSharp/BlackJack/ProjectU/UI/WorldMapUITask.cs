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

	public int CurMapId => m_playerContext.GamePlayer._0024MYd();

	public ConfigDataWorldMapInfo CurMapConf
	{
		get
		{
			int num = m_playerContext.GamePlayer._0024MYd();
			return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
		}
	}

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDes;

	protected override LayerDesc[] LayerDescArray => m_layerDes;

	public static WorldMapUITask StartTask(Action<bool> _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("WorldMapUITask");
		return UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, null, _1) as WorldMapUITask;
	}

	public void RfcWorldMapUITask()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		StartUpdatePipeLine(uIIntentCustom);
	}

	public void RfcWorldMapChange(PipeLineStateMaskType _1, bool _1 = true)
	{
		EnablePipelineStateMask(_1);
		if ((State == TaskState.Paused) & _1)
		{
			Resume();
			return;
		}
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		StartUpdatePipeLine(uIIntentCustom);
	}

	public WorldMapUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		Instance = this;
		m_isInTaskPool = false;
		PlayBgMusic();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		PlayBgMusic();
		CampMapTask.ResumeHudUITask();
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		CampMapTask.PauseHudUITask();
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		PlayBgMusic();
		return base.OnNewIntent(_1, _1);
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
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mapCtrl.UpdateAllRedPoint(flag);
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mapChatUICtrl.SetTextActive(_1: false);
			MapChangeUI(m_currPipeLineCtx.m_isInitPipeLine || !CheckCurStateValid());
			m_mapCtrl.OnEnterWorldUIStateEnd();
		}
		else if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.WorldMazeChange) || IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.StrangeAndMapChange))
		{
			MapChangeUI(_1: true);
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
		Singleton<EventManager>.Instance._0024sNb(EventID.WorldMap_RunningUpdateView, m_currPipeLineCtx.m_isInitPipeLine);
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
		m_mapCtrl.UpdateChangeBtn(m_playerContext.GamePlayer._0024MYd() == 1);
		m_mapCtrl.UpdateArrowState();
		m_mapCtrl.UpdateEraState();
		m_mapCtrl.UpdateHomeBtn();
		m_mapCtrl.UpdateArenaBtnState();
		m_mapCtrl.UpdateBagBtnState();
		m_mapCtrl.m_goSprintEntry.SetActiveSafely(_1: false);
		UpdateActivityBtn();
		m_mapCtrl.ShowSurveyButton(GetCurrentSurveyId());
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.OnRefreshUIState();
			int  = 0;
			if (m_playerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_SpringFestival, out ) && OperateActivityUIUtil.IsActivityOpen(OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_SpringFestival)))
			{
				m_mapCtrl.m_goSprintEntry.SetActiveSafely(_1: true);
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

	public void ShowUIState(WorldUIShowState _1, Action<UIProcess, bool> _1 = null, bool _1 = true, bool _1 = true, bool _1 = false)
	{
		if (MainLayer.State != SceneLayerBase.LayerState.InStack || State != TaskState.Running)
		{
			return;
		}
		if (_1 == WorldUIShowState.WorldMap || _1 == WorldUIShowState.WorldMapIn || _1 == WorldUIShowState.WorldMapOut)
		{
			m_mapCtrl.OnWorldUIOpenTip();
			m_curShowState = WorldUIShowState.WorldMap;
		}
		else
		{
			m_curShowState = WorldUIShowState.Camp;
		}
		PlayUIProcess(m_mapCtrl.CreateWorldShowState(_1, _1, _1), _1, (UIProcess arg, bool arg2) =>
		{
			m_mapCtrl.OnEnterWorldUIStateEnd();
			if (_1 != null)
			{
				_1(arg, arg2);
			}
		});
	}

	public void SetMapUIActive(MapUIActiveType _1, bool _1)
	{
		if (_1)
		{
			if (m_activeTypes.Contains(_1))
			{
				m_activeTypes.Remove(_1);
			}
		}
		else if (!m_activeTypes.Contains(_1))
		{
			m_activeTypes.Add(_1);
		}
		m_mapCtrl.m_mapRoot.SetActiveSafely(m_activeTypes.Count == 0);
	}

	public void RefreshWithFunctionOpen()
	{
		Singleton<FunctionOpenManager>.Instance.RefreshUI(m_mapCtrl.gameObject.name);
		m_mapCtrl.UpdateArrowState();
	}

	public void MapChangeUI(bool _1 = false)
	{
		if (CurMapConf.Type == WorldMapType.WorldMapType_Maze || CurMapConf.Type == WorldMapType.WorldMapType_Maze2)
		{
			ShowMazeUI(CurMapConf.ID);
			return;
		}
		ReturnToWorldMapUI();
		if (_1)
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
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_ADVEVENT, AdventureEventSweepUtils.UsedRandomEventCnt());
		if (null != m_mapCtrl)
		{
			m_mapCtrl.UpdateAdventureEvtList();
		}
	}

	public void ShowEventTip(int _1, Action _1 = null)
	{
		m_mapCtrl.ShowNewEvent(_1, _1);
	}

	public void ShowCampOpeUnlockEventTip(int _1, Action _1 = null)
	{
		m_mapCtrl.ShowUnlockCampOpe(_1, _1);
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

	public void ShowOrHideMazeUI(bool _1)
	{
		if (m_mazeUILayer != null && m_mazeCtrl != null)
		{
			m_mazeCtrl.ShowOrHidePanel(_1);
		}
	}

	protected void ShowMazeUI(int _1)
	{
		PopMainLayer();
		if (m_mazeUILayer != null && m_mazeUILayer.State != SceneLayerBase.LayerState.InStack)
		{
			PlayUIProcess(m_mazeCtrl.CreateShowUIProcess(_1));
			SceneManager.Instance.PushLayer(m_mazeUILayer);
		}
		m_mazeCtrl.UpdateView(_1);
	}

	public void ShowOrHideMazeStarangeUI(bool _1)
	{
	}

	private void RegisterEvent()
	{
		Singleton<EventManager>.Instance._0024MNb(EventID.Player_OnLevelUp, OnPlayerLevelUp);
		Singleton<EventManager>.Instance._0024MNb(EventID.WorldMap_OnHeroChg, UpdatePlayerInfo);
		Singleton<EventManager>.Instance._0024MNb(EventID.WorldMap_OnRedPointChg, RefreshAllRedPoint);
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024uJd(RedPointOfMissionCompleteWait);
			m_playerContext.GamePlayer._0024lkd(OnCliqueMissionUnlock);
			m_playerContext.EventOnReceiveChatMsg += RedPointOfChatMessage;
			m_playerContext.EventOnMailsChangedNtf += RefreshAllRedPoint;
			m_playerContext.EventOnFriendGetSocialRelationAck += RefreshAllRedPoint;
			m_playerContext.EventOnFriendReceivedReputationNtf += OnFriendReceivedReputationNtf;
			m_playerContext.GamePlayer._0024ckd(OnWayPointEventUnLock);
			m_playerContext.GamePlayer._0024rrd(OnCampOpeUnLock);
			m_playerContext.EventOnCampsiteDialog += OnCampsiteDialogRes;
			m_playerContext.EventOnChangeSurvey += OnSurveyChange;
			m_playerContext.EventOnDailyRefreshNtf += OnDailyRefreshNtf;
			m_playerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
			m_playerContext.EventOnGiftStoreBuyItemBaseNtf += OnGiftStoreBuyNtf;
			m_playerContext.GamePlayer._0024qkd(OnDivineWeaponSkillLevelChange);
			m_playerContext.EventOnAddNewOperationalActivityNtf += OnAddNewOperationalActivity;
			m_playerContext.EventOnOperationalActivityUpdateNtf += OnUpdateOperationalActivity;
			m_playerContext.GamePlayer._0024nkd(OnRemoveOperationalActivity);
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
		m_mapCtrl.SetButtonClickListener("m_baoQingTianButton", OnBaoQingTianCb);
		m_mapCtrl.SetButtonClickListener("m_bossChallengeButton", OnNewBossChallengeCb);
		m_mapCtrl.SetButtonClickListener("m_fuYunZhaoLuActivityButton", OnFuYunZhaoLuCb);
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
		Singleton<EventManager>.Instance._0024pNb(EventID.Player_OnLevelUp, OnPlayerLevelUp);
		Singleton<EventManager>.Instance._0024pNb(EventID.WorldMap_OnHeroChg, UpdatePlayerInfo);
		Singleton<EventManager>.Instance._0024pNb(EventID.WorldMap_OnRedPointChg, RefreshAllRedPoint);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		if (m_playerContext != null)
		{
			m_playerContext.GamePlayer._0024UJd(RedPointOfMissionCompleteWait);
			m_playerContext.GamePlayer._0024Lkd(OnCliqueMissionUnlock);
			m_playerContext.EventOnReceiveChatMsg -= RedPointOfChatMessage;
			m_playerContext.EventOnMailsChangedNtf -= RefreshAllRedPoint;
			m_playerContext.EventOnFriendGetSocialRelationAck -= RefreshAllRedPoint;
			m_playerContext.EventOnFriendReceivedReputationNtf -= OnFriendReceivedReputationNtf;
			m_playerContext.GamePlayer._0024Ckd(OnWayPointEventUnLock);
			m_playerContext.GamePlayer._0024Rrd(OnCampOpeUnLock);
			m_playerContext.EventOnCampsiteDialog -= OnCampsiteDialogRes;
			m_playerContext.EventOnChangeSurvey -= OnSurveyChange;
			m_playerContext.EventOnDailyRefreshNtf -= OnDailyRefreshNtf;
			m_playerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
			m_playerContext.EventOnGiftStoreBuyItemBaseNtf -= OnGiftStoreBuyNtf;
			m_playerContext.GamePlayer._0024Qkd(OnDivineWeaponSkillLevelChange);
			m_playerContext.EventOnAddNewOperationalActivityNtf -= OnAddNewOperationalActivity;
			m_playerContext.EventOnOperationalActivityUpdateNtf -= OnUpdateOperationalActivity;
			m_playerContext.GamePlayer._0024Nkd(OnRemoveOperationalActivity);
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

	private void OnAddNewOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024ECe() != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"WorldMapUITask.OnAddNewOperationalActivity, id: {_1._0024dCe()}, type: MultiDrop");
			if (m_mapCtrl != null)
			{
				m_mapCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnUpdateOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1 != null && _1._0024ECe() != null && _1._0024eCe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"WorldMapUITask.OnUpdateOperationalActivity, id: {_1._0024dCe()}, type: MultiDrop");
			if (m_mapCtrl != null)
			{
				m_mapCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnRemoveOperationalActivity(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_MultiDrop)
		{
			Debug.Log($"WorldMapUITask.OnRemoveOperationalActivity, id: {_1._0024dCe()}, type: MultiDrop");
			if (m_mapCtrl != null)
			{
				m_mapCtrl.UpdateAllMultiDropMarks();
			}
		}
	}

	private void OnCliqueMissionUnlock(int _1)
	{
		if (m_mapCtrl != null)
		{
			m_mapCtrl.UpdateUnchartRedPoint();
		}
	}

	protected void OnCampsiteDialogRes(int _1, int _1, int _1, int _1, int _1, List<BagItem> _1)
	{
		RefreshWithFunctionOpen();
		m_mapCtrl.UpdateCampDiaryRedPointAndState();
	}

	private void OnPlayerInfoInitEnd()
	{
		CheckOrderReward();
	}

	private void OnGiftStoreBuyNtf(string _1)
	{
		Debug.Log("OnGiftStoreBuyNtf WorldMap");
		CheckOrderReward();
	}

	private void CheckOrderReward()
	{
		GameDoPay.CheckOrderReward();
	}

	private void RefreshAllRedPoint(int _1)
	{
		m_mapCtrl.UpdateAllRedPoint();
	}

	private void RefreshAllRedPoint()
	{
		m_mapCtrl.UpdateAllRedPoint();
	}

	private void OnFriendReceivedReputationNtf(string _1)
	{
		m_mapCtrl.UpdateFriendRedPoint();
	}

	private void OnWayPointEventUnLock(List<int> _1)
	{
		if (_1.Count == 0)
		{
			return;
		}
		int num = 0;
		foreach (int item in _1)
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

	private void OnCampOpeUnLock(int _1)
	{
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
		if (configDataOperationInCamp != null && configDataOperationInCamp.IsHiddenEvent && CampMapTask.IsActive)
		{
			ShowCampOpeUnlockEventTip(_1);
		}
	}

	private void OnDivineWeaponSkillLevelChange(int _1, int _1, int _1)
	{
		if (m_playerContext.GamePlayer._0024ahD(_1) is StaticActor staticActor && staticActor._0024qjd()._0024RGd().EnhanceGroupInfoDic.TryGetValue(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, out var value) && value.Count > 0)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = value.get_Item(0);
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024rGd(configDataDivineWeaponEnhanceUnitInfo.ID);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = characterDivineWeaponEnhanceUnitInfo.GetLevelConf(_1);
			ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf2 = characterDivineWeaponEnhanceUnitInfo.GetLevelConf(_1);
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

	private bool CheckFunctionOpen(GameFunctionType _1, bool _1 = true)
	{
		int _2 = 0;
		bool flag = m_playerContext.GamePlayer._0024lpD(_1, out _2);
		if (!flag & _1)
		{
			CommonUtility.ShoGameFunctionOpenMessage(_1);
		}
		return flag;
	}

	private bool CheckNeedStartCampTimeLine()
	{
		int num = m_playerContext.GamePlayer._0024xgD(CampType.CampType_Normal);
		ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(num);
		if (configDataCampInfo == null)
		{
			configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(1);
		}
		if (configDataCampInfo != null && configDataCampInfo.StartTimeLine > 0 && !m_playerContext.GamePlayer._0024CGD(configDataCampInfo.StartTimeLine))
		{
			return true;
		}
		return false;
	}

	private void RedPointOfMissionCompleteWait(ILBGamePlayerProcessingMissionBase _1)
	{
	}

	private void RedPointOfChatMessage(ChatChannelType _1, ChatInfo _1)
	{
		switch (_1)
		{
		case ChatChannelType.Wisper:
			RedPointOfWisperChatMessage(_1);
			break;
		case ChatChannelType.Guild:
			RedPointOfGuildChatMessage(_1);
			break;
		}
	}

	private void RedPointOfWisperChatMessage(ChatInfo _1)
	{
		if (_1.m_playerInfo.UserId != m_playerContext.GamePlayer._0024PeD())
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_CHAT_PRIVATE, m_playerContext.GetNewMessagePlayerCount(ChatChannelType.Wisper));
		}
	}

	private void RedPointOfGuildChatMessage(ChatInfo _1)
	{
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_GUILDCHAT_GUILD, m_playerContext.GamePlayer._0024fqd(ChatChannelType.Guild));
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

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	public void StartShowFadeOutLoadingFadeIn(Action _1, FadeStyle _1 = FadeStyle.Black)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(_1, _1);
	}

	public void HideFadeOutLoadingFadeIn()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
	}

	private void OnShowSurvey(UIControllerBase _1)
	{
		if (!Singleton<SDKProxy>.Instance.IsInit)
		{
			return;
		}
		int currentSurveyId = GetCurrentSurveyId();
		if (currentSurveyId > 0)
		{
			Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
			Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
			Singleton<EventManager>.Instance._0024nNb<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
			Singleton<EventManager>.Instance._0024nNb<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
			Singleton<SDKProxy>.Instance.WebInvestigation(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_WebSurveyIdWorld));
			if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
			{
				projectUPlayerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_Survey, currentSurveyId);
			}
		}
	}

	private int GetCurrentSurveyId()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || projectUPlayerContext.GamePlayer._0024qXd() == null)
		{
			return 0;
		}
		return projectUPlayerContext.GamePlayer._0024qXd().Id;
	}

	private void OnShowPriviledge(UIControllerBase _1)
	{
		PriviledgeShortCutUITask.StartTask();
	}

	private void OnQianNv(UIControllerBase _1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_QianNv);
		if (activityInfo != null)
		{
			CommonUITask.Instance.EnterActivityCamp(activityInfo._0024dCe());
		}
	}

	private void OnShowCampActivity(UIControllerBase _1)
	{
		CommonUITask.Instance.FirstEnterXianJianCamp();
	}

	private void OnShowXuanYuanJianActivity(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask_V2.StartUITask(210502, m_currIntent);
		}
	}

	private void OnShowGoldWeapon(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask_V2.StartUITask(210710, m_currIntent);
		}
	}

	private void OnShow3cPreheat(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask_3CPreHeat.StartUITask(222012, m_currIntent);
		}
	}

	private void OnShowDouJiang(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask_V2.StartUITask(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_DouJiangYuReActivityId), m_currIntent);
		}
	}

	private void OnShowShenYun(UIControllerBase _1)
	{
		JianghuCollectLimitInfoTipUITask.StartUITask();
	}

	private void OnShowXunTianJi(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask.StartUITask(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_XunTianJiActivityId), 0, m_currIntent);
		}
	}

	private void OnShowQuHai(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			UnRealSeaManualUITask.StartUITask(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_QuHaiActivityId), 0, m_currIntent);
		}
	}

	private void OnShowDianCangUnrealSea(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_UnrealSea))
		{
			ULRCollectActivityUITask.StartUITaskByActivityId(ULRCollectActivityUITask.GetCurActivityId(), m_currIntent);
		}
	}

	private void OnShowSouShenPvP(UIControllerBase _1)
	{
		if (SouShenPvPUITask.IsPvPFuncOpen())
		{
			SouShenPvPUITask.StartUITask(m_currIntent);
		}
	}

	private void OnShowShenQueGift(UIControllerBase _1)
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

	private void OnShowXiYouStory(UIControllerBase _1)
	{
		if (!XiYouUtils.IsActivityEnd(_1: true))
		{
			XiYouUtils.EnterXiYouEntry(CurrentIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(XiYouEntryUITask));
				Pause();
			});
		}
	}

	private void OnRiftReviewCb(UIControllerBase _1)
	{
		if (!RiftReviewUtils.IsActivityOpen(_1: true))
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

	private void OnFaBaoLimitOpenBtnClick(UIControllerBase _1)
	{
		if (GameStaticVar.gamePlayer._0024pnD().Any())
		{
			FaBaoLimitOpenTipsUITask.StartUiTask();
		}
	}

	private void OnBotGameAssistButtonClick(UIControllerBase _1)
	{
		if (!BotGameAssistUIUtil.IsFuncOpen(_1: true))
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

	private void OnBotGameAssistLogBtnClick(UIControllerBase _1)
	{
		BotGameAssistLogUITask.StartTask(null, (bool flag) =>
		{
			if (flag)
			{
				m_mapCtrl.UpdateBotGameAssistLogRedPoint(_1: true);
			}
		});
	}

	private void OnShowBattlePass(UIControllerBase _1)
	{
		BattlePassUITask.StartUITask(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnShowXuanYuanSword(UIControllerBase _1)
	{
		if (XuanYuanSwordMainUtil.IsXuanYuanSwordOpen())
		{
			Action action = () =>
			{
				XuanYuanSwordMainUITask.StartUITask(m_currIntent, _1: true);
			};
			LoadingUITask.StartLoadingUITask(LoadingType.Normal, action);
		}
	}

	private void OnYunShanActivity(UIControllerBase _1)
	{
		if (YunShanBigMapUIUtil.IsYunShanOpen(_1: true))
		{
			YunShanBigMapUIUtil.EnterYunShanActivity(m_currIntent);
		}
	}

	private void OnSouShenActivity(UIControllerBase _1)
	{
		if (SouShenUIUtility.IsSouShenOpen(_1: true))
		{
			SouShenUIUtility.EnterSouShenMap(m_currIntent, Pause);
		}
	}

	private void OnYunNiActivity(UIControllerBase _1)
	{
		int activityId = MoziRoadUtils.GetActivityId(MoziType.MoziType_YunNi);
		if (activityId != 0 && MoziRoadUtils.IsActivityOpen(activityId))
		{
			MoziRoadUITask.EnterMoziRoad(m_currIntent, Pause, MoziRoadUITask.StartUIType.Default, activityId);
			Pause();
		}
	}

	private void OnJiuruCompanionActivity(UIControllerBase _1)
	{
		if (JiuRuCompanionUtils.IsOpen(_1: true))
		{
			JiuRuCompanionUITask.StartUITask(m_currIntent);
			Pause();
		}
	}

	private void OnShowBuddha(UIControllerBase _1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_Buddha);
		if (!BuddhaUIUtil.CanOpen() || !OperateActivityUIUtil.IsValidActivity(activityInfo))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			BuddhaUITask.StartTaskFromActivity(activityInfo._0024dCe(), m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(BuddhaUITask));
			});
		});
	}

	private void OnShowFreshLevel(UIControllerBase _1)
	{
		if (!FreshLevelActivityUITask.IsFreshLevelActivityOpen4Worldmap(_1: true))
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

	private void OnSuccessSurvey(string _1)
	{
		Debug.Log("[Survey: Success!]");
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int currentSurveyId = GetCurrentSurveyId();
		obj.SendGetSurveyRewardReq(currentSurveyId);
		m_mapCtrl.ShowSurveyButton(0);
	}

	private void OnFailSurvey(string _1)
	{
		Debug.Log("[Survey: Fail!]" + _1);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_SUCCESS, OnSuccessSurvey);
		Singleton<EventManager>.Instance._0024PNb<string>(EventID.SDK_QUESTION_FAIL, OnFailSurvey);
		m_mapCtrl.ShowSurveyButton(GetCurrentSurveyId());
	}

	private void OnShowDailyTaskPanel(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_DailyMission))
		{
			MissionUITask.StartUITask(m_currIntent, MissionType.MissionType_DailyMission, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(MissionUITask));
			});
		}
	}

	private void OnShowRankingListPanel(UIControllerBase _1)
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

	private void OnShowOperateActivityPanel(UIControllerBase _1)
	{
		OperateActivityUITask.StartTask(m_currIntent, null, () =>
		{
			UITask_OnLoadAllResCompleted(typeof(OperateActivityUITask));
		});
	}

	private void OnShowBackFlowPanel(UIControllerBase _1)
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

	private void OnShowLongTimeBackFlowPanel(UIControllerBase _1)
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

	private void OnShowChasmPanel(UIControllerBase _1)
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

	private void OnShowWebInfo(UIControllerBase _1)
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

	private void OnShowGuildPanel(UIControllerBase _1)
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

	private void OnGuildDynamicSaoDang(UIControllerBase _1)
	{
		if (GuildUITask.CanOpenGuildPage())
		{
			GuildUITask.SendOneAssistMsg(GuildUIRedPoint.UpdateDynamic);
		}
	}

	private void OnShowChatPanel(UIControllerBase _1)
	{
		ChatUITask.StartTask();
	}

	private void OnResetCamera(UIControllerBase _1)
	{
		if (WorldMapTask.Instance() != null)
		{
			WorldMapTask.Instance().ResetCamera();
		}
	}

	private void OnArrowButtonCb(UIControllerBase _1)
	{
	}

	private void OnPlayerInfoButtonCb(UIControllerBase _1)
	{
		PlayerInfoUITask.StartTask(m_currIntent);
		Pause();
	}

	private void CharacterButtonCb(UIControllerBase _1)
	{
		StartCharacterUITask();
	}

	private void BagButtonCb(UIControllerBase _1)
	{
		SatrtBagUITask();
	}

	private void TransferCb(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_Rift))
		{
			StartRiftUITask();
		}
	}

	private void DelegateCb(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_DelegateMission))
		{
			AudioPlayUtility.PlaySoundIndependently("UI_Menu_ShanHeZhiWindow_Show");
			StartDelegateUITask();
		}
	}

	private void OnUnchartedCb(UIControllerBase _1)
	{
		if (UIUtility.CheckFunctionOpen(m_mapCtrl.m_unchartedBtn.gameObject))
		{
			StartUnchartedUITask();
		}
	}

	private void AdvEvtCb(UIControllerBase _1)
	{
		if (!OldWorldClassicUtil.OldWorldClassicOpen)
		{
			ShowAdventureEvtList();
		}
	}

	private void SelectCardCb(UIControllerBase _1)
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

	private void OnCurScenarioCb(UIControllerBase _1)
	{
		int num = m_playerContext.GamePlayer._0024nYd();
		m_playerContext.GamePlayer._0024oYd();
		bool flag = m_playerContext.GamePlayer._0024LrD(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId1));
		bool flag2 = m_playerContext.GamePlayer._0024LrD(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MirrorWayPointEventId2));
		bool flag3 = m_playerContext.GamePlayer._0024DGD(30);
		bool flag4 = m_playerContext.GamePlayer._0024LrD(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId1));
		bool flag5 = m_playerContext.GamePlayer._0024LrD(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_Mirror2WayPointEventId2));
		if (WorldMapTask.Instance() == null)
		{
			return;
		}
		if (num <= 0)
		{
			if (!flag || !flag2)
			{
				CurScenarioInternal(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_MirrorWayPointId));
			}
			else if (flag3 && (!flag4 || !flag5))
			{
				CurScenarioInternal(ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_Mirror2WayPointId));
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

	private void CurScenarioInternal(int _1)
	{
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024KrD(_1);
		if (WorldMapUtil.GetWorldMapIdByWayPointId(_1) == CurMapId)
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.WolrdMap_OnRoadPointClick, wayPointInfo);
			return;
		}
		int worldMapIdByWayPointId = WorldMapUtil.GetWorldMapIdByWayPointId(_1);
		WorldMapTask.Instance().ChangeWorldMap(worldMapIdByWayPointId, WorldMapPipeType.MapChange, _1);
	}

	private void OnMailCb(UIControllerBase _1)
	{
		StartMailUITask();
	}

	private void OnFriendCb(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Friend))
		{
			StartFriendUITask();
		}
	}

	private void OnBookCb(UIControllerBase _1)
	{
		if (!CheckFunctionOpen(GameFunctionType.GameFunctionType_Diary))
		{
			return;
		}
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BambooRoom, _1: false) || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShareBook, _1: false) || UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_YiJianLu, _1: false))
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

	private void OnChangeCb(UIControllerBase _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_BambooRoom) && WorldMapTask.Instance() != null && WorldMapTask.Instance().State == TaskState.Running)
		{
			WorldMapTask.Instance().WorldAndGhostChange();
		}
	}

	private void OnArenaCb(UIControllerBase _1)
	{
		if (PeakArenaUtils.IsFuncOpen(_1: false))
		{
			ArenaEntryUITask.StartTask(m_currIntent);
		}
		else
		{
			if (!ArenaHelper._0024GDb())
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

	private void OnOpenActivityCb(UIControllerBase _1)
	{
		if (m_playerContext.GamePlayer._0024YsD())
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

	private void OnOpenSceneCb(UIControllerBase _1)
	{
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_QConfirmToOpenOpeningAnimation), () =>
		{
			WorldMapTask.StopTask();
			CampMapTask.StopTask();
			TeamCampSceneTask.StopTask();
			CaveRaidSceneTask.StopTask();
			XuanYuanSwordMainSceneTask.StopTask();
			Singleton<OpenSceneCreator>.Instance.EnterOpenScene(0);
		}, null);
	}

	private void OnJianghuCb(UIControllerBase _1)
	{
		if (JianghuPracticeMainUITask.StartUITask(m_currIntent) != null)
		{
			Pause();
		}
	}

	private void OnServiceCb(UIControllerBase _1)
	{
		Debug.LogWarning("SDKProxy  CallCustomServiceWeb  start ");
		Singleton<SDKProxy>.Instance.CallCustomServiceWeb();
	}

	private void OnCampCb(UIControllerBase _1)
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

	private void OnDestinyCb(UIControllerBase _1)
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

	private void OnStoreCb(UIControllerBase _1)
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
			StoreId storeId = StoreId.StoreId_OldWorldClassic;
			if (StoreUITask.IsStoreUnlock(StoreId.StoreId_RechargeActivity))
			{
				storeId = StoreId.StoreId_RechargeActivity;
			}
			else
			{
				FixedStore fixedStore = m_playerContext.GamePlayer._0024nOD(28);
				if (fixedStore != null)
				{
					foreach (FixedStoreItem item in fixedStore._0024Hib())
					{
						if (StoreGoldPanel.IsShouldShow(item) && !item._0024THb())
						{
							storeId = StoreId.StoreId_SpGift;
							break;
						}
					}
				}
			}
			StoreUITask.StartUITask(storeId, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(StoreUITask));
			}, m_currIntent);
		});
	}

	private void ComposeCb(UIControllerBase _1)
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

	public void ShowChatContent(ChatInfo _1, ChatChannelType _1)
	{
		if ((bool)m_mapChatUICtrl && State == TaskState.Running)
		{
			m_mapChatUICtrl.AddChatMsg(_1, _1);
		}
	}

	public void ShowAdventureEvtList()
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_WorldMapEvent))
		{
			m_mapCtrl.ShowAdventureEvtList();
		}
	}

	public void OnQingSheCb(UIControllerBase _1)
	{
		if (GreenSnakeUtils.IsActivityEnd(_1: true))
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

	public void OnTianDiZhanJiCb(UIControllerBase _1)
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

	public void OnQuShuiLiuShangClicked(UIControllerBase _1)
	{
		if (!QuShuiLiuShangUIHelper.CheckOpen(_1: true))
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

	private void OnLostRewardRetrievalClicked(UIControllerBase _1)
	{
		if (!LostRewardRetrievalUITask.CanRetrieval(out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			m_mapCtrl.UpdateLostRewardRetrievalButton();
		}
		else
		{
			LostRewardRetrievalUITask.StartUITask(CurrentIntent);
		}
	}

	public void OnDunHuangClicked(UIControllerBase _1)
	{
		if (!DunHuangHelper.IsActivityOpen(_1: true))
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

	public void OnSbSectionClicked(UIControllerBase _1)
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
		OperateActivityUIUtil.JumpToActivityIntegrationEntry(GameStaticVar.gamePlayer._0024cTD(OperationalActivityType.OperationalActivityType_ActivityIntegrationEntry).LastOrDefault(), CurrentIntent, Pause);
	}

	private void OnActivityDoubleRechargeCb(UIControllerBase _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024BTD().LastOrDefault((ILBOperationalActivityBase iLBOperationalActivityBase2) => iLBOperationalActivityBase2._0024ECe().ActivityClientType == OperationalActivityType.OperationalActivityType_DoubleRecharge);
		if (iLBOperationalActivityBase == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
		else if (OperateActivityUIUtil.OperateActivityJump(iLBOperationalActivityBase, iLBOperationalActivityBase._0024ECe().OperationalActivityParms.get_Item(0), CurrentIntent))
		{
			GameStaticVar.gamePlayer._0024NUd(GameFunctionType.GameFunctionType_DoubleRechargeEntry);
		}
	}

	private void MapMazeUIUIController_EventOnSkip(int _1)
	{
		if (WorldMapTask.Instance() != null)
		{
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
			int num = ((configDataWorldMapInfo.ReturnWorldMapId == 0) ? 1 : configDataWorldMapInfo.ReturnWorldMapId);
			WorldMapTask.Instance().ChangeWorldMap(num, WorldMapPipeType.MazeAndMapChange);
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
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Urd(recycleStoreInstanceId.Value);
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
		if (!XianJianChallengeUtils.CheckXianJianChallenge(_1: true))
		{
			AudioPlayUtility.PlayUISound("UI_General_ButtonClick_6");
			return;
		}
		Pause();
		AudioPlayUtility.PlayUISound("UI_XuanYuanJian_ShouLingZhan");
		XianJianChallengeUITask.StartUITask(m_currIntent);
	}

	private void UITask_OnLoadAllResCompleted(Type _1, bool _1 = true)
	{
		HideFadeOutLoadingFadeIn();
		UITaskBase uITaskBase = UIUtility.FindUITaskWithType(_1);
		if (uITaskBase != null)
		{
			if (_1)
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

	private void OnSpeedCb(UIControllerBase _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_NoviceSpeed))
		{
			if (m_playerContext.GamePlayer._0024keD() == null)
			{
				Debug.LogError("On OnSpeedCb, GetNoviceSpeedBuffInfo is null !");
			}
			else
			{
				GrowingFastUITask.StartUITask();
			}
		}
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnBattleReport(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_BattleReportWall))
		{
			BattleReportWallUITask.StartUITask(m_currIntent);
		}
	}

	private void OnLeftUpCb(UIControllerBase _1)
	{
		m_mapCtrl.m_isArrDown = false;
		m_mapCtrl.UpdateArrowState();
		m_mapCtrl.UpdateFestivalState();
		m_mapCtrl.UpdateUpAndDownBtnRedPoint();
	}

	private void OnLeftDownCb(UIControllerBase _1)
	{
		m_mapCtrl.m_isArrDown = true;
		m_mapCtrl.UpdateArrowState();
		m_mapCtrl.UpdateFestivalState();
		m_mapCtrl.UpdateUpAndDownBtnRedPoint();
	}

	private void OnOldWorldClick(UIControllerBase _1)
	{
		if (CheckFunctionOpen(GameFunctionType.GameFunctionType_OldWorldClassicTruly))
		{
			OldWorldClassicMainUITask.StartTask(m_currIntent, () =>
			{
				UITask_OnLoadAllResCompleted(typeof(OldWorldClassicMainUITask));
			});
		}
	}

	private void OnHomeCb(UIControllerBase _1)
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

	private void OnHomeXianLinCb(UIControllerBase _1)
	{
		HomeXianLinMainUITask.StartUITask(m_currIntent);
		Pause();
	}

	private void OnWorldTimeCb(UIControllerBase _1)
	{
		WorldMapTimeUITask.StartTask(m_currIntent);
	}

	private void OnBaoQingTianCb(UIControllerBase _1)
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

	private void OnMidAutomnCb(UIControllerBase _1)
	{
		if (MidAutumnActivityUtils.IsActivityOpen(_1: true))
		{
			Pause();
			MidAutumnActivityUtils.EnterMidAutomn(MidAutumnActivityVersion.OB33, MidAutumnActivityUtils.GetActivityId(), m_currIntent);
		}
	}

	private void OnNewBossChallengeCb(UIControllerBase _1)
	{
		if (!NewBossChallengeUtils.IsNewBossChallengeOpen(_1: true))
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

	private void OnFuYunZhaoLuCb(UIControllerBase _1)
	{
		if (!GaoHuangJunUtils.IsActivityOpen(_1: true))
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
