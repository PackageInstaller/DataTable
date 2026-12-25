using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ArenaUITask(string p1) : UITask(p1)
{
	public enum PipeLineUpdateMode
	{
		Normal,
		ShowOpponent3DCharacter
	}

	private bool m_isNeedUnLoadAsset;

	private float m_refreshTimer;

	private readonly List<CharInstanceInfo> m_charInsInfos = new List<CharInstanceInfo>();

	private int m_curOpponenetPlayerIndex = -1;

	private ulong m_curReportRevengeInstance;

	private bool m_isRevenge;

	private ArenaPlayerSimpleInfo m_arenaRevengePlayerSimpleInfo;

	private int m_arenaBattleMapId;

	private bool m_hasGotBattleReportList;

	private bool m_hasGotArenaIntegralRankList;

	private bool m_isPauseCurrencyChange;

	private static string PanelType = "ArenaPanelType";

	private ArenaUIController m_mainCtrl;

	private OpponentFormationUIController m_opponentFormationUIController;

	private OpponentFormation3DController m_opponentFormation3DController;

	private ArenaBattleReportUIController m_arenaBattleReportUIController;

	private ArenaIntegralRankUIController m_arenaIntegralRankUIController;

	private ArenaDefendMapUIController m_arenaDefendMapUIController;

	private BuyChallengeTicketUIController m_buyChallengeTicketUIController;

	private ArenaCurrencyUIController m_arenaCurrencyUIController;

	private ArenaAchievementUIController m_arenaAchievementUIController;

	private ArenaSweepUIController m_arenaSweepUIController;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[8]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArenaMainUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArenaBattleReportUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaBattleReportUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArenaIntegralRankUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaIntegralRankUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArenaDefendMapUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaDefendMapUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArenaBuyChallengeTicketUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/BuyChallengeTicketUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArenaAchievementUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaAchievemtUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ArenaSweepUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/ArenaSweepPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "OpponentFormation3D",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ArenaPrefab_ABS/OpponentFormation3DPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[10]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaMainUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaUIController"),
			m_ctrlName = "ArenaUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaMainUI",
			m_attachPath = "./Component/OpponentFormationPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OpponentFormationUIController"),
			m_ctrlName = "OpponentFormationUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "OpponentFormation3D",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.OpponentFormation3DController"),
			m_ctrlName = "OpponentFormation3DController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaBattleReportUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaBattleReportUIController"),
			m_ctrlName = "ArenaBattleReportUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaIntegralRankUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaIntegralRankUIController"),
			m_ctrlName = "ArenaIntegralRankUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaDefendMapUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaDefendMapUIController"),
			m_ctrlName = "ArenaDefendMapUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaBuyChallengeTicketUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BuyChallengeTicketUIController"),
			m_ctrlName = "BuyChallengeTicketUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaMainUI",
			m_attachPath = "./TopRoot/PlayerCurrency",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaCurrencyUIController"),
			m_ctrlName = "ArenaCurrencyUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaAchievementUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaAchievementUIController"),
			m_ctrlName = "ArenaAchievementUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaSweepUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaSweepUIController"),
			m_ctrlName = "ArenaSweepUIController"
		}
	};

	private ArenaPlayerInfo ArenaPlayerInfo => m_playerContext.GamePlayer._0024lHD();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		RegisterEvents();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		RegisterEvents();
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		UnregisterEvents();
		base.OnPause();
	}

	protected override void OnStop()
	{
		UnregisterEvents();
		base.OnStop();
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		if (CampMapTask.IsActive)
		{
			CampMapTask.Instance.PlayCampMusic();
		}
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().PlayBgMusic();
		}
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_hasGotArenaIntegralRankList = false;
		m_hasGotBattleReportList = false;
		p1.GetStructParam<ArenaPanelType>(PanelType);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return !IsNeedUpdatePipeLine(PipeLineUpdateMode.ShowOpponent3DCharacter);
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		List<ItemInfo> list2 = new List<ItemInfo>();
		foreach (KeyValuePair<int, ConfigDataArenaLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataArenaLevelInfo())
		{
			ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(item.Value.LevelRewardMailTemplateId);
			if (configDataMailInfo != null && configDataMailInfo.Attachments != null && configDataMailInfo.Attachments.Count != 0)
			{
				list2.AddRange(configDataMailInfo.Attachments);
			}
		}
		foreach (KeyValuePair<int, ConfigDataArenaRankRewardInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataArenaRankRewardInfo())
		{
			ConfigDataMailInfo configDataMailInfo2 = ConfigDataLoader.Instance.GetConfigDataMailInfo(item2.Value.MailTemplateId);
			if (configDataMailInfo2 != null && configDataMailInfo2.Attachments != null && configDataMailInfo2.Attachments.Count != 0)
			{
				list2.AddRange(configDataMailInfo2.Attachments);
			}
		}
		foreach (ItemInfo item3 in list2)
		{
			string itemIcon = UIUtility.GetItemIcon(item3.ItemId, item3.ItemType);
			CollectSprite(list, itemIcon);
		}
		return list;
	}

	protected override void StartLoadDynamicRes()
	{
		if (m_currPipeLineCtx.IsNeedUpdate(1))
		{
			if (m_charInsInfos.Count == 0)
			{
				OnLoadDynamicResCompleted();
				return;
			}
			foreach (CharInstanceInfo charInsInfo in m_charInsInfos)
			{
				Singleton<LoaderManager>.Instance.AddLoader(new LoaderCharacterBase(charInsInfo.m_charId, charInsInfo.m_weapon.Grade, charInsInfo.m_currentSkin));
			}
			m_loadingDynamicResCorutineCount++;
			Singleton<LoaderManager>.Instance.StartLoad(() =>
			{
				m_loadingDynamicResCorutineCount--;
				OnLoadDynamicResCompleted();
			});
		}
		else
		{
			base.StartLoadDynamicRes();
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		SceneLayerBase[] layerArray = m_layerArray;
		foreach (SceneLayerBase sceneLayerBase in layerArray)
		{
			if (sceneLayerBase.State != SceneLayerBase.LayerState.InStack)
			{
				SceneManager.Instance.PushLayer(sceneLayerBase);
			}
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnArenaCloseButtonClick);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnArenaExplainButtonClick);
			m_mainCtrl.SetButtonClickListener("m_arenaRewardButton", OnArenaRewardButtonClick);
			m_mainCtrl.SetButtonClickListener("m_arenaReportButton", OnArenaReportButtonClick);
			m_mainCtrl.SetButtonClickListener("m_achievementButton", OnArenaAchievementButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rankButton", OnArenaRankButtonClick);
			m_mainCtrl.SetButtonClickListener("m_refreshButton", OnArenaRefreshButtonClick);
			m_mainCtrl.SetButtonClickListener("m_sweepButton", OnArenaSweepButtonClick);
			m_mainCtrl.SetButtonClickListener("m_refreshOpponentConfirmButton", OnArenaRefreshConfirmButtonClick);
			m_mainCtrl.SetButtonClickListener("m_refreshOpponentCancelButton", OnArenaRefreshCancelButtonClick);
			m_mainCtrl.SetButtonClickListener("m_defendMapButton", OnArenaDefendMapButtonClick);
			m_mainCtrl.SetButtonClickListener("m_shopButton", OnArenaShopButtonClick);
			m_mainCtrl.SetButtonClickListener("m_leftOpponentButton", OnArenaAttackLeftOpponentButtonClick);
			m_mainCtrl.SetButtonClickListener("m_mysteryOpponentButton", OnArenaAttackMysteryOpponentButtonClick);
			m_mainCtrl.SetButtonClickListener("m_rightOpponentButton", OnArenaAttackRightOpponentButtonClick);
			m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
		}
		if (m_opponentFormationUIController != null)
		{
			m_opponentFormationUIController.SetButtonClickListener("m_blackColseButton", OnOpponentFormationCloseButtonClick);
			m_opponentFormationUIController.SetButtonClickListener("m_opponentFormationColseButton", OnOpponentFormationCloseButtonClick);
			m_opponentFormationUIController.SetButtonClickListener("m_autoButton", OnAutoBattleButtonClick);
			m_opponentFormationUIController.SetButtonClickListener("m_attackButton", OnManualBattleButtonClick);
		}
		if (m_arenaDefendMapUIController != null)
		{
			m_arenaDefendMapUIController.SetButtonClickListener("m_confirmtButton", OnDefendMapReplaceMapConfirmButtonClick);
		}
		if (m_arenaBattleReportUIController != null)
		{
			m_arenaBattleReportUIController.SetButtonClickListener("m_defendRewardButton", OnDefendRewardButtonClick);
		}
		if (m_buyChallengeTicketUIController != null)
		{
			m_buyChallengeTicketUIController.SetButtonClickListener("m_buyTicketButton", OnComfirmBuyTicketButtonClick);
		}
		if (m_arenaCurrencyUIController != null)
		{
			m_arenaCurrencyUIController.SetButtonClickListener("m_addCrystal", OnBuyCrystalButtonClick);
			m_arenaCurrencyUIController.SetButtonClickListener("m_addTicket", OnBuyTicketButtonClick);
		}
		if (m_arenaBattleReportUIController != null)
		{
			m_arenaBattleReportUIController.EventOnRevengeButtonClick += OnReportRevengeButtonClick;
			m_arenaBattleReportUIController.EventOnShareButtonClick += OnReportShareButtonClick;
			m_arenaBattleReportUIController.EventOnReviewButtonClick += OnReportReviewButtonClick;
		}
		if (m_arenaDefendMapUIController != null)
		{
			m_arenaDefendMapUIController.EventOnDefendFormation += OnDefendButtonClick;
			m_arenaDefendMapUIController.EventOnGetDefendAchievementRewardClickCallBack += EventOnGetMapDefendAchievementReward;
			m_arenaDefendMapUIController.EventOnClickDefendMapItem += OnDefendMapItemClick;
		}
		if (m_arenaCurrencyUIController != null)
		{
			m_arenaCurrencyUIController.EventOnGetPath += OnPathCb;
		}
		if (m_arenaAchievementUIController != null)
		{
			m_arenaAchievementUIController.EventOnGetMissionReward += EventOnGetAchievementReward;
		}
		if (m_arenaSweepUIController != null)
		{
			m_arenaSweepUIController.SetButtonClickListener("m_explainButton", OnArenaSweepExplainButtonClick);
			m_arenaSweepUIController.SetButtonClickListener("m_sweepConfirmButton", OnArenaSweepConfirmButtonClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_arenaBattleReportUIController)
		{
			m_arenaBattleReportUIController.EventOnRevengeButtonClick -= OnReportRevengeButtonClick;
			m_arenaBattleReportUIController.EventOnShareButtonClick -= OnReportShareButtonClick;
			m_arenaBattleReportUIController.EventOnReviewButtonClick -= OnReportReviewButtonClick;
		}
		if (m_arenaDefendMapUIController != null)
		{
			m_arenaDefendMapUIController.EventOnDefendFormation -= OnDefendButtonClick;
			m_arenaDefendMapUIController.EventOnGetDefendAchievementRewardClickCallBack -= EventOnGetMapDefendAchievementReward;
			m_arenaDefendMapUIController.EventOnClickDefendMapItem -= OnDefendMapItemClick;
		}
		if (m_arenaCurrencyUIController != null)
		{
			m_arenaCurrencyUIController.EventOnGetPath -= OnPathCb;
		}
		if (m_arenaAchievementUIController != null)
		{
			m_arenaAchievementUIController.EventOnGetMissionReward -= EventOnGetAchievementReward;
		}
		base.ClearAllContextAndRes();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ArenaUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_opponentFormationUIController = m_uiCtrlArray[1] as OpponentFormationUIController;
		}
		if (m_uiCtrlArray.Length > 2)
		{
			m_opponentFormation3DController = m_uiCtrlArray[2] as OpponentFormation3DController;
		}
		if (m_uiCtrlArray.Length > 3)
		{
			m_arenaBattleReportUIController = m_uiCtrlArray[3] as ArenaBattleReportUIController;
		}
		if (m_uiCtrlArray.Length > 4)
		{
			m_arenaIntegralRankUIController = m_uiCtrlArray[4] as ArenaIntegralRankUIController;
		}
		if (m_uiCtrlArray.Length > 5)
		{
			m_arenaDefendMapUIController = m_uiCtrlArray[5] as ArenaDefendMapUIController;
		}
		if (m_uiCtrlArray.Length > 6)
		{
			m_buyChallengeTicketUIController = m_uiCtrlArray[6] as BuyChallengeTicketUIController;
		}
		if (m_uiCtrlArray.Length > 7)
		{
			m_arenaCurrencyUIController = m_uiCtrlArray[7] as ArenaCurrencyUIController;
		}
		if (m_uiCtrlArray.Length > 8)
		{
			m_arenaAchievementUIController = m_uiCtrlArray[8] as ArenaAchievementUIController;
		}
		if (m_uiCtrlArray.Length > 9)
		{
			m_arenaSweepUIController = m_uiCtrlArray[9] as ArenaSweepUIController;
		}
	}

	protected override void UpdateView()
	{
		if (IsNeedUpdatePipeLine(PipeLineUpdateMode.ShowOpponent3DCharacter))
		{
			m_isNeedUnLoadAsset = true;
			ArenaPlayerSimpleInfo p;
			bool flag;
			if (m_isRevenge)
			{
				p = m_arenaRevengePlayerSimpleInfo;
				flag = false;
			}
			else
			{
				p = ArenaPlayerInfo.Opponents.get_Item(m_curOpponenetPlayerIndex);
				flag = m_curOpponenetPlayerIndex == 0;
			}
			m_opponentFormationUIController.UpdateOpponentFormationInfo(p, m_arenaBattleMapId, flag);
			m_opponentFormation3DController.Update3DInfo(m_charInsInfos, flag);
			PlayUIProcess(m_opponentFormationUIController.CreateShowUIProcess());
		}
		else
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess());
			UpdateActorInfo();
			GetArenaPlayerInfo();
		}
		m_mainCtrl.UpdateRedPoint();
	}

	protected void RegisterEvents()
	{
		m_isPauseCurrencyChange = false;
		m_playerContext.EventOnArenaReceiveLevelReward += EventOnArenaReceiveLevelReward;
		m_playerContext.EventOnArenaFlushOpponentsNtf += EventOnArenaFlushOpponentsNtf;
		m_playerContext.EventOnInitArenaSeasonNtf += EventOnInitArenaSeasonNtf;
		m_playerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		m_playerContext.GamePlayer._0024lpd(PlayerContext_OnCurrencyChange);
		Singleton<EventManager>.Instance._0024wob(EventID.Arena_SweepResultUpdate, EventOnArenaSweepResultUpdate);
		Singleton<EventManager>.Instance._0024wob(EventID.Arena_PauseCurrencyChange, OnPauseCurrencyChange);
		Singleton<EventManager>.Instance._0024wob(EventID.Arena_ResumeCurrencyChange, OnResumeCurrencyChange);
	}

	protected void UnregisterEvents()
	{
		m_playerContext.EventOnArenaReceiveLevelReward -= EventOnArenaReceiveLevelReward;
		m_playerContext.EventOnArenaFlushOpponentsNtf -= EventOnArenaFlushOpponentsNtf;
		m_playerContext.EventOnInitArenaSeasonNtf -= EventOnInitArenaSeasonNtf;
		m_playerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		m_playerContext.GamePlayer._0024Lpd(PlayerContext_OnCurrencyChange);
		Singleton<EventManager>.Instance._0024Yob(EventID.Arena_SweepResultUpdate, EventOnArenaSweepResultUpdate);
		Singleton<EventManager>.Instance._0024Yob(EventID.Arena_PauseCurrencyChange, OnPauseCurrencyChange);
		Singleton<EventManager>.Instance._0024Yob(EventID.Arena_ResumeCurrencyChange, OnResumeCurrencyChange);
	}

	private bool IsNeedUpdatePipeLine(PipeLineUpdateMode p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_refreshTimer += Time.deltaTime;
		if (m_refreshTimer >= 1f)
		{
			m_refreshTimer--;
			m_mainCtrl.UpdateRefreshTime(ArenaPlayerInfo);
		}
	}

	public static ArenaUITask StartUITask(ArenaPanelType p1 = ArenaPanelType.None, Action p2 = null, UIIntent p3 = null)
	{
		if (!ArenaHelper._0024Neb())
		{
			p2?.Invoke();
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(ArenaUITask).Name);
		uIIntentReturnable.SetParam(PanelType, p1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p2) as ArenaUITask;
	}

	public void RefreshTopInfo()
	{
		UpdateActorInfo();
	}

	private void UpdateActorInfo()
	{
		m_mainCtrl.UpdatePlayerInfo(ArenaPlayerInfo);
		UpdateTopCurrency();
	}

	private void UpdateTopCurrency()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			m_arenaCurrencyUIController.UpdateHonor(gamePlayer._0024ckD(CurrencyType.CurrencyType_OldWorldCoin2));
			m_arenaCurrencyUIController.UpdateCrystal(gamePlayer._0024ckD(CurrencyType.CurrencyType_Crystal));
			m_arenaCurrencyUIController.UpdateArenaTicket(gamePlayer._0024OHD());
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		m_isPauseCurrencyChange = false;
		UpdateActorInfo();
	}

	private void PlayerContext_OnCurrencyChange(CurrencyType p1, long p2)
	{
		if (!m_isPauseCurrencyChange)
		{
			UpdateTopCurrency();
		}
	}

	private void OnPauseCurrencyChange()
	{
		m_isPauseCurrencyChange = true;
	}

	private void OnResumeCurrencyChange()
	{
		m_isPauseCurrencyChange = false;
		UpdateTopCurrency();
	}

	private void TryBuyArenaTicket(bool p1 = true)
	{
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaTicketBuyNums);
		if (m_playerContext.GamePlayer._0024lHD().BoughtTicketTimes >= num)
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaBuyTicketLimitTip);
			}
		}
		else
		{
			m_buyChallengeTicketUIController.UpdateAndShowBuyInfo();
		}
	}

	private void EventOnArenaSweepResultUpdate()
	{
		UpdateActorInfo();
	}

	private void OnPathCb(ItemType p1, int p2)
	{
		ItemGetApproachUITask.StartFromCurrency(p1, p2, m_currIntent);
	}

	private void OnArenaCloseButtonClick(UIControllerBase p1)
	{
		if (m_isNeedUnLoadAsset)
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				Pause();
				CommonUITask.Instance.StartUnLoadUnUseAsset();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				ReturnPrevUITask();
				CommonUtility.FireWorldMapEnterEnd(m_currIntent);
			});
		}
		else
		{
			Pause();
			ReturnPrevUITask();
			CommonUtility.FireWorldMapEnterEnd(m_currIntent);
		}
	}

	private void OnArenaExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Arena);
	}

	private void OnArenaReportButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			if (!m_hasGotBattleReportList)
			{
				OnArenaReportListReq();
				return;
			}
			m_arenaBattleReportUIController.UpdateArenaDefendRewardInfo(m_playerContext.GamePlayer._0024xHD());
			m_arenaBattleReportUIController.UpdateReportItemList(m_playerContext.GamePlayer._0024DHD().ToList());
		}
	}

	private void OnArenaAchievementButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			List<ILBGamePlayerProcessingMissionBase> p2 = m_playerContext.GamePlayer._0024nyD(MissionType.MissionType_ArenaChallenge).ToList();
			List<int> p3 = m_playerContext.GamePlayer._0024NyD().ToList();
			m_arenaAchievementUIController.UpdateView(p2, p3, MissionType.MissionType_ArenaChallenge);
		}
	}

	private void OnArenaRankButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			if (!m_hasGotArenaIntegralRankList)
			{
				OnArenaRankListReq();
			}
			else
			{
				m_arenaIntegralRankUIController.UpdateRankItemList(ArenaPlayerInfo, m_playerContext.GamePlayer.ArenaTopRankPlayers);
			}
		}
	}

	private void OnArenaRefreshButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			m_refreshTimer = 0f;
			m_mainCtrl.ShowOrHideRefreshOpponentBox(ArenaPlayerInfo, p2: true);
		}
	}

	private void OnArenaSweepButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024oeb())
		{
			m_arenaSweepUIController.UpdateInfo(ArenaPlayerInfo);
		}
	}

	private void OnArenaRefreshConfirmButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			OnArenaFlushOpponentsReq(p1: false);
			m_mainCtrl.ShowOrHideRefreshOpponentBox(null, p2: false);
		}
	}

	private void OnArenaRefreshCancelButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.ShowOrHideRefreshOpponentBox(null, p2: false);
	}

	private void OnArenaDefendMapButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			m_arenaDefendMapUIController.UpdateDefendMapItemList(ArenaPlayerInfo, p2: true);
		}
	}

	private void OnArenaShopButtonClick(UIControllerBase p1)
	{
		WindowJump.JumpToStore(StoreId.StoreId_OldWorldClassic, 0, CurrentIntent);
	}

	private void OnArenaRewardButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			ArenaRewardUITask.StartUITask();
		}
	}

	private void OnArenaAttackLeftOpponentButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			m_curOpponenetPlayerIndex = 2;
			OnArenaOpponentViewReq(m_curOpponenetPlayerIndex);
		}
	}

	private void OnArenaAttackMysteryOpponentButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			m_curOpponenetPlayerIndex = 0;
			OnArenaOpponentViewReq(m_curOpponenetPlayerIndex);
		}
	}

	private void OnArenaAttackRightOpponentButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			m_curOpponenetPlayerIndex = 1;
			OnArenaOpponentViewReq(m_curOpponenetPlayerIndex);
		}
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnReportRevengeButtonClick(ulong p1)
	{
		if (ArenaHelper._0024Neb())
		{
			if (!ArenaHelper._0024Ueb())
			{
				TryBuyArenaTicket(p1: false);
				TipWindowUITask.ShowTipWindow(4510, TipWindowUITask.TipType.Normal);
			}
			else
			{
				m_curReportRevengeInstance = p1;
				OnArenaOpponentRevengeViewReq(m_curReportRevengeInstance);
			}
		}
	}

	private void OnReportShareButtonClick(ulong p1)
	{
		if (!ArenaHelper._0024Neb())
		{
			return;
		}
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_ArenaShareBattleRecordTimesDaily);
		if (m_playerContext.GamePlayer._0024Lud() < num)
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaBattleReportShareMessage), num - m_playerContext.GamePlayer._0024Lud()), () =>
			{
				StartSendShareBattleRecord(p1);
			}, null);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaBattleReportShareTimesNotEnoughTip));
		}
	}

	private void OnReportReviewButtonClick(ArenaBattleReportInfo p1)
	{
		if (ArenaHelper._0024Neb())
		{
			OnArenBattleReportPlayBackDataReq(p1);
		}
	}

	private void OnOpponentFormationCloseButtonClick(UIControllerBase p1)
	{
		m_opponentFormationUIController.ShowOrHideOpponentUIPanel(p1: false);
		m_opponentFormation3DController.CloseOpponent3DInfoPanel();
	}

	private void OnAutoBattleButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			if (!ArenaHelper._0024Ueb())
			{
				TryBuyArenaTicket(p1: false);
				TipWindowUITask.ShowTipWindow(4510, TipWindowUITask.TipType.Normal);
			}
			else if (m_isRevenge)
			{
				OnArenaOpponentRevengeReq(m_curReportRevengeInstance, p2: true);
			}
			else
			{
				OnArenaOpponentAttackReq(p1: true);
			}
		}
	}

	private void OnManualBattleButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			if (!ArenaHelper._0024Ueb())
			{
				TryBuyArenaTicket(p1: false);
				TipWindowUITask.ShowTipWindow(4510, TipWindowUITask.TipType.Normal);
			}
			else if (m_isRevenge)
			{
				OnArenaOpponentRevengeReq(m_curReportRevengeInstance, p2: false);
			}
			else
			{
				OnArenaOpponentAttackReq(p1: false);
			}
		}
	}

	private void OnDefendMapReplaceMapConfirmButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			if (ArenaPlayerInfo.CurDefensiveBattleMapId != m_arenaDefendMapUIController.CurrentSelectMapId)
			{
				SelectDefendBattleMapReq(m_arenaDefendMapUIController.CurrentSelectMapId);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaCannotSelectSameDefendMapTip);
			}
		}
	}

	private void OnDefendButtonClick(int p1)
	{
		if (ArenaHelper._0024Neb())
		{
			ArenaHelper._0024leb(p1, UIManager.Instance.FindUITaskWithName(typeof(ArenaUITask).Name));
		}
	}

	private void OnDefendMapItemClick(int p1)
	{
		if (m_playerContext.GamePlayer._0024WaD(GameFunctionType.GameFunctionType_ArenaDefendMap, p1))
		{
			m_mainCtrl.UpdateRedPoint();
		}
	}

	private void OnBuyCrystalButtonClick(UIControllerBase p1)
	{
		StoreUITask.StartUITask(StoreId.StoreId_Recharge);
	}

	private void OnBuyTicketButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			TryBuyArenaTicket();
		}
	}

	private void OnComfirmBuyTicketButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			m_buyChallengeTicketUIController.ClosePanel(p1: true);
			OnBuyChallengeTickReq();
		}
	}

	private void OnDefendRewardButtonClick(UIControllerBase p1)
	{
		if (ArenaHelper._0024Neb())
		{
			OnGetDefendRewardReq();
		}
	}

	private void OnArenaSweepExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ArenaSweep);
	}

	private void OnArenaSweepConfirmButtonClick(UIControllerBase p1)
	{
		ArenaSweepUIController arenaSweepUIController = p1 as ArenaSweepUIController;
		if (arenaSweepUIController != null && arenaSweepUIController.CanSweep)
		{
			OnArenaBattleSweepReq(arenaSweepUIController.ReportInstanceId);
		}
	}

	private void GetArenaPlayerInfo()
	{
		ArenaPlayerInfoGetNetTask arenaPlayerInfoGetNetTask = new ArenaPlayerInfoGetNetTask();
		arenaPlayerInfoGetNetTask.EventOnStop += (Task p1) =>
		{
			if (!(p1 is ArenaPlayerInfoGetNetTask arenaPlayerInfoGetNetTask2))
			{
				Debug.LogError("ArenaPlayerInfoGetNetTask == null");
			}
			else if (arenaPlayerInfoGetNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaPlayerInfoGetNetTask.IsNetworkError");
			}
			else if (arenaPlayerInfoGetNetTask2.Result == 0)
			{
				UpdateActorInfo();
			}
		};
		arenaPlayerInfoGetNetTask.Start();
	}

	private void OnArenaOpponentViewReq(int p1)
	{
		ArenaOpponentViewNetTask arenaOpponentViewNetTask = new ArenaOpponentViewNetTask(p1);
		arenaOpponentViewNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaOpponentViewNetTask arenaOpponentViewNetTask2))
			{
				Debug.LogError("ArenaOpponentViewNetTask == null");
			}
			else if (arenaOpponentViewNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaOpponentViewNetTask.IsNetworkError");
			}
			else if (arenaOpponentViewNetTask2.Result == 0)
			{
				m_isRevenge = false;
				m_charInsInfos.Clear();
				m_charInsInfos.AddRange(arenaOpponentViewNetTask2.m_charInsInfos);
				m_arenaBattleMapId = arenaOpponentViewNetTask2.m_arenaBattleMapId;
				m_currPipeLineCtx.AddUpdateMask(1);
				StartUpdatePipeLine();
			}
		};
		arenaOpponentViewNetTask.Start();
	}

	private void OnArenaOpponentAttackReq(bool p1)
	{
		if (m_charInsInfos.Count == 0)
		{
			Debug.LogError("[Arena] 对手阵容获取失败，不能开始战斗！");
			return;
		}
		ArenaOpponentAttackReqNetTask arenaOpponentAttackReqNetTask = new ArenaOpponentAttackReqNetTask(p1);
		arenaOpponentAttackReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaOpponentAttackReqNetTask arenaOpponentAttackReqNetTask2))
			{
				Debug.LogError("ArenaOpponentAttackReqNetTask == null");
			}
			else if (arenaOpponentAttackReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaOpponentAttackReqNetTask.IsNetworkError");
			}
			else if (arenaOpponentAttackReqNetTask2.Result == 0)
			{
				int p2 = m_playerContext.GamePlayer._0024KKd(0);
				ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p2);
				Singleton<BattleManager>.Instance.StartBattle(configDataArenaBattleInfo.BattleSceneId, p2: false, p3: true);
			}
		};
		arenaOpponentAttackReqNetTask.Start();
	}

	private void OnArenaOpponentRevengeReq(ulong p1, bool p2)
	{
		if (m_charInsInfos.Count == 0)
		{
			Debug.Log("[Arena] 复仇对手阵容初始化失败，不能开始战斗！");
			return;
		}
		ArenaOpponentRevengeReqNetTask arenaOpponentRevengeReqNetTask = new ArenaOpponentRevengeReqNetTask(p1, p2);
		arenaOpponentRevengeReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaOpponentRevengeReqNetTask arenaOpponentRevengeReqNetTask2))
			{
				Debug.LogError("ArenaOpponentRevengeReqNetTask == null");
			}
			else if (arenaOpponentRevengeReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaOpponentRevengeReqNetTask.IsNetworkError");
			}
			else if (arenaOpponentRevengeReqNetTask2.Result == 0)
			{
				int p3 = m_playerContext.GamePlayer._0024KKd(0);
				ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p3);
				Singleton<BattleManager>.Instance.StartBattle(configDataArenaBattleInfo.BattleSceneId, p2: false, p3: true);
			}
		};
		arenaOpponentRevengeReqNetTask.Start();
	}

	private void OnArenaRankListReq()
	{
		ArenaRankListReqNetTask arenaRankListReqNetTask = new ArenaRankListReqNetTask();
		arenaRankListReqNetTask.EventOnStop += (Task p1) =>
		{
			if (!(p1 is ArenaRankListReqNetTask arenaRankListReqNetTask2))
			{
				Debug.LogError("ArenaRankListReqNetTask == null");
			}
			else if (arenaRankListReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaRankListReqNetTask.IsNetworkError");
			}
			else if (arenaRankListReqNetTask2.Result == 0)
			{
				m_hasGotArenaIntegralRankList = true;
				m_arenaIntegralRankUIController.UpdateRankItemList(ArenaPlayerInfo, m_playerContext.GamePlayer.ArenaTopRankPlayers);
			}
		};
		arenaRankListReqNetTask.Start();
	}

	private void OnArenaReportListReq()
	{
		ArenaReportListReqNetTask arenaReportListReqNetTask = new ArenaReportListReqNetTask();
		arenaReportListReqNetTask.EventOnStop += (Task p1) =>
		{
			if (!(p1 is ArenaReportListReqNetTask arenaReportListReqNetTask2))
			{
				Debug.LogError("ArenaReportListReqNetTask == null");
			}
			else if (arenaReportListReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaReportListReqNetTask.IsNetworkError");
			}
			else if (arenaReportListReqNetTask2.Result == 0)
			{
				m_hasGotBattleReportList = true;
				m_arenaBattleReportUIController.UpdateArenaDefendRewardInfo(m_playerContext.GamePlayer._0024xHD());
				m_arenaBattleReportUIController.UpdateReportItemList(m_playerContext.GamePlayer._0024DHD().ToList());
			}
		};
		arenaReportListReqNetTask.Start();
	}

	private void OnArenaFlushOpponentsReq(bool p1)
	{
		ArenaFlushOpponentsReqNetTask arenaFlushOpponentsReqNetTask = new ArenaFlushOpponentsReqNetTask(p1);
		arenaFlushOpponentsReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaFlushOpponentsReqNetTask arenaFlushOpponentsReqNetTask2))
			{
				Debug.LogError("ArenaFlushOpponentsReqNetTask == null");
			}
			else if (arenaFlushOpponentsReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaFlushOpponentsReqNetTask.IsNetworkError");
			}
			else if (arenaFlushOpponentsReqNetTask2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ArenaOpponentFlushSuccessTip);
				m_mainCtrl.UpdateOpponentListInfo(ArenaPlayerInfo.Opponents);
			}
		};
		arenaFlushOpponentsReqNetTask.Start();
	}

	private void OnArenaOpponentRevengeViewReq(ulong p1)
	{
		ArenaOpponentRevengeViewNetTask arenaOpponentRevengeViewNetTask = new ArenaOpponentRevengeViewNetTask(p1);
		arenaOpponentRevengeViewNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaOpponentRevengeViewNetTask arenaOpponentRevengeViewNetTask2))
			{
				Debug.LogError("ArenaOpponentRevengeViewNetTask == null");
			}
			else if (arenaOpponentRevengeViewNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaOpponentRevengeViewNetTask.IsNetworkError");
			}
			else if (arenaOpponentRevengeViewNetTask2.Result == 0)
			{
				m_isRevenge = true;
				m_charInsInfos.Clear();
				m_charInsInfos.AddRange(arenaOpponentRevengeViewNetTask2.m_charInsInfos);
				m_arenaRevengePlayerSimpleInfo = arenaOpponentRevengeViewNetTask2.m_arenaPlayerSimpleInfo;
				m_arenaBattleMapId = arenaOpponentRevengeViewNetTask2.m_arenaBattleMapId;
				m_currPipeLineCtx.AddUpdateMask(1);
				StartUpdatePipeLine();
			}
		};
		arenaOpponentRevengeViewNetTask.Start();
	}

	private void OnArenBattleReportPlayBackDataReq(ArenaBattleReportInfo p1)
	{
		ArenaBattleReportPlayBackDataReqNetTask arenaBattleReportPlayBackDataReqNetTask = new ArenaBattleReportPlayBackDataReqNetTask(p1.InstanceId);
		arenaBattleReportPlayBackDataReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaBattleReportPlayBackDataReqNetTask arenaBattleReportPlayBackDataReqNetTask2))
			{
				Debug.LogError("ArenaBattleReportPlayBackDataReqNetTask == null");
			}
			else if (arenaBattleReportPlayBackDataReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaBattleReportPlayBackDataReqNetTask.IsNetworkError");
			}
			else if (arenaBattleReportPlayBackDataReqNetTask2.Result == 0)
			{
				ArenaHelper._0024keb(arenaBattleReportPlayBackDataReqNetTask2.Report, p2: true);
			}
		};
		arenaBattleReportPlayBackDataReqNetTask.Start();
	}

	private void OnBuyChallengeTickReq()
	{
		BuyChallengeTicketReqNetTask buyChallengeTicketReqNetTask = new BuyChallengeTicketReqNetTask();
		buyChallengeTicketReqNetTask.EventOnStop += (Task p1) =>
		{
			if (!(p1 is BuyChallengeTicketReqNetTask buyChallengeTicketReqNetTask2))
			{
				Debug.LogError("BuyChallengeTicketReqNetTask == null");
			}
			else if (buyChallengeTicketReqNetTask2.IsNetworkError)
			{
				Debug.LogError("BuyChallengeTicketReqNetTask.IsNetworkError");
			}
			else if (buyChallengeTicketReqNetTask2.Result == 0)
			{
				UpdateTopCurrency();
			}
		};
		buyChallengeTicketReqNetTask.Start();
	}

	private void SelectDefendBattleMapReq(int p1)
	{
		SelectDefendBattleMapReqNetTask selectDefendBattleMapReqNetTask = new SelectDefendBattleMapReqNetTask(p1);
		selectDefendBattleMapReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is SelectDefendBattleMapReqNetTask selectDefendBattleMapReqNetTask2))
			{
				Debug.LogError("SelectDefendBattleMapReqNetTask == null");
			}
			else if (selectDefendBattleMapReqNetTask2.IsNetworkError)
			{
				Debug.LogError("SelectDefendBattleMapReqNetTask.IsNetworkError");
			}
			else if (selectDefendBattleMapReqNetTask2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveArenaDefendMapSucceed);
				m_arenaDefendMapUIController.UpdateDefendMapItemList(ArenaPlayerInfo, p2: false);
			}
		};
		selectDefendBattleMapReqNetTask.Start();
	}

	private void OnGetDefendRewardReq()
	{
		DefendRewardReqNetTask defendRewardReqNetTask = new DefendRewardReqNetTask();
		defendRewardReqNetTask.EventOnStop += (Task p1) =>
		{
			if (!(p1 is DefendRewardReqNetTask defendRewardReqNetTask2))
			{
				Debug.LogError("DefendRewardReqNetTask == null");
			}
			else if (defendRewardReqNetTask2.IsNetworkError)
			{
				Debug.LogError("DefendRewardReqNetTask.IsNetworkError");
			}
			else if (defendRewardReqNetTask2.Result == 0)
			{
				m_arenaBattleReportUIController.UpdateArenaDefendRewardInfo(0);
				m_mainCtrl.UpdateRedPoint();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GetRewardSuccessTip);
			}
		};
		defendRewardReqNetTask.Start();
	}

	private void StartSendShareBattleRecord(ulong p1)
	{
		if (!ArenaHelper._0024Neb())
		{
			return;
		}
		ArenaSendShareBattleRecordReqNetTask arenaSendShareBattleRecordReqNetTask = new ArenaSendShareBattleRecordReqNetTask(p1, 0);
		arenaSendShareBattleRecordReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaSendShareBattleRecordReqNetTask arenaSendShareBattleRecordReqNetTask2))
			{
				Debug.LogError("ArenaSendShareBattleRecordReqNetTask == null");
			}
			else if (arenaSendShareBattleRecordReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaSendShareBattleRecordReqNetTask.IsNetworkError");
			}
			else if (arenaSendShareBattleRecordReqNetTask2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ArenaBattleReportShareSuccess));
			}
		};
		arenaSendShareBattleRecordReqNetTask.Start();
	}

	private void EventOnGetAchievementReward(int p1)
	{
		if (!ArenaHelper._0024Neb())
		{
			return;
		}
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, p1, p3: false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2))
			{
				Debug.LogError("ArenaOpponentAttackReqNetTask == null");
			}
			else if (missionCompletedConfirmReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaOpponentAttackReqNetTask.IsNetworkError");
			}
			else if (missionCompletedConfirmReqNetTask2.Result == 0)
			{
				m_mainCtrl.UpdateRedPoint();
				List<ILBGamePlayerProcessingMissionBase> p2 = m_playerContext.GamePlayer._0024nyD(MissionType.MissionType_ArenaChallenge).ToList();
				List<int> p3 = m_playerContext.GamePlayer._0024NyD().ToList();
				m_arenaAchievementUIController.UpdateView(p2, p3, MissionType.MissionType_ArenaChallenge);
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void EventOnGetMapDefendAchievementReward(int p1, int p2)
	{
		ArenaDefendAchievementRewardReqNetTask arenaDefendAchievementRewardReqNetTask = new ArenaDefendAchievementRewardReqNetTask(p2);
		arenaDefendAchievementRewardReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaDefendAchievementRewardReqNetTask arenaDefendAchievementRewardReqNetTask2))
			{
				Debug.LogError("ArenaDefendAchievementRewardReqNetTask == null");
			}
			else if (arenaDefendAchievementRewardReqNetTask2.IsNetworkError)
			{
				Debug.LogError("ArenaDefendAchievementRewardReqNetTask.IsNetworkError");
			}
			else if (arenaDefendAchievementRewardReqNetTask2.Result == 0)
			{
				m_arenaDefendMapUIController.UpdateDefendMapItemList(ArenaPlayerInfo, p2: false);
				m_mainCtrl.UpdateRedPoint();
				ShowRewardUITask.StartUITask(arenaDefendAchievementRewardReqNetTask2.Rewards);
			}
		};
		arenaDefendAchievementRewardReqNetTask.Start();
	}

	private void OnArenaBattleSweepReq(ulong p1)
	{
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		ArenaBattleSweepReqNetTask arenaBattleSweepReqNetTask = new ArenaBattleSweepReqNetTask(p1);
		arenaBattleSweepReqNetTask.EventOnStop += (Task task) =>
		{
			if (task is ArenaBattleSweepReqNetTask arenaBattleSweepReqNetTask2)
			{
				if (arenaBattleSweepReqNetTask2.Result == 0)
				{
					if (m_arenaSweepUIController != null)
					{
						m_arenaSweepUIController.CloseUI();
					}
					m_mainCtrl.UpdateRedPoint();
					collection.CollectFromTaskAfterReceive(task);
					ArenaSweepResultUITask.StartTask(collection);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(arenaBattleSweepReqNetTask2.Result);
				}
			}
		};
		arenaBattleSweepReqNetTask.Start();
	}

	private void EventOnArenaFlushOpponentsNtf()
	{
		m_mainCtrl.UpdateOpponentListInfo(ArenaPlayerInfo.Opponents);
	}

	private void EventOnInitArenaSeasonNtf()
	{
		m_playerContext.GamePlayer._0024yaD(GameFunctionType.GameFunctionType_ArenaDefendMap);
		UpdateActorInfo();
		m_arenaIntegralRankUIController.UpdateStaticItemInfo();
		if (m_arenaIntegralRankUIController.IsEnable)
		{
			m_arenaIntegralRankUIController.UpdateRankItemList(ArenaPlayerInfo, m_playerContext.GamePlayer.ArenaTopRankPlayers);
		}
		if (m_arenaDefendMapUIController.IsEnable)
		{
			m_arenaDefendMapUIController.UpdateDefendMapItemList(ArenaPlayerInfo, p2: false);
		}
		if (m_arenaBattleReportUIController.IsEnable)
		{
			m_arenaBattleReportUIController.UpdateArenaDefendRewardInfo(m_playerContext.GamePlayer._0024xHD());
			m_arenaBattleReportUIController.UpdateReportItemList(m_playerContext.GamePlayer._0024DHD().ToList());
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateOpponentListInfo(ArenaPlayerInfo.Opponents);
			m_mainCtrl.ShowOrHideRefreshOpponentBox(ArenaPlayerInfo, p2: false);
			m_mainCtrl.UpdateRedPoint();
		}
	}

	private void EventOnArenaReceiveLevelReward(int p1, int p2, List<BagItem> p3)
	{
		if (p2 != 0)
		{
			m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_ArenaDefendMap, p2);
		}
		m_mainCtrl.UpdateRedPoint();
	}
}
