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

public class ArenaKnockoutsSituationMainUITask(string _1) : UITask(typeof(ArenaKnockoutsSituationMainUITask).Name)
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

	public static ArenaKnockoutsSituationMainUITask StartUITask(UIIntentReturnable _1, Action _1 = null)
	{
		if (!(UIManager.Instance.StartUITask(_1, _1: true, _1: false, _1) is ArenaKnockoutsSituationMainUITask result))
		{
			Debug.LogError("start ArenaKnockoutsSituationMainUITask Error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_currPipeLineCtx = GetPipeLineCtx();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterListener();
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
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

	private void InitPipeLineCtx(UIIntent _1)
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
		Singleton<EventManager>.Instance._0024QNb<ulong>(EventID.ArenaKnockouts_WatchBattleReplay, OnReplayItemBtnClick);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.ArenaKnockouts_WatchBattleLive, OnWatchBattleLiveBtnClick);
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += OnDisConnect;
		Singleton<EventManager>.Instance._0024qNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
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
		Singleton<EventManager>.Instance._0024tNb<ulong>(EventID.ArenaKnockouts_WatchBattleReplay, OnReplayItemBtnClick);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.ArenaKnockouts_WatchBattleLive, OnWatchBattleLiveBtnClick);
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= OnDisConnect;
		Singleton<EventManager>.Instance._0024SNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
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

	private void OnBackBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnBackBtnClick");
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			OnBackBtnClickInternal();
		}, FadeStyle.Black, -1f, 0f);
	}

	private void OnAddCoinBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnAddCoinBtnClick");
		ItemGetApproachUITask.StartFromCurrency(ItemType.ItemType_Currency, 1, m_currIntent);
	}

	private void OnAddDiamondBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnAddDiamondBtnClick");
		ItemGetApproachUITask.StartFromCurrency(ItemType.ItemType_Currency, 2, m_currIntent);
	}

	private void OnFilterBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnFilterBtnClick");
		m_mainController.m_filterUIController.SetPlayerTag(m_playerContext.GamePlayer._0024oYd());
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_filterPanel, "Show"));
	}

	private void OnSessionPanelBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnSessionPanelBtnClick");
	}

	private void OnFilterTeamBtnClick(ArenaKnockoutsGroupType _1)
	{
		Debug.Log($"OnFilterTeamBtnClick  {Enum.GetName(typeof(ArenaKnockoutsGroupType), _1)}");
		m_mainController.SetGroupType(_1, _1: false);
		OnFilterCloseBtnClick();
	}

	private void OnFilterCloseBtnClick()
	{
		Debug.Log("OnFilterCloseBtnClick");
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_filterPanel, "Close"));
	}

	private void OnOpenBuyTicketPanelBtnClick(UIControllerBase _1)
	{
		Debug.Log("OnOpenBuyTicketPanelBtnClick");
		if (!m_playerContext.GamePlayer._0024Cae(1, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		m_mainController.m_buyTicketsUIController.RefreshUI();
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_buyTicketPanel, "Show"));
	}

	private void OnBuyTicketBtnClick()
	{
		Debug.Log("OnBuYTicketBtnClick");
		ArenaKnockoutBuyTicketNetTask arenaKnockoutBuyTicketNetTask = new ArenaKnockoutBuyTicketNetTask();
		arenaKnockoutBuyTicketNetTask.EventOnStop += (Task task) =>
		{
			Debug.Log("buyTicketNetTask.EventOnStop");
			if (!(task is ArenaKnockoutBuyTicketNetTask arenaKnockoutBuyTicketNetTask2))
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

	private void OnOpenBetPanelBtnClick(ArenaKnockoutsPlayerItemUIController _1)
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
			if (_1.m_knockoutsPlayerInfo.UserSummary == null)
			{
				Debug.LogError("playerItemUIController.m_knockoutsPlayerInfo.UserSummary is null");
				return;
			}
			_1.m_knockoutsPlayerInfo.LatestPlayerBattleState(out var _, out var _, out var _4);
			if (_4 == null)
			{
				Debug.LogError("matchupInfo is null");
				return;
			}
			string userId = _1.m_knockoutsPlayerInfo.UserSummary.UserId;
			m_playerContext.GamePlayer._0024vYd(_4.MatchupId, userId, 1, out var _5);
			if (_5 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(_5);
				return;
			}
			m_mainController.m_betUIController.m_currentBetCount = ArenaKnockoutsHelper.DefaultBetCount;
			m_mainController.m_betUIController.SetInfoOnOpen(_4.MatchupId, userId);
			m_mainController.m_betUIController.RefreshUI();
			PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_betPanel, "Show"));
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			m_mainController.m_betPanel.SetToUIStateExtra("Close", true);
		}
	}

	private void OnBetBtnClick(ArenaKnockoutsBetUIController _1)
	{
		Debug.Log("OnBetBtnClick");
		Debug.Log(_1.m_inputField.text);
		if (m_playerContext.GamePlayer._0024kYd(_1.m_matchUpId) != ArenaKnockoutsMatchState.NotStarted)
		{
			PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_betPanel, "Close"));
			return;
		}
		ArenaKnockoutBeNetTask arenaKnockoutBeNetTask = new ArenaKnockoutBeNetTask(_1.m_matchUpId, _1.m_userId, _1.m_currentBetCount);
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
					string userId = _1.m_userId;
					int matchUpId = _1.m_matchUpId;
					string name = ArenaKnockoutsHelper.GetUserSummaryFromId(userId).Name;
					long num = m_playerContext.GamePlayer._0024dae(matchUpId, userId);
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

	private void OnBetMinusBtnClick(ArenaKnockoutsBetUIController _1)
	{
		Debug.Log("OnBetMinusBtnClick");
		int currentBetCount = m_mainController.m_betUIController.m_currentBetCount;
		currentBetCount--;
		m_mainController.m_betUIController.m_currentBetCount = Mathf.Max(1, currentBetCount);
		RefreshUI();
	}

	private void OnBetAddBtnClick(ArenaKnockoutsBetUIController _1)
	{
		Debug.Log("OnBetAddBtnClick");
		int currentBetCount = m_mainController.m_betUIController.m_currentBetCount;
		currentBetCount++;
		int a = Mathf.Min(ArenaKnockoutsHelper.GetMaxBetTicketCountOneDay() - ArenaKnockoutsHelper.GetUsedTicketCountToday(), ArenaKnockoutsHelper.GetPlayerTotalTicketCount());
		Debug.Log("lastCanBetCount: " + a);
		m_mainController.m_betUIController.m_currentBetCount = Mathf.Min(a, currentBetCount);
		RefreshUI();
	}

	private void OnBetMaxBtnClick(ArenaKnockoutsBetUIController _1)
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

	private void OnKnockoutsInfoOpenBtnClick(UIControllerBase _1)
	{
		m_mainController.m_knockoutsInfoUIController.UpdateKnockoutsInfo();
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_knockoutsInfoPanel, "Show"));
	}

	private void OnKnockoutsInfoPanelCloseBtnClick()
	{
		PlayUIProcess(m_mainController.CreateUIProcess(m_mainController.m_knockoutsInfoPanel, "Close"));
	}

	private void OnOpenWatchBattlePanelBtnClick(ArenaKnockoutsBattleBtnUIController _1)
	{
		Debug.Log("OnOpenWatchBattlePanelBtnClick");
		new PeakArenaBattleLiveRoomMatchInfoReqNetTask(_1.m_matchUpInfo.MatchupId).Send((PeakArenaBattleLiveRoomMatchInfoReqNetTask peakArenaBattleLiveRoomMatchInfoReqNetTask) =>
		{
			if (peakArenaBattleLiveRoomMatchInfoReqNetTask.Result == 0)
			{
				m_mainController.m_watchBattlePanelUIController.SetInfo(WatchBattlePanelType.Live, _1.m_matchUpInfo, peakArenaBattleLiveRoomMatchInfoReqNetTask.RoomCreateTime);
				m_mainController.m_watchBattlePanelUIController.EnablePanel(_1: true);
			}
		});
	}

	private void OnWatchBattleLiveBtnClick(int _1)
	{
		Debug.Log("OnWatchBattleLiveBtnClick");
		if (PeakArenaDataUtils.GetMatchupInfoState(_1) == ArenaKnockoutsMatchState.Fighting)
		{
			PeakArenaUtils.WatchBattle(_1);
		}
		else
		{
			m_mainController.m_watchBattlePanelUIController.NoFightingBattle();
		}
	}

	private void OnOpenReplayPanelBtnClick(ArenaKnockoutsBattleBtnUIController _1)
	{
		Debug.Log("OnReplayBtnClick");
		if (_1.m_matchUpInfo.BattleInfos.Count <= 0 || _1.m_matchUpInfo.BattleInfos.get_Item(0).BattleReportId == 0L)
		{
			Debug.Log($"该战斗没有战报 matchUpId: {_1.m_matchUpInfo.MatchupId.ToString()}");
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PeakArenaNoBattleReplay);
		}
		else
		{
			_ = _1.m_matchUpInfo.MatchupId;
			m_mainController.m_watchBattlePanelUIController.SetInfo(WatchBattlePanelType.Replay, _1.m_matchUpInfo, 0L);
			m_mainController.m_watchBattlePanelUIController.EnablePanel(_1: true);
		}
	}

	private void OnReplayItemBtnClick(ulong _1)
	{
		Debug.Log($"OnReplayItemBtnClick reportId: {_1.ToString()}");
		PeakArenaUtils.PlayBackReport(_1, PeakArenaBattleReportPlaybackSource.KnockoutSituation, _1: true, (int)m_mainController.m_currentGroupType);
	}

	private void Init()
	{
		if (m_currIntent is UIIntentReturnable uIIntentReturnable && uIIntentReturnable.TryGetParam("SelectGroupType", out var ) && (ArenaKnockoutsGroupType) != ArenaKnockoutsGroupType.GroupNone)
		{
			m_mainController.SetGroupType((ArenaKnockoutsGroupType), _1: false);
			Debug.Log("打开选择的组界面:" + .ToString());
		}
		else if (ArenaKnockoutsHelper.CheckArenaRoundFinish(4))
		{
			m_mainController.SetGroupType(ArenaKnockoutsGroupType.Finals, _1: false);
			Debug.Log("当前第四轮比赛都已结束 默认打开Final组界面");
		}
		else
		{
			string text = m_playerContext.GamePlayer._0024ojD();
			ArenaKnockoutsGroupType arenaKnockoutsGroupType = m_playerContext.GamePlayer._0024oYd();
			if (arenaKnockoutsGroupType != ArenaKnockoutsGroupType.GroupNone && !m_playerContext.GamePlayer._0024pYd(text))
			{
				m_mainController.SetGroupType(arenaKnockoutsGroupType, _1: false);
				Debug.Log("当前第四轮比赛未结束 玩家参与了淘汰赛  默认打开玩家组界面");
			}
			else
			{
				m_mainController.SetGroupType(ArenaKnockoutsGroupType.GroupA, _1: false);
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
		m_mainController.RefreshKnockoutsUI(_1: true);
	}
}
