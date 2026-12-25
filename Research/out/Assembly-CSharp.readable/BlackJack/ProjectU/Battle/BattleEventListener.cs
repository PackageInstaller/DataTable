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

	public void Init(BattleBase p1, string p2)
	{
		m_battle = p1;
		m_logTitle = p2;
		m_battle._0024PxA(this);
	}

	public void Uninit()
	{
		m_actionListMap.Clear();
		if (m_battle != null)
		{
			m_battle._0024qxA(this);
		}
		m_playerContext = null;
		m_battle = null;
		m_logTitle = null;
	}

	private void RegisterListenerInternal(EBattleEventID p1, Delegate p2)
	{
		if (!m_actionListMap.TryGetValue((int)p1, out var value))
		{
			value = new List<Delegate>();
			m_actionListMap.Add((int)p1, value);
		}
		if (!value.Contains(p2))
		{
			value.Add(p2);
		}
	}

	private bool CheckAndGetActionList(EBattleEventID p1, out List<Delegate> p2)
	{
		if (!m_actionListMap.TryGetValue((int)p1, out p2))
		{
			Debug.LogErrorFormat("{0}的{1}消息没有注册却被调用", m_logTitle, p1);
			return false;
		}
		return true;
	}

	public void RegisterListener(EBattleEventID p1, Action p2)
	{
		RegisterListenerInternal(p1, p2);
	}

	public void RegisterListener<T1>(EBattleEventID p1, Action<T1> p2)
	{
		RegisterListenerInternal(p1, p2);
	}

	public void RegisterListener<T1, T2>(EBattleEventID p1, Action<T1, T2> p2)
	{
		RegisterListenerInternal(p1, p2);
	}

	public void RegisterListener<T1, T2, T3>(EBattleEventID p1, Action<T1, T2, T3> p2)
	{
		RegisterListenerInternal(p1, p2);
	}

	public void RegisterListener<T1, T2, T3, T4>(EBattleEventID p1, Action<T1, T2, T3, T4> p2)
	{
		RegisterListenerInternal(p1, p2);
	}

	public void RegisterListener<T1, T2, T3, T4, T5>(EBattleEventID p1, Action<T1, T2, T3, T4, T5> p2)
	{
		RegisterListenerInternal(p1, p2);
	}

	public void Broadcast(EBattleEventID p1)
	{
		if (!CheckAndGetActionList(p1, out var p2))
		{
			return;
		}
		foreach (Delegate item in p2)
		{
			if (item is Action action)
			{
				action();
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", p1);
		}
	}

	public void Broadcast<T1>(EBattleEventID p1, T1 p2)
	{
		if (!CheckAndGetActionList(p1, out var p3))
		{
			return;
		}
		foreach (Delegate item in p3)
		{
			if (item is Action<T1> action)
			{
				action(p2);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", p1);
		}
	}

	public void Broadcast<T1, T2>(EBattleEventID p1, T1 p2, T2 p3)
	{
		if (!CheckAndGetActionList(p1, out var p4))
		{
			return;
		}
		foreach (Delegate item in p4)
		{
			if (item is Action<T1, T2> action)
			{
				action(p2, p3);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", p1);
		}
	}

	public void Broadcast<T1, T2, T3>(EBattleEventID p1, T1 p2, T2 p3, T3 p4)
	{
		if (!CheckAndGetActionList(p1, out var p5))
		{
			return;
		}
		foreach (Delegate item in p5)
		{
			if (item is Action<T1, T2, T3> action)
			{
				action(p2, p3, p4);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", p1);
		}
	}

	public void Broadcast<T1, T2, T3, T4>(EBattleEventID p1, T1 p2, T2 p3, T3 p4, T4 p5)
	{
		if (!CheckAndGetActionList(p1, out var p6))
		{
			return;
		}
		foreach (Delegate item in p6)
		{
			if (item is Action<T1, T2, T3, T4> action)
			{
				action(p2, p3, p4, p5);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", p1);
		}
	}

	public void Broadcast<T1, T2, T3, T4, T5>(EBattleEventID p1, T1 p2, T2 p3, T3 p4, T4 p5, T5 p6)
	{
		if (!CheckAndGetActionList(p1, out var p7))
		{
			return;
		}
		foreach (Delegate item in p7)
		{
			if (item is Action<T1, T2, T3, T4, T5> action)
			{
				action(p2, p3, p4, p5, p6);
				continue;
			}
			Debug.LogErrorFormat("{0}的参数不一致", p1);
		}
	}

	public void OnActorAction(List<ActionProcess> p1)
	{
		Broadcast(EBattleEventID.ActorAction, p1);
	}

	public void OnPreCutsceneStart(Battle4CutScene p1)
	{
		Broadcast(EBattleEventID.PreCutSceneStart, p1);
	}

	public void OnPreCutsceneEnd()
	{
		Broadcast(EBattleEventID.PreCutSceneEnd);
	}

	public void OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> p1)
	{
		Broadcast(EBattleEventID.FormationSetupStart, p1);
	}

	public void OnTeamFormationSetupStart(BattleTeamPlayer p1)
	{
		Broadcast(EBattleEventID.TeamFormationSetupStart, p1);
	}

	public void OnTeamCancelFormationSetup(BattleTeamPlayer p1)
	{
		Broadcast(EBattleEventID.BattleTeamCancelFormationConfirm, p1);
	}

	public void OnTeamFormationConfirmTimeOut(ControllerId p1)
	{
		Broadcast(EBattleEventID.TeamFormationConfirmTimeOut, p1);
	}

	public void OnTeamFormationTimeOutGiveUp(ControllerId p1)
	{
		Broadcast(EBattleEventID.TeamFormationConfirmTimeOut, p1);
	}

	public void OnTeamFormationSetupEnd(BattleTeamPlayer p1)
	{
		Broadcast(EBattleEventID.TeamFormationSetupEnd, p1);
	}

	public void OnFormationSetupEnd()
	{
		Broadcast(EBattleEventID.FormationSetupEnd);
	}

	public void OnAllPlayerGetReady()
	{
		Broadcast(EBattleEventID.AllPlayerGetReady);
	}

	public void OnActorFormationSetup(BattleActorBase p1, Grid2D p2)
	{
		Broadcast(EBattleEventID.ActorFormationSetup, p1, p2);
	}

	public void OnActorFormationMove(BattleActorBase p1, Grid2D p2)
	{
		Broadcast(EBattleEventID.ActorFormationMove, p1, p2);
	}

	public void OnActorFormationExchangePose(BattleActorBase p1, BattleActorBase p2, Grid2D p3, Grid2D p4)
	{
		Broadcast(EBattleEventID.ActorFormationExchangePose, p1, p2, p3, p4);
	}

	public void OnActorFormationRemove(BattleActorBase p1)
	{
		Broadcast(EBattleEventID.ActorFormationRemove, p1);
	}

	public void OnFaBaoActorFormationSetup(BattleActorFaBao p1)
	{
		Broadcast(EBattleEventID.FaBaoActorFormationSetup, p1);
	}

	public void OnFaBaoActorFormationRemove(BattleActorFaBao p1)
	{
		Broadcast(EBattleEventID.FaBaoActorFormationRemove, p1);
	}

	public void OnReInforceActorFormationSetup(ControllerId p1, int p2, int p3, int p4)
	{
		Broadcast(EBattleEventID.ReInforceActorFormationSetup, p1, p2, p3, p4);
	}

	public void OnReInforceActorFormationRemove(ControllerId p1, int p2, int p3, int p4)
	{
		Broadcast(EBattleEventID.ReInforceActorFormationRemove, p1, p2, p3, p4);
	}

	public void OnReInforceActorFormationMove(ControllerId p1, int p2, int p3, int p4, int p5)
	{
		Broadcast(EBattleEventID.ReInforceActorFormationMove, p1, p2, p3, p4, p5);
	}

	public void OnActorSkillChange(int p1, SkillTypeEnum p2, int p3, bool p4)
	{
		Broadcast(EBattleEventID.FormationActorSkillChange, p1, p2, p3, p4);
	}

	public void OnActorTakeOnJewelry(int p1, CharacterEquipType p2, int p3)
	{
	}

	public void OnActorTakeDownJewelry(int p1, CharacterEquipType p2)
	{
	}

	public void OnActorWeaponSoulUpdate(int p1)
	{
	}

	public void OnActorEnterBattle(BattleActorChar p1)
	{
		if (BattleActorInfoManager.Instance != null)
		{
			BattleActorInfoManager.Instance.UpdateActorHp(p1);
			Singleton<EventManager>.Instance._0024BOb(EventID.UpdateSceneActorBloodValue, p1._0024wgC());
		}
	}

	public void OnActorSwapSkill(int p1, SkillTypeEnum p2, int p3, int p4, int p5)
	{
		Broadcast(EBattleEventID.BattleActorSwapSkill, p1, p2, p3, p4, p5);
	}

	public void OnBattleStart(bool p1)
	{
		Broadcast(EBattleEventID.BattleStart, p1);
		CheckAndSendViewEnd(BattleViewProcessType.Starting, p1);
	}

	public void OnBattleTurnStarting(bool p1)
	{
		Broadcast(EBattleEventID.BattleTurnStarting, p1);
		CheckAndSendViewEnd(BattleViewProcessType.BattleTurnStarting, p1);
	}

	[Obsolete("已弃用")]
	public void OnBattleCampActionStarting(BattleCamp p1, bool p2)
	{
		CheckAndSendViewEnd(BattleViewProcessType.BattleCampActionStarting, p2);
	}

	[Obsolete("已弃用")]
	public void OnBattleTeamActiving(BattleTeamBase p1, bool p2)
	{
		CheckAndSendViewEnd(BattleViewProcessType.TeamActiving, p2);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnStarting(BattleTeamBase p1, BattleTeamType p2, bool p3)
	{
		Broadcast(EBattleEventID.TeamTurnStarting, p1, p2, p3);
		CheckAndSendViewEnd(BattleViewProcessType.TeamTurnStarting, p3);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnStarted(BattleTeamBase p1)
	{
		Broadcast(EBattleEventID.TeamTurnStarted, p1);
	}

	[Obsolete("已弃用")]
	public void OnFireEventOnActorExtraMove(BattleActorBase p1)
	{
		Broadcast(EBattleEventID.FireEventOnActorExtraMove, p1);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnTimeOut(BattleTeamBase p1)
	{
		Broadcast(EBattleEventID.TeamTurnTimeOut, p1);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnEnd(BattleTeamBase p1)
	{
		Broadcast(EBattleEventID.TeamTurnEnd, p1);
	}

	[Obsolete("已弃用")]
	public void OnTeamTurnEnding(BattleTeamBase p1, bool p2)
	{
		Broadcast(EBattleEventID.TeamTurnEnding, p1, p2);
		CheckAndSendViewEnd(BattleViewProcessType.TeamTurnEnding, p2);
	}

	public void OnBattleTurnEnding(bool p1)
	{
		Broadcast(EBattleEventID.BattleTurnEnding, p1);
		CheckAndSendViewEnd(BattleViewProcessType.BattleTurnEnding, p1);
	}

	public void OnWaitInput(BattleTeamBase p1)
	{
		if (!m_battle._0024NEd() || m_battle._0024XWA() || m_battle._0024wEd())
		{
			return;
		}
		if (p1 is BattleTeamPlayer battleTeamPlayer)
		{
			if (GetPlayerContext().m_replay != null && GetPlayerContext().m_replay._0024Fob())
			{
				IEnumerable<IBattleCommand> source = GetPlayerContext().m_replay._0024Kob();
				Debug.Log($"[OnWaitInput] HasPendingCommands {p1._0024CiA()} {source.First()}");
			}
			else
			{
				if (p1._0024CiA() != BattleStaticVar.hostTeamControllerId && !m_battle._0024BDd())
				{
					return;
				}
				if (battleTeamPlayer._0024QvC())
				{
					ExecAIAction(battleTeamPlayer);
					return;
				}
				BattleActorChar battleActorChar = p1._0024YHA() as BattleActorChar;
				if (battleActorChar != null)
				{
					Debug.Log($"[OnWaitInput] ManualActionCtxOpen, ActorId: {battleActorChar._0024wgC()}, IsCanAction: {battleActorChar._0024vHC()}");
				}
				if (battleActorChar != null && !battleActorChar._0024HJC())
				{
					TryHandleCannotActionActor(battleActorChar);
				}
			}
			return;
		}
		if (m_battle._0024wEd())
		{
			DebugUtility._0024WDb("m_battle.IsAnyCommandPending");
		}
		if (p1._0024biA())
		{
			if (p1._0024YHA() is BattleActorChar p2)
			{
				TryHandleCannotActionActor(p2);
			}
			return;
		}
		BattleActorChar p3 = p1._0024YHA() as BattleActorChar;
		FightCmd fightCmd = m_battle._0024zZC(p1._0024CiA(), p3);
		if (fightCmd != null)
		{
			fightCmd.m_extraInfo.m_battleTeamType = p1._0024VHA();
			fightCmd.m_extraInfo.m_curTurn = m_battle._0024jad();
			m_battle._0024WEd(p1._0024vHA(), fightCmd);
		}
	}

	private void TryHandleCannotActionActor(BattleActorChar p1)
	{
		ProjectUPlayerContext playerContext = GetPlayerContext();
		if (!p1._0024vHC(p1: false))
		{
			if (m_battle._0024AxA(p1._0024sKC(), p1._0024wgC()))
			{
				playerContext.ManualActionCtxMakeWait(p1._0024sKC(), p1._0024wgC(), p1._0024GGC(), p4: true, out var _);
			}
		}
		else
		{
			if (p1._0024vHC())
			{
				return;
			}
			BattleTeamBase battleTeamBase = p1._0024cGC();
			FightCmd fightCmd = p1._0024vIC();
			if (fightCmd == null)
			{
				return;
			}
			int p3;
			if (fightCmd.m_cmdType == FightCmdType.Wait)
			{
				if (m_battle._0024AxA(p1._0024sKC(), p1._0024wgC()))
				{
					playerContext.ManualActionCtxMakeWait(p1._0024sKC(), fightCmd.m_actorId, fightCmd.m_moveTo, p4: true, out p3);
				}
			}
			else if (fightCmd.m_cmdType == FightCmdType.CastSkill)
			{
				if (m_battle._0024AxA(p1._0024sKC(), p1._0024wgC()))
				{
					playerContext.ManualActionCtxMakeCastSkill(p1._0024sKC(), fightCmd.m_actorId, fightCmd.m_param3, fightCmd.m_moveTo, new Grid2D(fightCmd.m_param1), new Grid2D(fightCmd.m_param2), out p3, null, p9: true);
				}
			}
			else
			{
				fightCmd.m_extraInfo.m_battleTeamType = battleTeamBase._0024VHA();
				fightCmd.m_extraInfo.m_curTurn = m_battle._0024jad();
				m_battle._0024WEd(battleTeamBase._0024vHA(), fightCmd);
			}
		}
	}

	private bool IsCardGame(BattleBase p1)
	{
		BattleType battleType = p1._0024HEC();
		if (battleType != BattleType.BattleType_SouShenMonsterRefiner && battleType != BattleType.BattleType_SouShenBoss && battleType != BattleType.BattleType_XiyouBoss && battleType != BattleType.BattleType_XiyouStory)
		{
			return battleType == BattleType.BattleType_XiyouStoryBoss;
		}
		return true;
	}

	public void OnTeamInputTimeOut(BattleTeamPlayer p1)
	{
	}

	public void OnTeamTrusteeshipStatusChange(BattleTeamPlayer p1)
	{
		Broadcast(EBattleEventID.BattleTeamTrusteeshipStatusChange, p1._0024CiA(), p1._0024zIA());
		if (p1._0024zIA() && (GetPlayerContext().m_replay == null || !GetPlayerContext().m_replay._0024Fob()) && m_battle._0024JEd() == p1 && m_battle._0024xWA() && (p1._0024CiA() == BattleStaticVar.hostTeamControllerId || m_battle._0024BDd()))
		{
			p1._0024niA();
			ExecAIAction(p1);
		}
	}

	public void OnBattleCtxParamChange(int p1, int p2)
	{
		Broadcast(EBattleEventID.BattleCtxParamChange, p1, p2);
	}

	public void OnBattleEnding(BattleRecord p1, bool p2)
	{
		Broadcast(EBattleEventID.BattleEnding, p1, p2);
		CheckAndSendViewEnd(BattleViewProcessType.BattleEnding, p2);
	}

	public void OnBattleEnd(BattleRecord p1)
	{
		Broadcast(EBattleEventID.BattleEnd, p1);
	}

	public void OnPostCutsceneStart(Battle4CutScene p1)
	{
		Broadcast(EBattleEventID.PostCutSceneStart, p1);
	}

	public void OnPostCutsceneEnd()
	{
		Broadcast(EBattleEventID.PostCutSceneEnd);
	}

	public void OnBattleFinalize(BattleRecord p1, bool p2)
	{
		throw new NotImplementedException();
	}

	public void OnBattleFinalize(BattleRecord p1)
	{
		Broadcast(EBattleEventID.BattleFinalize, p1);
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

	void IBattleEventListener.OnControllerGiveUp(ControllerId p1, bool p2)
	{
		Broadcast(EBattleEventID.BattleTeamControllerGiveUp, p1, p2);
	}

	void IBattleEventListener.OnBattleClampGiveUp(BattleCamp p1, bool p2)
	{
		Broadcast(EBattleEventID.BattleCampGiveUp, p1, p2);
	}

	void IBattleEventListener.OnControllerConnectStatusUpdate(ControllerId p1, bool p2)
	{
		Broadcast(EBattleEventID.BattleTeamControllerConnectStatusUpdate, p1, p2);
	}

	public void OnBattleSetAssist(ControllerId p1, int p2)
	{
		Broadcast(EBattleEventID.BattleSetAssist, p1, p2);
	}

	public void OnBanPickSetupStart()
	{
		Broadcast(EBattleEventID.BanPickSetupStart);
	}

	public void OnBanPickSequenceStart(ControllerId p1, int p2, int p3, long p4)
	{
		Broadcast(EBattleEventID.BanPickSequenceStart, p1, p2, p3, p4);
	}

	public void OnBanPickSequenceEnd(ControllerId p1, int p2, List<int> p3)
	{
		Broadcast(EBattleEventID.BanPickSequenceEnd, p1, p2, p3);
	}

	public void OnBanPickSetupEnd()
	{
		Broadcast(EBattleEventID.BanPickSetupEnd);
	}

	public void OnPrePick(ControllerId p1, int p2, List<int> p3)
	{
		Broadcast(EBattleEventID.PrePick, p1, p2, p3);
	}

	public void OnSetFirstAction(ControllerId p1)
	{
		Broadcast(EBattleEventID.BanPickSetFirstAction, p1);
	}

	public void OnUpdatePrepareTeam(ControllerId p1, List<int> p2)
	{
		Broadcast(EBattleEventID.BanPickUpdatePrepareTeam, p1, p2);
	}

	public void OnSetFirstActionBegin(long p1)
	{
		Broadcast(EBattleEventID.BanPickSetFirstActionBegin, p1);
	}

	public void OnUpdatePrepareTeamBegin(long p1)
	{
		Broadcast(EBattleEventID.BanPickUpdatePrepareTeamBegin, p1);
	}

	public void OnStartTeamQuitVote(ControllerId p1)
	{
		Broadcast(EBattleEventID.StartTeamVote, p1);
	}

	public void OnJoinTeamQuitVote(ControllerId p1, TeamVoteStatus p2)
	{
		Broadcast(EBattleEventID.JoinTeamVote, p1, p2);
	}

	public void OnNotifyTeamQuitVoteResult(bool p1, TeamQuitVoteInfo p2)
	{
		Broadcast(EBattleEventID.NotifyTeamVoteResult, p1, p2);
	}

	public void OnSkipReplayEnd()
	{
		Broadcast(EBattleEventID.SkipReplayEnd);
	}

	public void OnPutCardIntoHand(ControllerId p1, BattleSouShenCard p2)
	{
	}

	public void OnPutCardIntoCemetery(ControllerId p1, BattleSouShenCard p2)
	{
	}

	public void OnPopSelectBuf(int p1, List<int> p2)
	{
	}

	private void ExecAIAction(BattleTeamPlayer p1)
	{
		bool flag = p1._0024ZHA();
		if (!flag && ExecFaBaoAIAction(p1))
		{
			return;
		}
		ProjectUPlayerContext playerContext = GetPlayerContext();
		BattleActorChar battleActorChar = p1._0024YHA() as BattleActorChar;
		FightCmd fightCmd = m_battle._0024zZC(p1._0024CiA(), battleActorChar);
		if (fightCmd == null || (fightCmd.m_cmdType == FightCmdType.SummonHuanShou && !flag && ExecSummonHuanShouAIAction(battleActorChar, fightCmd)))
		{
			return;
		}
		fightCmd.m_extraInfo.m_battleTeamType = p1._0024VHA();
		fightCmd.m_extraInfo.m_curTurn = m_battle._0024jad();
		int p2 = int.MinValue;
		if (fightCmd.m_cmdType == FightCmdType.CastSkill)
		{
			if (battleActorChar != null && m_battle._0024AxA(battleActorChar._0024sKC(), battleActorChar._0024wgC()))
			{
				playerContext.ManualActionCtxMakeCastSkill(battleActorChar._0024sKC(), battleActorChar._0024wgC(), fightCmd.m_param3, fightCmd.m_moveTo, new Grid2D(fightCmd.m_param1), new Grid2D(fightCmd.m_param2), out p2, null, fightCmd.m_extraInfo.m_isForce);
			}
		}
		else if (fightCmd.m_cmdType == FightCmdType.Wait)
		{
			if (battleActorChar != null && m_battle._0024AxA(battleActorChar._0024sKC(), battleActorChar._0024wgC()))
			{
				playerContext.ManualActionCtxMakeWait(battleActorChar._0024sKC(), battleActorChar._0024wgC(), fightCmd.m_moveTo, !battleActorChar._0024vHC(), out p2);
			}
		}
		else
		{
			m_battle._0024WEd(p1._0024vHA(), fightCmd);
		}
	}

	private bool ExecFaBaoAIAction(BattleTeamPlayer p1)
	{
		ProjectUPlayerContext playerContext = GetPlayerContext();
		foreach (BattleActorFaBao item in p1._0024WIA())
		{
			FightCmd fightCmd = item._0024vIC();
			int p2;
			if (fightCmd.m_cmdType == FightCmdType.CastFaBaoSkill && m_battle._0024AxA(item._0024sKC(), item._0024wgC()))
			{
				return playerContext.ManualActionCtxMakeCastFaBaoSkill(item._0024sKC(), item._0024wgC(), fightCmd.m_param3, new Grid2D(fightCmd.m_param1), new Grid2D(fightCmd.m_param2), out p2);
			}
		}
		return false;
	}

	private bool ExecSummonHuanShouAIAction(BattleActorChar p1, FightCmd p2)
	{
		ProjectUPlayerContext playerContext = GetPlayerContext();
		if (p2.m_cmdType == FightCmdType.SummonHuanShou)
		{
			int param = p2.m_param2;
			int p3;
			return playerContext.ManualActionCtxMakeSummonHuanShou(p3: new Grid2D(p2.m_param3), p1: p1._0024sKC(), p2: param, p4: out p3);
		}
		return false;
	}

	private bool PreExecCardAction(BattleActorChar p1)
	{
		if (!p1._0024HJC())
		{
			return false;
		}
		if (!(p1 is BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner))
		{
			return false;
		}
		ControllerId p2 = p1._0024sKC();
		Grid2D p3 = Grid2D.Null;
		Grid2D p4 = Grid2D.Null;
		if (battleActorSouShenMonsterRefiner._0024KHA(out var p5))
		{
			if (m_battle._0024wZC(p2, out p5, out var p6) && p6 != null && p6.Any())
			{
				p3 = p6.First();
			}
			if (m_battle._0024oxA(p2, p3, p4, 0, out p5))
			{
				return true;
			}
		}
		foreach (BattleSouShenCard item in m_battle._0024AWC(p2))
		{
			int p7 = item._0024imA();
			if (m_battle._0024MxA(p2, p7, out p5))
			{
				p3 = Grid2D.Null;
				p4 = Grid2D.Null;
				if (m_battle._0024UZC(p2, p7, out p5, out var p8) && p8 != null && p8.Any())
				{
					p3 = p8.First();
				}
				if (m_battle._0024mxA(p2, p7, 0, p3, p4, out p5))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void PostExecCardAction(BattleActorChar p1)
	{
		BattleTeamBase battleTeamBase = p1._0024cGC();
		m_battle._0024NxA(battleTeamBase._0024CiA(), battleTeamBase._0024vHA(), out var _);
	}

	private ProjectUPlayerContext GetPlayerContext()
	{
		if (m_playerContext == null)
		{
			m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
		return m_playerContext;
	}

	private void CheckAndSendViewEnd(BattleViewProcessType p1, bool p2)
	{
		if (GameStaticVar.playerContext != null && GameStaticVar.playerContext.m_replay != null && BattleStaticVar.isSkippingBattlePerformance && p2)
		{
			m_battle._0024yWA(p1);
		}
	}
}
