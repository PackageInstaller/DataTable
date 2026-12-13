using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Log;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Protocol;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using BlackJack.Utils;
using EZ_Pooling;
using UnityEngine;
using behaviac;

namespace BlackJack.ProjectU.Battle;

public class BattleManager : Singleton<BattleManager>
{
	private readonly BattleStateMachine m_stateMachine = new BattleStateMachine();

	private readonly BattleLoader m_battleLoader = new BattleLoader();

	private readonly BattleEventListener m_mainBattleListener = new BattleEventListener();

	private BattleReplayOfflineOffline m_localReplay;

	private BattleBase m_mainBattle;

	private BattleReplayContext m_replayContext;

	private BattleResultBase m_battleResult;

	private BattleRecord m_record;

	private bool m_replayBattle;

	private bool m_isSkipPrepare;

	private bool m_needRecordAfterStart;

	private bool m_needSkipResult;

	private bool m_isBlockStartBattle;

	private bool m_isOnlineBattle;

	private bool m_isRunning;

	private bool m_pendingSkipLogic;

	private bool m_isRunningSkipLogic;

	private bool m_needRetryStartTeamBattle;

	private bool m_isResultHandled;

	private bool m_isGameSessionEnded;

	private bool m_needResultAfterPostStart;

	private BattleResultDataCollection m_collection;

	private bool m_isErrorOccured;

	private bool m_useWorldRiftTicket;

	private Dictionary<int, List<SkillWrap>> m_reinforceSkills;

	private DateTime m_releaseTime;

	private TinyCorutineHelper m_coroutine = new TinyCorutineHelper();

	public bool GameSessionEnded => m_isGameSessionEnded;

	public bool isOnlineBattle => m_isOnlineBattle;

	public BattleBase curBattle
	{
		get
		{
			if (m_stateMachine.curState == null)
			{
				return null;
			}
			return m_stateMachine.curState.battleInstance;
		}
	}

	public BattleStateBase curBattleState => m_stateMachine.curState;

	public EBattleStateType curBattleStateType
	{
		get
		{
			if (m_stateMachine.curState == null)
			{
				return EBattleStateType.None;
			}
			return m_stateMachine.curState.battleStateType;
		}
	}

	public bool NeedSkipPopup
	{
		get
		{
			if (m_replayContext != null)
			{
				return m_replayContext.skipDialog;
			}
			return false;
		}
	}

	private ProjectUPlayerContext PlayerContext => PlayerContextBase.GetInstance() as ProjectUPlayerContext;

	public BattleReplayContext replayContext => m_replayContext;

	public BattleBase mainBattle => m_mainBattle;

	public bool isSkipBattle => m_mainBattle._0024eYC()?.IsSkipBattle ?? false;

	public bool isBusy
	{
		get
		{
			if (m_stateMachine.curState != null)
			{
				return m_stateMachine.curState.isBusy;
			}
			return false;
		}
	}

	public bool IsStateMachineRunning
	{
		get
		{
			if (isBusy)
			{
				return true;
			}
			if (curBattleState is ProcessHandlerState { isBusy: not false })
			{
				return true;
			}
			return false;
		}
	}

	public bool isReportReplay
	{
		get
		{
			if (m_replayContext != null)
			{
				return m_replayContext.isReplayReport;
			}
			return false;
		}
	}

	public bool needResultAfterPostStart => m_needResultAfterPostStart;

	public bool IsActiveContinuousBattle { get; set; }

	public bool IsPausedInReplayReport { get; set; }

	public bool UseWorldRiftTicket => m_useWorldRiftTicket;

	public List<SkillWrap> ReinforceSkills(ControllerId _1)
	{
		if (m_reinforceSkills == null)
		{
			m_reinforceSkills = new Dictionary<int, List<SkillWrap>>();
		}
		if (!m_reinforceSkills.TryGetValue((int)_1, out var value))
		{
			return null;
		}
		return value;
	}

	public SkillWrap GetReinforceSkillById(int _1, ControllerId _1 = ControllerId.ControllerId_None)
	{
		if (_1 == ControllerId.ControllerId_None)
		{
			_1 = BattleStaticVar.hostTeamControllerId;
		}
		int key = (int)_1;
		if (!m_reinforceSkills.TryGetValue(key, out var value))
		{
			return null;
		}
		foreach (SkillWrap item in value)
		{
			if (item.SkillId == _1)
			{
				return item;
			}
		}
		return null;
	}

	protected override void Init()
	{
		Debug.Log("[BattleManager] Init\r\n" + new StackTrace());
		Singleton<TimeScaleManager>.Instance.ResetPerformTimeScaleMode();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.EnterBattleState();
		}
		UIManager.Instance.StopUITaskByGroup(3);
		BattleStaticVar.ResetBeforeStartBattle();
		m_stateMachine.AddBattleState(new PreCutSceneState());
		m_stateMachine.AddBattleState(new PVPBanPickState());
		m_stateMachine.AddBattleState(new PrepareState());
		m_stateMachine.AddBattleState(new MainBattleState());
		m_stateMachine.AddBattleState(new PostCutSceneState());
		if (MonoSingleton<CharacterPrefabPoolManager>.HasInstance())
		{
			MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanAllPool();
		}
		RegisterListener();
		Singleton<ClassPoolManager>.Instance.Clear();
		Singleton<BattleObjectPool>.Instance.ReleaseUnusedAll();
		BattleCardGameHelper.Clear();
		if (BattleCardGameHelper.IsCardGame())
		{
			Singleton<SouShenBattleClientManager>.CreateInstance();
		}
	}

	protected override void UnInit()
	{
		Debug.Log("[BattleManager] UnInit\r\n" + new StackTrace());
		m_stateMachine.Reset(null);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Battle);
		}
		Singleton<SceneActorLoadTask>.DestroyInstance();
		Singleton<BattleWithdrawManager>.DestroyInstance();
		Singleton<BattleModeHandler>.DestroyInstance();
		Singleton<GuideManager>.Instance.RestartAllTrigger();
		PlayerContext.GamePlayer._0024pQd();
		PlayerPrefs.SetInt($"ReconnectBattleId_{PlayerContext.GamePlayer._0024PeD()}", 0);
		PlayerPrefs.SetInt($"ReconnectCount_{PlayerContext.GamePlayer._0024PeD()}", 0);
		PlayerPrefs.Save();
		Singleton<BattleSceneManager>.Instance.Stop();
		BattlePerformUITask.StopUITask();
		DialogUITask.ActorWrapClear();
		UIManager.Instance.StopUITaskByGroup(5);
		UIManager.Instance.StopUITaskByGroup(3);
		m_stateMachine.Clear();
		UnregisterListener();
		BattleStaticVar.ResetBeforeStartBattle();
		BattleStaticVar.ResetAfterEndBattle();
		BattleCardGameHelper.Clear();
		Singleton<AnimClipLoader>.Instance.Clear();
		Singleton<ClassPoolManager>.Instance.Clear();
		Singleton<BattleObjectPool>.Instance.ReleaseUnusedAll();
		m_mainBattleListener.Uninit();
		Singleton<BattleAutoCastSkillManager>.DestroyInstance();
		Singleton<BattleSceneEffectManager>.DestroyInstance();
		if (MonoSingleton<CharacterPrefabPoolManager>.HasInstance())
		{
			MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool(CharResType.Spine);
		}
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.BattleManager, _1: true);
		Singleton<SouShenBattleClientManager>.DestroyInstance();
		MonoSingleton<WithDrawSnapShotLocalDataManager>.DestroyInstance();
		if (m_reinforceSkills != null)
		{
			m_reinforceSkills.Clear();
		}
	}

	private void RegisterListener()
	{
		Singleton<TickManager>.Instance.RegisterGlobalTick(OnTick);
		m_mainBattleListener.RegisterListener<Battle4CutScene>(EBattleEventID.PreCutSceneStart, OnPreCutSceneStart);
		m_mainBattleListener.RegisterListener(EBattleEventID.PreCutSceneEnd, OnPreCutSceneEnd);
		m_mainBattleListener.RegisterListener(EBattleEventID.BanPickSetupStart, OnBanPickSetupStart);
		m_mainBattleListener.RegisterListener(EBattleEventID.BanPickSetupEnd, OnBanPickSetupEnd);
		m_mainBattleListener.RegisterListener<List<BattleCompFormationSetupBase.PlayerAndTeam>>(EBattleEventID.FormationSetupStart, OnFormationSetupStart);
		m_mainBattleListener.RegisterListener(EBattleEventID.FormationSetupEnd, OnFormationSetupEnd);
		m_mainBattleListener.RegisterListener<bool>(EBattleEventID.BattleStart, OnMainBattleStart);
		m_mainBattleListener.RegisterListener<BattleRecord>(EBattleEventID.BattleEnd, OnMainBattleEnd);
		m_mainBattleListener.RegisterListener<BattleRecord>(EBattleEventID.BattleFinalize, OnBattleFinalize);
		m_mainBattleListener.RegisterListener<Battle4CutScene>(EBattleEventID.PostCutSceneStart, OnPostCutSceneStart);
		m_mainBattleListener.RegisterListener(EBattleEventID.PostCutSceneEnd, OnPostCutSceneEnd);
		m_mainBattleListener.RegisterListener<ControllerId, bool>(EBattleEventID.BattleTeamControllerGiveUp, OnBattleTeamControllerGiveUp);
		m_mainBattleListener.RegisterListener<BattleCamp, bool>(EBattleEventID.BattleCampGiveUp, OnBattleCampGiveUp);
		m_mainBattleListener.RegisterListener<ControllerId, bool>(EBattleEventID.BattleTeamControllerConnectStatusUpdate, OnBattleTeamControllerConnectStatusUpdate);
		m_mainBattleListener.RegisterListener<ControllerId, bool>(EBattleEventID.BattleTeamTrusteeshipStatusChange, OnTeamTrusteeshipStatusChange);
		m_mainBattleListener.RegisterListener(EBattleEventID.AllPlayerGetReady, OnBattleAllPlayerGetReady);
		Singleton<EventManager>.Instance._0024MNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		GameStaticVar.playerContext.EventOnGameSessionEndNtf += OnGameSessionEnd;
		GameStaticVar.playerContext.EventOnBattleCommandCommitAck += OnBattleCommandCommit;
		GameStaticVar.playerContext.EventPeakArenaDataUpdateNtf += OnPeakArenaDataUpdate;
		GameStaticVar.playerContext.EventOnPeakArenaPlayOffFinish += OnPeakArenaPlayOffFinish;
		GameStaticVar.playerContext.EventOnPeakArenaDataUpdate += OnPeakArenaDataUpdate;
		GameStaticVar.playerContext.EventOnPeakArenaBattleLiveRoomBattleFinishNtf += OnPeakArenaBattleLiveRoomBattleFinishNtf;
		GameStaticVar.playerContext.EventOnPVPLobbyBattleReportNtf += OnPVPLobbyGetBattleRecordNtf;
		GameStaticVar.playerContext.EventOnArenaBattleReportNtf += OnArenaBattleReportNtf;
	}

	private void UnregisterListener()
	{
		Singleton<TickManager>.Instance.UnregisterGlobalTick(OnTick);
		Singleton<EventManager>.Instance._0024pNb(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
		GameStaticVar.playerContext.EventOnGameSessionEndNtf -= OnGameSessionEnd;
		GameStaticVar.playerContext.EventOnBattleCommandCommitAck -= OnBattleCommandCommit;
		GameStaticVar.playerContext.EventPeakArenaDataUpdateNtf -= OnPeakArenaDataUpdate;
		GameStaticVar.playerContext.EventOnPeakArenaPlayOffFinish -= OnPeakArenaPlayOffFinish;
		GameStaticVar.playerContext.EventOnPeakArenaDataUpdate -= OnPeakArenaDataUpdate;
		GameStaticVar.playerContext.EventOnPeakArenaBattleLiveRoomBattleFinishNtf -= OnPeakArenaBattleLiveRoomBattleFinishNtf;
		GameStaticVar.playerContext.EventOnPVPLobbyBattleReportNtf -= OnPVPLobbyGetBattleRecordNtf;
		GameStaticVar.playerContext.EventOnArenaBattleReportNtf -= OnArenaBattleReportNtf;
	}

	private void OnArenaBattleReportNtf()
	{
		if (m_battleResult == null)
		{
			m_battleResult = CreateResult();
			Debug.LogError("[BattleManager.OnArenaBattleReportNtf] CreateResult: " + m_battleResult.GetType().Name);
		}
		if (m_battleResult is BattleResultArenaAttack battleResultArenaAttack)
		{
			battleResultArenaAttack.ReceiveArenaBattleReportNtf();
		}
	}

	private void OnPeakArenaBattleLiveRoomBattleFinishNtf(ProPeakArenaReportPlayerSimpleInfo _1, ProPeakArenaReportPlayerSimpleInfo _1, string _1, bool _1)
	{
		Debug.LogError("[BattleManager.OnPeakArenaBattleLiveRoomBattleFinishNtf] Enter ");
		if (m_battleResult == null)
		{
			m_battleResult = CreateResult();
			Debug.LogError("[BattleManager.OnPeakArenaBattleLiveRoomBattleFinishNtf] CreateResult: " + m_battleResult.GetType().Name);
		}
		if (m_battleResult is BattleResultPeakArenaWatch battleResultPeakArenaWatch)
		{
			battleResultPeakArenaWatch.ReceivePeakArena(m_collection, _1, _1, _1);
		}
	}

	private void OnPVPLobbyGetBattleRecordNtf(PVPLobbyBattleReportInfo _1)
	{
		Debug.LogError("[BattleManager.OnPVPLobbyGetBattleRecordNtf] Enter ");
		if (m_battleResult == null)
		{
			m_battleResult = CreateResult();
			Debug.LogError("[BattleManager.OnPVPLobbyGetBattleRecordNtf] CreateResult: " + m_battleResult.GetType().Name);
		}
		if (m_battleResult is BattleResultPVPLobby battleResultPVPLobby)
		{
			battleResultPVPLobby.ReceivePVPLobby(m_collection, _1.AttackerInfo, _1.DefenderInfo, _1.WinUserId);
		}
	}

	private void OnPeakArenaDataUpdate(int _1, int _1, int _1, int _1, int _1)
	{
		if (m_battleResult == null)
		{
			m_battleResult = CreateResult();
			Debug.LogError("[BattleManager.OnPeakArenaDataUpdate] CreateResult: " + m_battleResult.GetType().Name);
		}
		if (m_battleResult is BattleResultPeakArena battleResultPeakArena)
		{
			battleResultPeakArena.ReceivePeakArena(_1, _1, _1, _1, m_collection);
		}
	}

	private void OnPeakArenaPlayOffFinish(int _1, int _1, bool _1, DateTime _1, List<ProUserWinInfo> _1)
	{
		if (m_battleResult == null)
		{
			m_battleResult = CreateResult();
			Debug.LogError("[BattleManager.OnPeakArenaDataUpdate] CreateResult: " + m_battleResult.GetType().Name);
		}
		if (m_battleResult is BattleResultPeakArenaBo3 battleResultPeakArenaBo)
		{
			battleResultPeakArenaBo.ReceivePeakArena(m_collection, _1, _1, _1, _1);
		}
	}

	private void OnPeakArenaDataUpdate(PeakArenaBattleDataInfo _1)
	{
		if (m_collection != null && !BattleStaticVar.isSpectator && (m_collection.battleType == BattleType.BattleType_PeakArena || m_collection.battleType == BattleType.BattleType_PeakArenaPlus || m_collection.battleType == BattleType.BattleType_PeakArenaOldWorld) && _1 != null)
		{
			if (_1.MvpInfo != null)
			{
				m_collection.peakArenaResultFeatureData.peakArenaMvpInfo = _1.MvpInfo;
			}
			if (_1.TeamCharInfos != null)
			{
				m_collection.peakArenaResultFeatureData.peakArenaTeamDisplayActors = _1.TeamCharInfos;
			}
			if (_1.SideDetailInfos != null)
			{
				m_collection.peakArenaResultFeatureData.peakArenaSideDetailInfos = _1.SideDetailInfos;
			}
		}
	}

	private void OnBattleCommandCommit(IRawBattleCommand _1, int _1)
	{
		if (_1 == 0)
		{
			return;
		}
		BattleCommandType battleCommandType = _1._0024ndd();
		ControllerId controllerId = _1._0024Mdd();
		bool flag = false;
		switch (battleCommandType)
		{
		case BattleCommandType.GiveUp:
			if (BattleStaticVar.isSpectator)
			{
				HandleWatchEnd();
			}
			else if (BattleStaticVar.isOnlineBattle)
			{
				HandlePvpBattleEnd(_1: true);
			}
			break;
		case BattleCommandType.CastSkill:
			if (_1 == 1054 || _1 == 1009)
			{
				int actorId = ((RawBattleCommandActorCastSkill)_1).ActorId;
				BattleActorChar battleActorChar = m_mainBattle._0024mqC(actorId);
				if (battleActorChar != null)
				{
					m_mainBattle._0024gWA(controllerId, actorId);
					flag = battleActorChar._0024KbC()._0024Pub();
				}
				if (!flag)
				{
					BattleUITask.GetUITask()?.ClosePreBattleActorInfo();
				}
			}
			break;
		case BattleCommandType.Wait:
			if (_1 == 1054 || _1 == 1009)
			{
				int actorId = ((RawBattleCommandActorWait)_1).ActorId;
				BattleActorChar battleActorChar2 = m_mainBattle._0024mqC(actorId);
				if (battleActorChar2 != null)
				{
					m_mainBattle._0024gWA(controllerId, actorId);
					flag = battleActorChar2._0024KbC()._0024Pub();
				}
			}
			break;
		case BattleCommandType.MovePlayerActorInFormation:
		{
			int actorId = ((RawBattleCommandMovePlayerActorInFormation)_1).ActorId;
			BattleActorInfo actor2 = BattleActorInfoManager.Instance.GetActor(actorId);
			if (actor2 != null)
			{
				BattleSceneActorManager.Instance.AddSceneActor(actor2);
			}
			break;
		}
		case BattleCommandType.RemovePlayerActorInFormation:
		{
			int actorId = ((RawBattleCommandRemovePlayerActorInFormation)_1).ActorId;
			BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(actorId);
			if (actor != null)
			{
				BattleSceneActorManager.Instance.AddSceneActor(actor);
			}
			break;
		}
		}
		if (!flag || mainBattle._0024WqC(PlayerContext.GamePlayer._0024PeD())._0024rHA() != controllerId)
		{
			return;
		}
		Singleton<TimerManager>.Instance.Start(1f, () =>
		{
			if (m_mainBattle != null)
			{
				m_mainBattle._0024jWA(controllerId, _1: true);
			}
		});
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (BattleStaticVar.isSpectator)
		{
			HandleWatchEnd();
		}
		else if (BattleStaticVar.CheckOnLineBattle())
		{
			if (!m_isGameSessionEnded && GameStaticVar.gamePlayer._0024Rfd() != 0)
			{
				RestartBattle();
			}
			else
			{
				HandlePvpBattleEnd(_1: false);
			}
		}
		else if (BattleStaticVar.isOnlineBattle)
		{
			HandlePvpBattleEnd(_1: false);
		}
	}

	private void OnMainBattleStart(bool _1)
	{
		if (m_reinforceSkills != null)
		{
			m_reinforceSkills.Clear();
		}
		EnterState(EBattleStateType.MainBattleScene, null, mainBattle, _1);
		if (!m_replayBattle && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		if (!ReinforceHelper._0024Fvb() && (!m_replayBattle || BattleStaticVar.battleType != BattleType.BattleType_ArenaAttack))
		{
			return;
		}
		if (m_reinforceSkills == null)
		{
			m_reinforceSkills = new Dictionary<int, List<SkillWrap>>();
		}
		foreach (BattleTeamBase item in m_mainBattle._0024hqC())
		{
			ControllerId controllerId = item._0024rHA();
			int key = (int)controllerId;
			List<ActorSkillBase> list = m_mainBattle._0024ByA(controllerId);
			List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = m_mainBattle._0024rPC(controllerId);
			if (list.Count == list2.Count && list2.Count != 0)
			{
				List<SkillWrap> list3 = new List<SkillWrap>(ConstDefine.ReinforceHeroNum);
				for (int i = 0; i < list.Count; i++)
				{
					ActorSkillBase actorSkillBase = list.get_Item(i);
					PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem = list2.get_Item(i);
					list3.Add(new SkillWrap(actorSkillBase._0024AoC(), actorSkillBase, reInforceItem));
				}
				m_reinforceSkills.set_Item(key, list3);
			}
		}
	}

	private void OnMainBattleEnd(BattleRecord _1)
	{
		if (BattleHelper._0024lUb(m_mainBattle._0024eYC(), _1))
		{
			m_stateMachine.Pause(BattleStateMachine.PauseType.MainBattle);
			ExitState(EBattleStateType.MainBattleScene, null, _1);
			if (CheckWithDrawOrRestart(() =>
			{
				m_stateMachine.Resume(BattleStateMachine.PauseType.MainBattle);
			}))
			{
				Singleton<EventManager>.Instance._0024SNb(EventID.Battle_SetAutoState, false, true);
			}
		}
		else
		{
			ExitState(EBattleStateType.MainBattleScene, null, _1);
		}
	}

	private void OnPreCutSceneStart(Battle4CutScene _1)
	{
		BattleEventListener battleEventListener = new BattleEventListener();
		battleEventListener.Init(_1, EBattleStateType.PreCutScene.ToString());
		m_stateMachine.GetState(EBattleStateType.PreCutScene).SetBattle(_1, battleEventListener);
		EnterState(EBattleStateType.PreCutScene, null);
	}

	private void OnPreCutSceneEnd()
	{
		ExitState(EBattleStateType.PreCutScene, null);
		if (BattleStaticVar.battleType == BattleType.BattleType_BossChallenge)
		{
			XianJianChallengeUtils.SetDialogOrSceneIsPlayed(BattleStaticVar.battleSceneId, BossPerformanceEnum.Before_Scene);
		}
		if (HappeningManager.IsOncePerformanceEnable())
		{
			HappeningManager.SetDialogOrSceneIsPlayed(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleStaticVar.battleSceneId).PreBattleSceneId, BossPerformanceEnum.Before_Scene);
		}
	}

	private void OnPostCutSceneStart(Battle4CutScene _1)
	{
		BattleEventListener battleEventListener = new BattleEventListener();
		battleEventListener.Init(_1, EBattleStateType.PostCutScene.ToString());
		m_stateMachine.GetState(EBattleStateType.PostCutScene).SetBattle(_1, battleEventListener);
		EnterState(EBattleStateType.PostCutScene, null);
	}

	private void OnPostCutSceneEnd()
	{
		ExitState(EBattleStateType.PostCutScene, null);
		if (BattleStaticVar.battleType == BattleType.BattleType_BossChallenge)
		{
			XianJianChallengeUtils.SetDialogOrSceneIsPlayed(BattleStaticVar.battleSceneId, BossPerformanceEnum.After_Scene);
		}
		if (HappeningManager.IsOncePerformanceEnable())
		{
			HappeningManager.SetDialogOrSceneIsPlayed(ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(BattleStaticVar.battleSceneId).PostBattleSceneId, BossPerformanceEnum.After_Scene);
		}
	}

	private void OnBanPickSetupStart()
	{
		EnterState(EBattleStateType.PVPBanPick, null);
	}

	private void OnBanPickSetupEnd()
	{
		ExitState(EBattleStateType.PVPBanPick, null);
	}

	private void OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
		if (m_isSkipPrepare || BattleStaticVar.isSpectator)
		{
			Debug.Log("[BattleManager] OnFormationSetupStart skip");
			return;
		}
		EnterState(EBattleStateType.Prepare, null, _1);
	}

	private void OnFormationSetupEnd()
	{
		if (m_isSkipPrepare || BattleStaticVar.isSpectator)
		{
			Debug.Log("[BattleManager] OnFormationSetupEnd skip");
		}
		else
		{
			ExitState(EBattleStateType.Prepare, null);
		}
	}

	private void OnBattleTeamControllerGiveUp(ControllerId _1, bool _1)
	{
		if (!BattleStaticVar.isOnlineBattle)
		{
			return;
		}
		if (_1 == BattleStaticVar.hostTeamControllerId)
		{
			bool flag = GameStaticVar.playerContext.IsTeamVoteQuitSuccess();
			if (BattleHelper._0024iUb())
			{
				OnGameSessionEnd(0, null);
			}
			else if (flag)
			{
				OnGameSessionEnd(0, null);
				OnBattleFinalize(m_mainBattle._0024mwA());
			}
			else
			{
				HandlePvpBattleEnd(_1: true);
			}
		}
		else
		{
			Singleton<EventManager>.Instance._0024SNb(EventID.Battle_OnBattleTeamControllerGiveUp, _1, _1);
		}
	}

	private void OnBattleCampGiveUp(BattleCamp _1, bool _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_OnBattleCampGiveUp, _1, _1);
	}

	private void OnBattleTeamControllerConnectStatusUpdate(ControllerId _1, bool _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_OnBattleTeamControllerConnectStatusUpdate, _1, _1);
	}

	private void OnTeamTrusteeshipStatusChange(ControllerId _1, bool _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Battle_OnTeamTrusteeshipStatusChange, _1, _1);
	}

	private void OnBattleAllPlayerGetReady()
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.Battle_OnAllPlayerGetReady);
	}

	private void OnBattleFinalize(BattleRecord _1)
	{
		if (!m_isResultHandled)
		{
			m_isResultHandled = true;
			CommonUtility.SetReconnectBattleId(0);
			if (!m_needSkipResult)
			{
				m_record = _1;
				Debug.LogError("[BattleManager.OnBattleFinalize] record count: " + m_record._0024Yeb());
				AddEndCallbackClipOrInvoke(OnHandleFinalize);
			}
		}
	}

	private void OnHandleFinalize()
	{
		int num = ((m_mainBattle != null) ? m_mainBattle._0024EZC() : 0);
		DebugUtility._0024Odb("----------------OnHandleFinalize battleInitInfo:{0}", m_record._0024web(num));
		if (!DEBUG_REPLAY())
		{
			return;
		}
		if (BattleHelper._0024lUb(m_mainBattle._0024eYC(), m_record))
		{
			HandleFinalize(_1: true);
			return;
		}
		CheckWithDrawOrRestart(() =>
		{
			HandleFinalize(_1: true);
		});
	}

	private void HandleFinalize(bool _1)
	{
		m_isRunning = false;
		BattleLocalManager.Instance.IsReplaying = false;
		behaviac.LogManager.Instance._0024aB();
		Singleton<TimeScaleManager>.Instance.ResetPerformTimeScaleMode();
		BattleUITask.GetUITask()?.ShowOrHideBattleUIPrefab(_1: false);
		MessageBox.Close();
		if (UIManager.Instance.FindUITaskWithName(typeof(BattleFormationUITask).Name, _1: false) != null)
		{
			UIManager.Instance.PauseUITask(typeof(BattleFormationUITask).Name);
		}
		if (Singleton<PeakArenaManager>.HasInstance)
		{
			Singleton<PeakArenaManager>.Instance.ExitBanPickAfterBanPickOk(false);
		}
		BattleFirstHandUITask.StopUITask();
		if (m_battleResult == null)
		{
			m_battleResult = CreateResult();
			Debug.Log("[BattleManager.HandleFinalize] CreateResult: " + m_battleResult.GetType().Name);
		}
		m_battleResult.Init();
		BattleRecord battleRecord = m_record;
		if (m_replayContext != null && m_replayContext.isReplayReport)
		{
			battleRecord = m_replayContext.battleRecord;
		}
		if (battleRecord == null)
		{
			Debug.LogError("[BattleManager.HandleFinalize] record is null");
			LoadingUITask.StartLoadingUITask(LoadingType.Normal, () =>
			{
				CommonUITask.Instance.EnterCamp();
			});
			Singleton<BattleManager>.DestroyInstance();
			return;
		}
		Debug.Log($"[BattleManager.HandleFinalize] record count: {battleRecord._0024Yeb()}");
		m_battleResult.StartResult(battleRecord, m_collection, _1);
		PlayerContext.SetGameSessionOperateProxy(null);
		if (MonoSingleton<WithDrawSnapShotLocalDataManager>.HasInstance())
		{
			MonoSingleton<WithDrawSnapShotLocalDataManager>.Instance.DeleteAll();
		}
		if (PlayerContext.GamePlayer._0024gfd() == BattleType.BattleType_SkillEffectPreview)
		{
			PlayerContext.GamePlayer._0024Nfd();
		}
	}

	public void StartBattle(int _1, bool _1 = false, bool _1 = false, bool _1 = false)
	{
		Debug.Log($"StartBattle\r\n{new StackTrace()}");
		Singleton<WithdrawLocalHandler>.Instance.InitWithdrawTimes();
		if (_1 == 0)
		{
			Debug.Log("StartBattle failed, battleSceneId=0");
		}
		else
		{
			if (m_isBlockStartBattle)
			{
				return;
			}
			m_isBlockStartBattle = true;
			m_isGameSessionEnded = false;
			m_needResultAfterPostStart = false;
			m_needRecordAfterStart = _1;
			m_replayContext = null;
			m_needSkipResult = false;
			BattleStaticVar.ResetBeforeStartBattle();
			m_stateMachine.Reset(() =>
			{
				BattleLocalManager.Instance.IsReplaying = false;
				BattleLocalManager.Instance.needSkipPerform = false;
				m_replayBattle = false;
				BattleStaticVar.battleType = PlayerContext.GamePlayer._0024gfd();
				m_mainBattle = PlayerContext.OpenBattle(_1, _1, BattleType.BattleType_None, _1);
				PostOpenBattle(PlayerContext.GamePlayer._0024PeD(), () =>
				{
					m_mainBattle.m_started = true;
					foreach (IBattleCompBase comp in m_mainBattle.m_compList)
					{
						comp._0024gzc();
					}
				});
			});
		}
	}

	public void StartBattleLocal(BattleType _1, int _1, bool _1 = false, bool _1 = false)
	{
		Debug.Log($"StartBattle\r\n{new StackTrace()}");
		Singleton<WithdrawLocalHandler>.Instance.InitWithdrawTimes();
		if (_1 == 0)
		{
			Debug.Log("StartBattle failed, battleSceneId=0");
		}
		else
		{
			if (m_isBlockStartBattle)
			{
				return;
			}
			m_isBlockStartBattle = true;
			m_isGameSessionEnded = false;
			m_needResultAfterPostStart = false;
			m_needRecordAfterStart = _1;
			m_replayContext = null;
			m_needSkipResult = false;
			BattleStaticVar.ResetBeforeStartBattle();
			m_stateMachine.Reset(() =>
			{
				BattleLocalManager.Instance.IsReplaying = false;
				BattleLocalManager.Instance.needSkipPerform = false;
				m_replayBattle = false;
				BattleStaticVar.battleType = _1;
				m_mainBattle = PlayerContext.OpenBattle(_1, _1, _1);
				PostOpenBattle(PlayerContext.GamePlayer._0024PeD(), () =>
				{
					m_mainBattle.m_started = true;
					foreach (IBattleCompBase comp in m_mainBattle.m_compList)
					{
						comp._0024gzc();
					}
				});
			});
		}
	}

	public void StartBattle(BattleReplayContext _1, bool _1)
	{
		if (m_isBlockStartBattle)
		{
			return;
		}
		Debug.Log($"StartBattle\r\n{new StackTrace()}");
		Singleton<WithdrawLocalHandler>.Instance.UpdateWithdrawTimes();
		m_isBlockStartBattle = true;
		m_isGameSessionEnded = false;
		m_needResultAfterPostStart = false;
		m_needSkipResult = false;
		m_replayContext = _1;
		BattleStaticVar.ResetBeforeStartBattle();
		m_stateMachine.Reset(() =>
		{
			if (_1.needRestart)
			{
				m_replayBattle = false;
				BattleLocalManager.Instance.IsReplaying = false;
				BattleLocalManager.Instance.needSkipPerform = false;
				BattleStaticVar.battleType = _1.battleType;
				m_mainBattle = PlayerContext.OpenBattle(_1.battleSceneId, _1: true, BattleType.BattleType_None, _1: false);
				PostOpenBattle(PlayerContext.GamePlayer._0024PeD(), () =>
				{
					m_mainBattle.m_started = true;
					foreach (IBattleCompBase comp in m_mainBattle.m_compList)
					{
						comp._0024gzc();
					}
				});
			}
			else
			{
				m_replayBattle = true;
				BattleLocalManager.Instance.IsReplaying = true;
				BattleLocalManager.Instance.needSkipPerform = _1;
				BattleStaticVar.battleType = _1.battleType;
				m_mainBattle = PlayerContext.OpenBattle(_1, _1);
				string text = string.Empty;
				for (int num = 0; num < _1.battleRecord.m_playerFormationList.Count; num++)
				{
					if (_1.battleRecord.m_playerFormationList.get_Item(num).m_playerCtxKey == PlayerContext.GamePlayer._0024PeD())
					{
						text = PlayerContext.GamePlayer._0024PeD();
						break;
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					text = _1.battleRecord.m_playerFormationList.get_Item(0).m_playerCtxKey;
				}
				PostOpenBattle(text, OnStartReplay);
				m_mainBattle._0024kXA();
			}
		});
	}

	public void StartBattleByGameSession(bool _1 = false)
	{
		if (m_isBlockStartBattle)
		{
			return;
		}
		Debug.Log($"StartBattleByGameSession\r\n{new StackTrace()}");
		m_isBlockStartBattle = true;
		m_needResultAfterPostStart = false;
		m_isGameSessionEnded = false;
		IClientGameSession gameSession = GameStaticVar.gamePlayer._0024Mpd();
		BattleBase battleBase = gameSession._0024aed();
		GameStaticVar.playerContext.SetGameSessionOperateProxy(new BattleOperateProxy(gameSession));
		m_replayContext = null;
		m_needSkipResult = false;
		BattleStaticVar.ResetBeforeStartBattle();
		BattleLocalManager.Instance.IsReplaying = _1;
		m_replayBattle = _1;
		BattleLocalManager.Instance.needSkipPerform = true;
		BattleStaticVar.battleType = GameStaticVar.gamePlayer._0024gfd();
		m_stateMachine.Reset(() =>
		{
			SendGameSessionSyncReqNetTask syncTask = new SendGameSessionSyncReqNetTask(gameSession._0024zDd());
			syncTask.EventOnStop += delegate
			{
				if (syncTask.Result == 1045)
				{
					m_needResultAfterPostStart = true;
				}
				else if (syncTask.Result != 0)
				{
					m_isBlockStartBattle = false;
					return;
				}
				m_mainBattle = PlayerContext.OpenBattle(battleBase);
				PostOpenBattle(PlayerContext.GamePlayer._0024PeD(), () =>
				{
					if (m_needRetryStartTeamBattle)
					{
						m_needRetryStartTeamBattle = false;
						RestartBattle();
					}
					else
					{
						OnStartReplay();
					}
				});
			};
			syncTask.Start();
		});
	}

	public void StartLiveRoomBattle()
	{
		if (m_isBlockStartBattle)
		{
			return;
		}
		Debug.Log($"StartLiveRoomBattle\r\n{new StackTrace()}");
		m_isBlockStartBattle = true;
		m_needResultAfterPostStart = false;
		m_isGameSessionEnded = false;
		IClientGameSession clientGameSession = GameStaticVar.gamePlayer._0024Mpd();
		BattleBase battleBase = clientGameSession._0024aed();
		GameStaticVar.playerContext.SetGameSessionOperateProxy(new BattleOperateProxy(clientGameSession));
		m_replayContext = null;
		m_needSkipResult = false;
		BattleStaticVar.ResetBeforeStartBattle();
		BattleLocalManager.Instance.IsReplaying = false;
		m_replayBattle = false;
		BattleLocalManager.Instance.needSkipPerform = true;
		BattleStaticVar.battleType = GameStaticVar.gamePlayer._0024gfd();
		m_stateMachine.Reset(() =>
		{
			m_mainBattle = PlayerContext.OpenBattle(battleBase);
			PostOpenBattle(PlayerContext.GamePlayer._0024PeD(), () =>
			{
				OnStartReplay();
			});
		});
	}

	public void EndLiveRoomBattle()
	{
		m_isGameSessionEnded = true;
		GameStaticVar.playerContext.SetGameSessionOperateProxy(null);
	}

	public void RestartBattle(bool _1 = false)
	{
		Debug.Log($"RestartBattle\r\n{new StackTrace()}");
		if (BattleStaticVar.CheckOnLineBattle())
		{
			if (m_isBlockStartBattle)
			{
				m_needRetryStartTeamBattle = true;
				return;
			}
			ClearProcessHandlerClips();
			PauseProcess(ProcessHandlerState.EPauseId.Main);
			GameStaticVar.gamePlayer._0024Npd();
			GameStaticVar.playerContext.m_replay = null;
			GameStaticVar.playerContext.SetGameSessionOperateProxy(null);
			SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask = new SendGameSessionInitInfoGetReqNetTask(GameStaticVar.gamePlayer._0024Rfd());
			sendGameSessionInitInfoGetReqNetTask.Start();
			sendGameSessionInitInfoGetReqNetTask.EventOnStop += (BlackJack.BJFramework.Runtime.TaskNs.Task task) =>
			{
				if (!(task is SendGameSessionInitInfoGetReqNetTask sendGameSessionInitInfoGetReqNetTask2))
				{
					Debug.LogError("SendGameSessionInitInfoGetReqNetTask == null");
				}
				else if (sendGameSessionInitInfoGetReqNetTask2.IsNetworkError)
				{
					Debug.LogError("SendGameSessionInitInfoGetReqNetTask.IsNetworkError");
				}
				else if (sendGameSessionInitInfoGetReqNetTask2.Result == 1045)
				{
					HandlePvpBattleEnd(_1: false);
				}
				else if (sendGameSessionInitInfoGetReqNetTask2.Result == 0)
				{
					StartBattleByGameSession(_1: true);
				}
			};
		}
		else if (m_mainBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_mainBattle._0024eYC();
			if (configDataBattleSceneInfo != null)
			{
				Singleton<BattleWithdrawManager>.Instance.EndWithdraw();
				StartBattle(configDataBattleSceneInfo.ID, _1);
			}
		}
	}

	private void PostOpenBattle(string _1, System.Action _1)
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Battle);
		}
		m_battleResult = null;
		m_isResultHandled = false;
		BattleStaticVar.hostUserId = _1;
		BattleStaticVar.hostTeam = m_mainBattle._0024WqC(_1);
		m_collection = new BattleResultDataCollection();
		m_collection.Init();
		m_collection.battleType = BattleStaticVar.battleType;
		m_collection.battleMode = m_mainBattle._0024QZC();
		m_collection.CollectFromGamePlayer();
		m_mainBattleListener.Init(m_mainBattle, EBattleStateType.MainBattleScene.ToString());
		GetState(EBattleStateType.PVPBanPick).SetBattle(m_mainBattle, m_mainBattleListener);
		GetState(EBattleStateType.Prepare).SetBattle(m_mainBattle, m_mainBattleListener);
		GetState(EBattleStateType.MainBattleScene).SetBattle(m_mainBattle, m_mainBattleListener);
		m_isSkipPrepare = m_mainBattle._0024eYC().IsSkipInit;
		m_isOnlineBattle = BattleStaticVar.CheckOnLineBattle();
		if (m_needRecordAfterStart && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
			m_needRecordAfterStart = false;
		}
		if (m_isOnlineBattle)
		{
			Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.BattleManager, _1: false);
		}
		if (!m_battleLoader.isComplete)
		{
			m_battleLoader.Load(m_mainBattle, () =>
			{
				m_isBlockStartBattle = false;
				m_isRunning = true;
				_1();
				Singleton<EventManager>.Instance._0024SNb(EventID.BattleMessage_BattleStarted, m_mainBattle._0024eYC().ID, m_replayBattle);
				if (m_needResultAfterPostStart)
				{
					HandlePvpBattleEnd(_1: false);
				}
			});
			return;
		}
		m_isBlockStartBattle = false;
		m_isRunning = true;
		Singleton<BattleSceneManager>.Instance.RestartBattle();
		Singleton<BattleSceneManager>.Instance.UpdateSceneEffectObject();
		_1();
		Singleton<EventManager>.Instance._0024SNb(EventID.BattleMessage_BattleStarted, m_mainBattle._0024eYC().ID, m_replayBattle);
		if (m_needResultAfterPostStart)
		{
			HandlePvpBattleEnd(_1: false);
		}
	}

	private bool NeedChangeFileLogState()
	{
		return Singleton<BattleWithdrawManager>.Instance.isWithdrawing;
	}

	public void StartNextReplay(BattleWithdrawManager.EWithdrawMode _1)
	{
		if (_1 == BattleWithdrawManager.EWithdrawMode.CutCmdList)
		{
			m_mainBattle._0024vyC()?._0024AXC();
		}
		ResumeProcess(ProcessHandlerState.EPauseId.Main);
		OnReplayRun();
	}

	private void OnStartReplay()
	{
		m_mainBattle._0024cyC();
		OnReplayRun();
	}

	private void OnReplayRun()
	{
		BattleStaticVar.isSkippingBattlePerformance = Singleton<BattleWithdrawManager>.Instance.CheckContinueSkipOnSkipReplay();
		int num = 200000;
		bool  = true;
		bool flag = NeedChangeFileLogState();
		if (flag)
		{
			PreSkip(out );
		}
		Stopwatch stopwatch = new Stopwatch();
		Stopwatch stopwatch2 = new Stopwatch();
		Stopwatch stopwatch3 = new Stopwatch();
		while (BattleStaticVar.isSkippingBattlePerformance)
		{
			num--;
			if ((float)num < 0f)
			{
				Debug.LogError("Error:OutofRange");
				break;
			}
			_ = 1000;
			GameStaticVar.playerContext.Tick();
			BattleReplay4Online replay = GameStaticVar.playerContext.m_replay;
			if (replay != null)
			{
				replay._0024xnb();
				if (replay._0024ced())
				{
					BattleLocalManager.Instance.IsReplaying = false;
				}
			}
			stopwatch.Start();
			m_mainBattle._0024DyC(0u);
			stopwatch.Stop();
			stopwatch2.Start();
			m_stateMachine.Tick(1f);
			stopwatch2.Stop();
			if (Singleton<SceneActorLoadTask>.HasInstance && Singleton<SceneActorLoadTask>.Instance.IsLoadingCharacter)
			{
				ResourceManager.Instance.Tick();
			}
			BattleStaticVar.isSkippingBattlePerformance = Singleton<BattleWithdrawManager>.Instance.CheckContinueSkipOnSkipReplay();
		}
		stopwatch3.Start();
		BattleLocalManager.Instance.needSkipPerform = false;
		MainBattleState mainBattleState = m_stateMachine.GetState(EBattleStateType.MainBattleScene) as MainBattleState;
		if (mainBattleState != null && BattleSceneActorManager.Instance.GetSceneActor(BattleStaticVar.actionActorId) != null)
		{
			BattleStaticVar.actionActorId = 0;
		}
		if (flag)
		{
			PostSkip();
		}
		if (!BattleLocalManager.Instance.IsReplaying && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
		Singleton<EventManager>.Instance._0024RNb(EventID.BattleManager_OnReplayingEnd);
		if (BattleStaticVar.needPauseAfterReplayEnd)
		{
			BattleStaticVar.needPauseAfterReplayEnd = false;
			DefaultActionActorActiveProcessClip defaultActionActorActiveProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<DefaultActionActorActiveProcessClip>();
			defaultActionActorActiveProcessClip.actorId = Singleton<BattleWithdrawManager>.Instance.lastFocusActorId;
			mainBattleState.processHandler.Start(defaultActionActorActiveProcessClip);
			PauseProcess(ProcessHandlerState.EPauseId.Main);
			m_mainBattle._0024vyC().NeedWaitView = true;
		}
		if (!Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			Singleton<EventManager>.Instance._0024RNb(EventID.Update_BattleBgm);
		}
		stopwatch3.Stop();
		Debug.Log($"OnStartReplay: MainBattle:{stopwatch.ElapsedMilliseconds} StateMachine:{stopwatch2.ElapsedMilliseconds} other={stopwatch3.ElapsedMilliseconds}");
	}

	public void ClearProcessHandlerClips()
	{
		if (curBattleState is ProcessHandlerState processHandlerState)
		{
			processHandlerState.TryClearClip();
		}
	}

	public void SkipLogic()
	{
		if (m_pendingSkipLogic || m_isRunningSkipLogic)
		{
			Debug.Log($"[SkipBattle] SkipLogic忽略, pending:{m_pendingSkipLogic}, running:{m_isRunningSkipLogic}");
			return;
		}
		Debug.Log("[SkipBattle] SkipLogic挂起");
		m_pendingSkipLogic = true;
	}

	private bool TryRunPendingSkipLogic()
	{
		if (!m_pendingSkipLogic || m_isRunningSkipLogic)
		{
			return false;
		}
		if (m_mainBattle == null)
		{
			Debug.Log("[SkipBattle] SkipLogic取消, mainBattle为空");
			m_pendingSkipLogic = false;
			return false;
		}
		if (IsStateMachineRunning)
		{
			return false;
		}
		m_pendingSkipLogic = false;
		m_isRunningSkipLogic = true;
		try
		{
			OnSkipLogic();
		}
		finally
		{
			m_isRunningSkipLogic = false;
		}
		return true;
	}

	private void OnSkipLogic()
	{
		int num = 1000000;
		Stopwatch stopwatch = Stopwatch.StartNew();
		BattleStaticVar.isSkippingBattlePerformance = true;
		BattleStaticVar.onlySendProcess = true;
		PreSkip(out var , _1: false);
		while (BattleStaticVar.isSkippingBattlePerformance)
		{
			num--;
			if ((float)num < 0f)
			{
				Debug.LogErrorFormat("[SkipBattle] OnSkipLogic耗尽debugTick, Elapsed:{0} ms", stopwatch.ElapsedMilliseconds);
				break;
			}
			_ = 1000;
			GameStaticVar.playerContext.Tick();
			m_mainBattle._0024DyC(0u);
			m_stateMachine.Tick(1f);
			if (m_mainBattle._0024AWA())
			{
				BattleStaticVar.isSkippingBattlePerformance = false;
				BattleStaticVar.onlySendProcess = false;
				Debug.Log($"[SkipBattle] OnSkipLogic战斗结束, Elapsed:{stopwatch.ElapsedMilliseconds} ms");
				break;
			}
		}
		PostSkip();
		BattleLocalManager.Instance.needSkipPerform = false;
	}

	private void PreSkip(out bool _1, bool _1 = true)
	{
		Debug.Log("[BattleManager] PreSkip");
		_1 = BlackJack.BJFramework.Runtime.Log.LogManager.Instance.NeedFileLog;
		BlackJack.BJFramework.Runtime.Log.LogManager.Instance.NeedFileLog = !_1;
		WwiseAudioHelper.DisablePlaySoundGlobally = true;
	}

	private void PostSkip(bool _1)
	{
		Debug.Log("[BattleManager] PostSkip");
		WwiseAudioHelper.DisablePlaySoundGlobally = false;
		BlackJack.BJFramework.Runtime.Log.LogManager.Instance.NeedFileLog = _1;
	}

	private void OnGameSessionEnd(int _1, GameSessionEndRewardInfo _1)
	{
		Debug.LogError("[BattleManager.OnGameSessionEnd] Start");
		m_isGameSessionEnded = true;
		if (_1 != 0)
		{
			Debug.LogErrorFormat("[BattleManager.OnGameSessionEnd], result:{0}", _1);
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_1);
			HandlePvpBattleEnd(_1: false);
			return;
		}
		if (m_battleResult == null)
		{
			m_battleResult = CreateResult();
			Debug.LogError("[BattleManager.OnGameSessionEnd] CreateResult: " + m_battleResult.GetType().Name);
		}
		Debug.LogError("[BattleManager.OnGameSessionEnd] Type: " + m_battleResult.GetType().Name);
		if (m_battleResult is BattleResultMultiPlayer battleResultMultiPlayer)
		{
			battleResultMultiPlayer.SetResult(_1, m_collection);
		}
	}

	private void OnTick(float _1)
	{
		m_coroutine.Tick();
		if (m_isErrorOccured || TryRunPendingSkipLogic())
		{
			return;
		}
		m_stateMachine.Tick(_1);
		if (!m_battleLoader.isComplete)
		{
			m_battleLoader.Tick();
		}
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			Singleton<BattleAutoCastSkillManager>.Instance.Tick();
		}
		if (!m_isRunning)
		{
			return;
		}
		for (int i = 0; i < 10; i++)
		{
			try
			{
				m_mainBattle._0024DyC(0u);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
				if (BattleAutoCastSkillManager.IsInAutoPlaying())
				{
					m_isErrorOccured = false;
					Singleton<BattleAutoCastSkillManager>.Instance.Next();
				}
				else
				{
					ShowExceptionMsgBox();
					m_isErrorOccured = true;
				}
			}
		}
	}

	public void ShowExceptionMsgBoxOnException()
	{
		m_isErrorOccured = true;
		ShowExceptionMsgBox();
	}

	public void PauseBattle()
	{
		m_isRunning = false;
	}

	public void ResumeBattle()
	{
		m_isRunning = true;
	}

	private void ShowExceptionMsgBox()
	{
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_BattleExceptionOccured), () =>
		{
			if (isReportReplay)
			{
				HandleBattleQuit();
			}
			else if (BattleStaticVar.isOnlineBattle)
			{
				GameStaticVar.playerContext.GiveUp(BattleStaticVar.hostTeamControllerId, out var _);
			}
			else if (BattleStaticVar.battleType == BattleType.BattleType_PeakArena && BattleStaticVar.isSpectator)
			{
				new PeakArenaBattleLiveRoomQuitReqNetTask(GameStaticVar.gamePlayer._0024JUD()).Send(delegate
				{
					HandleWatchEnd();
				});
			}
			else
			{
				if (m_collection != null)
				{
					m_collection.SetIntParam("uploadLog", -110);
				}
				HandleBattleQuit();
			}
		});
	}

	private void EnterState(EBattleStateType _1, Action<BattleStateBase> _1, params object[] _1)
	{
		Debug.Log($"BattleManager EnterState:{_1}");
		m_stateMachine.EnterState(_1, _1, _1);
	}

	private void ExitState(EBattleStateType _1, Action<BattleStateBase> _1, params object[] _1)
	{
		m_stateMachine.ExitState(_1, _1, _1);
		Debug.Log($"BattleManager ExitState:{_1}");
	}

	public BattleStateBase GetState(EBattleStateType _1)
	{
		return m_stateMachine.GetState(_1);
	}

	public void PauseProcess(ProcessHandlerState.EPauseId _1)
	{
		if (curBattleState is ProcessHandlerState processHandlerState)
		{
			processHandlerState.Pause(_1);
		}
	}

	public void ResumeProcess(ProcessHandlerState.EPauseId _1)
	{
		if (curBattleState is ProcessHandlerState processHandlerState)
		{
			processHandlerState.Resume(_1);
		}
	}

	public void SendRetry(Action<bool> _1, BattleResultBase _1)
	{
		BattleResultBase battleResultBase = _1 ?? m_battleResult;
		BattleResultLocal resultLocal = battleResultBase as BattleResultLocal;
		if (resultLocal != null)
		{
			if (BattleStaticVar.battleType == BattleType.BattleType_TearlessGate)
			{
				MessageBox.Show(StringTableId.StringTableId_TearlessGateRestart, () =>
				{
					resultLocal.SendRetry(_1);
				}, () =>
				{
					if (_1 != null)
					{
						_1(obj: false);
					}
				});
			}
			else
			{
				resultLocal.SendRetry(_1);
			}
		}
		else
		{
			battleResultBase = _1 ?? m_battleResult;
			if (battleResultBase is BattleResultDefault && _1 != null)
			{
				_1(obj: true);
			}
		}
	}

	public void AddEndCallbackClipOrInvoke(System.Action _1)
	{
		if (!AddCallbackClip(_1))
		{
			_1?.Invoke();
		}
	}

	public bool AddCallbackClip(System.Action _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return AddEndClip(CallbackProcessClip.Create(_1));
	}

	public bool AddEndClip(ProcessClip _1)
	{
		if (curBattleState is ProcessHandlerState processHandlerState)
		{
			processHandlerState.AddEndClip(_1);
			return true;
		}
		_1.Release();
		return false;
	}

	public void HandleBattleQuit(BattleResultBase _1 = null)
	{
		Debug.Log("[BattleManager] HandleBattleQuit");
		m_needSkipResult = true;
		AddEndCallbackClipOrInvoke(() =>
		{
			ClearProcessHandlerClips();
			if (_1 != null)
			{
				m_battleResult = _1;
			}
			HandleFinalize(_1: false);
			PauseProcess(ProcessHandlerState.EPauseId.Main);
		});
	}

	public void HandlePeakArenaEnd()
	{
		HandleBattleQuit(new BattleResultPeakArenaQuit());
	}

	public void HandleWatchEnd()
	{
		HandleBattleQuit(new BattleResultPeakArenaWatchQuit());
	}

	private void HandlePvpBattleEnd(bool _1)
	{
		BattleResultBase battleResultBase = null;
		battleResultBase = ((BattleStaticVar.battleType != BattleType.BattleType_PeakArena && BattleStaticVar.battleType != BattleType.BattleType_SouShenPVPFast && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaPlus && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaOldWorld && BattleStaticVar.battleType != BattleType.BattleType_PeakArenaLobby) ? ((BattleResultBase)new BattleResultTeamBattleEnd
		{
			isGiveUp = _1
		}) : ((BattleResultBase)new BattleResultPeakArenaQuit()));
		if (battleResultBase != null)
		{
			HandleBattleQuit(battleResultBase);
		}
	}

	private bool CheckWithDrawOrRestart(System.Action _1)
	{
		bool result = false;
		bool flag = false;
		bool flag2 = false;
		string text = string.Empty;
		string text2 = string.Empty;
		bool flag3 = false;
		bool flag4 = false;
		BattleRecord battleRecord = mainBattle._0024mwA();
		if (!battleRecord._0024Zeb(BattleStaticVar.hostUserId))
		{
			if (!battleRecord.m_isGiveUp)
			{
				flag = true;
				flag4 = false;
				text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_MsgBox_BattleFailedAskWithdraw);
			}
		}
		else if (BattleHelper._0024CUb(BattleStaticVar.battleType, mainBattle._0024eYC().ID) && !CheckAllTreasureGain())
		{
			flag2 = false;
			flag = true;
			flag3 = false;
			flag4 = false;
			text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_AchieveWinRestart);
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_AchieveWinWithdraw);
		}
		else if (UIUtility.CanShowAchievement(BattleStaticVar.battleType, _1: false) && BattleStaticVar.achievementBattleSceneId == mainBattle._0024eYC().ID && (!CheckAllAchieveCompleted() || !CheckAllTreasureGain()))
		{
			flag2 = false;
			flag = true;
			flag3 = false;
			flag4 = false;
			text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_AchieveWinRestart);
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_AchieveWinWithdraw);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_Mountain && CheckAnyFormActorDead(battleRecord) && !CheckLastMountainBattleNode())
		{
			flag2 = true;
			flag = true;
			flag3 = true;
			flag4 = true;
			text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CaveRaidDeadWinRestart);
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CaveRaidDeadWinWithdraw);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_TearlessGate && CheckAnyFormActorDead(battleRecord))
		{
			flag2 = false;
			flag = true;
			flag3 = true;
			flag4 = true;
			text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TearlessGateDeadWinRestart);
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_TearlessGateDeadWinWithdraw);
		}
		else if (BattleStaticVar.battleType == BattleType.BattleType_ClimbTower && CheckAnyFormActorDead(battleRecord))
		{
			flag2 = true;
			flag = true;
			flag3 = true;
			flag4 = true;
			text2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanDeadWinRestart);
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_XuanYuanDeadWinWithdraw);
		}
		if (flag && GameStaticVar.gamePlayer._0024lpD(GameFunctionType.GameFunctionType_Regret, out var _) && Singleton<WithdrawLocalHandler>.Instance.CanShowWithdrawButton() && Singleton<WithdrawLocalHandler>.Instance.CanWithdraw() && Singleton<BattleWithdrawManager>.Instance.hasWithdrawKeyFrame)
		{
			System.Action action = () =>
			{
				BattleUITask uITask = BattleUITask.GetUITask();
				if (uITask != null)
				{
					uITask.ShowOrHideBattleUIPrefab(_1: true);
					uITask.StartWithdraw(_1: false);
				}
			};
			if (flag4)
			{
				MessageBox.Show(text, _1, action);
			}
			else
			{
				MessageBox.Show(text, action, _1);
			}
			result = true;
		}
		else if (flag2)
		{
			if (flag3)
			{
				MessageBox.Show(text2, _1, () =>
				{
					RestartBattle();
				});
			}
			else
			{
				MessageBox.Show(text2, () =>
				{
					RestartBattle();
				}, _1);
			}
			result = true;
		}
		else
		{
			_1?.Invoke();
		}
		return result;
	}

	private bool CheckAnyFormActorDead(BattleRecord _1)
	{
		BattleTeamBase hostTeam = TeamUtility.GetHostTeam();
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = null;
		foreach (PlayerTeamBattleFormationInfo playerFormation in _1.m_playerFormationList)
		{
			if (playerFormation.m_playerCtxKey == BattleStaticVar.hostUserId)
			{
				playerTeamBattleFormationInfo = playerFormation;
			}
		}
		if (playerTeamBattleFormationInfo == null)
		{
			return false;
		}
		foreach (PlayerTeamBattleFormationInfo.Item member in playerTeamBattleFormationInfo.m_members)
		{
			bool flag = false;
			foreach (BattleActorBase item in hostTeam._0024MHA())
			{
				if (item._0024EbC() == member.m_actorId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckLastMountainBattleNode()
	{
		return GameStaticVar.gamePlayer._0024aTd() == GameStaticVar.gamePlayer._0024cTd().Count - 1;
	}

	private bool CheckAllAchieveCompleted()
	{
		List<int> list = new List<int>();
		if (mainBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = mainBattle._0024eYC();
			if (configDataBattleSceneInfo != null)
			{
				foreach (ConfigDataBattleAchievementInfo battleAchievementInfo in configDataBattleSceneInfo.BattleAchievementInfos)
				{
					if (!battleAchievementInfo.IsHide && !AchievementUtility.IsAchievementCompleted(battleAchievementInfo.ID))
					{
						list.Add(battleAchievementInfo.ID);
					}
				}
			}
			BattleRecord battleRecord = mainBattle._0024mwA();
			if (battleRecord != null)
			{
				foreach (int achievement in battleRecord.m_achievements)
				{
					list.Remove(achievement);
				}
			}
		}
		return list.Count == 0;
	}

	private bool CheckAllTreasureGain()
	{
		List<int> list = new List<int>();
		if (mainBattle != null)
		{
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = mainBattle._0024eYC();
			if (configDataBattleSceneInfo != null)
			{
				foreach (int battleTreasureBoxId in configDataBattleSceneInfo.BattleTreasureBoxIds)
				{
					if (!GameStaticVar.gamePlayer._0024Ofd().Contains(battleTreasureBoxId))
					{
						list.Add(battleTreasureBoxId);
					}
				}
			}
			BattleRecord battleRecord = mainBattle._0024mwA();
			if (battleRecord != null)
			{
				foreach (int treasureBoxId in battleRecord.m_treasureBoxIds)
				{
					list.Remove(treasureBoxId);
				}
			}
		}
		return list.Count == 0;
	}

	private BattleResultBase CreateResult()
	{
		if (m_replayContext != null && m_replayContext.isReplayReport)
		{
			if (m_replayContext.isAutoReplay)
			{
				return new BattleResultRecordReplay(m_replayContext);
			}
			if (BattleHelper._0024jUb(_1: false))
			{
				return new BattleResultPeakArenaReplay(m_replayContext);
			}
			if (m_replayContext.arenaReport != null)
			{
				return new BattleResultArenaReplay(m_replayContext.arenaReport, m_replayContext.isArena);
			}
			switch (BattleStaticVar.battleType)
			{
			case BattleType.BattleType_GuildBattlePveMonster:
			case BattleType.BattleType_GuildBattlePveHero:
				return new BattleResultGuildBattlePveReplay();
			case BattleType.BattleType_GuildBattleAttack:
				return new BattleResultGuildBattleAttackReplay();
			case BattleType.BattleType_SelfBuildSect:
				return new BattleResultSBSectAttackCityReplay(m_replayContext);
			case BattleType.BattleType_SouShenPVPFast:
				return new BattleResultSouShenPvpFastReplay(m_replayContext);
			case BattleType.BattleType_BotGame:
			case BattleType.BattleType_BotGameOldWorld:
				return new BattleResultBotGameReplay(m_replayContext);
			case BattleType.BattleType_PeakArenaLobby:
				return new BattleResultPVPLobbyReplay(m_replayContext);
			}
		}
		if (BattleStaticVar.isOnlineBattle)
		{
			switch (BattleStaticVar.battleType)
			{
			case BattleType.BattleType_SecretsCreateLife:
			case BattleType.BattleType_SecretsSpiritLight:
			case BattleType.BattleType_ExpInstance:
				return new BattleResultSecretTeam();
			case BattleType.BattleType_ArenaBattle:
				return new BattleResultFriendlyArena();
			case BattleType.BattleType_OldRegionTeam:
				return new BattleResultOldRegionTeam();
			case BattleType.BattleType_PeakArena:
				if (m_mainBattle._0024QZC()._0024Ieb())
				{
					return new BattleResultFriendlyArena();
				}
				if (BattleStaticVar.isSpectator)
				{
					return new BattleResultPeakArenaWatch();
				}
				if (m_mainBattle._0024QXA())
				{
					return new BattleResultPeakArenaBo3();
				}
				return new BattleResultPeakArena();
			case BattleType.BattleType_PeakArenaLobby:
				return new BattleResultPVPLobby();
			case BattleType.BattleType_FastMatchingArena:
				return new BattleResultPeakArena();
			case BattleType.BattleType_PeakArenaPlus:
			case BattleType.BattleType_PeakArenaOldWorld:
				if (m_mainBattle._0024QZC()._0024Ieb())
				{
					return new BattleResultFriendlyArena();
				}
				return new BattleResultPeakArena();
			case BattleType.BattleType_SouShenPVPFast:
				return new BattleResultSouShenPvpFast();
			}
		}
		switch (BattleStaticVar.battleType)
		{
		case BattleType.BattleType_WayPointEvent:
		case BattleType.BattleType_WayPointRandomEvent:
			return new BattleResultWayPoint();
		case BattleType.BattleType_Rift:
			return new BattleResultRift();
		case BattleType.BattleType_RiftReview:
			if (RiftReviewUtils.IsAchievementDialogueBattle(m_mainBattle._0024eYC().ID))
			{
				return new BattleResultRiftReviewDialogue();
			}
			return new BattleResultRiftReview();
		case BattleType.BattleType_ArenaAttack:
			return new BattleResultArenaAttack();
		case BattleType.BattleType_SecretsCreateLife:
			return new BattleResultCreateLife();
		case BattleType.BattleType_SecretsSpiritLight:
			return new BattleResultSpiritLight();
		case BattleType.BattleType_SecretsArrestWarrant:
			return new BattleResultArrestWarrant();
		case BattleType.BattleType_ExpInstance:
			return new BattleResultExpInstance();
		case BattleType.BattleType_Halloween:
			return new BattleResultHalloween();
		case BattleType.BattleType_Mountain:
			return new BattleResultMountain();
		case BattleType.BattleType_UnrealSea:
			return new BattleResultUnrealSea();
		case BattleType.BattleType_GMTest:
			return new BattleResultGmTest();
		case BattleType.BattleType_MoziScenario:
			return new BattleResultMoziScenario();
		case BattleType.BattleType_MoziBoss:
			return new BattleResultMoziBoss();
		case BattleType.BattleType_OldRegion:
			return new BattleResultOldRegion();
		case BattleType.BattleType_BuddhaDaily:
		case BattleType.BattleType_BuddhaChallenge:
			return new BattleResultBuddha();
		case BattleType.BattleType_BossChallenge:
			return new BattleResultBossChallenge();
		case BattleType.BattleType_BossChallengeEx:
			return new BattleResultBossChallengeEx();
		case BattleType.BattleType_ClimbTower:
			return new BattleResultClimbTower();
		case BattleType.BattleType_JiuruTower:
			return new BattleResultJiuRuTower();
		case BattleType.BattleType_DivineWeapon:
			return new BattleResultDivineWeaponAchievement();
		case BattleType.BattleType_GuildBattlePveMonster:
		case BattleType.BattleType_GuildBattlePveHero:
			return new BattleResultGuildBattlePve();
		case BattleType.BattleType_GuildBattleAttack:
			return new BattleResultGuildBattleAttack();
		case BattleType.BattleType_BaoQingTian:
			return new BattleResultBaoQingTian();
		case BattleType.BattleType_CliqueChallengeNormal:
		case BattleType.BattleType_CliqueChallengeChallenge:
			return new BattleResultJianghu();
		case BattleType.BattleType_AbysslChallenge:
			return new BattleResultAbyssChallenge();
		case BattleType.BattleType_AbysslChallengeNewHard:
			return new BattleResultAbyssChallengeNewHard();
		case BattleType.BattleType_YiJianLu:
			return new BattleResultYiJianLu();
		case BattleType.BattleType_TianDiZhanJi:
			return new BattleResultTianDiZhanJi();
		case BattleType.BattleType_TearlessGate:
			return new BattleResultTearlessGate();
		case BattleType.BattleType_YunShan:
			return new BattleResultYunShan();
		case BattleType.BattleType_YunShanRepeat:
			return new BattleResultYunShanRepeat();
		case BattleType.BattleType_YunShanReview:
			return new BattleResultYunShanReview();
		case BattleType.BattleType_SelfBuildSect:
			return new BattleResultSBSectAttackCity();
		case BattleType.BattleType_SelfBuildSect_DefenceTest:
			return new BattleResultSBSectDefenceTest();
		case BattleType.BattleType_PreviewLevel:
			return new BattleResultPreviewLevel();
		case BattleType.BattleType_SkillEffectPreview:
			return new BattleResultSkillEffectPreview();
		case BattleType.BattleType_FaBaoChallenge:
			return new BattleResultFabaoChallenge();
		case BattleType.BattleType_FengShen:
			return new BattleResultFengShen();
		case BattleType.BattleType_SouShenMonsterRefiner:
		case BattleType.BattleType_SouShenNormal:
		case BattleType.BattleType_SouShenBoss:
			return new BattleResultSouShen();
		case BattleType.BattleType_XiyouBoss:
		case BattleType.BattleType_XiyouStory:
		case BattleType.BattleType_XiyouStoryBoss:
			return new BattleResultXiYou();
		case BattleType.BattleType_JiuruCompanion:
			return new BattleResultJiuRuCompanion();
		case BattleType.BattleType_EightDiagram:
			return new BattleResultEightDiagram();
		case BattleType.BattleType_AbyssReappear:
			return new BattleResultWangZhiYuan();
		case BattleType.BattleType_CloudGallery:
			return new BattleResultCloudGallery();
		case BattleType.BattleType_Crossword:
			return new BattleResultCrossword();
		case BattleType.BattleType_GDTribulation:
			return new BattleResultGDTribulation();
		case BattleType.BattleType_RelicBattle:
			return new BattleResultRelicBattle();
		case BattleType.BattleType_CTriditionalStyle:
			return new BattleResultCTriditionalStyle();
		case BattleType.BattleType_SixXuanXu:
			return new BattleResultSixXuanXu();
		case BattleType.BattleType_BotGame:
		case BattleType.BattleType_BotGameReward:
		case BattleType.BattleType_BotGameOldWorld:
		case BattleType.BattleType_BotGameRewardOldWorld:
			return new BattleResultBotGame();
		case BattleType.BattleType_JiuRuPro:
			return new BattleResultJiuRuPro();
		case BattleType.BattleType_WuDaoCup:
			return new BattleResultWuDaoCup();
		default:
			return new BattleResultDefault();
		}
	}

	public void PauseBattleStateMachine(BattleStateMachine.PauseType _1)
	{
		m_stateMachine.Pause(_1);
	}

	public void ResumeBattleStateMachine(BattleStateMachine.PauseType _1)
	{
		m_stateMachine.Resume(_1);
	}

	public void OnUseWorldRiftTicket()
	{
		if (BagUtilty.GetWorldRiftBattleTicketNum() > 0)
		{
			MessageBox.Show(StringTableId.StringTableId_CouponMsg, () =>
			{
				FinalizeBattle(_1: true);
			}, null);
		}
	}

	public void FinalizeBattle(bool _1)
	{
		if (m_mainBattle != null)
		{
			m_useWorldRiftTicket = _1;
			BattleRecord battleRecord = m_mainBattle._0024mwA();
			if (_1)
			{
				battleRecord.m_winTeam = ((BattleStaticVar.hostTeam != null) ? BattleStaticVar.hostTeam._0024kHA() : BattleTeamType.Invalid);
			}
			OnBattleFinalize(battleRecord);
		}
	}

	public void ResetBattle(System.Action _1)
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			DialogUITask dialogUITask = TaskManager.Instance.FindTaskByName<DialogUITask>(typeof(DialogUITask).Name);
			if (dialogUITask != null && dialogUITask.State == BlackJack.BJFramework.Runtime.TaskNs.Task.TaskState.Running)
			{
				DialogUITask.PauseUITask();
				Singleton<BattleManager>.Instance.ClearProcessHandlerClips();
				_1?.Invoke();
			}
			else
			{
				Singleton<BattleManager>.Instance.AddEndCallbackClipOrInvoke(_1);
			}
		}
	}

	private bool DEBUG_REPLAY()
	{
		return true;
	}

	public bool IsHuanShouOpenAndHasHuanShou()
	{
		try
		{
			bool flag = GameStaticVar.gamePlayer._0024cwd() >= 0;
			return GameStaticVar.gamePlayer._0024hXD(mainBattle._0024YYC()) & flag;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return false;
		}
	}

	public bool SummonHuanShou(Grid2D _1, out int _1)
	{
		int num = 0;
		return GameStaticVar.playerContext.ManualActionCtxMakeSummonHuanShou(BattleStaticVar.hostTeamControllerId, num, _1, out _1);
	}

	public void UnLoadUnusedResInBattle()
	{
		if (BattleSceneActorManager.Instance != null)
		{
			BattleSceneActorManager.Instance.ClearUnusedActorResLowMemory();
		}
		if (Singleton<ClassPoolManager>.HasInstance)
		{
			Singleton<ClassPoolManager>.Instance.Clear();
		}
		if (Singleton<EZ_PoolManager>.HasInstance)
		{
			Singleton<EZ_PoolManager>.Instance.ClearUnusedPool();
		}
		if (MonoSingleton<TimelineManager>.HasInstance())
		{
			MonoSingleton<TimelineManager>.Instance.Clear();
		}
		if (Singleton<BattleResourceScheduler>.HasInstance)
		{
			Singleton<BattleResourceScheduler>.Instance.Clear();
		}
		AssetUtility.Clear();
		CommonUITask.Instance.StartUnLoadUnUseAsset();
	}

	public bool NeedUnloadUnusedRes()
	{
		if (BattleHelper._0024iUb())
		{
			return true;
		}
		if (BattleStaticVar.battleType == BattleType.BattleType_ArenaAttack || BattleStaticVar.battleType == BattleType.BattleType_PVP || BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveMonster || BattleStaticVar.battleType == BattleType.BattleType_GuildBattlePveHero || BattleStaticVar.battleType == BattleType.BattleType_SelfBuildSect)
		{
			return true;
		}
		return false;
	}

	public void ReleaseResMemoryIfNeed()
	{
		if (!DeviceInfoRatingHelper._0024INb())
		{
			return;
		}
		int deviceLimitMemory = GameManager.GetDeviceLimitMemory();
		if (deviceLimitMemory <= 0)
		{
			return;
		}
		int num = 204800;
		int num2 = 20;
		DateTime dateTime = GameStaticVar.gamePlayer._0024Jpd();
		double totalSeconds = (dateTime - m_releaseTime).TotalSeconds;
		if (deviceLimitMemory < num >> 1)
		{
			if (!(totalSeconds < 5.0))
			{
				Debug.Log($"[battle res release]激进地释放内存，看看起不起效果 mem={deviceLimitMemory}");
				m_coroutine.StartCorutine(ReleaseMemoryRadical);
				m_releaseTime = dateTime;
			}
		}
		else if (totalSeconds > (double)num2 && deviceLimitMemory < num)
		{
			Debug.Log($"[battle res release]内存绷不住了，先释放点看看 mem={deviceLimitMemory}");
			UnLoadUnusedResInBattle();
			m_releaseTime = dateTime;
		}
	}

	private IEnumerator ReleaseMemoryRadical()
	{
		yield return null;
		MonoSingleton<CharacterPrefabPoolManager>.Instance.CleanUnusedPool();
		yield return null;
		ResourceManager.Instance.UnloadUnusedResourceAll();
		yield return null;
		ResourceManager.Instance.CleanUnusedAssetsCache();
		yield return null;
		ResourceManager.Instance.UnloadAllBundle("ReleaseMemoryRadical");
		GC.Collect();
		AsyncOperation operation = Resources.UnloadUnusedAssets();
		while (!operation.isDone)
		{
			yield return null;
		}
		GC.Collect();
		Resources.UnloadUnusedAssets();
	}
}
