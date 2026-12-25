using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.UI.BanPickPlus;

namespace BlackJack.ProjectU.Battle;

public class PVPBanPickState : BattleStateBase
{
	private bool m_hasEnterBanPick;

	private int m_delayCloseTimerId;

	public override EBattleStateType battleStateType => EBattleStateType.PVPBanPick;

	protected override bool needShowLoadViewOnExit => false;

	protected override BattleStateLoader CreateLoader()
	{
		return new PVPBanPickLoader();
	}

	protected override void RegisterListener()
	{
		base.RegisterListener();
		GameStaticVar.playerContext.EventOnBattleCommandNtf += OnEventBattleCommandNtf;
	}

	protected override void UnregisterListener()
	{
		base.UnregisterListener();
		GameStaticVar.playerContext.EventOnBattleCommandNtf -= OnEventBattleCommandNtf;
	}

	protected override void OnReset()
	{
		base.OnReset();
		m_hasEnterBanPick = false;
	}

	protected override void OnEnter(object[] p1)
	{
		m_hasEnterBanPick = true;
		if (m_delayCloseTimerId != -1)
		{
			Singleton<TimerManager>.Instance.Stop(m_delayCloseTimerId);
			m_delayCloseTimerId = -1;
		}
		Singleton<PeakArenaManager>.Instance.isLoadingViewClosed = false;
		if (Singleton<BattleManager>.Instance.isReportReplay)
		{
			Singleton<PeakArenaManager>.Instance.StartBanPickPlayback(Singleton<BattleManager>.Instance.replayContext.battleRecord);
		}
		else
		{
			Singleton<PeakArenaManager>.Instance.EnterBanPickAfterMatchOk();
		}
	}

	protected override void OnExit(object[] p1)
	{
		m_hasEnterBanPick = false;
		if (m_delayCloseTimerId != -1)
		{
			Singleton<TimerManager>.Instance.Stop(m_delayCloseTimerId);
			m_delayCloseTimerId = -1;
			Singleton<PeakArenaManager>.Instance.ExitBanPickAfterBanPickOk(p1: false);
		}
	}

	protected override void OnSetBattle()
	{
		base.OnSetBattle();
	}

	private void UpdateForReconnect()
	{
		BattleReplay4Online replay = GameStaticVar.playerContext.m_replay;
		if (replay != null && m_battleInstance._0024ded() != null)
		{
			OnEventBattleCommandNtf(replay._0024Kob(), p2: true);
		}
	}

	protected override void OnSetListener()
	{
		base.OnSetListener();
		m_listener.RegisterListener(EBattleEventID.BanPickSetupStart, BanPickSetupStart);
		m_listener.RegisterListener<long>(EBattleEventID.BanPickSetFirstActionBegin, SetFirstHandStart);
		m_listener.RegisterListener<ControllerId>(EBattleEventID.BanPickSetFirstAction, SetFirstHand);
		m_listener.RegisterListener<long>(EBattleEventID.BanPickUpdatePrepareTeamBegin, UpdateTeamStart);
		m_listener.RegisterListener<ControllerId, List<int>>(EBattleEventID.BanPickUpdatePrepareTeam, UpdateTeam);
		m_listener.RegisterListener<ControllerId, int, int, long>(EBattleEventID.BanPickSequenceStart, BanPickSequenceStart);
		m_listener.RegisterListener<ControllerId, int, List<int>>(EBattleEventID.BanPickSequenceEnd, BanPickSequenceEnd);
		m_listener.RegisterListener(EBattleEventID.BanPickSetupEnd, BanPickSetupEnd);
		m_listener.RegisterListener<List<BattleCompFormationSetupBase.PlayerAndTeam>>(EBattleEventID.FormationSetupStart, OnFormationSetupStart);
		m_listener.RegisterListener(EBattleEventID.FormationSetupEnd, OnFormationSetupEnd);
		m_listener.RegisterListener<ControllerId, int, List<int>>(EBattleEventID.PrePick, PrePick);
	}

	protected override void OnLoadingViewCloseEnd()
	{
		base.OnLoadingViewCloseEnd();
		if (!Singleton<PeakArenaManager>.HasInstance)
		{
			return;
		}
		Singleton<PeakArenaManager>.Instance.isLoadingViewClosed = true;
		Debug.Log($"[PVPBanPickState]OnLoadingViewCloseEnd,isPlayback={Singleton<PeakArenaManager>.Instance.isPlayback}");
		if (m_hasEnterBanPick && (!BattleLocalManager.Instance.IsReplaying || Singleton<PeakArenaManager>.Instance.isPlayback))
		{
			BattleBase battleBase = (Singleton<BattleManager>.HasInstance ? Singleton<BattleManager>.Instance.mainBattle : null);
			BattleType num = battleBase?._0024HEC() ?? BattleType.BattleType_None;
			bool flag = num == BattleType.BattleType_PeakArenaPlus;
			if (num == BattleType.BattleType_PeakArenaLobby && battleBase != null)
			{
				flag = battleBase._0024iEC(GameInitParamType.PVPLobby_BattleMode) == 3;
			}
			if (flag)
			{
				PeakArenaPlusBanPickUITask.PlayOpenAnim();
			}
			else
			{
				PeakArenaBanPickUITask.PlayOpenAnim();
			}
			if (Singleton<PeakArenaManager>.Instance.isPlayback)
			{
				Singleton<PeakArenaManager>.Instance.playbackProcess.ResetTimer();
			}
		}
	}

	private void BanPickSetupStart()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.BanPick_OnSetupStart);
	}

	private void SetFirstHandStart(long p1)
	{
		if (!Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(p1);
		}
		Singleton<EventManager>.Instance._0024BOb(EventID.BanPick_OnSetFirstHandStart, p1);
	}

	private void SetFirstHand(ControllerId p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.BanPick_OnSetFirstHand, p1);
	}

	private void UpdateTeamStart(long p1)
	{
		if (!Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(p1);
		}
		Singleton<EventManager>.Instance._0024BOb(EventID.BanPick_OnUpdateTeamStart, p1);
	}

	private void UpdateTeam(ControllerId p1, List<int> p2)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.BanPick_OnUpdateTeam, p1, p2);
	}

	private void BanPickSequenceStart(ControllerId p1, int p2, int p3, long p4)
	{
		if (!Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(p4);
		}
		Singleton<EventManager>.Instance._0024dOb(EventID.BanPick_OnSequenceStart, p1, p2, p3, p4);
	}

	private void BanPickSequenceEnd(ControllerId p1, int p2, List<int> p3)
	{
		Singleton<EventManager>.Instance._0024COb(EventID.BanPick_OnSequenceEnd, p1, p2, p3);
	}

	private void PrePick(ControllerId p1, int p2, List<int> p3)
	{
		Singleton<EventManager>.Instance._0024COb(EventID.PeakArena_PrePick, p1, p2, p3);
	}

	private void BanPickSetupEnd()
	{
		if (!Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			if (BattleLocalManager.Instance.IsReplaying)
			{
				if (Singleton<PeakArenaManager>.Instance.realTimeProcess.myRole != PeakArenaRoleType.Audience)
				{
					Singleton<PeakArenaManager>.Instance.ExitBanPickAfterBanPickOk(p1: false);
				}
			}
			else if (Singleton<PeakArenaManager>.Instance.currentProcess.myRole != PeakArenaRoleType.Audience)
			{
				ExitBanPickAfterBanPickOk(3f);
			}
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.BanPick_OnSetupEnd);
	}

	private void OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> p1)
	{
		if (Singleton<PeakArenaManager>.HasInstance && !Singleton<PeakArenaManager>.Instance.isPlayback && Singleton<PeakArenaManager>.Instance.currentProcess.myRole == PeakArenaRoleType.Audience)
		{
			long p2 = GameStaticVar.playerContext.GameSessionStartTime;
			if (Singleton<BattleManager>.Instance.mainBattle != null)
			{
				p2 = Singleton<BattleManager>.Instance.mainBattle._0024vfd();
			}
			Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(p2);
		}
	}

	private void OnFormationSetupEnd()
	{
		ExitBanPickAfterBanPickOk(1f);
	}

	private void OnEventBattleCommandNtf(IEnumerable<IBattleCommand> p1)
	{
	}

	private void OnEventBattleCommandNtf(IEnumerable<IBattleCommand> p1, bool p2)
	{
		if (p1 == null)
		{
			return;
		}
		if (p2)
		{
			long p3 = 0L;
			foreach (IBattleCommand item in p1)
			{
				switch (item._0024rId())
				{
				case BattleCommandType.GetReady:
					if (item._0024RId() is RawBattleCommandGetReady rawBattleCommandGetReady && !m_hasEnterBanPick)
					{
						m_hasEnterBanPick = true;
						p3 = rawBattleCommandGetReady.GetReadyTime;
						Singleton<PeakArenaManager>.Instance.EnterBanPickAfterMatchOk();
					}
					break;
				case BattleCommandType.BanPick:
					if (item._0024RId() is RawBattleCommandBanPick rawBattleCommandBanPick && m_hasEnterBanPick)
					{
						p3 = rawBattleCommandBanPick.ExecuteTime;
						Singleton<EventManager>.Instance._0024COb(EventID.BanPick_OnCommandNtf, rawBattleCommandBanPick._0024QId(), rawBattleCommandBanPick.BanPickType, rawBattleCommandBanPick.TargetCharIds);
					}
					break;
				}
			}
			if (m_hasEnterBanPick)
			{
				Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(p3);
			}
			return;
		}
		foreach (IBattleCommand item2 in p1)
		{
			switch (item2._0024rId())
			{
			case BattleCommandType.GetReady:
				if (item2._0024RId() is RawBattleCommandGetReady rawBattleCommandGetReady2 && !m_hasEnterBanPick)
				{
					m_hasEnterBanPick = true;
					Singleton<PeakArenaManager>.Instance.EnterBanPickAfterMatchOk();
					Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(rawBattleCommandGetReady2.GetReadyTime);
				}
				break;
			case BattleCommandType.BanPick:
				if (item2._0024RId() is RawBattleCommandBanPick rawBattleCommandBanPick2 && m_hasEnterBanPick)
				{
					Singleton<EventManager>.Instance._0024COb(EventID.BanPick_OnCommandNtf, rawBattleCommandBanPick2._0024QId(), rawBattleCommandBanPick2.BanPickType, rawBattleCommandBanPick2.TargetCharIds);
					Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(rawBattleCommandBanPick2.ExecuteTime);
				}
				break;
			}
		}
	}

	private void ExitBanPickAfterBanPickOk(float p1)
	{
		if (Singleton<PeakArenaManager>.HasInstance)
		{
			if (m_delayCloseTimerId != -1)
			{
				Singleton<TimerManager>.Instance.Stop(m_delayCloseTimerId);
			}
			m_delayCloseTimerId = Singleton<TimerManager>.Instance.Start(p1, () =>
			{
				m_delayCloseTimerId = -1;
				Singleton<PeakArenaManager>.Instance.ExitBanPickAfterBanPickOk(p1: true);
			});
		}
	}
}
