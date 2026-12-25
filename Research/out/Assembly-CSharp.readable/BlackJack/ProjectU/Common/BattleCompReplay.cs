using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompReplay : BattleCompBase, IBattleCompReplay, IBattleCompBase
{
	protected BattleRecord m_inputRecord;

	private int _0024ZU = -1;

	private int _0024av = -1;

	protected BattleCompFormationSetupBase m_compFormationSetup;

	protected BattleCompProcessQueue m_compProcessQueue;

	protected BattleCompFightBase m_compFight;

	protected BattleCompSceneActionHandler m_compSceneActionHandler;

	[CompilerGenerated]
	private Action _0024Av;

	protected bool m_isSkipPreCutScene;

	protected bool m_isSkipPostCutScene;

	public event Action EventOnSkipReplayEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Av;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Av, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Av;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Av, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompReplay(IBattleCompOwner p1, BattleRecord p2, bool p3, bool p4)
		: base(p1)
	{
		m_inputRecord = p2._0024gid();
		m_isSkipPreCutScene = p3;
		m_isSkipPostCutScene = p4;
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compFormationSetup = m_owner._0024TDd() as BattleCompFormationSetupBase;
		m_compProcessQueue = m_owner._0024sDd() as BattleCompProcessQueue;
		m_compFight = m_owner._0024VDd() as BattleCompFightBase;
		m_compSceneActionHandler = m_owner._0024XDd() as BattleCompSceneActionHandler;
		_0024TvA();
		return true;
	}

	private void _0024TvA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene p1) =>
		{
			if (m_isSkipPreCutScene)
			{
				p1._0024Ydd();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
		};
		m_compProcessQueue.EventOnActorAction += (List<ActionProcess> p1) =>
		{
			if (!_0024EVA())
			{
				return;
			}
			foreach (ActionProcess item in p1)
			{
				m_compProcessQueue._0024TEC(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart += (List<BattleCompFormationSetupBase.PlayerAndTeam> p1) =>
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += (BattleTeamPlayer p1) =>
		{
			if (m_inputRecord.m_battleState != 4)
			{
				m_compFormationSetup._0024tYC(p1._0024CiA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
		};
		m_compFight.EventOnBattleStarting += (bool p1) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting += (bool p1) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)((BattleCamp p1, bool p2) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleCampActionStarting);
			}
		}));
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamActiving);
			}
		}));
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)((BattleTeamBase p1, BattleTeamType p2, bool p3) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamTurnStarting);
			}
		}));
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamTurnEnding);
			}
		}));
		m_compFight.EventOnBattleTurnEnding += (bool p1) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding += (BattleRecord p1, bool p2) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd += (BattleRecord p1) =>
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase p1) =>
		{
			int num = _0024gdd();
			int num2 = _0024hdd();
			if (num2 >= 0 && num == num2)
			{
				_0024eVA();
			}
			else
			{
				FightCmd fightCmd = _0024fVA();
				if (fightCmd != null)
				{
					m_compFight._0024JAd(fightCmd);
					DebugUtility._0024VDb("normal, push cmd, teamType={0} teamId={1} cmdActorId={2} cmdType={3}", p1._0024VHA(), p1._0024vHA(), fightCmd.m_actorId, fightCmd.m_cmdType);
				}
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm += () =>
		{
			FightCmd fightCmd = _0024fVA();
			if (fightCmd != null)
			{
				m_owner._0024aed()._0024hGd(0, fightCmd.m_param1, fightCmd.m_param2);
			}
			else
			{
				DebugUtility._0024WDb("cmd null");
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene p1) =>
		{
			if (m_isSkipPostCutScene)
			{
				p1._0024Ydd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
		};
	}

	private void _0024uvA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart -= (Battle4CutScene p1) =>
		{
			if (m_isSkipPreCutScene)
			{
				p1._0024Ydd();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd -= () =>
		{
		};
		m_compProcessQueue.EventOnActorAction -= (List<ActionProcess> p1) =>
		{
			if (!_0024EVA())
			{
				return;
			}
			foreach (ActionProcess item in p1)
			{
				m_compProcessQueue._0024TEC(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart -= (List<BattleCompFormationSetupBase.PlayerAndTeam> p1) =>
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart -= (BattleTeamPlayer p1) =>
		{
			if (m_inputRecord.m_battleState != 4)
			{
				m_compFormationSetup._0024tYC(p1._0024CiA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd -= () =>
		{
		};
		m_compFight.EventOnBattleStarting -= (bool p1) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting -= (bool p1) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Remove(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)((BattleCamp p1, bool p2) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleCampActionStarting);
			}
		}));
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamActiving);
			}
		}));
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Remove(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)((BattleTeamBase p1, BattleTeamType p2, bool p3) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamTurnStarting);
			}
		}));
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)((BattleTeamBase p1, bool p2) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.TeamTurnEnding);
			}
		}));
		m_compFight.EventOnBattleTurnEnding -= (bool p1) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding -= (BattleRecord p1, bool p2) =>
		{
			if (_0024EVA())
			{
				m_compFight._0024jAd(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd -= (BattleRecord p1) =>
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase p1) =>
		{
			int num = _0024gdd();
			int num2 = _0024hdd();
			if (num2 >= 0 && num == num2)
			{
				_0024eVA();
			}
			else
			{
				FightCmd fightCmd = _0024fVA();
				if (fightCmd != null)
				{
					m_compFight._0024JAd(fightCmd);
					DebugUtility._0024VDb("normal, push cmd, teamType={0} teamId={1} cmdActorId={2} cmdType={3}", p1._0024VHA(), p1._0024vHA(), fightCmd.m_actorId, fightCmd.m_cmdType);
				}
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm -= () =>
		{
			FightCmd fightCmd = _0024fVA();
			if (fightCmd != null)
			{
				m_owner._0024aed()._0024hGd(0, fightCmd.m_param1, fightCmd.m_param2);
			}
			else
			{
				DebugUtility._0024WDb("cmd null");
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart -= (Battle4CutScene p1) =>
		{
			if (m_isSkipPostCutScene)
			{
				p1._0024Ydd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd -= () =>
		{
		};
	}

	private void _0024UvA(Battle4CutScene p1)
	{
		if (m_isSkipPreCutScene)
		{
			p1._0024Ydd();
		}
	}

	private void _0024vvA()
	{
	}

	private void _0024VvA(List<BattleCompFormationSetupBase.PlayerAndTeam> p1)
	{
	}

	private void _0024wvA(BattleTeamPlayer p1)
	{
		if (m_inputRecord.m_battleState != 4)
		{
			m_compFormationSetup._0024tYC(p1._0024CiA(), out var _);
		}
	}

	private void _0024WvA()
	{
	}

	protected virtual void _0024edd(bool p1)
	{
		if (_0024EVA())
		{
			m_compFight._0024jAd(BattleViewProcessType.Starting);
		}
	}

	private void _0024xvA(bool p1)
	{
		if (_0024EVA())
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleTurnStarting);
		}
	}

	private void _0024XvA(BattleCamp p1, bool p2)
	{
		if (_0024EVA())
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleCampActionStarting);
		}
	}

	private void _0024yvA(BattleTeamBase p1, bool p2)
	{
		if (_0024EVA())
		{
			m_compFight._0024jAd(BattleViewProcessType.TeamActiving);
		}
	}

	private void _0024YvA(BattleTeamBase p1, BattleTeamType p2, bool p3)
	{
		if (_0024EVA())
		{
			m_compFight._0024jAd(BattleViewProcessType.TeamTurnStarting);
		}
	}

	private void _0024zvA(bool p1)
	{
		if (_0024EVA())
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleTurnEnding);
		}
	}

	private void _0024ZvA(BattleTeamBase p1)
	{
	}

	private void _0024aVA(BattleTeamBase p1, bool p2)
	{
		if (_0024EVA())
		{
			m_compFight._0024jAd(BattleViewProcessType.TeamTurnEnding);
		}
	}

	private void _0024AVA(List<ActionProcess> p1)
	{
		if (!_0024EVA())
		{
			return;
		}
		foreach (ActionProcess item in p1)
		{
			m_compProcessQueue._0024TEC(item);
		}
	}

	private void _0024bVA(BattleRecord p1, bool p2)
	{
		if (_0024EVA())
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleEnding);
		}
	}

	private void _0024BVA(BattleRecord p1)
	{
	}

	private void _0024cVA(Battle4CutScene p1)
	{
		if (m_isSkipPostCutScene)
		{
			p1._0024Ydd();
		}
	}

	private void _0024CVA()
	{
	}

	private void _0024dVA()
	{
		FightCmd fightCmd = _0024fVA();
		if (fightCmd != null)
		{
			m_owner._0024aed()._0024hGd(0, fightCmd.m_param1, fightCmd.m_param2);
		}
		else
		{
			DebugUtility._0024WDb("cmd null");
		}
	}

	public BattleRecord _0024Edd()
	{
		return m_inputRecord;
	}

	public FightCmd _0024fdd()
	{
		int num = _0024ZU + 1;
		if (num < m_inputRecord.m_fightCmdList.Count)
		{
			return m_inputRecord.m_fightCmdList.get_Item(num);
		}
		return null;
	}

	public void _0024Fdd(int p1, int p2)
	{
		_0024ZU = p1;
		_0024av = p2;
	}

	public int _0024gdd()
	{
		return _0024ZU;
	}

	public int _0024Gdd()
	{
		return m_inputRecord._0024gfb() - 1;
	}

	public int _0024hdd()
	{
		return _0024av;
	}

	protected void _0024DVA(BattleTeamBase p1)
	{
		int num = _0024gdd();
		int num2 = _0024hdd();
		if (num2 >= 0 && num == num2)
		{
			_0024eVA();
			return;
		}
		FightCmd fightCmd = _0024fVA();
		if (fightCmd != null)
		{
			m_compFight._0024JAd(fightCmd);
			DebugUtility._0024VDb("normal, push cmd, teamType={0} teamId={1} cmdActorId={2} cmdType={3}", p1._0024VHA(), p1._0024vHA(), fightCmd.m_actorId, fightCmd.m_cmdType);
		}
	}

	protected void _0024eVA()
	{
		DebugUtility._0024VDb("OnSkipReplayEnd, currCmdIndex={0} expendEndCmdIndex={1}", _0024gdd(), _0024hdd());
		_0024av = -1;
		if (_0024Av != null)
		{
			_0024Av();
		}
	}

	protected bool _0024EVA()
	{
		return _0024av >= 0;
	}

	protected FightCmd _0024fVA()
	{
		FightCmd result = null;
		int num = _0024ZU + 1;
		if (num < m_inputRecord._0024gfb())
		{
			result = m_inputRecord._0024Ffb(num);
			_0024ZU = num;
			DebugUtility._0024VDb("DequeueFightCmd, index={0}", num);
		}
		return result;
	}
}
