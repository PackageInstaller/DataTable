using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BanPickPlus;

public class PeakArenaPlusBanPickUITask(string _1) : UITask(_1)
{
	private PeakArenaRealTimeProcess m_processController;

	private PeakArenaPlusBanPickUIController m_mainCtrl;

	private PeakArenaBanPickEndUIController m_banPickEndCtrl;

	private int m_messageBoxId;

	private List<int> m_tempIntList = new List<int>();

	private List<int> m_emptyIntList = new List<int>();

	private LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaPlusBanPickUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/TopArenaBanpicNew.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PeakArenaBanPickEndUILayer",
			m_layerResPath = ConstDefine.m_peakArenaBanPickEndResPath,
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaPlusBanPickUILayer",
			m_attachPath = "./",
			m_ctrlName = "PeakArenaPlusBanPickUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BanPickPlus.PeakArenaPlusBanPickUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaBanPickEndUILayer",
			m_attachPath = "./",
			m_ctrlName = "PeakArenaBanPickEndUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaBanPickEndUIController")
		}
	};

	private bool m_hasPreviewResult;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaPlusBanPickUITask StartTask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(PeakArenaPlusBanPickUITask).Name);
		PeakArenaPlusBanPickUITask peakArenaPlusBanPickUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as PeakArenaPlusBanPickUITask;
		if (peakArenaPlusBanPickUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(PeakArenaPlusBanPickUITask).Name);
		}
		else
		{
			peakArenaPlusBanPickUITask.OnOpen();
		}
		return peakArenaPlusBanPickUITask;
	}

	public static void StopTask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(PeakArenaPlusBanPickUITask).Name, _1: false)?.Stop();
	}

	public static void PauseTask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(PeakArenaPlusBanPickUITask).Name, _1: false)?.Pause();
	}

	public static void PlayAnimation(bool _1, Action _1)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PeakArenaPlusBanPickUITask).Name, _1: false) is PeakArenaPlusBanPickUITask peakArenaPlusBanPickUITask)
		{
			peakArenaPlusBanPickUITask.PlayAnim(_1, _1);
		}
		else
		{
			_1?.Invoke();
		}
	}

	public static void PlayOpenAnim()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PeakArenaPlusBanPickUITask).Name, _1: false) is PeakArenaPlusBanPickUITask peakArenaPlusBanPickUITask)
		{
			peakArenaPlusBanPickUITask.PlayAnim(_1: true, peakArenaPlusBanPickUITask.RefreshOnPlayOpenAnimEnd);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
	}

	protected override void OnStop()
	{
		OnClose();
		base.OnStop();
	}

	protected override void OnPause()
	{
		OnClose();
		base.OnPause();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		SceneManager.Instance.PushLayer(m_layerArray[1]);
		SceneLayerBase[] layerArray = m_layerArray;
		for (int i = 0; i < layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(layerArray[i], 120);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		Singleton<PeakArenaManager>.DestroyInstance();
		m_processController = null;
		base.ClearAllContextAndRes();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaPlusBanPickUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_chatBtn", OnChatBtnClick);
			m_mainCtrl.SetButtonClickListener("m_exitBtn", OnExitBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playbackSkipBtn", OnSkipBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playbackPrevBtn", OnPrevBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playbackNextBtn", OnNextBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playbackPauseBtn", OnPauseBtnClick);
			m_mainCtrl.EventOnBlueBan += ActionOnBlueBan;
			m_mainCtrl.EventOnBluePick += ActionOnBluePick;
			m_mainCtrl.EventOnRedBan += ActionOnRedBan;
			m_mainCtrl.EventOnRedPick += ActionOnRedPick;
			m_mainCtrl.ActionOnPrePick = OnPrePick;
		}
		m_banPickEndCtrl = m_uiCtrlArray[1] as PeakArenaBanPickEndUIController;
		m_banPickEndCtrl.SetActiveSafely(_1: false);
	}

	private void RemoveUIEventListener()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.EventOnBlueBan -= ActionOnBlueBan;
			m_mainCtrl.EventOnBluePick -= ActionOnBluePick;
			m_mainCtrl.EventOnRedBan -= ActionOnRedBan;
			m_mainCtrl.EventOnRedPick -= ActionOnRedPick;
		}
	}

	private void AddLogicEventListener()
	{
		RemoveLogicEventListener();
		Singleton<PeakArenaManager>.Instance.realTimeProcess.onTimerTick = OnTimerTick_RealTime;
		Singleton<PeakArenaManager>.Instance.realTimeProcess.onTimeOut = OnTimeOut_RealTime;
		Singleton<PeakArenaManager>.Instance.realTimeProcess.onLocalActionDone = OnActionDone_RealTime;
		Singleton<PeakArenaManager>.Instance.realTimeProcess.onStageChangeTo = OnStageChangeTo_RealTime;
		Singleton<PeakArenaManager>.Instance.playbackProcess.onTimerTick = OnTimerTick_Playback;
		Singleton<PeakArenaManager>.Instance.playbackProcess.onTimeOut = OnTimeOut_Playback;
		Singleton<PeakArenaManager>.Instance.playbackProcess.onLocalActionDone = OnActionDone_Playback;
		Singleton<PeakArenaManager>.Instance.playbackProcess.onStageChangeTo = OnStageChangeTo_Playback;
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnShowFirstHandResult = OnEventShowFirstHandResult;
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnShowAdjustHeroResult = OnEventShowAdjustHeroResult;
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnShowBanResult = OnEventShowBanResult;
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnShowPickResult = OnEventShowPickResult;
		Singleton<EventManager>.Instance._0024QNb<ControllerId>(EventID.BanPick_OnSetFirstHand, OnEventServerBanPickSetFirstHand);
		Singleton<EventManager>.Instance._0024rNb<ControllerId, List<int>>(EventID.BanPick_OnUpdateTeam, OnEventServerBanPickUpdateTeam);
		Singleton<EventManager>.Instance._0024sNb<ControllerId, int, int, long>(EventID.BanPick_OnSequenceStart, OnEventServerBanPickSequenceStart);
		Singleton<EventManager>.Instance._0024RNb<ControllerId, int, List<int>>(EventID.BanPick_OnSequenceEnd, OnEventServerBanPickSequenceEnd);
		Singleton<EventManager>.Instance._0024rNb<string, int>(EventID.OnPeakArenaExpressionChatAck, OnEventExpressionAck);
		Singleton<EventManager>.Instance._0024RNb<ControllerId, int, List<int>>(EventID.PeakArena_PrePick, OnEventServerPrePick);
		m_playerContext.EventOnPeakArenaExpressionNtf += OnEventExpressionNtf;
	}

	private void RemoveLogicEventListener()
	{
		Singleton<PeakArenaManager>.Instance.realTimeProcess.onTimerTick = null;
		Singleton<PeakArenaManager>.Instance.realTimeProcess.onTimeOut = null;
		Singleton<PeakArenaManager>.Instance.realTimeProcess.onLocalActionDone = null;
		Singleton<PeakArenaManager>.Instance.realTimeProcess.onStageChangeTo = null;
		Singleton<PeakArenaManager>.Instance.playbackProcess.onTimerTick = null;
		Singleton<PeakArenaManager>.Instance.playbackProcess.onTimeOut = null;
		Singleton<PeakArenaManager>.Instance.playbackProcess.onLocalActionDone = null;
		Singleton<PeakArenaManager>.Instance.playbackProcess.onStageChangeTo = null;
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnShowFirstHandResult = null;
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnShowAdjustHeroResult = null;
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnPreviewAdjustHeroResult = null;
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnShowBanResult = null;
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnShowPickResult = null;
		Singleton<EventManager>.Instance._0024tNb<ControllerId>(EventID.BanPick_OnSetFirstHand, OnEventServerBanPickSetFirstHand);
		Singleton<EventManager>.Instance._0024TNb<ControllerId, List<int>>(EventID.BanPick_OnUpdateTeam, OnEventServerBanPickUpdateTeam);
		Singleton<EventManager>.Instance._0024UNb<ControllerId, int, int, long>(EventID.BanPick_OnSequenceStart, OnEventServerBanPickSequenceStart);
		Singleton<EventManager>.Instance._0024uNb<ControllerId, int, List<int>>(EventID.BanPick_OnSequenceEnd, OnEventServerBanPickSequenceEnd);
		Singleton<EventManager>.Instance._0024TNb<string, int>(EventID.OnPeakArenaExpressionChatAck, OnEventExpressionAck);
		Singleton<EventManager>.Instance._0024uNb<ControllerId, int, List<int>>(EventID.PeakArena_PrePick, OnEventServerPrePick);
		m_playerContext.EventOnPeakArenaExpressionNtf -= OnEventExpressionNtf;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitUI();
		}
		m_mainCtrl.RefreshUI();
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
	}

	private void OnExitBtnClick(UIControllerBase _1)
	{
		Action action = () =>
		{
			m_messageBoxId = 0;
		};
		int _2;
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			m_messageBoxId = MessageBox.Show(StringTableId.StringTableId_ArenaReportReplayExitTip, BattleRetreat, action);
		}
		else if (m_processController.myRole == PeakArenaRoleType.Audience)
		{
			m_messageBoxId = MessageBox.Show(StringTableId.StringTableId_StringTable_MsgBoxAudienceExitWatch, BattleRetreat, action);
		}
		else if (!m_playerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_QuitBattle, out _2))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_QuitBattle);
		}
		else
		{
			m_messageBoxId = MessageBox.Show(StringTableId.StringTableId_EndBattle, BattleRetreat, action);
		}
	}

	private void BattleRetreat()
	{
		m_messageBoxId = 0;
		if (!Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		int ;
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			Singleton<BattleManager>.Instance.HandleBattleQuit();
		}
		else if (m_processController.myRole == PeakArenaRoleType.Audience)
		{
			new PeakArenaBattleLiveRoomQuitReqNetTask(GameStaticVar.gamePlayer._0024bae()).Send(delegate
			{
				Singleton<BattleManager>.Instance.HandleWatchEnd();
			});
		}
		else if (!m_playerContext.GiveUp(BattleStaticVar.hostTeamControllerId, out ))
		{
			CommonUtility.ShowErrorCodeStringInfo();
		}
	}

	private void OnChatBtnClick(UIControllerBase _1)
	{
		EmotionUITask.StartEmotionUITaskInBattle(new Vector2(396f, 82f));
	}

	private void OnEventExpressionAck(string _1, int _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowEmotionMsg(_1, string.Empty, _1);
		}
	}

	private void OnEventExpressionNtf(string _1, string _1, int _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowEmotionMsg(_1, _1, _1);
		}
	}

	private void OnOpen()
	{
		Debug.Log("PeakArenaPlusBanPickUITask open");
		m_processController = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		AddLogicEventListener();
	}

	private void OnClose()
	{
		Debug.Log("PeakArenaPlusBanPickUITask close");
		RemoveLogicEventListener();
		if (m_messageBoxId != 0)
		{
			MessageBox.Close(m_messageBoxId);
			m_messageBoxId = 0;
		}
	}

	private void UpdateData()
	{
	}

	private void PlayAnim(bool _1, Action _1)
	{
		Debug.Log($"[PeakArenaPlusBanPickUITask] PlayAnim, isShow={_1}");
		if (m_mainCtrl != null && Singleton<PeakArenaManager>.Instance.isLoadingViewClosed)
		{
			Debug.Log("[PeakArenaPlusBanPickUITask] Start PlayUIProcess");
			if (_1)
			{
				m_mainCtrl.RefreshUI(_1);
				return;
			}
			SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
			m_banPickEndCtrl.UpdateView();
			PlayUIProcess(m_banPickEndCtrl.CreateUIProcess(_1: true), _1: true, delegate
			{
				PlayUIProcess(m_banPickEndCtrl.CreateUIProcess(_1: false), _1: true, delegate
				{
					if (_1 != null)
					{
						_1();
					}
				});
			});
		}
		else if (_1 != null)
		{
			_1();
		}
	}

	private void PlayOperateVoicePrompt()
	{
	}

	private void RefreshOnPlayOpenAnimEnd()
	{
		PlayOperateVoicePrompt();
	}

	private void OnPrevBtnClick(UIControllerBase _1)
	{
		Singleton<PeakArenaManager>.Instance.playbackProcess.GoPrev();
	}

	private void OnNextBtnClick(UIControllerBase _1)
	{
		Singleton<PeakArenaManager>.Instance.playbackProcess.GoNext();
	}

	private void OnPauseBtnClick(UIControllerBase _1)
	{
		PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
		if (playbackProcess.Pausing)
		{
			playbackProcess.Resume();
			PlayUIProcess(m_mainCtrl.GetPlaybackGroupUIProcess("PauseToNormal"));
		}
		else
		{
			playbackProcess.Pause();
			PlayUIProcess(m_mainCtrl.GetPlaybackGroupUIProcess("NormalToPause"));
		}
		m_mainCtrl.RefreshPauseResume(_1: true);
	}

	private void OnSkipBtnClick(UIControllerBase _1)
	{
		Singleton<PeakArenaManager>.Instance.playbackProcess.GoToEnd();
	}

	private void OnPlaybackRestartBtnClick(UIControllerBase _1)
	{
		PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
		playbackProcess.Start();
		playbackProcess.ResetTimer();
	}

	private void OnTimerTick_Playback(PeakArenaStage _1)
	{
		if ((bool)m_mainCtrl && !m_hasPreviewResult)
		{
			PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
			if (playbackProcess.currentStage == PeakArenaStage.AdjustHero && playbackProcess.adjustHeroTime - playbackProcess.timer >= 0.3f)
			{
				m_hasPreviewResult = true;
				playbackProcess.PreviewResult();
			}
		}
	}

	private void OnTimeOut_Playback(PeakArenaStage _1)
	{
		Debug.LogError("[PeakArenaBanPickUITask] OnTimeOut_Playback:" + _1);
	}

	private void OnActionDone_Playback(PeakArenaStage _1)
	{
		Debug.LogError("[PeakArenaBanPickUITask] OnActionDone_Playback:" + _1);
	}

	private void OnStageChangeTo_Playback(PeakArenaStage _1)
	{
		m_hasPreviewResult = false;
		PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
		if (_1 == PeakArenaStage.AdjustHero)
		{
			_ = (bool)m_mainCtrl;
		}
		switch (_1)
		{
		case PeakArenaStage.Battling:
			if ((bool)m_mainCtrl)
			{
				m_mainCtrl.RefreshPlaybackBtnGroup();
			}
			StartBattle();
			return;
		case PeakArenaStage.None:
			return;
		}
		if (playbackProcess.m_currentBanPickStep > 0 && (_1 == PeakArenaStage.BluePlayerBanHero || _1 == PeakArenaStage.BluePlayerChooseHero || _1 == PeakArenaStage.RedPlayerBanHero || _1 == PeakArenaStage.RedPlayerChooseHero))
		{
			if ((bool)m_mainCtrl)
			{
				m_mainCtrl.RefreshStage();
			}
		}
		else if ((bool)m_mainCtrl)
		{
			m_mainCtrl.RefreshAll();
		}
	}

	private void StartBattle()
	{
		Debug.Log("PeakArenaBanPickUITask StartBattle");
		IBattleCompBanPick battleCompBanPick = Singleton<BattleManager>.Instance.mainBattle?._0024bdd();
		if (battleCompBanPick != null)
		{
			long ticks = GameStaticVar.playerContext.GetCurrServerTime().Ticks;
			BattleCompBanPick4Replay battleCompBanPick4Replay = battleCompBanPick as BattleCompBanPick4Replay;
			if (battleCompBanPick is BattleCompPVPLobbyBanPick4Replay battleCompPVPLobbyBanPick4Replay)
			{
				battleCompPVPLobbyBanPick4Replay._0024rNA(ticks);
			}
			else
			{
				battleCompBanPick4Replay?._0024VmA(ticks);
			}
		}
		else
		{
			Debug.LogError("[PeakArenaBanPickUITask]StartBattle，获取 BattleCompBanPick4Replay == null");
		}
	}

	private void OnEventShowFirstHandResult()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.RefreshFirstHand(_1: true);
		}
	}

	private void OnEventShowAdjustHeroResult()
	{
	}

	private void OnEventShowBanResult(PeakArenaPlayerType _1, List<int> _1)
	{
		if ((bool)m_mainCtrl)
		{
			List<int> list = ((_1 == PeakArenaPlayerType.Blue) ? _1 : null);
			List<int> list2 = ((_1 == PeakArenaPlayerType.Red) ? _1 : null);
			m_mainCtrl.RefreshBannedHeroes(list, list2);
		}
	}

	private void OnEventShowPickResult(PeakArenaPlayerType _1, List<int> _1)
	{
		if ((bool)m_mainCtrl)
		{
			List<int> list = ((_1 == PeakArenaPlayerType.Blue) ? _1 : null);
			List<int> list2 = ((_1 == PeakArenaPlayerType.Red) ? _1 : null);
			m_mainCtrl.RefreshPickedHeroes(list, list2);
		}
	}

	private void OnMatchBtnClick(UIControllerBase _1)
	{
		if (!Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			m_processController.BeginMatching();
			if (SendRequestMatch())
			{
				m_processController.ActionDone(PeakArenaStage.Matching);
			}
			UpdateView();
		}
	}

	private void EventOnMatchOk(int _1, string _1, int _1, string _1, int _1)
	{
	}

	private void OnCancelMatchBtnClick(UIControllerBase _1)
	{
		if (m_processController.currentStage == PeakArenaStage.Matching)
		{
			SendRequestCancelMatch();
		}
	}

	private void EventOnCancelMatchOk()
	{
		m_processController.ResetToBegin();
		UpdateView();
	}

	private void OnDecideFirstHandBtnClick(bool _1)
	{
		if (m_processController.myRole != PeakArenaRoleType.Audience && !m_processController.isActionDone && m_processController.currentStage == PeakArenaStage.DecideFirstHand)
		{
			if (m_processController.myRole == PeakArenaRoleType.Blue && m_processController.whoDecideFirstHand == PeakArenaPlayerType.Blue)
			{
				ActionOnDecideFirstHand(PeakArenaPlayerType.Blue, _1);
				return;
			}
			if (m_processController.myRole == PeakArenaRoleType.Red && m_processController.whoDecideFirstHand == PeakArenaPlayerType.Red)
			{
				ActionOnDecideFirstHand(PeakArenaPlayerType.Red, _1);
				return;
			}
			Debug.LogWarningFormat("PeakArenaBanPickUITask 动作行为方不符。动作行为=DecideFirstHand, myRole={0}, whoDecideFirstHand={1}", m_processController.myRole, m_processController.whoDecideFirstHand);
		}
	}

	private void ActionOnDecideFirstHand(PeakArenaPlayerType _1, bool _1)
	{
		if (!m_processController.isActionDone && SendDecideFirstHandMsg(_1, _1))
		{
			m_processController.ActionDone(PeakArenaStage.DecideFirstHand);
		}
	}

	private void EventOnDecideFirstHandOK(PeakArenaPlayerType _1)
	{
		if (m_processController.currentStage == PeakArenaStage.DecideFirstHand)
		{
			m_processController.SetFirstHand(_1);
			m_processController.NextStage();
			if ((bool)m_mainCtrl)
			{
				UpdateView();
				m_mainCtrl.RefreshFirstHand(_1: true);
			}
		}
		else
		{
			Debug.LogWarningFormat("PeakArenaBanPickUITask 消息行为与当前阶段不符。消息行为=DecideFirstHand, 当前阶段={0}", m_processController.currentStage);
		}
	}

	private void OnAdjustHeroOkBtnClick()
	{
		if (m_processController.myRole != PeakArenaRoleType.Audience && !m_processController.isActionDone && m_processController.currentStage == PeakArenaStage.AdjustHero)
		{
			PeakArenaPlayerType peakArenaPlayerType = ((m_processController.myRole != PeakArenaRoleType.Blue) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
			ActionOnAdjustHero(peakArenaPlayerType, null);
		}
	}

	private void ActionOnAdjustHero(PeakArenaPlayerType _1, List<long> _1)
	{
		if (m_processController.isActionDone)
		{
			return;
		}
		List<int> list = null;
		if (_1 != null && _1.Count == PeakArenaDefine.TeamHeroNum)
		{
			list = m_tempIntList;
			list.Clear();
			for (int i = 0; i < _1.Count; i++)
			{
				list.Add(PeakArenaHeroData.GetHeroId(_1.get_Item(i)));
			}
		}
		if (SendAdjustHeroMsg(_1, list))
		{
			m_processController.ActionDone(PeakArenaStage.AdjustHero);
		}
	}

	private void EventOnAdjustHeroOk(PeakArenaPlayerType _1, List<int> _1)
	{
		if (m_processController.currentStage == PeakArenaStage.AdjustHero)
		{
			m_processController.SetAdjustHeros(_1, _1);
			if (m_processController.m_bluePlayer.isChangeHerosDone && m_processController.m_redPlayer.isChangeHerosDone)
			{
				m_processController.NextStage();
				if ((bool)m_mainCtrl)
				{
					UpdateView();
				}
			}
		}
		else
		{
			Debug.LogWarningFormat("PeakArenaBanPickUITask 消息行为与当前阶段不符。消息行为=AdjustHero, 当前阶段={0}", m_processController.currentStage);
		}
	}

	private void ActionOnBlueBan(bool _1, List<int> _1)
	{
		if (_1)
		{
			ActionOnBanPick(PeakArenaPlayerType.Blue, BanpickType.BanpickType_Ban, _1);
		}
	}

	private void ActionOnBluePick(bool _1, List<int> _1)
	{
		if (_1)
		{
			ActionOnBanPick(PeakArenaPlayerType.Blue, BanpickType.BanpickType_Pick, _1);
			return;
		}
		m_mainCtrl.RefreshPickedHeroes();
		m_mainCtrl.RefreshAssistInfo();
	}

	private void ActionOnRedBan(bool _1, List<int> _1)
	{
		if (_1)
		{
			ActionOnBanPick(PeakArenaPlayerType.Red, BanpickType.BanpickType_Ban, _1);
		}
	}

	private void ActionOnRedPick(bool _1, List<int> _1)
	{
		if (_1)
		{
			ActionOnBanPick(PeakArenaPlayerType.Red, BanpickType.BanpickType_Pick, _1);
			return;
		}
		m_mainCtrl.RefreshPickedHeroes();
		m_mainCtrl.RefreshAssistInfo();
	}

	private void ActionOnBanPick(PeakArenaPlayerType _1, BanpickType _1, List<int> _1)
	{
		if (!m_processController.isActionDone && SendBanPickMsg(_1, _1, _1) && (m_processController.currentStage == PeakArenaStage.BluePlayerBanHero || m_processController.currentStage == PeakArenaStage.BluePlayerChooseHero || m_processController.currentStage == PeakArenaStage.RedPlayerBanHero || m_processController.currentStage == PeakArenaStage.RedPlayerChooseHero))
		{
			m_processController.ActionDone(m_processController.currentStage);
		}
	}

	private void EventOnBanPickOk(PeakArenaPlayerType _1, BanpickType _1, List<int> _1)
	{
		m_tempIntList.Clear();
		if (_1 != null && _1.Count > 0)
		{
			m_tempIntList.AddRange(_1);
		}
		Debug.Log($"PeakArenaBanPickUITask OnBanPickOk. actor={_1}, operation={_1},operandCount={m_tempIntList.Count}");
		switch (_1)
		{
		case PeakArenaPlayerType.Blue:
			switch (_1)
			{
			case BanpickType.BanpickType_Ban:
				if (m_processController.currentStage == PeakArenaStage.BluePlayerBanHero)
				{
					m_processController.AddBanHeros(m_processController.m_bluePlayer.playerId, m_tempIntList);
					m_processController.NextStage();
					if ((bool)m_mainCtrl)
					{
						m_mainCtrl.RefreshBannedHeroes(m_tempIntList);
						m_mainCtrl.RefreshStage();
					}
				}
				else
				{
					Debug.LogWarningFormat("PeakArenaBanPickUITask 消息行为与当前阶段不符。消息行为={0}, 当前阶段={1}", "BlueBan", m_processController.currentStage);
				}
				break;
			case BanpickType.BanpickType_Pick:
				if (m_processController.currentStage == PeakArenaStage.BluePlayerChooseHero)
				{
					m_processController.AddPickHeros(m_processController.m_bluePlayer.playerId, m_tempIntList);
					m_processController.NextStage();
					if ((bool)m_mainCtrl)
					{
						m_mainCtrl.RefreshStage();
					}
				}
				else
				{
					Debug.LogWarningFormat("PeakArenaBanPickUITask 消息行为与当前阶段不符。消息行为={0}, 当前阶段={1}", "BluePick", m_processController.currentStage);
				}
				break;
			default:
				Debug.LogWarningFormat("PeakArenaBanPickUITask 未知BanPick行为：{0}", _1);
				break;
			}
			break;
		case PeakArenaPlayerType.Red:
			switch (_1)
			{
			case BanpickType.BanpickType_Ban:
				if (m_processController.currentStage == PeakArenaStage.RedPlayerBanHero)
				{
					m_processController.AddBanHeros(m_processController.m_redPlayer.playerId, m_tempIntList);
					m_processController.NextStage();
					if ((bool)m_mainCtrl)
					{
						m_mainCtrl.RefreshBannedHeroes(null, m_tempIntList);
						m_mainCtrl.RefreshStage();
					}
				}
				else
				{
					Debug.LogWarningFormat("PeakArenaBanPickUITask 消息行为与当前阶段不符。消息行为={0}, 当前阶段={1}", "RedBan", m_processController.currentStage);
				}
				break;
			case BanpickType.BanpickType_Pick:
				if (m_processController.currentStage == PeakArenaStage.RedPlayerChooseHero)
				{
					m_processController.AddPickHeros(m_processController.m_redPlayer.playerId, m_tempIntList);
					m_processController.NextStage();
					if ((bool)m_mainCtrl)
					{
						m_mainCtrl.RefreshStage();
					}
				}
				else
				{
					Debug.LogWarningFormat("PeakArenaBanPickUITask 消息行为与当前阶段不符。消息行为={0}, 当前阶段={1}", "RedPick", m_processController.currentStage);
				}
				break;
			default:
				Debug.LogWarningFormat("PeakArenaBanPickUITask 未知BanPick行为：{0}", _1);
				break;
			}
			break;
		default:
			Debug.LogErrorFormat("PeakArenaBanPickUITask 未知操作方:{0}", _1);
			break;
		}
	}

	private void OnTimerTick_RealTime(PeakArenaStage _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.RefreshTimer(Singleton<PeakArenaManager>.Instance.isPlayback);
		}
	}

	private void OnTimeOut_RealTime(PeakArenaStage _1)
	{
		Debug.Log("PeakArenaBanPickUITask 超时点：" + _1);
		if (_1 != PeakArenaStage.DecideFirstHand && _1 != PeakArenaStage.AdjustHero && _1 != PeakArenaStage.BluePlayerBanHero && _1 != PeakArenaStage.BluePlayerChooseHero && _1 != PeakArenaStage.RedPlayerBanHero && _1 != PeakArenaStage.RedPlayerChooseHero && _1 == PeakArenaStage.BattleReady)
		{
			SendBattleReadyMsg();
			m_processController.NextStage();
		}
	}

	private void OnActionDone_RealTime(PeakArenaStage _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.RefreshStageOnActionDone(_1);
		}
	}

	private void OnStageChangeTo_RealTime(PeakArenaStage _1)
	{
		Debug.Log("OnStageChangeTo_RealTime: " + _1);
		if (_1 == PeakArenaStage.AdjustHero)
		{
			_ = (bool)m_mainCtrl;
		}
	}

	private bool SendRequestMatch()
	{
		return true;
	}

	private void SendRequestCancelMatch()
	{
	}

	private bool SendDecideFirstHandMsg(PeakArenaPlayerType _1, bool _1)
	{
		ControllerId controllerId = ((_1 != PeakArenaPlayerType.Blue) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		bool flag = m_playerContext.SetFirstAction(controllerId, _1, out var _2);
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		return flag;
	}

	private bool SendAdjustHeroMsg(PeakArenaPlayerType _1, List<int> _1)
	{
		if (_1 == null)
		{
			_1 = m_emptyIntList;
		}
		ControllerId controllerId = ((_1 != PeakArenaPlayerType.Blue) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		bool flag = m_playerContext.UpdatePrepareTeam(controllerId, _1, out var _2);
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		return flag;
	}

	private bool SendBanPickMsg(PeakArenaPlayerType _1, BanpickType _1, List<int> _1)
	{
		if (_1 == null)
		{
			_1 = m_emptyIntList;
		}
		ControllerId controllerId = ((_1 != PeakArenaPlayerType.Blue) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		bool flag = m_playerContext.ManualActionCtxBanPick(controllerId, (int)_1, _1, out var _2);
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		return flag;
	}

	private void OnPrePick(PeakArenaPlayerType _1, BanpickType _1, List<int> _1)
	{
		Debug.Log("PeakArenaPlusBanPickUITask OnPrePick: " + _1.ToString() + ", " + _1.ToString() + ", " + _1.Count);
		SendBanPickMsg(_1, _1, _1);
	}

	private void SendBattleReadyMsg()
	{
	}

	private void OnEventServerBanPickSetFirstHand(ControllerId _1)
	{
		Debug.Log($"PeakArenaBanPickUITask server event banpick SetFirstHand: controller={_1}");
		PeakArenaPlayerType peakArenaPlayerType = ((_1 != ControllerId.ControllerId_AttackPlayer0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		EventOnDecideFirstHandOK(peakArenaPlayerType);
	}

	private void OnEventServerBanPickUpdateTeam(ControllerId _1, List<int> _1)
	{
		Debug.Log($"PeakArenaBanPickUITask server event banpick UpdateTeam: controller={_1}, num={_1?.Count ?? 0}");
		PeakArenaPlayerType peakArenaPlayerType = ((_1 != ControllerId.ControllerId_AttackPlayer0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		EventOnAdjustHeroOk(peakArenaPlayerType, _1);
	}

	private void OnEventServerBanPickSequenceStart(ControllerId _1, int _1, int _1, long _1)
	{
		Debug.Log($"PeakArenaBanPickUITask server event banpick onstart: controller={_1}, op={(BanpickType)_1}, num={_1}");
	}

	private void OnEventServerBanPickSequenceEnd(ControllerId _1, int _1, List<int> _1)
	{
		Debug.Log($"PeakArenaBanPickUITask server event banpick onend: controller={_1}, op={(BanpickType)_1}, num={_1.Count}");
		PeakArenaPlayerType peakArenaPlayerType = ((_1 != ControllerId.ControllerId_AttackPlayer0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		EventOnBanPickOk(peakArenaPlayerType, (BanpickType)_1, _1);
	}

	private void OnEventServerPrePick(ControllerId _1, int _1, List<int> _1)
	{
		Debug.Log($"PeakArenaBanPickUITask server event prepick: controller={_1}, op={(BanpickType)_1}, num={_1.Count}");
		if (_1 == 2 && !(m_mainCtrl == null))
		{
			if (_1 == ControllerId.ControllerId_AttackPlayer0 || 1 == 0)
			{
				m_mainCtrl.RefreshPickedHeroes(_1);
			}
			else
			{
				m_mainCtrl.RefreshPickedHeroes(null, _1);
			}
			m_mainCtrl.RefreshAssistInfo();
		}
	}

	private void OnEventServerBanPickCommandNtf(ControllerId _1, int _1, List<int> _1)
	{
		Debug.Log($"PeakArenaBanPickUITask server banpick CommandNtf: controller={_1}, op={(BanpickType)_1}, num={_1.Count}");
		PeakArenaPlayerType peakArenaPlayerType = ((_1 != ControllerId.ControllerId_AttackPlayer0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		EventOnBanPickOk(peakArenaPlayerType, (BanpickType)_1, _1);
	}
}
