using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompReplay : BattleCompBase, IBattleCompReplay, IBattleCompBase
{
	protected BattleRecord m_inputRecord;

	private int _0024oU = -1;

	private int _0024OU = -1;

	protected BattleCompFormationSetupBase m_compFormationSetup;

	protected BattleCompProcessQueue m_compProcessQueue;

	protected BattleCompFightBase m_compFight;

	protected BattleCompSceneActionHandler m_compSceneActionHandler;

	[CompilerGenerated]
	private Action _0024pU;

	protected bool m_isSkipPreCutScene;

	protected bool m_isSkipPostCutScene;

	public event Action EventOnSkipReplayEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024pU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pU, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024pU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pU, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompReplay(IBattleCompOwner _1, BattleRecord _1, bool _1, bool _1)
		: base(_1)
	{
		m_inputRecord = _1._0024ehd();
		m_isSkipPreCutScene = _1;
		m_isSkipPostCutScene = _1;
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compFormationSetup = m_owner._0024RCd() as BattleCompFormationSetupBase;
		m_compProcessQueue = m_owner._0024qCd() as BattleCompProcessQueue;
		m_compFight = m_owner._0024TCd() as BattleCompFightBase;
		m_compSceneActionHandler = m_owner._0024VCd() as BattleCompSceneActionHandler;
		_0024ZUA();
		return true;
	}

	private void _0024ZUA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			if (m_isSkipPreCutScene)
			{
				battle4CutScene._0024Wcd();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
		};
		m_compProcessQueue.EventOnActorAction += (List<ActionProcess> list) =>
		{
			if (!_0024KvA())
			{
				return;
			}
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024yDC(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart += delegate
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += (BattleTeamPlayer battleTeamPlayer) =>
		{
			if (m_inputRecord.m_battleState != 4)
			{
				m_compFormationSetup._0024SXC(battleTeamPlayer._0024oHA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
		};
		m_compFight.EventOnBattleStarting += delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting += delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleCampActionStarting);
			}
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamActiving);
			}
		});
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamTurnStarting);
			}
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamTurnEnding);
			}
		});
		m_compFight.EventOnBattleTurnEnding += delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding += delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd += delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			int num = _0024fcd();
			int num2 = _0024gcd();
			if (num2 >= 0 && num == num2)
			{
				_0024kvA();
			}
			else
			{
				FightCmd fightCmd = _0024lvA();
				if (fightCmd != null)
				{
					m_compFight._0024IZC(fightCmd);
					DebugUtility._0024qdb("normal, push cmd, teamType={0} teamId={1} cmdActorId={2} cmdType={3}", battleTeamBase._0024hHA(), battleTeamBase._0024GHA(), fightCmd.m_actorId, fightCmd.m_cmdType);
				}
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm += () =>
		{
			FightCmd fightCmd = _0024lvA();
			if (fightCmd != null)
			{
				m_owner._0024yCd()._0024fFd(0, fightCmd.m_param1, fightCmd.m_param2);
			}
			else
			{
				DebugUtility._0024rdb("cmd null");
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			if (m_isSkipPostCutScene)
			{
				battle4CutScene._0024Wcd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
		};
	}

	private void _0024avA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart -= (Battle4CutScene battle4CutScene) =>
		{
			if (m_isSkipPreCutScene)
			{
				battle4CutScene._0024Wcd();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd -= () =>
		{
		};
		m_compProcessQueue.EventOnActorAction -= (List<ActionProcess> list) =>
		{
			if (!_0024KvA())
			{
				return;
			}
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024yDC(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart -= delegate
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart -= (BattleTeamPlayer battleTeamPlayer) =>
		{
			if (m_inputRecord.m_battleState != 4)
			{
				m_compFormationSetup._0024SXC(battleTeamPlayer._0024oHA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd -= () =>
		{
		};
		m_compFight.EventOnBattleStarting -= delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting -= delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Remove(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleCampActionStarting);
			}
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamActiving);
			}
		});
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Remove(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamTurnStarting);
			}
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.TeamTurnEnding);
			}
		});
		m_compFight.EventOnBattleTurnEnding -= delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding -= delegate
		{
			if (_0024KvA())
			{
				m_compFight._0024iZC(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd -= delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			int num = _0024fcd();
			int num2 = _0024gcd();
			if (num2 >= 0 && num == num2)
			{
				_0024kvA();
			}
			else
			{
				FightCmd fightCmd = _0024lvA();
				if (fightCmd != null)
				{
					m_compFight._0024IZC(fightCmd);
					DebugUtility._0024qdb("normal, push cmd, teamType={0} teamId={1} cmdActorId={2} cmdType={3}", battleTeamBase._0024hHA(), battleTeamBase._0024GHA(), fightCmd.m_actorId, fightCmd.m_cmdType);
				}
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm -= () =>
		{
			FightCmd fightCmd = _0024lvA();
			if (fightCmd != null)
			{
				m_owner._0024yCd()._0024fFd(0, fightCmd.m_param1, fightCmd.m_param2);
			}
			else
			{
				DebugUtility._0024rdb("cmd null");
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart -= (Battle4CutScene battle4CutScene) =>
		{
			if (m_isSkipPostCutScene)
			{
				battle4CutScene._0024Wcd();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd -= () =>
		{
		};
	}

	private void _0024AvA(Battle4CutScene _1)
	{
		if (m_isSkipPreCutScene)
		{
			_1._0024Wcd();
		}
	}

	private void _0024bvA()
	{
	}

	private void _0024BvA(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
	}

	private void _0024cvA(BattleTeamPlayer _1)
	{
		if (m_inputRecord.m_battleState != 4)
		{
			m_compFormationSetup._0024SXC(_1._0024oHA(), out var _);
		}
	}

	private void _0024CvA()
	{
	}

	protected virtual void _0024dcd(bool _1)
	{
		if (_0024KvA())
		{
			m_compFight._0024iZC(BattleViewProcessType.Starting);
		}
	}

	private void _0024dvA(bool _1)
	{
		if (_0024KvA())
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleTurnStarting);
		}
	}

	private void _0024DvA(BattleCamp _1, bool _1)
	{
		if (_0024KvA())
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleCampActionStarting);
		}
	}

	private void _0024evA(BattleTeamBase _1, bool _1)
	{
		if (_0024KvA())
		{
			m_compFight._0024iZC(BattleViewProcessType.TeamActiving);
		}
	}

	private void _0024EvA(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		if (_0024KvA())
		{
			m_compFight._0024iZC(BattleViewProcessType.TeamTurnStarting);
		}
	}

	private void _0024fvA(bool _1)
	{
		if (_0024KvA())
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleTurnEnding);
		}
	}

	private void _0024FvA(BattleTeamBase _1)
	{
	}

	private void _0024gvA(BattleTeamBase _1, bool _1)
	{
		if (_0024KvA())
		{
			m_compFight._0024iZC(BattleViewProcessType.TeamTurnEnding);
		}
	}

	private void _0024GvA(List<ActionProcess> _1)
	{
		if (!_0024KvA())
		{
			return;
		}
		foreach (ActionProcess item in _1)
		{
			m_compProcessQueue._0024yDC(item);
		}
	}

	private void _0024hvA(BattleRecord _1, bool _1)
	{
		if (_0024KvA())
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleEnding);
		}
	}

	private void _0024HvA(BattleRecord _1)
	{
	}

	private void _0024ivA(Battle4CutScene _1)
	{
		if (m_isSkipPostCutScene)
		{
			_1._0024Wcd();
		}
	}

	private void _0024IvA()
	{
	}

	private void _0024jvA()
	{
		FightCmd fightCmd = _0024lvA();
		if (fightCmd != null)
		{
			m_owner._0024yCd()._0024fFd(0, fightCmd.m_param1, fightCmd.m_param2);
		}
		else
		{
			DebugUtility._0024rdb("cmd null");
		}
	}

	public BattleRecord _0024Dcd()
	{
		return m_inputRecord;
	}

	public FightCmd _0024ecd()
	{
		int num = _0024oU + 1;
		if (num < m_inputRecord.m_fightCmdList.Count)
		{
			return m_inputRecord.m_fightCmdList.get_Item(num);
		}
		return null;
	}

	public void _0024Ecd(int _1, int _1)
	{
		_0024oU = _1;
		_0024OU = _1;
	}

	public int _0024fcd()
	{
		return _0024oU;
	}

	public int _0024Fcd()
	{
		return m_inputRecord._0024aEb() - 1;
	}

	public int _0024gcd()
	{
		return _0024OU;
	}

	protected void _0024JvA(BattleTeamBase _1)
	{
		int num = _0024fcd();
		int num2 = _0024gcd();
		if (num2 >= 0 && num == num2)
		{
			_0024kvA();
			return;
		}
		FightCmd fightCmd = _0024lvA();
		if (fightCmd != null)
		{
			m_compFight._0024IZC(fightCmd);
			DebugUtility._0024qdb("normal, push cmd, teamType={0} teamId={1} cmdActorId={2} cmdType={3}", _1._0024hHA(), _1._0024GHA(), fightCmd.m_actorId, fightCmd.m_cmdType);
		}
	}

	protected void _0024kvA()
	{
		DebugUtility._0024qdb("OnSkipReplayEnd, currCmdIndex={0} expendEndCmdIndex={1}", _0024fcd(), _0024gcd());
		_0024OU = -1;
		if (_0024pU != null)
		{
			_0024pU();
		}
	}

	protected bool _0024KvA()
	{
		return _0024OU >= 0;
	}

	protected FightCmd _0024lvA()
	{
		FightCmd result = null;
		int num = _0024oU + 1;
		if (num < m_inputRecord._0024aEb())
		{
			result = m_inputRecord._0024Zeb(num);
			_0024oU = num;
			DebugUtility._0024qdb("DequeueFightCmd, index={0}", num);
		}
		return result;
	}
}
