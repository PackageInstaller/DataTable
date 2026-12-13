using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompViewSim4Server : BattleCompBase, IBattleCompViewSim4Server, IBattleCompBase
{
	protected BattleCompFormationSetupBase m_compFormationSetup;

	protected BattleCompProcessQueue m_compProcessQueue;

	protected BattleCompFightBase m_compFight;

	protected BattleCompEventDispatcher m_compEventDispatcher;

	protected BattleCompSceneActionHandler m_compSceneActionHandler;

	protected BattleCompRecord m_compRecord;

	protected bool m_skipAllAnimation;

	protected Battle4CutScene m_battle4CutScene;

	public BattleCompViewSim4Server(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public bool _0024EXC(bool _1)
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_skipAllAnimation = _1;
		m_compFormationSetup = m_owner._0024PyC() as BattleCompFormationSetupBase;
		m_compProcessQueue = m_owner._0024oyC() as BattleCompProcessQueue;
		m_compFight = m_owner._0024RyC() as BattleCompFightBase;
		m_compSceneActionHandler = m_owner._0024TyC() as BattleCompSceneActionHandler;
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			m_battle4CutScene = battle4CutScene;
			m_battle4CutScene._0024ByC(m_skipAllAnimation);
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
			m_battle4CutScene = null;
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			m_battle4CutScene = battle4CutScene;
			m_battle4CutScene._0024ByC(m_skipAllAnimation);
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
			m_battle4CutScene = null;
		};
		m_compBasicCtx.EventOnBattleFinalize += delegate
		{
		};
		m_compProcessQueue.EventOnActorAction += (List<ActionProcess> list) =>
		{
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024CZc(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart += delegate
		{
		};
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += delegate
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupEnd += delegate
		{
		};
		m_compFight.EventOnBattleStarting += delegate
		{
			m_compFight._0024gvC(BattleViewProcessType.Starting);
		};
		m_compFight.EventOnBattleTurnStarting += delegate
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleTurnStarting);
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleCampActionStarting);
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			m_compFight._0024gvC(BattleViewProcessType.TeamActiving);
		});
		m_compFight.EventOnBattleTurnEnding += delegate
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleTurnEnding);
		};
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			m_compFight._0024gvC(BattleViewProcessType.TeamTurnStarting);
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			m_compFight._0024gvC(BattleViewProcessType.TeamTurnEnding);
		});
		m_compFight.EventOnBattleEnding += delegate
		{
			m_compFight._0024gvC(BattleViewProcessType.BattleEnding);
		};
		m_compFight.EventOnBattleEnd += delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)delegate
		{
			if (m_owner._0024UyC() != null)
			{
				FightCmd fightCmd = m_owner._0024UyC()._0024cXC();
				if (fightCmd == null)
				{
					throw new Exception("fightCmd is unexpected");
				}
				m_compFight._0024GvC(fightCmd);
			}
		});
		m_compSceneActionHandler.EventOnWait4ChooseConfirm += () =>
		{
			FightCmd fightCmd = m_owner._0024UyC()._0024cXC();
			if (fightCmd != null)
			{
				m_owner._0024wyC()._0024dbd(0, fightCmd.m_param1, fightCmd.m_param2);
				return;
			}
			throw new Exception("chooseCmd is unexpected");
		};
		return true;
	}

	private void _0024kvA(Battle4CutScene _1)
	{
		m_battle4CutScene = _1;
		m_battle4CutScene._0024ByC(m_skipAllAnimation);
	}

	private void _0024KvA()
	{
		m_battle4CutScene = null;
	}

	private void _0024lvA(Battle4CutScene _1)
	{
		m_battle4CutScene = _1;
		m_battle4CutScene._0024ByC(m_skipAllAnimation);
	}

	private void _0024LvA()
	{
		m_battle4CutScene = null;
	}

	private void _0024mvA(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
	}

	private void _0024MvA(BattleTeamPlayer _1)
	{
	}

	private void _0024nvA(BattleTeamPlayer _1)
	{
	}

	private void _0024NvA()
	{
	}

	private void _0024ovA(bool _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.Starting);
	}

	private void _0024OvA(bool _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.BattleTurnStarting);
	}

	private void _0024pvA(BattleCamp _1, bool _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.BattleCampActionStarting);
	}

	private void _0024PvA(BattleTeamBase _1, bool _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.TeamActiving);
	}

	private void _0024qvA(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.TeamTurnStarting);
	}

	private void _0024QvA(BattleTeamBase _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.TeamTurnStarting);
	}

	private void _0024rvA(BattleTeamBase _1)
	{
	}

	private void _0024RvA(BattleTeamBase _1, bool _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.TeamTurnEnding);
	}

	private void _0024svA(BattleTeamBase _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.TeamTurnEnding);
	}

	private void _0024SvA(bool _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.BattleTurnEnding);
	}

	private void _0024tvA(List<ActionProcess> _1)
	{
		foreach (ActionProcess item in _1)
		{
			m_compProcessQueue._0024CZc(item);
		}
	}

	private void _0024TvA(BattleRecord _1, bool _1)
	{
		m_compFight._0024gvC(BattleViewProcessType.BattleEnding);
	}

	private void _0024uvA(BattleRecord _1)
	{
	}

	private void _0024UvA(BattleTeamBase _1)
	{
		if (m_owner._0024UyC() != null)
		{
			FightCmd fightCmd = m_owner._0024UyC()._0024cXC();
			if (fightCmd == null)
			{
				throw new Exception("fightCmd is unexpected");
			}
			m_compFight._0024GvC(fightCmd);
		}
	}

	protected void _0024vvA(BattleRecord _1)
	{
	}

	protected void _0024VvA()
	{
		FightCmd fightCmd = m_owner._0024UyC()._0024cXC();
		if (fightCmd != null)
		{
			m_owner._0024wyC()._0024dbd(0, fightCmd.m_param1, fightCmd.m_param2);
			return;
		}
		throw new Exception("chooseCmd is unexpected");
	}
}
