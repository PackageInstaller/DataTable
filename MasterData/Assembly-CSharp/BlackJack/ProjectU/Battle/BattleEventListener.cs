using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.Battle;

public class BattleEventListener : IBattleEventListener
{
	private ProjectUPlayerContext m_playerContext;

	private BattleBase m_battle;

	private string m_logTitle;

	private Dictionary<int, List<Delegate>> m_actionListMap = new Dictionary<int, List<Delegate>>();

	public void Init(BattleBase _1, string _1)
	{
		m_battle = _1;
		m_logTitle = _1;
		m_battle._0024VWA(this);
	}

	public void Uninit()
	{
		m_actionListMap.Clear();
		if (m_battle != null)
		{
			m_battle._0024wWA(this);
		}
		m_playerContext = null;
		m_battle = null;
		m_logTitle = null;
	}

	private void RegisterListenerInternal(EBattleEventID _1, Delegate _1)
	{
		if (!m_actionListMap.TryGetValue((int)_1, out var value))
		{
			value = new List<Delegate>();
			m_actionListMap.Add((int)_1, value);
		}
		if (!value.Contains(_1))
		{
			value.Add(_1);
		}
	}

	private bool CheckAndGetActionList(EBattleEventID _1, out List<Delegate> _1)
	{
		if (!m_actionListMap.TryGetValue((int)_1, out _1))
		{
			Debug.LogErrorFormat("{0}的{1}消息没有注册却被调用", m_logTitle, _1);
			return false;
		}
		return true;
	}

	public void RegisterListener(EBattleEventID _1, Action _1)
	{
		RegisterListenerInternal(_1, _1);
	}

	public void RegisterListener<T1>(EBattleEventID _1, Action<T1> _1)
	{
		RegisterListenerInternal(_1, _1);
	}

	public void RegisterListener<T1, T2>(EBattleEventID _1, Action<T1, T2> _1)
	{
		RegisterListenerInternal(_1, _1);
	}

	public void RegisterListener<T1, T2, T3>(EBattleEventID _1, Action<T1, T2, T3> _1)
	{
		RegisterListenerInternal(_1, _1);
	}

	public void RegisterListener<T1, T2, T3, T4>(EBattleEventID _1, Action<T1, T2, T3, T4> _1)
	{
		RegisterListenerInternal(_1, _1);
	}

	public void RegisterListener<T1, T2, T3, T4, T5>(EBattleEventID _1, Action<T1, T2, T3, T4, T5> _1)
	{
		RegisterListenerInternal(_1, _1);
	}

	public void Broadcast(EBattleEventID _1)
	{
		if (!CheckAndGetActionList(_1, out var _2))
		{
			return;
		}
		foreach (Delegate item in _2)
		{
			if (item is Action action)
			{
				action();
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", _1);
		}
	}

	public void Broadcast<T1>(EBattleEventID _1, T1 _1)
	{
		if (!CheckAndGetActionList(_1, out var _2))
		{
			return;
		}
		foreach (Delegate item in _2)
		{
			if (item is Action<T1> action)
			{
				action(_1);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", _1);
		}
	}

	public void Broadcast<T1, T2>(EBattleEventID _1, T1 _1, T2 _1)
	{
		if (!CheckAndGetActionList(_1, out var _2))
		{
			return;
		}
		foreach (Delegate item in _2)
		{
			if (item is Action<T1, T2> action)
			{
				action(_1, _1);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", _1);
		}
	}

	public void Broadcast<T1, T2, T3>(EBattleEventID _1, T1 _1, T2 _1, T3 _1)
	{
		if (!CheckAndGetActionList(_1, out var _2))
		{
			return;
		}
		foreach (Delegate item in _2)
		{
			if (item is Action<T1, T2, T3> action)
			{
				action(_1, _1, _1);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", _1);
		}
	}

	public void Broadcast<T1, T2, T3, T4>(EBattleEventID _1, T1 _1, T2 _1, T3 _1, T4 _1)
	{
		if (!CheckAndGetActionList(_1, out var _2))
		{
			return;
		}
		foreach (Delegate item in _2)
		{
			if (item is Action<T1, T2, T3, T4> action)
			{
				action(_1, _1, _1, _1);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", _1);
		}
	}

	public void Broadcast<T1, T2, T3, T4, T5>(EBattleEventID _1, T1 _1, T2 _1, T3 _1, T4 _1, T5 _1)
	{
		if (!CheckAndGetActionList(_1, out var _2))
		{
			return;
		}
		foreach (Delegate item in _2)
		{
			if (item is Action<T1, T2, T3, T4, T5> action)
			{
				action(_1, _1, _1, _1, _1);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", _1);
		}
	}

	public void OnActorAction(List<ActionProcess> _1)
	{
		Broadcast(EBattleEventID.ActorAction, _1);
	}

	public void OnPreCutsceneStart(Battle4CutScene _1)
	{
		Broadcast(EBattleEventID.PreCutSceneStart, _1);
	}

	public void OnPreCutsceneEnd()
	{
		Broadcast(EBattleEventID.PreCutSceneEnd);
	}

	public void OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
		Broadcast(EBattleEventID.FormationSetupStart, _1);
	}

	public void OnTeamFormationSetupStart(BattleTeamPlayer _1)
	{
		Broadcast(EBattleEventID.TeamFormationSetupStart, _1);
	}

	public void OnTeamCancelFormationSetup(BattleTeamPlayer _1)
	{
		Broadcast(EBattleEventID.BattleTeamCancelFormationConfirm, _1);
	}

	public void OnTeamFormationConfirmTimeOut(ControllerId _1)
	{
		Broadcast(EBattleEventID.TeamFormationConfirmTimeOut, _1);
	}

	public void OnTeamFormationTimeOutGiveUp(ControllerId _1)
	{
		Broadcast(EBattleEventID.TeamFormationConfirmTimeOut, _1);
	}

	public void OnTeamFormationSetupEnd(BattleTeamPlayer _1)
	{
		Broadcast(EBattleEventID.TeamFormationSetupEnd, _1);
	}

	public void OnFormationSetupEnd()
	{
		Broadcast(EBattleEventID.FormationSetupEnd);
	}

	public void OnAllPlayerGetReady()
	{
		Broadcast(EBattleEventID.AllPlayerGetReady);
	}

	public void OnActorFormationSetup(BattleActorBase _1, Grid2D _1)
	{
		Broadcast(EBattleEventID.ActorFormationSetup, _1, _1);
	}

	public void OnActorFormationMove(BattleActorBase _1, Grid2D _1)
	{
		Broadcast(EBattleEventID.ActorFormationMove, _1, _1);
	}

	public void OnActorFormationExchangePose(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1)
	{
		Broadcast(EBattleEventID.ActorFormationExchangePose, _1, _1, _1, _1);
	}

	public void OnActorFormationRemove(BattleActorBase _1)
	{
		Broadcast(EBattleEventID.ActorFormationRemove, _1);
	}

	public void OnFaBaoActorFormationSetup(BattleActorFaBao _1)
	{
		Broadcast(EBattleEventID.FaBaoActorFormationSetup, _1);
	}

	public void OnFaBaoActorFormationRemove(BattleActorFaBao _1)
	{
		Broadcast(EBattleEventID.FaBaoActorFormationRemove, _1);
	}

	public void OnReInforceActorFormationSetup(ControllerId _1, int _1, int _1, int _1)
	{
		Broadcast(EBattleEventID.ReInforceActorFormationSetup, _1, _1, _1, _1);
	}

	public void OnReInforceActorFormationRemove(ControllerId _1, int _1, int _1, int _1)
	{
		Broadcast(EBattleEventID.ReInforceActorFormationRemove, _1, _1, _1, _1);
	}

	public void OnReInforceActorFormationMove(ControllerId _1, int _1, int _1, int _1, int _1)
	{
		Broadcast(EBattleEventID.ReInforceActorFormationMove, _1, _1, _1, _1, _1);
	}

	public void OnActorSkillChange(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
		Broadcast(EBattleEventID.FormationActorSkillChange, _1, _1, _1, _1);
	}

	public void OnActorTakeOnJewelry(int _1, CharacterEquipType _1, int _1)
	{
	}

	public void OnActorTakeDownJewelry(int _1, CharacterEquipType _1)
	{
	}

	public void OnActorWeaponSoulUpdate(int _1)
	{
	}

	public void OnActorEnterBattle(BattleActorChar _1)
	{
		if (BattleActorInfoManager.Instance != null)
		{
			BattleActorInfoManager.Instance.UpdateActorHp(_1);
			Singleton<EventManager>.Instance._0024VNb(EventID.UpdateSceneActorBloodValue, _1._0024AFC());
		}
	}

	public void OnActorSwapSkill(int _1, SkillTypeEnum _1, int _1, int _1, int _1)
	{
		Broadcast(EBattleEventID.BattleActorSwapSkill, _1, _1, _1, _1, _1);
	}

	public void OnBattleStart(bool _1)
	{
		Broadcast(EBattleEventID.BattleStart, _1);
		CheckAndSendViewEnd(BattleViewProcessType.Starting, _1);
	}

	public void OnBattleTurnStarting(bool _1)
	{
		Broadcast(EBattleEventID.BattleTurnStarting, _1);
		CheckAndSendViewEnd(BattleViewProcessType.BattleTurnStarting, _1);
	}

	[Obsolete("已弃用")]
	public void OnBattleCampActionStarting(BattleCamp _1, bool _1)
	{
		CheckAndSendViewEnd(BattleViewProcessType.BattleCampActionStarting, _1);
	}

	[Obsolete("已弃用")]
	public void OnBattleTeamActiving(BattleTeamBase _1, bool _1)
	{
		CheckAndSendViewEnd(BattleViewProcessType.TeamActiving, _1);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnStarting(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		Broadcast(EBattleEventID.TeamTurnStarting, _1, _1, _1);
		CheckAndSendViewEnd(BattleViewProcessType.TeamTurnStarting, _1);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnStarted(BattleTeamBase _1)
	{
		Broadcast(EBattleEventID.TeamTurnStarted, _1);
	}

	[Obsolete("已弃用")]
	public void OnFireEventOnActorExtraMove(BattleActorBase _1)
	{
		Broadcast(EBattleEventID.FireEventOnActorExtraMove, _1);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnTimeOut(BattleTeamBase _1)
	{
		Broadcast(EBattleEventID.TeamTurnTimeOut, _1);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnEnd(BattleTeamBase _1)
	{
		Broadcast(EBattleEventID.TeamTurnEnd, _1);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnEnding(BattleTeamBase _1, bool _1)
	{
		Broadcast(EBattleEventID.TeamTurnEnding, _1, _1);
		CheckAndSendViewEnd(BattleViewProcessType.TeamTurnEnding, _1);
	}

	public void OnBattleTurnEnding(bool _1)
	{
		Broadcast(EBattleEventID.BattleTurnEnding, _1);
		CheckAndSendViewEnd(BattleViewProcessType.BattleTurnEnding, _1);
	}

	public void OnWaitInput(BattleTeamBase _1)
	{
		if (!m_battle._0024LDd() || m_battle._0024DWA() || m_battle._0024uDd())
		{
			return;
		}
		if (_1 is BattleTeamPlayer battleTeamPlayer)
		{
			if (GetPlayerContext().m_replay != null && GetPlayerContext().m_replay._0024Znb())
			{
				IEnumerable<IBattleCommand> source = GetPlayerContext().m_replay._0024ENb();
				Debug.Log($"[OnWaitInput] HasPendingCommands {_1._0024oHA()} {source.First()}");
			}
			else
			{
				if (_1._0024oHA() != BattleStaticVar.hostTeamControllerId && !m_battle._0024Zcd())
				{
					return;
				}
				if (battleTeamPlayer._0024quC())
				{
					ExecAIAction(battleTeamPlayer);
					return;
				}
				BattleActorChar battleActorChar = _1._0024kHA() as BattleActorChar;
				if (battleActorChar != null)
				{
					Debug.Log($"[OnWaitInput] ManualActionCtxOpen, ActorId: {battleActorChar._0024AFC()}, IsCanAction: {battleActorChar._0024zGC()}");
				}
				if (battleActorChar != null && !battleActorChar._0024LIC())
				{
					TryHandleCannotActionActor(battleActorChar);
				}
			}
			return;
		}
		if (m_battle._0024uDd())
		{
			DebugUtility._0024rdb("m_battle.IsAnyCommandPending");
		}
		if (_1._0024MHA())
		{
			if (_1._0024kHA() is BattleActorChar battleActorChar2)
			{
				TryHandleCannotActionActor(battleActorChar2);
			}
			return;
		}
		BattleActorChar battleActorChar3 = _1._0024kHA() as BattleActorChar;
		FightCmd fightCmd = m_battle._0024yYC(_1._0024oHA(), battleActorChar3);
		if (fightCmd != null)
		{
			fightCmd.m_extraInfo.m_battleTeamType = _1._0024hHA();
			fightCmd.m_extraInfo.m_curTurn = m_battle._0024izC();
			m_battle._0024UDd(_1._0024GHA(), fightCmd);
		}
	}

	private void TryHandleCannotActionActor(BattleActorChar _1)
	{
		ProjectUPlayerContext playerContext = GetPlayerContext();
		if (!_1._0024zGC(_1: false))
		{
			if (m_battle._0024GWA(_1._0024UJC(), _1._0024AFC()))
			{
				playerContext.ManualActionCtxMakeWait(_1._0024UJC(), _1._0024AFC(), _1._0024lFC(), _1: true, out var _);
			}
		}
		else
		{
			if (_1._0024zGC())
			{
				return;
			}
			BattleTeamBase battleTeamBase = _1._0024GFC();
			FightCmd fightCmd = _1._0024zHC();
			if (fightCmd == null)
			{
				return;
			}
			int _3;
			if (fightCmd.m_cmdType == FightCmdType.Wait)
			{
				if (m_battle._0024GWA(_1._0024UJC(), _1._0024AFC()))
				{
					playerContext.ManualActionCtxMakeWait(_1._0024UJC(), fightCmd.m_actorId, fightCmd.m_moveTo, _1: true, out _3);
				}
			}
			else if (fightCmd.m_cmdType == FightCmdType.CastSkill)
			{
				if (m_battle._0024GWA(_1._0024UJC(), _1._0024AFC()))
				{
					playerContext.ManualActionCtxMakeCastSkill(_1._0024UJC(), fightCmd.m_actorId, fightCmd.m_param3, fightCmd.m_moveTo, new Grid2D(fightCmd.m_param1), new Grid2D(fightCmd.m_param2), out _3, null, _1: true);
				}
			}
			else
			{
				fightCmd.m_extraInfo.m_battleTeamType = battleTeamBase._0024hHA();
				fightCmd.m_extraInfo.m_curTurn = m_battle._0024izC();
				m_battle._0024UDd(battleTeamBase._0024GHA(), fightCmd);
			}
		}
	}

	private bool IsCardGame(BattleBase _1)
	{
		BattleType battleType = _1._0024MDC();
		if (battleType != BattleType.BattleType_SouShenMonsterRefiner && battleType != BattleType.BattleType_SouShenBoss && battleType != BattleType.BattleType_XiyouBoss && battleType != BattleType.BattleType_XiyouStory)
		{
			return battleType == BattleType.BattleType_XiyouStoryBoss;
		}
		return true;
	}

	public void OnTeamInputTimeOut(BattleTeamPlayer _1)
	{
	}

	public void OnTeamTrusteeshipStatusChange(BattleTeamPlayer _1)
	{
		Broadcast(EBattleEventID.BattleTeamTrusteeshipStatusChange, _1._0024oHA(), _1._0024JIA());
		if (_1._0024JIA() && (GetPlayerContext().m_replay == null || !GetPlayerContext().m_replay._0024Znb()) && m_battle._0024HDd() == _1 && m_battle._0024dWA() && (_1._0024oHA() == BattleStaticVar.hostTeamControllerId || m_battle._0024Zcd()))
		{
			_1._0024YHA();
			ExecAIAction(_1);
		}
	}

	public void OnBattleCtxParamChange(int _1, int _1)
	{
		Broadcast(EBattleEventID.BattleCtxParamChange, _1, _1);
	}

	public void OnBattleEnding(BattleRecord _1, bool _1)
	{
		Broadcast(EBattleEventID.BattleEnding, _1, _1);
		CheckAndSendViewEnd(BattleViewProcessType.BattleEnding, _1);
	}

	public void OnBattleEnd(BattleRecord _1)
	{
		Broadcast(EBattleEventID.BattleEnd, _1);
	}

	public void OnPostCutsceneStart(Battle4CutScene _1)
	{
		Broadcast(EBattleEventID.PostCutSceneStart, _1);
	}

	public void OnPostCutsceneEnd()
	{
		Broadcast(EBattleEventID.PostCutSceneEnd);
	}

	public void OnBattleFinalize(BattleRecord _1, bool _1)
	{
		throw new NotImplementedException();
	}

	public void OnBattleFinalize(BattleRecord _1)
	{
		Broadcast(EBattleEventID.BattleFinalize, _1);
	}

	public void OnBattleRebuildBegin()
	{
		Broadcast(EBattleEventID.BattleRebuildBegin);
	}

	public void OnBattleRebuildEnd()
	{
		Broadcast(EBattleEventID.BattleRebuildEnd);
	}

	public void OnBattleRebuildFail()
	{
		Broadcast(EBattleEventID.BattleRebuildFail);
	}

	void IBattleEventListener.OnControllerGiveUp(ControllerId _1, bool _1)
	{
		Broadcast(EBattleEventID.BattleTeamControllerGiveUp, _1, _1);
	}

	void IBattleEventListener.OnBattleClampGiveUp(BattleCamp _1, bool _1)
	{
		Broadcast(EBattleEventID.BattleCampGiveUp, _1, _1);
	}

	void IBattleEventListener.OnControllerConnectStatusUpdate(ControllerId _1, bool _1)
	{
		Broadcast(EBattleEventID.BattleTeamControllerConnectStatusUpdate, _1, _1);
	}

	public void OnBattleSetAssist(ControllerId _1, int _1)
	{
		Broadcast(EBattleEventID.BattleSetAssist, _1, _1);
	}

	public void OnBanPickSetupStart()
	{
		Broadcast(EBattleEventID.BanPickSetupStart);
	}

	public void OnBanPickSequenceStart(ControllerId _1, int _1, int _1, long _1)
	{
		Broadcast(EBattleEventID.BanPickSequenceStart, _1, _1, _1, _1);
	}

	public void OnBanPickSequenceEnd(ControllerId _1, int _1, List<int> _1)
	{
		Broadcast(EBattleEventID.BanPickSequenceEnd, _1, _1, _1);
	}

	public void OnBanPickSetupEnd()
	{
		Broadcast(EBattleEventID.BanPickSetupEnd);
	}

	public void OnPrePick(ControllerId _1, int _1, List<int> _1)
	{
		Broadcast(EBattleEventID.PrePick, _1, _1, _1);
	}

	public void OnSetFirstAction(ControllerId _1)
	{
		Broadcast(EBattleEventID.BanPickSetFirstAction, _1);
	}

	public void OnUpdatePrepareTeam(ControllerId _1, List<int> _1)
	{
		Broadcast(EBattleEventID.BanPickUpdatePrepareTeam, _1, _1);
	}

	public void OnSetFirstActionBegin(long _1)
	{
		Broadcast(EBattleEventID.BanPickSetFirstActionBegin, _1);
	}

	public void OnUpdatePrepareTeamBegin(long _1)
	{
		Broadcast(EBattleEventID.BanPickUpdatePrepareTeamBegin, _1);
	}

	public void OnStartTeamQuitVote(ControllerId _1)
	{
		Broadcast(EBattleEventID.StartTeamVote, _1);
	}

	public void OnJoinTeamQuitVote(ControllerId _1, TeamVoteStatus _1)
	{
		Broadcast(EBattleEventID.JoinTeamVote, _1, _1);
	}

	public void OnNotifyTeamQuitVoteResult(bool _1, TeamQuitVoteInfo _1)
	{
		Broadcast(EBattleEventID.NotifyTeamVoteResult, _1, _1);
	}

	public void OnSkipReplayEnd()
	{
		Broadcast(EBattleEventID.SkipReplayEnd);
	}

	public void OnPutCardIntoHand(ControllerId _1, BattleSouShenCard _1)
	{
	}

	public void OnPutCardIntoCemetery(ControllerId _1, BattleSouShenCard _1)
	{
	}

	public void OnPopSelectBuf(int _1, List<int> _1)
	{
	}

	private void ExecAIAction(BattleTeamPlayer _1)
	{
		bool flag = _1._0024lHA();
		if (!flag && ExecFaBaoAIAction(_1))
		{
			return;
		}
		ProjectUPlayerContext playerContext = GetPlayerContext();
		BattleActorChar battleActorChar = _1._0024kHA() as BattleActorChar;
		FightCmd fightCmd = m_battle._0024yYC(_1._0024oHA(), battleActorChar);
		if (fightCmd == null || (fightCmd.m_cmdType == FightCmdType.SummonHuanShou && !flag && ExecSummonHuanShouAIAction(battleActorChar, fightCmd)))
		{
			return;
		}
		fightCmd.m_extraInfo.m_battleTeamType = _1._0024hHA();
		fightCmd.m_extraInfo.m_curTurn = m_battle._0024izC();
		int _2 = int.MinValue;
		if (fightCmd.m_cmdType == FightCmdType.CastSkill)
		{
			if (battleActorChar != null && m_battle._0024GWA(battleActorChar._0024UJC(), battleActorChar._0024AFC()))
			{
				playerContext.ManualActionCtxMakeCastSkill(battleActorChar._0024UJC(), battleActorChar._0024AFC(), fightCmd.m_param3, fightCmd.m_moveTo, new Grid2D(fightCmd.m_param1), new Grid2D(fightCmd.m_param2), out _2, null, fightCmd.m_extraInfo.m_isForce);
			}
		}
		else if (fightCmd.m_cmdType == FightCmdType.Wait)
		{
			if (battleActorChar != null && m_battle._0024GWA(battleActorChar._0024UJC(), battleActorChar._0024AFC()))
			{
				playerContext.ManualActionCtxMakeWait(battleActorChar._0024UJC(), battleActorChar._0024AFC(), fightCmd.m_moveTo, !battleActorChar._0024zGC(), out _2);
			}
		}
		else
		{
			m_battle._0024UDd(_1._0024GHA(), fightCmd);
		}
	}

	private bool ExecFaBaoAIAction(BattleTeamPlayer _1)
	{
		ProjectUPlayerContext playerContext = GetPlayerContext();
		foreach (BattleActorFaBao item in _1._0024hIA())
		{
			FightCmd fightCmd = item._0024zHC();
			int _2;
			if (fightCmd.m_cmdType == FightCmdType.CastFaBaoSkill && m_battle._0024GWA(item._0024UJC(), item._0024AFC()))
			{
				return playerContext.ManualActionCtxMakeCastFaBaoSkill(item._0024UJC(), item._0024AFC(), fightCmd.m_param3, new Grid2D(fightCmd.m_param1), new Grid2D(fightCmd.m_param2), out _2);
			}
		}
		return false;
	}

	private bool ExecSummonHuanShouAIAction(BattleActorChar _1, FightCmd _1)
	{
		ProjectUPlayerContext playerContext = GetPlayerContext();
		if (_1.m_cmdType == FightCmdType.SummonHuanShou)
		{
			int param = _1.m_param2;
			Grid2D grid2D = new Grid2D(_1.m_param3);
			int _2;
			return playerContext.ManualActionCtxMakeSummonHuanShou(_1._0024UJC(), param, grid2D, out _2);
		}
		return false;
	}

	private bool PreExecCardAction(BattleActorChar _1)
	{
		if (!_1._0024LIC())
		{
			return false;
		}
		if (!(_1 is BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner))
		{
			return false;
		}
		ControllerId controllerId = _1._0024UJC();
		Grid2D grid2D = Grid2D.Null;
		Grid2D grid2D2 = Grid2D.Null;
		if (battleActorSouShenMonsterRefiner._0024whA(out var _2))
		{
			if (m_battle._0024vYC(controllerId, out _2, out var _3) && _3 != null && _3.Any())
			{
				grid2D = _3.First();
			}
			if (m_battle._0024uWA(controllerId, grid2D, grid2D2, 0, out _2))
			{
				return true;
			}
		}
		foreach (BattleSouShenCard item in m_battle._0024aVC(controllerId))
		{
			int num = item._0024sLA();
			if (m_battle._0024SWA(controllerId, num, out _2))
			{
				grid2D = Grid2D.Null;
				grid2D2 = Grid2D.Null;
				if (m_battle._0024TYC(controllerId, num, out _2, out var _4) && _4 != null && _4.Any())
				{
					grid2D = _4.First();
				}
				if (m_battle._0024sWA(controllerId, num, 0, grid2D, grid2D2, out _2))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void PostExecCardAction(BattleActorChar _1)
	{
		BattleTeamBase battleTeamBase = _1._0024GFC();
		m_battle._0024TWA(battleTeamBase._0024oHA(), battleTeamBase._0024GHA(), out var _);
	}

	private ProjectUPlayerContext GetPlayerContext()
	{
		if (m_playerContext == null)
		{
			m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
		return m_playerContext;
	}

	private void CheckAndSendViewEnd(BattleViewProcessType _1, bool _1)
	{
		if (GameStaticVar.playerContext != null && GameStaticVar.playerContext.m_replay != null && BattleStaticVar.isSkippingBattlePerformance && _1)
		{
			m_battle._0024eWA(_1);
		}
	}
}
