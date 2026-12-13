using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace BlackJack.ProjectU.Common;

public class BattleCompReplay : BattleCompBase, IBattleCompReplay, IBattleCompBase
{
	protected BattleRecord m_inputRecord;

	private int _0024KU = -1;

	private int _0024lU = -1;

	protected BattleCompFormationSetupBase m_compFormationSetup;

	protected BattleCompProcessQueue m_compProcessQueue;

	protected BattleCompFightBase m_compFight;

	protected BattleCompSceneActionHandler m_compSceneActionHandler;

	[CompilerGenerated]
	private Action _0024LU;

	protected bool m_isSkipPreCutScene;

	protected bool m_isSkipPostCutScene;

	public event Action EventOnSkipReplayEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024LU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024LU, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024LU;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024LU, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompReplay(IBattleCompOwner _1, BattleRecord _1, bool _1, bool _1)
		: base(_1)
	{
		m_inputRecord = _1._0024cCd();
		m_isSkipPreCutScene = _1;
		m_isSkipPostCutScene = _1;
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compFormationSetup = m_owner._0024PyC() as BattleCompFormationSetupBase;
		m_compProcessQueue = m_owner._0024oyC() as BattleCompProcessQueue;
		m_compFight = m_owner._0024RyC() as BattleCompFightBase;
		m_compSceneActionHandler = m_owner._0024TyC() as BattleCompSceneActionHandler;
		_0024yUA();
		return true;
	}

	private void _0024yUA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			if (m_isSkipPreCutScene)
			{
				battle4CutScene._0024UXC();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
		};
		m_compProcessQueue.EventOnActorAction += (List<ActionProcess> list) =>
		{
			if (!_0024jvA())
			{
				return;
			}
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024CZc(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart += delegate
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += (BattleTeamPlayer battleTeamPlayer) =>
		{
			if (m_inputRecord.m_battleState != 4)
			{
				m_compFormationSetup._0024qtC(battleTeamPlayer._0024rHA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
		};
		m_compFight.EventOnBattleStarting += delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting += delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleCampActionStarting);
			}
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamActiving);
			}
		});
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamTurnStarting);
			}
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamTurnEnding);
			}
		});
		m_compFight.EventOnBattleTurnEnding += delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding += delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd += delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			int num = _0024dXC();
			int num2 = _0024eXC();
			if (num2 >= 0 && num == num2)
			{
				_0024IvA();
			}
			else
			{
				FightCmd fightCmd = _0024JvA();
				if (fightCmd != null)
				{
					m_compFight._0024GvC(fightCmd);
					DebugUtility._0024Odb("normal, push cmd, teamType={0} teamId={1} cmdActorId={2} cmdType={3}", battleTeamBase._0024kHA(), battleTeamBase._0024JHA(), fightCmd.m_actorId, fightCmd.m_cmdType);
				}
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm += () =>
		{
			FightCmd fightCmd = _0024JvA();
			if (fightCmd != null)
			{
				m_owner._0024wyC()._0024dbd(0, fightCmd.m_param1, fightCmd.m_param2);
			}
			else
			{
				DebugUtility._0024Pdb("cmd null");
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			if (m_isSkipPostCutScene)
			{
				battle4CutScene._0024UXC();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
		};
	}

	private void _0024YUA()
	{
		m_compBasicCtx.EventOnPreCutsceneStart -= (Battle4CutScene battle4CutScene) =>
		{
			if (m_isSkipPreCutScene)
			{
				battle4CutScene._0024UXC();
			}
		};
		m_compBasicCtx.EventOnPreCutsceneEnd -= () =>
		{
		};
		m_compProcessQueue.EventOnActorAction -= (List<ActionProcess> list) =>
		{
			if (!_0024jvA())
			{
				return;
			}
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024CZc(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart -= delegate
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart -= (BattleTeamPlayer battleTeamPlayer) =>
		{
			if (m_inputRecord.m_battleState != 4)
			{
				m_compFormationSetup._0024qtC(battleTeamPlayer._0024rHA(), out var _);
			}
		};
		m_compFormationSetup.EventOnFormationSetupEnd -= () =>
		{
		};
		m_compFight.EventOnBattleStarting -= delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.Starting);
			}
		};
		m_compFight.EventOnBattleTurnStarting -= delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleTurnStarting);
			}
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Remove(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleCampActionStarting);
			}
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamActiving);
			}
		});
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Remove(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamTurnStarting);
			}
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Remove(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.TeamTurnEnding);
			}
		});
		m_compFight.EventOnBattleTurnEnding -= delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleTurnEnding);
			}
		};
		m_compFight.EventOnBattleEnding -= delegate
		{
			if (_0024jvA())
			{
				m_compFight._0024gvC(BattleViewProcessType.BattleEnding);
			}
		};
		m_compFight.EventOnBattleEnd -= delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			int num = _0024dXC();
			int num2 = _0024eXC();
			if (num2 >= 0 && num == num2)
			{
				_0024IvA();
			}
			else
			{
				FightCmd fightCmd = _0024JvA();
				if (fightCmd != null)
				{
					m_compFight._0024GvC(fightCmd);
					DebugUtility._0024Odb("normal, push cmd, teamType={0} teamId={1} cmdActorId={2} cmdType={3}", battleTeamBase._0024kHA(), battleTeamBase._0024JHA(), fightCmd.m_actorId, fightCmd.m_cmdType);
				}
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm -= () =>
		{
			FightCmd fightCmd = _0024JvA();
			if (fightCmd != null)
			{
				m_owner._0024wyC()._0024dbd(0, fightCmd.m_param1, fightCmd.m_param2);
			}
			else
			{
				DebugUtility._0024Pdb("cmd null");
			}
		};
		m_compBasicCtx.EventOnPostCutsceneStart -= (Battle4CutScene battle4CutScene) =>
		{
			if (m_isSkipPostCutScene)
			{
				battle4CutScene._0024UXC();
			}
		};
		m_compBasicCtx.EventOnPostCutsceneEnd -= () =>
		{
		};
	}

	private void _0024zUA(Battle4CutScene _1)
	{
		if (m_isSkipPreCutScene)
		{
			_1._0024UXC();
		}
	}

	private void _0024ZUA()
	{
	}

	private void _0024avA(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
	}

	private void _0024AvA(BattleTeamPlayer _1)
	{
		if (m_inputRecord.m_battleState != 4)
		{
			m_compFormationSetup._0024qtC(_1._0024rHA(), out var _);
		}
	}

	private void _0024bvA()
	{
	}

	protected virtual void _0024bXC(bool _1)
	{
		if (_0024jvA())
		{
			m_compFight._0024gvC(BattleViewProcessType.Starting);
		}
	}

	private void _0024BvA(bool _1)
	{
		if (_0024jvA())
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleTurnStarting);
		}
	}

	private void _0024cvA(BattleCamp _1, bool _1)
	{
		if (_0024jvA())
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleCampActionStarting);
		}
	}

	private void _0024CvA(BattleTeamBase _1, bool _1)
	{
		if (_0024jvA())
		{
			m_compFight._0024gvC(BattleViewProcessType.TeamActiving);
		}
	}

	private void _0024dvA(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		if (_0024jvA())
		{
			m_compFight._0024gvC(BattleViewProcessType.TeamTurnStarting);
		}
	}

	private void _0024DvA(bool _1)
	{
		if (_0024jvA())
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleTurnEnding);
		}
	}

	private void _0024evA(BattleTeamBase _1)
	{
	}

	private void _0024EvA(BattleTeamBase _1, bool _1)
	{
		if (_0024jvA())
		{
			m_compFight._0024gvC(BattleViewProcessType.TeamTurnEnding);
		}
	}

	private void _0024fvA(List<ActionProcess> _1)
	{
		if (!_0024jvA())
		{
			return;
		}
		foreach (ActionProcess item in _1)
		{
			m_compProcessQueue._0024CZc(item);
		}
	}

	private void _0024FvA(BattleRecord _1, bool _1)
	{
		if (_0024jvA())
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleEnding);
		}
	}

	private void _0024gvA(BattleRecord _1)
	{
	}

	private void _0024GvA(Battle4CutScene _1)
	{
		if (m_isSkipPostCutScene)
		{
			_1._0024UXC();
		}
	}

	private void _0024hvA()
	{
	}

	private void _0024HvA()
	{
		FightCmd fightCmd = _0024JvA();
		if (fightCmd != null)
		{
			m_owner._0024wyC()._0024dbd(0, fightCmd.m_param1, fightCmd.m_param2);
		}
		else
		{
			DebugUtility._0024Pdb("cmd null");
		}
	}

	public BattleRecord _0024BXC()
	{
		return m_inputRecord;
	}

	public FightCmd _0024cXC()
	{
		int num = _0024KU + 1;
		if (num < m_inputRecord.m_fightCmdList.Count)
		{
			return m_inputRecord.m_fightCmdList.get_Item(num);
		}
		return null;
	}

	public void _0024CXC(int _1, int _1)
	{
		_0024KU = _1;
		_0024lU = _1;
	}

	public int _0024dXC()
	{
		return _0024KU;
	}

	public int _0024DXC()
	{
		return m_inputRecord._0024Yeb() - 1;
	}

	public int _0024eXC()
	{
		return _0024lU;
	}

	protected void _0024ivA(BattleTeamBase _1)
	{
		int num = _0024dXC();
		int num2 = _0024eXC();
		if (num2 >= 0 && num == num2)
		{
			_0024IvA();
			return;
		}
		FightCmd fightCmd = _0024JvA();
		if (fightCmd != null)
		{
			m_compFight._0024GvC(fightCmd);
			DebugUtility._0024Odb("normal, push cmd, teamType={0} teamId={1} cmdActorId={2} cmdType={3}", _1._0024kHA(), _1._0024JHA(), fightCmd.m_actorId, fightCmd.m_cmdType);
		}
	}

	protected void _0024IvA()
	{
		DebugUtility._0024Odb("OnSkipReplayEnd, currCmdIndex={0} expendEndCmdIndex={1}", _0024dXC(), _0024eXC());
		_0024lU = -1;
		if (_0024LU != null)
		{
			_0024LU();
		}
	}

	protected bool _0024jvA()
	{
		return _0024lU >= 0;
	}

	protected FightCmd _0024JvA()
	{
		FightCmd result = null;
		int num = _0024KU + 1;
		if (num < m_inputRecord._0024Yeb())
		{
			result = m_inputRecord._0024yeb(num);
			_0024KU = num;
			DebugUtility._0024Odb("DequeueFightCmd, index={0}", num);
		}
		return result;
	}
}
