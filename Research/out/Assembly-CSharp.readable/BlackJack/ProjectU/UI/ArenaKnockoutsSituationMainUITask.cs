using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ArenaKnockoutsSituationMainUITask(string p1) : UITask(typeof(ArenaKnockoutsSituationMainUITask).Name)
{
	private enum PipeLineStateMaskType
	{
		Init
	}

	private float m_tickTime = 20f;

	private float m_nowTickedTime;

	private ArenaKnockoutsSituationMainUIController m_mainController;

	private new ProjectUPlayerContext m_playerContext;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ArenaKnockoutsSituationMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaKnockoutPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArenaKnockoutsSituationMainUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaKnockoutsSituationMainUIController"),
			m_ctrlName = "ArenaKnockoutsSituationMainUIController"
		}
	};

	private int m_seasonId => ArenaKnockoutsHelper.GetCurrentOrBreakSeasonId();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArenaKnockoutsSituationMainUITask StartUITask(UIIntentReturnable p1, Action p2 = null)
	{
		if (!(UIManager.Instance.StartUITask(p1, p2: true, p3: false, p2) is ArenaKnockoutsSituationMainUITask result))
		{
			Debug.LogError("start ArenaKnockoutsSituationMainUITask Error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterListener();
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_nowTickedTime += Time.deltaTime;
		if (m_nowTickedTime > m_tickTime)
		{
			Debug.Log("定时刷新赛程UI 发送获取数据请求");
			m_playerContext.SendPeakArenaPlayOffInfoGetReq(m_seasonId);
			m_nowTickedTime = 0f;
		}
	}

	protected override void ClearContextOnPause()
	{
		base.ClearContextOnPause();
		Clear();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return base.IsNeedUpdateDataCache();
	}

	protected override void UpdateDataCache()
	{
		base.UpdateDataCache();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return base.IsNeedLoadDynamicRes();
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return base.CollectAllDynamicResForLoad();
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void UpdateView()
	{
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.Init))
		{
			Init();
			RefreshUI();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		EnablePipelineStateMask(PipeLineStateMaskType.Init);
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainController = m_uiCtrlArray[0] as ArenaKnockoutsSituationMainUIController;
			if (m_mainController == null)
			{
				Debug.LogError("ArenaKnockoutsSituationMainUIController is Null!");
			}
			else
			{
				RegisterListener();
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		UnRegisterListener();
		Clear();
		base.ClearAllContextAndRes();
	}

	private void RegisterListener()
	{
		m_mainController.SetButtonClickListener("m_backButton", OnBackBtnClick);
		m_mainController.SetButtonClickListener("m_moneyUI", OnAddCoinBtnClick);
		m_mainController.SetButtonClickListener("m_coinAddButton", OnAddCoinBtnClick);
		m_mainController.SetButtonClickListener("m_diamondUI", OnAddDiamondBtnClick);
		m_mainController.SetButtonClickListener("m_diamondAddButton", OnAddDiamondBtnClick);
		m_mainController.SetButtonClickListener("m_filterButton", OnFilterBtnClick);
		m_mainController.m_filterUIController.EventOnTeamBtnClick += OnFilterTeamBtnClick;
		m_mainController.m_filterUIController.EventOnCloseFilterBtnClick += OnFilterCloseBtnClick;
		m_mainController.EventOnOpenBetPanelBtnClick += OnOpenBetPanelBtnClick;
		m_mainController.SetButtonClickListener("m_ticketUI", OnOpenBuyTicketPanelBtnClick);
		m_mainController.SetButtonClickListener("m_ticketAddButton", OnOpenBuyTicketPanelBtnClick);
		m_mainController.m_buyTicketsUIController.EventOnBuyTicketBtnClick += OnBuyTicketBtnClick;
		m_mainController.m_betUIController.EventOnBetBtnClick += OnBetBtnClick;
		m_mainController.m_betUIController.EventOnMinusBtnClick += OnBetMinusBtnClick;
		m_mainController.m_betUIController.EventOnAddBtnClick += OnBetAddBtnClick;
		m_mainController.m_betUIController.EventOnMaxBtnCLick += OnBetMaxBtnClick;
		m_mainController.m_betUIController.EventOnBGBtnClick += OnBetPanelBGBtnClick;
		m_mainController.SetButtonClickListener("m_knockoutsInfoPanelButton", OnKnockoutsInfoOpenBtnClick);
		m_mainController.m_knockoutsInfoUIController.EventOnClosePanel += OnKnockoutsInfoPanelCloseBtnClick;
		m_mainController.EventOnReplayBattle += OnOpenReplayPanelBtnClick;
		m_mainController.EventOnWatchBattle += OnOpenWatchBattlePanelBtnClick;
		m_playerContext.EventOnPeakArenaPlayOffInfoUpdate += RefreshUI;
		Singleton<EventManager>.Instance._0024Wob<ulong>(EventID.ArenaKnockouts_WatchBattleReplay, OnReplayItemBtnClick);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.ArenaKnockouts_WatchBattleLive, OnWatchBattleLiveBtnClick);
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += OnDisConnect;
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		m_mainController.m_buyTicketsUIController.m_blackBG.AddClickListener(OnBuyTicketPanelBgBtnClick);
	}

	private void UnRegisterListener()
	{
		m_mainController.m_filterUIController.EventOnTeamBtnClick -= OnFilterTeamBtnClick;
		m_mainController.m_filterUIController.EventOnCloseFilterBtnClick -= OnFilterCloseBtnClick;
		m_mainController.EventOnOpenBetPanelBtnClick -= OnOpenBetPanelBtnClick;
		m_mainController.m_buyTicketsUIController.EventOnBuyTicketBtnClick -= OnBuyTicketBtnClick;
		m_mainController.m_betUIController.EventOnBetBtnClick -= OnBetBtnClick;
		m_mainController.m_betUIController.EventOnMinusBtnClick -= OnBetMinusBtnClick;
		m_mainController.m_betUIController.EventOnAddBtnClick -= OnBetAddBtnClick;
		m_mainController.m_betUIController.EventOnMaxBtnCLick -= OnBetMaxBtnClick;
		m_mainController.m_betUIController.EventOnBGBtnClick -= OnBetPanelBGBtnClick;
		m_mainController.m_knockoutsInfoUIController.EventOnClosePanel -= OnKnockoutsInfoPanelCloseBtnClick;
		m_mainController.EventOnReplayBattle -= OnOpenReplayPanelBtnClick;
		m_mainController.EventOnWatchBattle -= OnOpenWatchBattlePanelBtnClick;
		m_playerContext.EventOnPeakArenaPlayOffInfoUpdate -= RefreshUI;
		Singleton<EventManager>.Instance._0024zob<ulong>(EventID.ArenaKnockouts_WatchBattleReplay, OnReplayItemBtnClick);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.ArenaKnockouts_WatchBattleLive, OnWatchBattleLiveBtnClick);
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= OnDisConnect;
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void OnDisConnect()
	{
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		UnRegisterListener();
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running)
		{
			m_playerContext.SendPeakArenaPlayOffInfoGetReq(m_seasonId);
		}
	}

	private void OnBackBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnBackBtnClick");
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			OnBackBtnClickInternal();
		}, FadeStyle.Black, -1f, 0f);
	}

	private void OnAddCoinBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnAddCoinBtnClick");
		ItemGetApproachUITask.StartFromCurrency(ItemType.ItemType_Currency, 1, m_currIntent);
	}

	private void OnAddDiamondBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnAddDiamondBtnClick");
		ItemGetApproachUITask.StartFromCurrency(ItemType.ItemType_Currency, 2, m_currIntent);
	}

	private void OnFilterBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnFilterBtnClick");
		m_mainController.m_filterUIController.SetPlayerTag(m_playerContext.GamePlayer._0024qZd());
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_filterPanel, "Show"));
	}

	private void OnSessionPanelBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnSessionPanelBtnClick");
	}

	private void OnFilterTeamBtnClick(ArenaKnockoutsGroupType p1)
	{
		Debug.Log($"OnFilterTeamBtnClick  {Enum.GetName(typeof(ArenaKnockoutsGroupType), p1)}");
		m_mainController.SetGroupType(p1, p2: false);
		OnFilterCloseBtnClick();
	}

	private void OnFilterCloseBtnClick()
	{
		Debug.Log("OnFilterCloseBtnClick");
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_filterPanel, "Close"));
	}

	private void OnOpenBuyTicketPanelBtnClick(UIControllerBase p1)
	{
		Debug.Log("OnOpenBuyTicketPanelBtnClick");
		if (!m_playerContext.GamePlayer._0024Ebe(1, out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		m_mainController.m_buyTicketsUIController.RefreshUI();
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_buyTicketPanel, "Show"));
	}

	private void OnBuyTicketBtnClick()
	{
		Debug.Log("OnBuYTicketBtnClick");
		ArenaKnockoutBuyTicketNetTask arenaKnockoutBuyTicketNetTask = new ArenaKnockoutBuyTicketNetTask();
		arenaKnockoutBuyTicketNetTask.EventOnStop += (Task p1) =>
		{
			Debug.Log("buyTicketNetTask.EventOnStop");
			if (!(p1 is ArenaKnockoutBuyTicketNetTask arenaKnockoutBuyTicketNetTask2))
			{
				Debug.LogError("Network Error");
			}
			else if (!arenaKnockoutBuyTicketNetTask2.IsNetworkError && arenaKnockoutBuyTicketNetTask2.Result == 0)
			{
				Debug.Log("netTask.Result:" + arenaKnockoutBuyTicketNetTask2.Result);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PurchasePeakArenaStakeSuccess);
				RefreshUI();
				PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_buyTicketPanel, "Close"));
			}
			else
			{
				Debug.Log("netTask.Result:" + arenaKnockoutBuyTicketNetTask2.Result);
				CommonUtility.ShowErrorCodeStringInfo(arenaKnockoutBuyTicketNetTask2.Result);
			}
		};
		arenaKnockoutBuyTicketNetTask.Start();
	}

	private void OnBuyTicketPanelBgBtnClick()
	{
		Debug.Log("OnBuyTicketPanelBgBtnClick");
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_buyTicketPanel, "Close"));
	}

	private void OnOpenBetPanelBtnClick(ArenaKnockoutsPlayerItemUIController p1)
	{
		try
		{
			Debug.Log("OnOpenBetPanelBtnClick");
			if (ArenaKnockoutsHelper.GetMaxBetTicketCountOneDay() - ArenaKnockoutsHelper.GetUsedTicketCountToday() == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaStakeDailyLimitTip);
				return;
			}
			if (ArenaKnockoutsHelper.GetPlayerTotalTicketCount() == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaStakeNoneTip);
				return;
			}
			if (p1.m_knockoutsPlayerInfo.UserSummary == null)
			{
				Debug.LogError("playerItemUIController.m_knockoutsPlayerInfo.UserSummary is null");
				return;
			}
			p1.m_knockoutsPlayerInfo.LatestPlayerBattleState(out var _, out var _, out var p4);
			if (p4 == null)
			{
				Debug.LogError("matchupInfo is null");
				return;
			}
			string userId = p1.m_knockoutsPlayerInfo.UserSummary.UserId;
			m_playerContext.GamePlayer._0024xZd(p4.MatchupId, userId, 1, out var p5);
			if (p5 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(p5);
				return;
			}
			m_mainController.m_betUIController.m_currentBetCount = ArenaKnockoutsHelper.DefaultBetCount;
			m_mainController.m_betUIController.SetInfoOnOpen(p4.MatchupId, userId);
			m_mainController.m_betUIController.RefreshUI();
			PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_betPanel, "Show"));
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			m_mainController.m_betPanel.SetToUIStateExtra("Close", p2: true);
		}
	}

	private void OnBetBtnClick(ArenaKnockoutsBetUIController p1)
	{
		Debug.Log("OnBetBtnClick");
		Debug.Log(p1.m_inputField.text);
		if (m_playerContext.GamePlayer._0024mZd(p1.m_matchUpId) != ArenaKnockoutsMatchState.NotStarted)
		{
			PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_betPanel, "Close"));
			return;
		}
		ArenaKnockoutBeNetTask arenaKnockoutBeNetTask = new ArenaKnockoutBeNetTask(p1.m_matchUpId, p1.m_userId, p1.m_currentBetCount);
		arenaKnockoutBeNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is ArenaKnockoutBeNetTask arenaKnockoutBeNetTask2))
			{
				Debug.LogError("NetworkError");
			}
			else
			{
				if (!arenaKnockoutBeNetTask2.IsNetworkError && arenaKnockoutBeNetTask2.Result == 0)
				{
					string userId = p1.m_userId;
					int matchUpId = p1.m_matchUpId;
					string name = ArenaKnockoutsHelper.GetUserSummaryFromId(userId).Name;
					long num = m_playerContext.GamePlayer._0024fbe(matchUpId, userId);
					TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_PeakArenaStakeSuccessTip.GetString(), name, num.ToString()));
					RefreshUI();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(arenaKnockoutBeNetTask2.Result);
				}
				PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_betPanel, "Close"));
			}
		};
		arenaKnockoutBeNetTask.Start();
	}

	private void OnBetMinusBtnClick(ArenaKnockoutsBetUIController p1)
	{
		Debug.Log("OnBetMinusBtnClick");
		int currentBetCount = m_mainController.m_betUIController.m_currentBetCount;
		currentBetCount--;
		m_mainController.m_betUIController.m_currentBetCount = Mathf.Max(1, currentBetCount);
		RefreshUI();
	}

	private void OnBetAddBtnClick(ArenaKnockoutsBetUIController p1)
	{
		Debug.Log("OnBetAddBtnClick");
		int currentBetCount = m_mainController.m_betUIController.m_currentBetCount;
		currentBetCount++;
		int a = Mathf.Min(ArenaKnockoutsHelper.GetMaxBetTicketCountOneDay() - ArenaKnockoutsHelper.GetUsedTicketCountToday(), ArenaKnockoutsHelper.GetPlayerTotalTicketCount());
		Debug.Log("lastCanBetCount: " + a);
		m_mainController.m_betUIController.m_currentBetCount = Mathf.Min(a, currentBetCount);
		RefreshUI();
	}

	private void OnBetMaxBtnClick(ArenaKnockoutsBetUIController p1)
	{
		Debug.Log("OnBetMaxBtnClick");
		int currentBetCount = Mathf.Min(ArenaKnockoutsHelper.GetMaxBetTicketCountOneDay() - ArenaKnockoutsHelper.GetUsedTicketCountToday(), ArenaKnockoutsHelper.GetPlayerTotalTicketCount());
		m_mainController.m_betUIController.m_currentBetCount = currentBetCount;
		RefreshUI();
	}

	private void OnBetPanelBGBtnClick()
	{
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_betPanel, "Close"));
	}

	private void OnKnockoutsInfoOpenBtnClick(UIControllerBase p1)
	{
		m_mainController.m_knockoutsInfoUIController.UpdateKnockoutsInfo();
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_knockoutsInfoPanel, "Show"));
	}

	private void OnKnockoutsInfoPanelCloseBtnClick()
	{
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_knockoutsInfoPanel, "Close"));
	}

	private void OnOpenWatchBattlePanelBtnClick(ArenaKnockoutsBattleBtnUIController p1)
	{
		Debug.Log("OnOpenWatchBattlePanelBtnClick");
		new PeakArenaBattleLiveRoomMatchInfoReqNetTask(p1.m_matchUpInfo.MatchupId).Send((PeakArenaBattleLiveRoomMatchInfoReqNetTask peakArenaBattleLiveRoomMatchInfoReqNetTask) =>
		{
			if (peakArenaBattleLiveRoomMatchInfoReqNetTask.Result == 0)
			{
				m_mainController.m_watchBattlePanelUIController.SetInfo(WatchBattlePanelType.Live, p1.m_matchUpInfo, peakArenaBattleLiveRoomMatchInfoReqNetTask.RoomCreateTime);
				m_mainController.m_watchBattlePanelUIController.EnablePanel(p1: true);
			}
		});
	}

	private void OnWatchBattleLiveBtnClick(int p1)
	{
		Debug.Log("OnWatchBattleLiveBtnClick");
		if (PeakArenaDataUtils.GetMatchupInfoState(p1) == ArenaKnockoutsMatchState.Fighting)
		{
			PeakArenaUtils.WatchBattle(p1);
		}
		else
		{
			m_mainController.m_watchBattlePanelUIController.NoFightingBattle();
		}
	}

	private void OnOpenReplayPanelBtnClick(ArenaKnockoutsBattleBtnUIController p1)
	{
		Debug.Log("OnReplayBtnClick");
		if (p1.m_matchUpInfo.BattleInfos.Count <= 0 || p1.m_matchUpInfo.BattleInfos.get_Item(0).BattleReportId == 0L)
		{
			Debug.Log($"该战斗没有战报 matchUpId: {p1.m_matchUpInfo.MatchupId.ToString()}");
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaNoBattleReplay);
		}
		else
		{
			_ = p1.m_matchUpInfo.MatchupId;
			m_mainController.m_watchBattlePanelUIController.SetInfo(WatchBattlePanelType.Replay, p1.m_matchUpInfo, 0L);
			m_mainController.m_watchBattlePanelUIController.EnablePanel(p1: true);
		}
	}

	private void OnReplayItemBtnClick(ulong p1)
	{
		Debug.Log($"OnReplayItemBtnClick reportId: {p1.ToString()}");
		PeakArenaUtils.PlayBackReport(p1, PeakArenaBattleReportPlaybackSource.KnockoutSituation, p3: true, (int)m_mainController.m_currentGroupType);
	}

	private void Init()
	{
		if (m_currIntent is UIIntentReturnable uIIntentReturnable && uIIntentReturnable.TryGetParam("SelectGroupType", out var p) && (ArenaKnockoutsGroupType)p != ArenaKnockoutsGroupType.GroupNone)
		{
			m_mainController.SetGroupType((ArenaKnockoutsGroupType)p, p2: false);
			Debug.Log("打开选择的组界面:" + p.ToString());
		}
		else if (ArenaKnockoutsHelper.CheckArenaRoundFinish(4))
		{
			m_mainController.SetGroupType(ArenaKnockoutsGroupType.Finals, p2: false);
			Debug.Log("当前第四轮比赛都已结束 默认打开Final组界面");
		}
		else
		{
			string p2 = m_playerContext.GamePlayer._0024qkD();
			ArenaKnockoutsGroupType arenaKnockoutsGroupType = m_playerContext.GamePlayer._0024qZd();
			if (arenaKnockoutsGroupType != ArenaKnockoutsGroupType.GroupNone && !m_playerContext.GamePlayer._0024rZd(p2))
			{
				m_mainController.SetGroupType(arenaKnockoutsGroupType, p2: false);
				Debug.Log("当前第四轮比赛未结束 玩家参与了淘汰赛  默认打开玩家组界面");
			}
			else
			{
				m_mainController.SetGroupType(ArenaKnockoutsGroupType.GroupA, p2: false);
				Debug.Log("当前第四轮比赛未结束 默认打开A组界面");
			}
		}
		m_mainController.m_scrollView.verticalNormalizedPosition = 1f;
		Debug.Log($"当前赛季id：{m_seasonId.ToString()}");
		m_mainController.m_sessionNumberText.text = ArenaKnockoutsHelper.GetCurrentOrBreakSeasonShowId().ToString();
	}

	private void Clear()
	{
		m_nowTickedTime = 0f;
	}

	private void OnBackBtnClickInternal()
	{
		Pause();
		ReturnPrevUITask();
	}

	private void RefreshUI()
	{
		m_mainController.RefreshKnockoutsUI(p1: true);
	}
}
