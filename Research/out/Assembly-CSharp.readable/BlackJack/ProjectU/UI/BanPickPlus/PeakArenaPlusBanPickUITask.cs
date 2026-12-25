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

public class PeakArenaPlusBanPickUITask(string p1) : UITask(p1)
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

	public static PeakArenaPlusBanPickUITask StartTask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(PeakArenaPlusBanPickUITask).Name);
		PeakArenaPlusBanPickUITask peakArenaPlusBanPickUITask = UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as PeakArenaPlusBanPickUITask;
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
		UIManager.Instance.FindUITaskWithName(typeof(PeakArenaPlusBanPickUITask).Name, p2: false)?.Stop();
	}

	public static void PauseTask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(PeakArenaPlusBanPickUITask).Name, p2: false)?.Pause();
	}

	public static void PlayAnimation(bool p1, Action p2)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PeakArenaPlusBanPickUITask).Name, p2: false) is PeakArenaPlusBanPickUITask peakArenaPlusBanPickUITask)
		{
			peakArenaPlusBanPickUITask.PlayAnim(p1, p2);
		}
		else
		{
			p2?.Invoke();
		}
	}

	public static void PlayOpenAnim()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PeakArenaPlusBanPickUITask).Name, p2: false) is PeakArenaPlusBanPickUITask peakArenaPlusBanPickUITask)
		{
			peakArenaPlusBanPickUITask.PlayAnim(p1: true, peakArenaPlusBanPickUITask.RefreshOnPlayOpenAnimEnd);
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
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
		m_banPickEndCtrl.SetActiveSafely(p2: false);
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
		Singleton<EventManager>.Instance._0024Wob<ControllerId>(EventID.BanPick_OnSetFirstHand, OnEventServerBanPickSetFirstHand);
		Singleton<EventManager>.Instance._0024xob<ControllerId, List<int>>(EventID.BanPick_OnUpdateTeam, OnEventServerBanPickUpdateTeam);
		Singleton<EventManager>.Instance._0024yob<ControllerId, int, int, long>(EventID.BanPick_OnSequenceStart, OnEventServerBanPickSequenceStart);
		Singleton<EventManager>.Instance._0024Xob<ControllerId, int, List<int>>(EventID.BanPick_OnSequenceEnd, OnEventServerBanPickSequenceEnd);
		Singleton<EventManager>.Instance._0024xob<string, int>(EventID.OnPeakArenaExpressionChatAck, OnEventExpressionAck);
		Singleton<EventManager>.Instance._0024Xob<ControllerId, int, List<int>>(EventID.PeakArena_PrePick, OnEventServerPrePick);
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
		Singleton<EventManager>.Instance._0024zob<ControllerId>(EventID.BanPick_OnSetFirstHand, OnEventServerBanPickSetFirstHand);
		Singleton<EventManager>.Instance._0024Zob<ControllerId, List<int>>(EventID.BanPick_OnUpdateTeam, OnEventServerBanPickUpdateTeam);
		Singleton<EventManager>.Instance._0024AOb<ControllerId, int, int, long>(EventID.BanPick_OnSequenceStart, OnEventServerBanPickSequenceStart);
		Singleton<EventManager>.Instance._0024aOb<ControllerId, int, List<int>>(EventID.BanPick_OnSequenceEnd, OnEventServerBanPickSequenceEnd);
		Singleton<EventManager>.Instance._0024Zob<string, int>(EventID.OnPeakArenaExpressionChatAck, OnEventExpressionAck);
		Singleton<EventManager>.Instance._0024aOb<ControllerId, int, List<int>>(EventID.PeakArena_PrePick, OnEventServerPrePick);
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

	private void OnCloseBtnClick(UIControllerBase p1)
	{
	}

	private void OnExitBtnClick(UIControllerBase p1)
	{
		Action p2 = () =>
		{
			m_messageBoxId = 0;
		};
		int p3;
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			m_messageBoxId = MessageBox.Show(StringTableId.StringTableId_ArenaReportReplayExitTip, BattleRetreat, p2);
		}
		else if (m_processController.myRole == PeakArenaRoleType.Audience)
		{
			m_messageBoxId = MessageBox.Show(StringTableId.StringTableId_StringTable_MsgBoxAudienceExitWatch, BattleRetreat, p2);
		}
		else if (!m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_QuitBattle, out p3))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_QuitBattle);
		}
		else
		{
			m_messageBoxId = MessageBox.Show(StringTableId.StringTableId_EndBattle, BattleRetreat, p2);
		}
	}

	private void BattleRetreat()
	{
		m_messageBoxId = 0;
		if (!Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		int p;
		if (Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			Singleton<BattleManager>.Instance.HandleBattleQuit();
		}
		else if (m_processController.myRole == PeakArenaRoleType.Audience)
		{
			new PeakArenaBattleLiveRoomQuitReqNetTask(GameStaticVar.gamePlayer._0024dbe()).Send((PeakArenaBattleLiveRoomQuitReqNetTask peakArenaBattleLiveRoomQuitReqNetTask) =>
			{
				Singleton<BattleManager>.Instance.HandleWatchEnd();
			});
		}
		else if (!m_playerContext.GiveUp(BattleStaticVar.hostTeamControllerId, out p))
		{
			CommonUtility.ShowErrorCodeStringInfo(p);
		}
	}

	private void OnChatBtnClick(UIControllerBase p1)
	{
		EmotionUITask.StartEmotionUITaskInBattle(new Vector2(396f, 82f));
	}

	private void OnEventExpressionAck(string p1, int p2)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowEmotionMsg(p1, string.Empty, p2);
		}
	}

	private void OnEventExpressionNtf(string p1, string p2, int p3)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowEmotionMsg(p1, p2, p3);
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

	private void PlayAnim(bool p1, Action p2)
	{
		Debug.Log($"[PeakArenaPlusBanPickUITask] PlayAnim, isShow={p1}");
		if (m_mainCtrl != null && Singleton<PeakArenaManager>.Instance.isLoadingViewClosed)
		{
			Debug.Log("[PeakArenaPlusBanPickUITask] Start PlayUIProcess");
			if (p1)
			{
				m_mainCtrl.RefreshUI(p2);
				return;
			}
			SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
			m_banPickEndCtrl.UpdateView();
			PlayUIProcess(m_banPickEndCtrl.CreateUIProcess(p1: true), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				PlayUIProcess(m_banPickEndCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess2, bool flag2) =>
				{
					if (p2 != null)
					{
						p2();
					}
				});
			});
		}
		else if (p2 != null)
		{
			p2();
		}
	}

	private void PlayOperateVoicePrompt()
	{
	}

	private void RefreshOnPlayOpenAnimEnd()
	{
		PlayOperateVoicePrompt();
	}

	private void OnPrevBtnClick(UIControllerBase p1)
	{
		Singleton<PeakArenaManager>.Instance.playbackProcess.GoPrev();
	}

	private void OnNextBtnClick(UIControllerBase p1)
	{
		Singleton<PeakArenaManager>.Instance.playbackProcess.GoNext();
	}

	private void OnPauseBtnClick(UIControllerBase p1)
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
		m_mainCtrl.RefreshPauseResume(p1: true);
	}

	private void OnSkipBtnClick(UIControllerBase p1)
	{
		Singleton<PeakArenaManager>.Instance.playbackProcess.GoToEnd();
	}

	private void OnPlaybackRestartBtnClick(UIControllerBase p1)
	{
		PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
		playbackProcess.Start();
		playbackProcess.ResetTimer();
	}

	private void OnTimerTick_Playback(PeakArenaStage p1)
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

	private void OnTimeOut_Playback(PeakArenaStage p1)
	{
		Debug.LogError("[PeakArenaBanPickUITask] OnTimeOut_Playback:" + p1);
	}

	private void OnActionDone_Playback(PeakArenaStage p1)
	{
		Debug.LogError("[PeakArenaBanPickUITask] OnActionDone_Playback:" + p1);
	}

	private void OnStageChangeTo_Playback(PeakArenaStage p1)
	{
		m_hasPreviewResult = false;
		PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
		if (p1 == PeakArenaStage.AdjustHero)
		{
			_ = (bool)m_mainCtrl;
		}
		switch (p1)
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
		if (playbackProcess.m_currentBanPickStep > 0 && (p1 == PeakArenaStage.BluePlayerBanHero || p1 == PeakArenaStage.BluePlayerChooseHero || p1 == PeakArenaStage.RedPlayerBanHero || p1 == PeakArenaStage.RedPlayerChooseHero))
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
		IBattleCompBanPick battleCompBanPick = Singleton<BattleManager>.Instance.mainBattle?._0024ded();
		if (battleCompBanPick != null)
		{
			long ticks = GameStaticVar.playerContext.GetCurrServerTime().Ticks;
			BattleCompBanPick4Replay battleCompBanPick4Replay = battleCompBanPick as BattleCompBanPick4Replay;
			if (battleCompBanPick is BattleCompPVPLobbyBanPick4Replay battleCompPVPLobbyBanPick4Replay)
			{
				battleCompPVPLobbyBanPick4Replay._0024hoA(ticks);
			}
			else
			{
				battleCompBanPick4Replay?._0024LMA(ticks);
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
			m_mainCtrl.RefreshFirstHand(p1: true);
		}
	}

	private void OnEventShowAdjustHeroResult()
	{
	}

	private void OnEventShowBanResult(PeakArenaPlayerType p1, List<int> p2)
	{
		if ((bool)m_mainCtrl)
		{
			List<int> p3 = ((p1 == PeakArenaPlayerType.Blue) ? p2 : null);
			List<int> p4 = ((p1 == PeakArenaPlayerType.Red) ? p2 : null);
			m_mainCtrl.RefreshBannedHeroes(p3, p4);
		}
	}

	private void OnEventShowPickResult(PeakArenaPlayerType p1, List<int> p2)
	{
		if ((bool)m_mainCtrl)
		{
			List<int> p3 = ((p1 == PeakArenaPlayerType.Blue) ? p2 : null);
			List<int> p4 = ((p1 == PeakArenaPlayerType.Red) ? p2 : null);
			m_mainCtrl.RefreshPickedHeroes(p3, p4);
		}
	}

	private void OnMatchBtnClick(UIControllerBase p1)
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

	private void EventOnMatchOk(int p1, string p2, int p3, string p4, int p5)
	{
	}

	private void OnCancelMatchBtnClick(UIControllerBase p1)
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

	private void OnDecideFirstHandBtnClick(bool p1)
	{
		if (m_processController.myRole != PeakArenaRoleType.Audience && !m_processController.isActionDone && m_processController.currentStage == PeakArenaStage.DecideFirstHand)
		{
			if (m_processController.myRole == PeakArenaRoleType.Blue && m_processController.whoDecideFirstHand == PeakArenaPlayerType.Blue)
			{
				ActionOnDecideFirstHand(PeakArenaPlayerType.Blue, p1);
				return;
			}
			if (m_processController.myRole == PeakArenaRoleType.Red && m_processController.whoDecideFirstHand == PeakArenaPlayerType.Red)
			{
				ActionOnDecideFirstHand(PeakArenaPlayerType.Red, p1);
				return;
			}
			Debug.LogWarningFormat("PeakArenaBanPickUITask 动作行为方不符。动作行为=DecideFirstHand, myRole={0}, whoDecideFirstHand={1}", m_processController.myRole, m_processController.whoDecideFirstHand);
		}
	}

	private void ActionOnDecideFirstHand(PeakArenaPlayerType p1, bool p2)
	{
		if (!m_processController.isActionDone && SendDecideFirstHandMsg(p1, p2))
		{
			m_processController.ActionDone(PeakArenaStage.DecideFirstHand);
		}
	}

	private void EventOnDecideFirstHandOK(PeakArenaPlayerType p1)
	{
		if (m_processController.currentStage == PeakArenaStage.DecideFirstHand)
		{
			m_processController.SetFirstHand(p1);
			m_processController.NextStage();
			if ((bool)m_mainCtrl)
			{
				UpdateView();
				m_mainCtrl.RefreshFirstHand(p1: true);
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
			PeakArenaPlayerType p = ((m_processController.myRole != PeakArenaRoleType.Blue) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
			ActionOnAdjustHero(p, null);
		}
	}

	private void ActionOnAdjustHero(PeakArenaPlayerType p1, List<long> p2)
	{
		if (m_processController.isActionDone)
		{
			return;
		}
		List<int> list = null;
		if (p2 != null && p2.Count == PeakArenaDefine.TeamHeroNum)
		{
			list = m_tempIntList;
			list.Clear();
			for (int i = 0; i < p2.Count; i++)
			{
				list.Add(PeakArenaHeroData.GetHeroId(p2.get_Item(i)));
			}
		}
		if (SendAdjustHeroMsg(p1, list))
		{
			m_processController.ActionDone(PeakArenaStage.AdjustHero);
		}
	}

	private void EventOnAdjustHeroOk(PeakArenaPlayerType p1, List<int> p2)
	{
		if (m_processController.currentStage == PeakArenaStage.AdjustHero)
		{
			m_processController.SetAdjustHeros(p1, p2);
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

	private void ActionOnBlueBan(bool p1, List<int> p2)
	{
		if (p1)
		{
			ActionOnBanPick(PeakArenaPlayerType.Blue, BanpickType.BanpickType_Ban, p2);
		}
	}

	private void ActionOnBluePick(bool p1, List<int> p2)
	{
		if (p1)
		{
			ActionOnBanPick(PeakArenaPlayerType.Blue, BanpickType.BanpickType_Pick, p2);
			return;
		}
		m_mainCtrl.RefreshPickedHeroes();
		m_mainCtrl.RefreshAssistInfo();
	}

	private void ActionOnRedBan(bool p1, List<int> p2)
	{
		if (p1)
		{
			ActionOnBanPick(PeakArenaPlayerType.Red, BanpickType.BanpickType_Ban, p2);
		}
	}

	private void ActionOnRedPick(bool p1, List<int> p2)
	{
		if (p1)
		{
			ActionOnBanPick(PeakArenaPlayerType.Red, BanpickType.BanpickType_Pick, p2);
			return;
		}
		m_mainCtrl.RefreshPickedHeroes();
		m_mainCtrl.RefreshAssistInfo();
	}

	private void ActionOnBanPick(PeakArenaPlayerType p1, BanpickType p2, List<int> p3)
	{
		if (!m_processController.isActionDone && SendBanPickMsg(p1, p2, p3) && (m_processController.currentStage == PeakArenaStage.BluePlayerBanHero || m_processController.currentStage == PeakArenaStage.BluePlayerChooseHero || m_processController.currentStage == PeakArenaStage.RedPlayerBanHero || m_processController.currentStage == PeakArenaStage.RedPlayerChooseHero))
		{
			m_processController.ActionDone(m_processController.currentStage);
		}
	}

	private void EventOnBanPickOk(PeakArenaPlayerType p1, BanpickType p2, List<int> p3)
	{
		m_tempIntList.Clear();
		if (p3 != null && p3.Count > 0)
		{
			m_tempIntList.AddRange(p3);
		}
		Debug.Log($"PeakArenaBanPickUITask OnBanPickOk. actor={p1}, operation={p2},operandCount={m_tempIntList.Count}");
		switch (p1)
		{
		case PeakArenaPlayerType.Blue:
			switch (p2)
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
				Debug.LogWarningFormat("PeakArenaBanPickUITask 未知BanPick行为：{0}", p2);
				break;
			}
			break;
		case PeakArenaPlayerType.Red:
			switch (p2)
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
				Debug.LogWarningFormat("PeakArenaBanPickUITask 未知BanPick行为：{0}", p2);
				break;
			}
			break;
		default:
			Debug.LogErrorFormat("PeakArenaBanPickUITask 未知操作方:{0}", p1);
			break;
		}
	}

	private void OnTimerTick_RealTime(PeakArenaStage p1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.RefreshTimer(Singleton<PeakArenaManager>.Instance.isPlayback);
		}
	}

	private void OnTimeOut_RealTime(PeakArenaStage p1)
	{
		Debug.Log("PeakArenaBanPickUITask 超时点：" + p1);
		if (p1 != PeakArenaStage.DecideFirstHand && p1 != PeakArenaStage.AdjustHero && p1 != PeakArenaStage.BluePlayerBanHero && p1 != PeakArenaStage.BluePlayerChooseHero && p1 != PeakArenaStage.RedPlayerBanHero && p1 != PeakArenaStage.RedPlayerChooseHero && p1 == PeakArenaStage.BattleReady)
		{
			SendBattleReadyMsg();
			m_processController.NextStage();
		}
	}

	private void OnActionDone_RealTime(PeakArenaStage p1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.RefreshStageOnActionDone(p1);
		}
	}

	private void OnStageChangeTo_RealTime(PeakArenaStage p1)
	{
		Debug.Log("OnStageChangeTo_RealTime: " + p1);
		if (p1 == PeakArenaStage.AdjustHero)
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

	private bool SendDecideFirstHandMsg(PeakArenaPlayerType p1, bool p2)
	{
		ControllerId p3 = ((p1 != PeakArenaPlayerType.Blue) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		bool flag = m_playerContext.SetFirstAction(p3, p2, out var p4);
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
		}
		return flag;
	}

	private bool SendAdjustHeroMsg(PeakArenaPlayerType p1, List<int> p2)
	{
		if (p2 == null)
		{
			p2 = m_emptyIntList;
		}
		ControllerId p3 = ((p1 != PeakArenaPlayerType.Blue) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		bool flag = m_playerContext.UpdatePrepareTeam(p3, p2, out var p4);
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
		}
		return flag;
	}

	private bool SendBanPickMsg(PeakArenaPlayerType p1, BanpickType p2, List<int> p3)
	{
		if (p3 == null)
		{
			p3 = m_emptyIntList;
		}
		ControllerId p4 = ((p1 != PeakArenaPlayerType.Blue) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		bool flag = m_playerContext.ManualActionCtxBanPick(p4, (int)p2, p3, out var p5);
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p5);
		}
		return flag;
	}

	private void OnPrePick(PeakArenaPlayerType p1, BanpickType p2, List<int> p3)
	{
		Debug.Log("PeakArenaPlusBanPickUITask OnPrePick: " + p1.ToString() + ", " + p2.ToString() + ", " + p3.Count);
		SendBanPickMsg(p1, p2, p3);
	}

	private void SendBattleReadyMsg()
	{
	}

	private void OnEventServerBanPickSetFirstHand(ControllerId p1)
	{
		Debug.Log($"PeakArenaBanPickUITask server event banpick SetFirstHand: controller={p1}");
		PeakArenaPlayerType p2 = ((p1 != ControllerId.ControllerId_AttackPlayer0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		EventOnDecideFirstHandOK(p2);
	}

	private void OnEventServerBanPickUpdateTeam(ControllerId p1, List<int> p2)
	{
		Debug.Log($"PeakArenaBanPickUITask server event banpick UpdateTeam: controller={p1}, num={p2?.Count ?? 0}");
		PeakArenaPlayerType p3 = ((p1 != ControllerId.ControllerId_AttackPlayer0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		EventOnAdjustHeroOk(p3, p2);
	}

	private void OnEventServerBanPickSequenceStart(ControllerId p1, int p2, int p3, long p4)
	{
		Debug.Log($"PeakArenaBanPickUITask server event banpick onstart: controller={p1}, op={(BanpickType)p2}, num={p3}");
	}

	private void OnEventServerBanPickSequenceEnd(ControllerId p1, int p2, List<int> p3)
	{
		Debug.Log($"PeakArenaBanPickUITask server event banpick onend: controller={p1}, op={(BanpickType)p2}, num={p3.Count}");
		PeakArenaPlayerType p4 = ((p1 != ControllerId.ControllerId_AttackPlayer0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		EventOnBanPickOk(p4, (BanpickType)p2, p3);
	}

	private void OnEventServerPrePick(ControllerId p1, int p2, List<int> p3)
	{
		Debug.Log($"PeakArenaBanPickUITask server event prepick: controller={p1}, op={(BanpickType)p2}, num={p3.Count}");
		if (p2 == 2 && !(m_mainCtrl == null))
		{
			if (p1 == ControllerId.ControllerId_AttackPlayer0 || 1 == 0)
			{
				m_mainCtrl.RefreshPickedHeroes(p3);
			}
			else
			{
				m_mainCtrl.RefreshPickedHeroes(null, p3);
			}
			m_mainCtrl.RefreshAssistInfo();
		}
	}

	private void OnEventServerBanPickCommandNtf(ControllerId p1, int p2, List<int> p3)
	{
		Debug.Log($"PeakArenaBanPickUITask server banpick CommandNtf: controller={p1}, op={(BanpickType)p2}, num={p3.Count}");
		PeakArenaPlayerType p4 = ((p1 != ControllerId.ControllerId_AttackPlayer0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		EventOnBanPickOk(p4, (BanpickType)p2, p3);
	}
}
