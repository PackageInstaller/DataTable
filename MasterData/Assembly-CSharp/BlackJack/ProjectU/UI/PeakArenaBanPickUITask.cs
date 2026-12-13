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

namespace BlackJack.ProjectU.UI;

public class PeakArenaBanPickUITask(string _1) : UITask(_1)
{
	private PeakArenaRealTimeProcess m_processController;

	private PeakArenaBanPickUIController m_mainCtrl;

	private PeakArenaDecideFirstHandUIController m_decideFirstHandCtrl;

	private PeakArenaAdjustHeroUIController m_adjustHeroCtrl;

	private PeakArenaBanPickEndUIController m_banPickEndCtrl;

	private int m_messageBoxId;

	private List<int> m_tempIntList = new List<int>();

	private List<int> m_emptyIntList = new List<int>(0);

	private LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaBanPickUILayer",
			m_layerResPath = ConstDefine.m_peakArenaBanPickResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "PeakArenaBanPickEndUILayer",
			m_layerResPath = ConstDefine.m_peakArenaBanPickEndResPath,
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaBanPickUILayer",
			m_attachPath = "./",
			m_ctrlName = "PeakArenaBanPickUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaBanPickUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaBanPickUILayer",
			m_attachPath = "./Component/DecideFirstHand",
			m_ctrlName = "PeakArenaDecideFirstHandUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaDecideFirstHandUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaBanPickUILayer",
			m_attachPath = "./OverAll/MiddleRoot/AdjustHero",
			m_ctrlName = "PeakArenaAdjustHeroUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaAdjustHeroUIController")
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

	public static PeakArenaBanPickUITask StartTask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(PeakArenaBanPickUITask).Name);
		PeakArenaBanPickUITask peakArenaBanPickUITask = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as PeakArenaBanPickUITask;
		if (peakArenaBanPickUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(PeakArenaBanPickUITask).Name);
		}
		else
		{
			peakArenaBanPickUITask.OnOpen();
		}
		return peakArenaBanPickUITask;
	}

	public static void StopTask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(PeakArenaBanPickUITask).Name, _1: false)?.Stop();
	}

	public static void PauseTask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(PeakArenaBanPickUITask).Name, _1: false)?.Pause();
	}

	public static void PlayAnimation(bool _1, Action _1)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PeakArenaBanPickUITask).Name, _1: false) is PeakArenaBanPickUITask peakArenaBanPickUITask)
		{
			peakArenaBanPickUITask.PlayAnim(_1, _1);
		}
		else
		{
			_1?.Invoke();
		}
	}

	public static void PlayOpenAnim()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(PeakArenaBanPickUITask).Name, _1: false) is PeakArenaBanPickUITask peakArenaBanPickUITask)
		{
			peakArenaBanPickUITask.PlayAnim(_1: true, peakArenaBanPickUITask.RefreshOnPlayOpenAnimEnd);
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
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaBanPickUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_exitBtn", OnExitBtnClick);
			m_mainCtrl.SetButtonClickListener("m_matchBtn", OnMatchBtnClick);
			m_mainCtrl.SetButtonClickListener("m_chatBtn", OnChatBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playbackSkipBtn", OnSkipBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playbackPrevBtn", OnPrevBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playbackNextBtn", OnNextBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playbackPauseBtn", OnPauseBtnClick);
			m_mainCtrl.SetButtonClickListener("m_playbackRestartBtn", OnPlaybackRestartBtnClick);
			m_mainCtrl.EventOnBlueBan += ActionOnBlueBan;
			m_mainCtrl.EventOnBluePick += ActionOnBluePick;
			m_mainCtrl.EventOnRedBan += ActionOnRedBan;
			m_mainCtrl.EventOnRedPick += ActionOnRedPick;
		}
		m_decideFirstHandCtrl = m_uiCtrlArray[1] as PeakArenaDecideFirstHandUIController;
		if ((bool)m_decideFirstHandCtrl)
		{
			PeakArenaDecideFirstHandUIController decideFirstHandCtrl = m_decideFirstHandCtrl;
			decideFirstHandCtrl.EventOnDecideFirstHand = (Action<PeakArenaPlayerType, bool>)Delegate.Combine(decideFirstHandCtrl.EventOnDecideFirstHand, new Action<PeakArenaPlayerType, bool>(ActionOnDecideFirstHand));
		}
		m_adjustHeroCtrl = m_uiCtrlArray[2] as PeakArenaAdjustHeroUIController;
		if ((bool)m_adjustHeroCtrl)
		{
			PeakArenaAdjustHeroUIController adjustHeroCtrl = m_adjustHeroCtrl;
			adjustHeroCtrl.EventOnAdjustHeroOk = (Action<PeakArenaPlayerType, List<long>>)Delegate.Combine(adjustHeroCtrl.EventOnAdjustHeroOk, new Action<PeakArenaPlayerType, List<long>>(ActionOnAdjustHero));
			PeakArenaAdjustHeroUIController adjustHeroCtrl2 = m_adjustHeroCtrl;
			adjustHeroCtrl2.EventOnAdjustHero = (Action)Delegate.Combine(adjustHeroCtrl2.EventOnAdjustHero, new Action(ActionOnAdjustHeroChange));
		}
		m_banPickEndCtrl = m_uiCtrlArray[3] as PeakArenaBanPickEndUIController;
		m_banPickEndCtrl.SetActiveSafely(_1: false);
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.m_decideFirstHandCtrl = m_decideFirstHandCtrl;
			m_mainCtrl.m_adjustHeroCtrl = m_adjustHeroCtrl;
			if ((bool)m_adjustHeroCtrl)
			{
				m_adjustHeroCtrl.m_teamHeroUIList = m_mainCtrl.leftHeroUIList;
			}
		}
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
		if ((bool)m_decideFirstHandCtrl)
		{
			PeakArenaDecideFirstHandUIController decideFirstHandCtrl = m_decideFirstHandCtrl;
			decideFirstHandCtrl.EventOnDecideFirstHand = (Action<PeakArenaPlayerType, bool>)Delegate.Remove(decideFirstHandCtrl.EventOnDecideFirstHand, new Action<PeakArenaPlayerType, bool>(ActionOnDecideFirstHand));
		}
		if ((bool)m_adjustHeroCtrl)
		{
			PeakArenaAdjustHeroUIController adjustHeroCtrl = m_adjustHeroCtrl;
			adjustHeroCtrl.EventOnAdjustHeroOk = (Action<PeakArenaPlayerType, List<long>>)Delegate.Remove(adjustHeroCtrl.EventOnAdjustHeroOk, new Action<PeakArenaPlayerType, List<long>>(ActionOnAdjustHero));
			PeakArenaAdjustHeroUIController adjustHeroCtrl2 = m_adjustHeroCtrl;
			adjustHeroCtrl2.EventOnAdjustHero = (Action)Delegate.Remove(adjustHeroCtrl2.EventOnAdjustHero, new Action(ActionOnAdjustHeroChange));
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
		Singleton<PeakArenaManager>.Instance.playbackProcess.EventOnPreviewAdjustHeroResult = OnEventPreviewAdjustHeroResult;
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
		m_mainCtrl.RefreshAll();
		m_decideFirstHandCtrl.RefreshView();
		m_adjustHeroCtrl.RefreshView();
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
		Debug.Log("PeakArenaBanPickUITask open");
		m_processController = Singleton<PeakArenaManager>.Instance.realTimeProcess;
		AddLogicEventListener();
	}

	private void OnClose()
	{
		Debug.Log("PeakArenaBanPickUITask close");
		RemoveLogicEventListener();
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.Dispose();
		}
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
		Debug.Log($"[PeakArenaBanPickUITask] PlayAnim, isShow={_1}");
		if (m_mainCtrl != null && Singleton<PeakArenaManager>.Instance.isLoadingViewClosed)
		{
			Debug.Log("[PeakArenaBanPickUITask] Start PlayUIProcess");
			if (_1)
			{
				PlayUIProcess(m_mainCtrl.GetUIProcess(_1), _1: false, delegate
				{
					if (_1 != null)
					{
						_1();
					}
				});
				return;
			}
			m_banPickEndCtrl.UpdateView();
			m_banPickEndCtrl.SetActiveSafely(_1: true);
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
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.PlayOperateVoicePrompt();
		}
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
		if (!m_mainCtrl)
		{
			return;
		}
		m_mainCtrl.RefreshTimer_Playback();
		if (!m_hasPreviewResult)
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
	}

	private void OnActionDone_Playback(PeakArenaStage _1)
	{
	}

	private void OnStageChangeTo_Playback(PeakArenaStage _1)
	{
		m_hasPreviewResult = false;
		PeakArenaPlaybackProcess playbackProcess = Singleton<PeakArenaManager>.Instance.playbackProcess;
		if (_1 == PeakArenaStage.AdjustHero && (bool)m_mainCtrl)
		{
			m_mainCtrl.m_isBtnOnOfLeftShowAdjustHeroResult = false;
			m_mainCtrl.m_isBtnOnOfRightShowAdjustHeroResult = false;
		}
		switch (_1)
		{
		case PeakArenaStage.Battling:
			if ((bool)m_mainCtrl)
			{
				m_mainCtrl.RefreshPlaybackBtnGroup();
				m_mainCtrl.RefreshPauseResume(_1: true);
				m_mainCtrl.RefreshPrevNextBtn();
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
			UpdateView();
		}
	}

	private void StartBattle()
	{
		Debug.Log("PeakArenaBanPickUITask StartBattle");
		IBattleCompBanPick battleCompBanPick = Singleton<BattleManager>.Instance.mainBattle?._0024bdd();
		if (battleCompBanPick != null)
		{
			BattleCompBanPick4Replay battleCompBanPick4Replay = battleCompBanPick as BattleCompBanPick4Replay;
			BattleCompPVPLobbyBanPick4Replay battleCompPVPLobbyBanPick4Replay = battleCompBanPick as BattleCompPVPLobbyBanPick4Replay;
			long ticks = GameStaticVar.playerContext.GetCurrServerTime().Ticks;
			if (battleCompPVPLobbyBanPick4Replay != null)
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

	private void OnEventPreviewAdjustHeroResult()
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.PreviewAdjustHeroResult();
		}
	}

	private void OnEventShowBanResult(PeakArenaPlayerType _1, List<int> _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowBannedHero(_1, _1);
		}
	}

	private void OnEventShowPickResult(PeakArenaPlayerType _1, List<int> _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.ShowPickedHero(_1, _1);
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
		if (m_mainCtrl != null)
		{
			m_mainCtrl.UpdateAssistInfoForAdjustStage(_1: true);
		}
	}

	private void ActionOnAdjustHeroChange()
	{
		if (m_processController.currentStage == PeakArenaStage.AdjustHero && !(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateAssistInfoForAdjustStage();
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
					m_mainCtrl.ShowAdjustHeroResult();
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
		}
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
		}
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
						m_mainCtrl.ShowBannedHero(PeakArenaPlayerType.Blue, m_tempIntList);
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
						m_mainCtrl.ShowPickedHero(PeakArenaPlayerType.Blue, m_tempIntList);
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
						m_mainCtrl.ShowBannedHero(PeakArenaPlayerType.Red, m_tempIntList);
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
						m_mainCtrl.ShowPickedHero(PeakArenaPlayerType.Red, m_tempIntList);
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
			m_mainCtrl.RefreshTimer_RealTime();
		}
	}

	private void OnTimeOut_RealTime(PeakArenaStage _1)
	{
		Debug.Log("PeakArenaBanPickUITask 超时点：" + _1);
		switch (_1)
		{
		case PeakArenaStage.DecideFirstHand:
			if ((bool)m_decideFirstHandCtrl)
			{
				m_decideFirstHandCtrl.AutoActionOnDecideFirstHandTimeout();
			}
			break;
		case PeakArenaStage.AdjustHero:
			if ((bool)m_adjustHeroCtrl)
			{
				m_adjustHeroCtrl.AutoActionOnAdjustHeroTimeOut();
			}
			break;
		case PeakArenaStage.BluePlayerBanHero:
		case PeakArenaStage.BluePlayerChooseHero:
		case PeakArenaStage.RedPlayerBanHero:
		case PeakArenaStage.RedPlayerChooseHero:
			if ((bool)m_mainCtrl)
			{
				m_mainCtrl.AutoActionOnBanPickTimeOut(_1);
			}
			break;
		case PeakArenaStage.BattleReady:
			SendBattleReadyMsg();
			m_processController.NextStage();
			break;
		}
	}

	private void OnActionDone_RealTime(PeakArenaStage _1)
	{
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.RefreshStageOnActionDone(_1);
		}
		if ((bool)m_adjustHeroCtrl)
		{
			m_adjustHeroCtrl.RefreshOnActionDone(_1);
		}
	}

	private void OnStageChangeTo_RealTime(PeakArenaStage _1)
	{
		if (_1 == PeakArenaStage.AdjustHero && (bool)m_mainCtrl)
		{
			m_mainCtrl.m_isBtnOnOfLeftShowAdjustHeroResult = false;
			m_mainCtrl.m_isBtnOnOfRightShowAdjustHeroResult = false;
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
	}

	private void OnEventServerBanPickCommandNtf(ControllerId _1, int _1, List<int> _1)
	{
		Debug.Log($"PeakArenaBanPickUITask server banpick CommandNtf: controller={_1}, op={(BanpickType)_1}, num={_1.Count}");
		PeakArenaPlayerType peakArenaPlayerType = ((_1 != ControllerId.ControllerId_AttackPlayer0) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
		EventOnBanPickOk(peakArenaPlayerType, (BanpickType)_1, _1);
	}
}
