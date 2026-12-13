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

	protected override void OnEnter(object[] _1)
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

	protected override void OnExit(object[] _1)
	{
		m_hasEnterBanPick = false;
		if (m_delayCloseTimerId != -1)
		{
			Singleton<TimerManager>.Instance.Stop(m_delayCloseTimerId);
			m_delayCloseTimerId = -1;
			Singleton<PeakArenaManager>.Instance.ExitBanPickAfterBanPickOk(false);
		}
	}

	protected override void OnSetBattle()
	{
		base.OnSetBattle();
	}

	private void UpdateForReconnect()
	{
		BattleReplay4Online replay = GameStaticVar.playerContext.m_replay;
		if (replay != null && m_battleInstance._0024zyC() != null)
		{
			OnEventBattleCommandNtf(replay._0024bNb(), _1: true);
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
			BattleType num = battleBase?._0024Qzc() ?? BattleType.BattleType_None;
			bool flag = num == BattleType.BattleType_PeakArenaPlus;
			if (num == BattleType.BattleType_PeakArenaLobby && battleBase != null)
			{
				flag = battleBase._0024rzc(GameInitParamType.PVPLobby_BattleMode) == 3;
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
		Singleton<EventManager>.Instance._0024RNb(EventID.BanPick_OnSetupStart);
	}

	private void SetFirstHandStart(long _1)
	{
		if (!Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(_1);
		}
		Singleton<EventManager>.Instance._0024sNb(EventID.BanPick_OnSetFirstHandStart, _1);
	}

	private void SetFirstHand(ControllerId _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.BanPick_OnSetFirstHand, _1);
	}

	private void UpdateTeamStart(long _1)
	{
		if (!Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(_1);
		}
		Singleton<EventManager>.Instance._0024sNb(EventID.BanPick_OnUpdateTeamStart, _1);
	}

	private void UpdateTeam(ControllerId _1, List<int> _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.BanPick_OnUpdateTeam, _1, _1);
	}

	private void BanPickSequenceStart(ControllerId _1, int _1, int _1, long _1)
	{
		if (!Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(_1);
		}
		Singleton<EventManager>.Instance._0024TNb(EventID.BanPick_OnSequenceStart, _1, _1, _1, _1);
	}

	private void BanPickSequenceEnd(ControllerId _1, int _1, List<int> _1)
	{
		Singleton<EventManager>.Instance._0024tNb(EventID.BanPick_OnSequenceEnd, _1, _1, _1);
	}

	private void PrePick(ControllerId _1, int _1, List<int> _1)
	{
		Singleton<EventManager>.Instance._0024tNb(EventID.PeakArena_PrePick, _1, _1, _1);
	}

	private void BanPickSetupEnd()
	{
		if (!Singleton<PeakArenaManager>.Instance.isPlayback)
		{
			if (BattleLocalManager.Instance.IsReplaying)
			{
				if (Singleton<PeakArenaManager>.Instance.realTimeProcess.myRole != PeakArenaRoleType.Audience)
				{
					Singleton<PeakArenaManager>.Instance.ExitBanPickAfterBanPickOk(false);
				}
			}
			else if (Singleton<PeakArenaManager>.Instance.currentProcess.myRole != PeakArenaRoleType.Audience)
			{
				ExitBanPickAfterBanPickOk(3f);
			}
		}
		Singleton<EventManager>.Instance._0024RNb(EventID.BanPick_OnSetupEnd);
	}

	private void OnFormationSetupStart(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
		if (Singleton<PeakArenaManager>.HasInstance && !Singleton<PeakArenaManager>.Instance.isPlayback && Singleton<PeakArenaManager>.Instance.currentProcess.myRole == PeakArenaRoleType.Audience)
		{
			long num = GameStaticVar.playerContext.GameSessionStartTime;
			if (Singleton<BattleManager>.Instance.mainBattle != null)
			{
				num = Singleton<BattleManager>.Instance.mainBattle._0024rZC();
			}
			Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(num);
		}
	}

	private void OnFormationSetupEnd()
	{
		ExitBanPickAfterBanPickOk(1f);
	}

	private void OnEventBattleCommandNtf(IEnumerable<IBattleCommand> _1)
	{
	}

	private void OnEventBattleCommandNtf(IEnumerable<IBattleCommand> _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1)
		{
			long num = 0L;
			foreach (IBattleCommand item in _1)
			{
				switch (item._0024ndd())
				{
				case BattleCommandType.GetReady:
					if (item._0024Ndd() is RawBattleCommandGetReady rawBattleCommandGetReady && !m_hasEnterBanPick)
					{
						m_hasEnterBanPick = true;
						num = rawBattleCommandGetReady.GetReadyTime;
						Singleton<PeakArenaManager>.Instance.EnterBanPickAfterMatchOk();
					}
					break;
				case BattleCommandType.BanPick:
					if (item._0024Ndd() is RawBattleCommandBanPick rawBattleCommandBanPick && m_hasEnterBanPick)
					{
						num = rawBattleCommandBanPick.ExecuteTime;
						Singleton<EventManager>.Instance._0024tNb(EventID.BanPick_OnCommandNtf, rawBattleCommandBanPick._0024Mdd(), rawBattleCommandBanPick.BanPickType, rawBattleCommandBanPick.TargetCharIds);
					}
					break;
				}
			}
			if (m_hasEnterBanPick)
			{
				Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(num);
			}
			return;
		}
		foreach (IBattleCommand item2 in _1)
		{
			switch (item2._0024ndd())
			{
			case BattleCommandType.GetReady:
				if (item2._0024Ndd() is RawBattleCommandGetReady rawBattleCommandGetReady2 && !m_hasEnterBanPick)
				{
					m_hasEnterBanPick = true;
					Singleton<PeakArenaManager>.Instance.EnterBanPickAfterMatchOk();
					Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(rawBattleCommandGetReady2.GetReadyTime);
				}
				break;
			case BattleCommandType.BanPick:
				if (item2._0024Ndd() is RawBattleCommandBanPick rawBattleCommandBanPick2 && m_hasEnterBanPick)
				{
					Singleton<EventManager>.Instance._0024tNb(EventID.BanPick_OnCommandNtf, rawBattleCommandBanPick2._0024Mdd(), rawBattleCommandBanPick2.BanPickType, rawBattleCommandBanPick2.TargetCharIds);
					Singleton<PeakArenaManager>.Instance.realTimeProcess.RecoverTimerFromGameContext(rawBattleCommandBanPick2.ExecuteTime);
				}
				break;
			}
		}
	}

	private void ExitBanPickAfterBanPickOk(float _1)
	{
		if (Singleton<PeakArenaManager>.HasInstance)
		{
			if (m_delayCloseTimerId != -1)
			{
				Singleton<TimerManager>.Instance.Stop(m_delayCloseTimerId);
			}
			m_delayCloseTimerId = Singleton<TimerManager>.Instance.Start(_1, () =>
			{
				m_delayCloseTimerId = -1;
				Singleton<PeakArenaManager>.Instance.ExitBanPickAfterBanPickOk(true);
			});
		}
	}
}
