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

	public bool _0024Gcd(bool _1)
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_skipAllAnimation = _1;
		m_compFormationSetup = m_owner._0024RCd() as BattleCompFormationSetupBase;
		m_compProcessQueue = m_owner._0024qCd() as BattleCompProcessQueue;
		m_compFight = m_owner._0024TCd() as BattleCompFightBase;
		m_compSceneActionHandler = m_owner._0024VCd() as BattleCompSceneActionHandler;
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			m_battle4CutScene = battle4CutScene;
			m_battle4CutScene._0024DCd(m_skipAllAnimation);
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
			m_battle4CutScene = null;
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			m_battle4CutScene = battle4CutScene;
			m_battle4CutScene._0024DCd(m_skipAllAnimation);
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
				m_compProcessQueue._0024yDC(item);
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
			m_compFight._0024iZC(BattleViewProcessType.Starting);
		};
		m_compFight.EventOnBattleTurnStarting += delegate
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleTurnStarting);
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)delegate
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleCampActionStarting);
		});
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)delegate
		{
			m_compFight._0024iZC(BattleViewProcessType.TeamActiving);
		});
		m_compFight.EventOnBattleTurnEnding += delegate
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleTurnEnding);
		};
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)delegate
		{
			m_compFight._0024iZC(BattleViewProcessType.TeamTurnStarting);
		});
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)delegate
		{
			m_compFight._0024iZC(BattleViewProcessType.TeamTurnEnding);
		});
		m_compFight.EventOnBattleEnding += delegate
		{
			m_compFight._0024iZC(BattleViewProcessType.BattleEnding);
		};
		m_compFight.EventOnBattleEnd += delegate
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)delegate
		{
			if (m_owner._0024WCd() != null)
			{
				FightCmd fightCmd = m_owner._0024WCd()._0024ecd();
				if (fightCmd == null)
				{
					throw new Exception("fightCmd is unexpected");
				}
				m_compFight._0024IZC(fightCmd);
			}
		});
		m_compSceneActionHandler.EventOnWait4ChooseConfirm += () =>
		{
			FightCmd fightCmd = m_owner._0024WCd()._0024ecd();
			if (fightCmd != null)
			{
				m_owner._0024yCd()._0024fFd(0, fightCmd.m_param1, fightCmd.m_param2);
				return;
			}
			throw new Exception("chooseCmd is unexpected");
		};
		return true;
	}

	private void _0024LvA(Battle4CutScene _1)
	{
		m_battle4CutScene = _1;
		m_battle4CutScene._0024DCd(m_skipAllAnimation);
	}

	private void _0024mvA()
	{
		m_battle4CutScene = null;
	}

	private void _0024MvA(Battle4CutScene _1)
	{
		m_battle4CutScene = _1;
		m_battle4CutScene._0024DCd(m_skipAllAnimation);
	}

	private void _0024nvA()
	{
		m_battle4CutScene = null;
	}

	private void _0024NvA(List<BattleCompFormationSetupBase.PlayerAndTeam> _1)
	{
	}

	private void _0024ovA(BattleTeamPlayer _1)
	{
	}

	private void _0024OvA(BattleTeamPlayer _1)
	{
	}

	private void _0024pvA()
	{
	}

	private void _0024PvA(bool _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.Starting);
	}

	private void _0024qvA(bool _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.BattleTurnStarting);
	}

	private void _0024QvA(BattleCamp _1, bool _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.BattleCampActionStarting);
	}

	private void _0024rvA(BattleTeamBase _1, bool _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.TeamActiving);
	}

	private void _0024RvA(BattleTeamBase _1, BattleTeamType _1, bool _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.TeamTurnStarting);
	}

	private void _0024svA(BattleTeamBase _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.TeamTurnStarting);
	}

	private void _0024SvA(BattleTeamBase _1)
	{
	}

	private void _0024tvA(BattleTeamBase _1, bool _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.TeamTurnEnding);
	}

	private void _0024TvA(BattleTeamBase _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.TeamTurnEnding);
	}

	private void _0024uvA(bool _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.BattleTurnEnding);
	}

	private void _0024UvA(List<ActionProcess> _1)
	{
		foreach (ActionProcess item in _1)
		{
			m_compProcessQueue._0024yDC(item);
		}
	}

	private void _0024vvA(BattleRecord _1, bool _1)
	{
		m_compFight._0024iZC(BattleViewProcessType.BattleEnding);
	}

	private void _0024VvA(BattleRecord _1)
	{
	}

	private void _0024wvA(BattleTeamBase _1)
	{
		if (m_owner._0024WCd() != null)
		{
			FightCmd fightCmd = m_owner._0024WCd()._0024ecd();
			if (fightCmd == null)
			{
				throw new Exception("fightCmd is unexpected");
			}
			m_compFight._0024IZC(fightCmd);
		}
	}

	protected void _0024WvA(BattleRecord _1)
	{
	}

	protected void _0024xvA()
	{
		FightCmd fightCmd = m_owner._0024WCd()._0024ecd();
		if (fightCmd != null)
		{
			m_owner._0024yCd()._0024fFd(0, fightCmd.m_param1, fightCmd.m_param2);
			return;
		}
		throw new Exception("chooseCmd is unexpected");
	}
}
