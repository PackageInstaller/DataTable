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

public class ArenaUITask(string _1) : UITask(_1)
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

	private ArenaPlayerInfo ArenaPlayerInfo => m_playerContext.GamePlayer._0024KBD();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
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
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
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
		return base.OnResume(_1, _1);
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

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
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
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_hasGotArenaIntegralRankList = false;
		m_hasGotBattleReportList = false;
		_1.GetStructParam<ArenaPanelType>(PanelType);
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
			ArenaPlayerSimpleInfo arenaPlayerSimpleInfo;
			bool flag;
			if (m_isRevenge)
			{
				arenaPlayerSimpleInfo = m_arenaRevengePlayerSimpleInfo;
				flag = false;
			}
			else
			{
				arenaPlayerSimpleInfo = ArenaPlayerInfo.Opponents.get_Item(m_curOpponenetPlayerIndex);
				flag = m_curOpponenetPlayerIndex == 0;
			}
			m_opponentFormationUIController.UpdateOpponentFormationInfo(arenaPlayerSimpleInfo, m_arenaBattleMapId, flag);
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
		m_playerContext.GamePlayer._0024gJd(PlayerContext_OnCurrencyChange);
		Singleton<EventManager>.Instance._0024MNb(EventID.Arena_SweepResultUpdate, EventOnArenaSweepResultUpdate);
		Singleton<EventManager>.Instance._0024MNb(EventID.Arena_PauseCurrencyChange, OnPauseCurrencyChange);
		Singleton<EventManager>.Instance._0024MNb(EventID.Arena_ResumeCurrencyChange, OnResumeCurrencyChange);
	}

	protected void UnregisterEvents()
	{
		m_playerContext.EventOnArenaReceiveLevelReward -= EventOnArenaReceiveLevelReward;
		m_playerContext.EventOnArenaFlushOpponentsNtf -= EventOnArenaFlushOpponentsNtf;
		m_playerContext.EventOnInitArenaSeasonNtf -= EventOnInitArenaSeasonNtf;
		m_playerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		m_playerContext.GamePlayer._0024GJd(PlayerContext_OnCurrencyChange);
		Singleton<EventManager>.Instance._0024pNb(EventID.Arena_SweepResultUpdate, EventOnArenaSweepResultUpdate);
		Singleton<EventManager>.Instance._0024pNb(EventID.Arena_PauseCurrencyChange, OnPauseCurrencyChange);
		Singleton<EventManager>.Instance._0024pNb(EventID.Arena_ResumeCurrencyChange, OnResumeCurrencyChange);
	}

	private bool IsNeedUpdatePipeLine(PipeLineUpdateMode _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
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

	public static ArenaUITask StartUITask(ArenaPanelType _1 = ArenaPanelType.None, Action _1 = null, UIIntent _1 = null)
	{
		if (!ArenaHelper._0024GDb())
		{
			_1?.Invoke();
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ArenaUITask).Name);
		uIIntentReturnable.SetParam(PanelType, _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as ArenaUITask;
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
			m_arenaCurrencyUIController.UpdateHonor(gamePlayer._0024BeD(CurrencyType.CurrencyType_OldWorldCoin2));
			m_arenaCurrencyUIController.UpdateCrystal(gamePlayer._0024BeD(CurrencyType.CurrencyType_Crystal));
			m_arenaCurrencyUIController.UpdateArenaTicket(gamePlayer._0024oBD());
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		m_isPauseCurrencyChange = false;
		UpdateActorInfo();
	}

	private void PlayerContext_OnCurrencyChange(CurrencyType _1, long _1)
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

	private void TryBuyArenaTicket(bool _1 = true)
	{
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_ArenaTicketBuyNums);
		if (m_playerContext.GamePlayer._0024KBD().BoughtTicketTimes >= num)
		{
			if (_1)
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

	private void OnPathCb(ItemType _1, int _1)
	{
		ItemGetApproachUITask.StartFromCurrency(_1, _1, m_currIntent);
	}

	private void OnArenaCloseButtonClick(UIControllerBase _1)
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

	private void OnArenaExplainButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Arena);
	}

	private void OnArenaReportButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			if (!m_hasGotBattleReportList)
			{
				OnArenaReportListReq();
				return;
			}
			m_arenaBattleReportUIController.UpdateArenaDefendRewardInfo(m_playerContext.GamePlayer._0024WBD());
			m_arenaBattleReportUIController.UpdateReportItemList(m_playerContext.GamePlayer._0024dBD().ToList());
		}
	}

	private void OnArenaAchievementButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			List<ILBGamePlayerProcessingMissionBase> list = m_playerContext.GamePlayer._0024TRD(MissionType.MissionType_ArenaChallenge).ToList();
			List<int> list2 = m_playerContext.GamePlayer._0024uRD().ToList();
			m_arenaAchievementUIController.UpdateView(list, list2, MissionType.MissionType_ArenaChallenge);
		}
	}

	private void OnArenaRankButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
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

	private void OnArenaRefreshButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			m_refreshTimer = 0f;
			m_mainCtrl.ShowOrHideRefreshOpponentBox(ArenaPlayerInfo, _1: true);
		}
	}

	private void OnArenaSweepButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024hDb())
		{
			m_arenaSweepUIController.UpdateInfo(ArenaPlayerInfo);
		}
	}

	private void OnArenaRefreshConfirmButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			OnArenaFlushOpponentsReq(_1: false);
			m_mainCtrl.ShowOrHideRefreshOpponentBox(null, _1: false);
		}
	}

	private void OnArenaRefreshCancelButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.ShowOrHideRefreshOpponentBox(null, _1: false);
	}

	private void OnArenaDefendMapButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			m_arenaDefendMapUIController.UpdateDefendMapItemList(ArenaPlayerInfo, _1: true);
		}
	}

	private void OnArenaShopButtonClick(UIControllerBase _1)
	{
		WindowJump.JumpToStore(StoreId.StoreId_OldWorldClassic, 0, CurrentIntent);
	}

	private void OnArenaRewardButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			ArenaRewardUITask.StartUITask();
		}
	}

	private void OnArenaAttackLeftOpponentButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			m_curOpponenetPlayerIndex = 2;
			OnArenaOpponentViewReq(m_curOpponenetPlayerIndex);
		}
	}

	private void OnArenaAttackMysteryOpponentButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			m_curOpponenetPlayerIndex = 0;
			OnArenaOpponentViewReq(m_curOpponenetPlayerIndex);
		}
	}

	private void OnArenaAttackRightOpponentButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			m_curOpponenetPlayerIndex = 1;
			OnArenaOpponentViewReq(m_curOpponenetPlayerIndex);
		}
	}

	private void OnQuickCb(UIControllerBase _1)
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnReportRevengeButtonClick(ulong _1)
	{
		if (ArenaHelper._0024GDb())
		{
			if (!ArenaHelper._0024NDb())
			{
				TryBuyArenaTicket(_1: false);
				TipWindowUITask.ShowTipWindow(4510, TipWindowUITask.TipType.Normal);
			}
			else
			{
				m_curReportRevengeInstance = _1;
				OnArenaOpponentRevengeViewReq(m_curReportRevengeInstance);
			}
		}
	}

	private void OnReportShareButtonClick(ulong _1)
	{
		if (!ArenaHelper._0024GDb())
		{
			return;
		}
		int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_ArenaShareBattleRecordTimesDaily);
		if (m_playerContext.GamePlayer._0024FOd() < num)
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ArenaBattleReportShareMessage), num - m_playerContext.GamePlayer._0024FOd()), () =>
			{
				StartSendShareBattleRecord(_1);
			}, null);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ArenaBattleReportShareTimesNotEnoughTip));
		}
	}

	private void OnReportReviewButtonClick(ArenaBattleReportInfo _1)
	{
		if (ArenaHelper._0024GDb())
		{
			OnArenBattleReportPlayBackDataReq(_1);
		}
	}

	private void OnOpponentFormationCloseButtonClick(UIControllerBase _1)
	{
		m_opponentFormationUIController.ShowOrHideOpponentUIPanel(_1: false);
		m_opponentFormation3DController.CloseOpponent3DInfoPanel();
	}

	private void OnAutoBattleButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			if (!ArenaHelper._0024NDb())
			{
				TryBuyArenaTicket(_1: false);
				TipWindowUITask.ShowTipWindow(4510, TipWindowUITask.TipType.Normal);
			}
			else if (m_isRevenge)
			{
				OnArenaOpponentRevengeReq(m_curReportRevengeInstance, _1: true);
			}
			else
			{
				OnArenaOpponentAttackReq(_1: true);
			}
		}
	}

	private void OnManualBattleButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			if (!ArenaHelper._0024NDb())
			{
				TryBuyArenaTicket(_1: false);
				TipWindowUITask.ShowTipWindow(4510, TipWindowUITask.TipType.Normal);
			}
			else if (m_isRevenge)
			{
				OnArenaOpponentRevengeReq(m_curReportRevengeInstance, _1: false);
			}
			else
			{
				OnArenaOpponentAttackReq(_1: false);
			}
		}
	}

	private void OnDefendMapReplaceMapConfirmButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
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

	private void OnDefendButtonClick(int _1)
	{
		if (ArenaHelper._0024GDb())
		{
			ArenaHelper._0024eDb(_1, UIManager.Instance.FindUITaskWithName(typeof(ArenaUITask).Name));
		}
	}

	private void OnDefendMapItemClick(int _1)
	{
		if (m_playerContext.GamePlayer._0024KUd(GameFunctionType.GameFunctionType_ArenaDefendMap, _1))
		{
			m_mainCtrl.UpdateRedPoint();
		}
	}

	private void OnBuyCrystalButtonClick(UIControllerBase _1)
	{
		StoreUITask.StartUITask(StoreId.StoreId_Recharge);
	}

	private void OnBuyTicketButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			TryBuyArenaTicket();
		}
	}

	private void OnComfirmBuyTicketButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			m_buyChallengeTicketUIController.ClosePanel(_1: true);
			OnBuyChallengeTickReq();
		}
	}

	private void OnDefendRewardButtonClick(UIControllerBase _1)
	{
		if (ArenaHelper._0024GDb())
		{
			OnGetDefendRewardReq();
		}
	}

	private void OnArenaSweepExplainButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_ArenaSweep);
	}

	private void OnArenaSweepConfirmButtonClick(UIControllerBase _1)
	{
		ArenaSweepUIController arenaSweepUIController = _1 as ArenaSweepUIController;
		if (arenaSweepUIController != null && arenaSweepUIController.CanSweep)
		{
			OnArenaBattleSweepReq(arenaSweepUIController.ReportInstanceId);
		}
	}

	private void GetArenaPlayerInfo()
	{
		ArenaPlayerInfoGetNetTask arenaPlayerInfoGetNetTask = new ArenaPlayerInfoGetNetTask();
		arenaPlayerInfoGetNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaPlayerInfoGetNetTask arenaPlayerInfoGetNetTask2))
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

	private void OnArenaOpponentViewReq(int _1)
	{
		ArenaOpponentViewNetTask arenaOpponentViewNetTask = new ArenaOpponentViewNetTask(_1);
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

	private void OnArenaOpponentAttackReq(bool _1)
	{
		if (m_charInsInfos.Count == 0)
		{
			Debug.LogError("[Arena] 对手阵容获取失败，不能开始战斗！");
			return;
		}
		ArenaOpponentAttackReqNetTask arenaOpponentAttackReqNetTask = new ArenaOpponentAttackReqNetTask(_1);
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
				int num = m_playerContext.GamePlayer._0024Gfd(0);
				ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(num);
				Singleton<BattleManager>.Instance.StartBattle(configDataArenaBattleInfo.BattleSceneId, false, true);
			}
		};
		arenaOpponentAttackReqNetTask.Start();
	}

	private void OnArenaOpponentRevengeReq(ulong _1, bool _1)
	{
		if (m_charInsInfos.Count == 0)
		{
			Debug.Log("[Arena] 复仇对手阵容初始化失败，不能开始战斗！");
			return;
		}
		ArenaOpponentRevengeReqNetTask arenaOpponentRevengeReqNetTask = new ArenaOpponentRevengeReqNetTask(_1, _1);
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
				int num = m_playerContext.GamePlayer._0024Gfd(0);
				ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(num);
				Singleton<BattleManager>.Instance.StartBattle(configDataArenaBattleInfo.BattleSceneId, false, true);
			}
		};
		arenaOpponentRevengeReqNetTask.Start();
	}

	private void OnArenaRankListReq()
	{
		ArenaRankListReqNetTask arenaRankListReqNetTask = new ArenaRankListReqNetTask();
		arenaRankListReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaRankListReqNetTask arenaRankListReqNetTask2))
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
		arenaReportListReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaReportListReqNetTask arenaReportListReqNetTask2))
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
				m_arenaBattleReportUIController.UpdateArenaDefendRewardInfo(m_playerContext.GamePlayer._0024WBD());
				m_arenaBattleReportUIController.UpdateReportItemList(m_playerContext.GamePlayer._0024dBD().ToList());
			}
		};
		arenaReportListReqNetTask.Start();
	}

	private void OnArenaFlushOpponentsReq(bool _1)
	{
		ArenaFlushOpponentsReqNetTask arenaFlushOpponentsReqNetTask = new ArenaFlushOpponentsReqNetTask(_1);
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

	private void OnArenaOpponentRevengeViewReq(ulong _1)
	{
		ArenaOpponentRevengeViewNetTask arenaOpponentRevengeViewNetTask = new ArenaOpponentRevengeViewNetTask(_1);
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

	private void OnArenBattleReportPlayBackDataReq(ArenaBattleReportInfo _1)
	{
		ArenaBattleReportPlayBackDataReqNetTask arenaBattleReportPlayBackDataReqNetTask = new ArenaBattleReportPlayBackDataReqNetTask(_1.InstanceId);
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
				ArenaHelper._0024dDb(arenaBattleReportPlayBackDataReqNetTask2.Report, _1: true);
			}
		};
		arenaBattleReportPlayBackDataReqNetTask.Start();
	}

	private void OnBuyChallengeTickReq()
	{
		BuyChallengeTicketReqNetTask buyChallengeTicketReqNetTask = new BuyChallengeTicketReqNetTask();
		buyChallengeTicketReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is BuyChallengeTicketReqNetTask buyChallengeTicketReqNetTask2))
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

	private void SelectDefendBattleMapReq(int _1)
	{
		SelectDefendBattleMapReqNetTask selectDefendBattleMapReqNetTask = new SelectDefendBattleMapReqNetTask(_1);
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
				m_arenaDefendMapUIController.UpdateDefendMapItemList(ArenaPlayerInfo, _1: false);
			}
		};
		selectDefendBattleMapReqNetTask.Start();
	}

	private void OnGetDefendRewardReq()
	{
		DefendRewardReqNetTask defendRewardReqNetTask = new DefendRewardReqNetTask();
		defendRewardReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is DefendRewardReqNetTask defendRewardReqNetTask2))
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

	private void StartSendShareBattleRecord(ulong _1)
	{
		if (!ArenaHelper._0024GDb())
		{
			return;
		}
		ArenaSendShareBattleRecordReqNetTask arenaSendShareBattleRecordReqNetTask = new ArenaSendShareBattleRecordReqNetTask(_1, 0);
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
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ArenaBattleReportShareSuccess));
			}
		};
		arenaSendShareBattleRecordReqNetTask.Start();
	}

	private void EventOnGetAchievementReward(int _1)
	{
		if (!ArenaHelper._0024GDb())
		{
			return;
		}
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_MissionLock, _1, false))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_GMTMissionLockTip);
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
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
				List<ILBGamePlayerProcessingMissionBase> list = m_playerContext.GamePlayer._0024TRD(MissionType.MissionType_ArenaChallenge).ToList();
				List<int> list2 = m_playerContext.GamePlayer._0024uRD().ToList();
				m_arenaAchievementUIController.UpdateView(list, list2, MissionType.MissionType_ArenaChallenge);
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void EventOnGetMapDefendAchievementReward(int _1, int _1)
	{
		ArenaDefendAchievementRewardReqNetTask arenaDefendAchievementRewardReqNetTask = new ArenaDefendAchievementRewardReqNetTask(_1);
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
				m_arenaDefendMapUIController.UpdateDefendMapItemList(ArenaPlayerInfo, _1: false);
				m_mainCtrl.UpdateRedPoint();
				ShowRewardUITask.StartUITask(arenaDefendAchievementRewardReqNetTask2.Rewards);
			}
		};
		arenaDefendAchievementRewardReqNetTask.Start();
	}

	private void OnArenaBattleSweepReq(ulong _1)
	{
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		ArenaBattleSweepReqNetTask arenaBattleSweepReqNetTask = new ArenaBattleSweepReqNetTask(_1);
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
		m_playerContext.GamePlayer._0024mUd(GameFunctionType.GameFunctionType_ArenaDefendMap);
		UpdateActorInfo();
		m_arenaIntegralRankUIController.UpdateStaticItemInfo();
		if (m_arenaIntegralRankUIController.IsEnable)
		{
			m_arenaIntegralRankUIController.UpdateRankItemList(ArenaPlayerInfo, m_playerContext.GamePlayer.ArenaTopRankPlayers);
		}
		if (m_arenaDefendMapUIController.IsEnable)
		{
			m_arenaDefendMapUIController.UpdateDefendMapItemList(ArenaPlayerInfo, _1: false);
		}
		if (m_arenaBattleReportUIController.IsEnable)
		{
			m_arenaBattleReportUIController.UpdateArenaDefendRewardInfo(m_playerContext.GamePlayer._0024WBD());
			m_arenaBattleReportUIController.UpdateReportItemList(m_playerContext.GamePlayer._0024dBD().ToList());
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateOpponentListInfo(ArenaPlayerInfo.Opponents);
			m_mainCtrl.ShowOrHideRefreshOpponentBox(ArenaPlayerInfo, _1: false);
			m_mainCtrl.UpdateRedPoint();
		}
	}

	private void EventOnArenaReceiveLevelReward(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			m_playerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_ArenaDefendMap, _1);
		}
		m_mainCtrl.UpdateRedPoint();
	}
}
