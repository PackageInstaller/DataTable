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

	public BattleCompViewSim4Server(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public bool _0024Hdd(bool p1)
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_skipAllAnimation = p1;
		m_compFormationSetup = m_owner._0024TDd() as BattleCompFormationSetupBase;
		m_compProcessQueue = m_owner._0024sDd() as BattleCompProcessQueue;
		m_compFight = m_owner._0024VDd() as BattleCompFightBase;
		m_compSceneActionHandler = m_owner._0024XDd() as BattleCompSceneActionHandler;
		m_compBasicCtx.EventOnPreCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			m_battle4CutScene = battle4CutScene;
			m_battle4CutScene._0024FDd(m_skipAllAnimation);
		};
		m_compBasicCtx.EventOnPreCutsceneEnd += () =>
		{
			m_battle4CutScene = null;
		};
		m_compBasicCtx.EventOnPostCutsceneStart += (Battle4CutScene battle4CutScene) =>
		{
			m_battle4CutScene = battle4CutScene;
			m_battle4CutScene._0024FDd(m_skipAllAnimation);
		};
		m_compBasicCtx.EventOnPostCutsceneEnd += () =>
		{
			m_battle4CutScene = null;
		};
		m_compBasicCtx.EventOnBattleFinalize += (BattleRecord battleRecord) =>
		{
		};
		m_compProcessQueue.EventOnActorAction += (List<ActionProcess> list) =>
		{
			foreach (ActionProcess item in list)
			{
				m_compProcessQueue._0024TEC(item);
			}
		};
		m_compFormationSetup.EventOnFormationSetupStart += (List<BattleCompFormationSetupBase.PlayerAndTeam> list) =>
		{
		};
		m_compFormationSetup.EventOnFormationSetupEnd += () =>
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupStart += (BattleTeamPlayer battleTeamPlayer) =>
		{
		};
		m_compFormationSetup.EventOnTeamFormationSetupEnd += (BattleTeamPlayer battleTeamPlayer) =>
		{
		};
		m_compFight.EventOnBattleStarting += (bool flag) =>
		{
			m_compFight._0024jAd(BattleViewProcessType.Starting);
		};
		m_compFight.EventOnBattleTurnStarting += (bool flag) =>
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleTurnStarting);
		};
		BattleCompFightBase compFight = m_compFight;
		compFight.EventOnBattleCampActionStarting = (Action<BattleCamp, bool>)Delegate.Combine(compFight.EventOnBattleCampActionStarting, (Action<BattleCamp, bool>)((BattleCamp battleCamp, bool flag) =>
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleCampActionStarting);
		}));
		BattleCompFightBase compFight2 = m_compFight;
		compFight2.EventOnBattleTeamActiving = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight2.EventOnBattleTeamActiving, (Action<BattleTeamBase, bool>)((BattleTeamBase battleTeamBase, bool flag) =>
		{
			m_compFight._0024jAd(BattleViewProcessType.TeamActiving);
		}));
		m_compFight.EventOnBattleTurnEnding += (bool flag) =>
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleTurnEnding);
		};
		BattleCompFightBase compFight3 = m_compFight;
		compFight3.EventOnTeamTurnStarting = (Action<BattleTeamBase, BattleTeamType, bool>)Delegate.Combine(compFight3.EventOnTeamTurnStarting, (Action<BattleTeamBase, BattleTeamType, bool>)((BattleTeamBase battleTeamBase, BattleTeamType battleTeamType, bool flag) =>
		{
			m_compFight._0024jAd(BattleViewProcessType.TeamTurnStarting);
		}));
		BattleCompFightBase compFight4 = m_compFight;
		compFight4.EventOnTeamTurnEnding = (Action<BattleTeamBase, bool>)Delegate.Combine(compFight4.EventOnTeamTurnEnding, (Action<BattleTeamBase, bool>)((BattleTeamBase battleTeamBase, bool flag) =>
		{
			m_compFight._0024jAd(BattleViewProcessType.TeamTurnEnding);
		}));
		m_compFight.EventOnBattleEnding += (BattleRecord battleRecord, bool flag) =>
		{
			m_compFight._0024jAd(BattleViewProcessType.BattleEnding);
		};
		m_compFight.EventOnBattleEnd += (BattleRecord battleRecord) =>
		{
		};
		BattleCompFightBase compFight5 = m_compFight;
		compFight5.EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(compFight5.EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			if (m_owner._0024YDd() != null)
			{
				FightCmd fightCmd = m_owner._0024YDd()._0024fdd();
				if (fightCmd == null)
				{
					throw new Exception("fightCmd is unexpected");
				}
				m_compFight._0024JAd(fightCmd);
			}
		}));
		m_compSceneActionHandler.EventOnWait4ChooseConfirm += () =>
		{
			FightCmd fightCmd = m_owner._0024YDd()._0024fdd();
			if (fightCmd != null)
			{
				m_owner._0024aed()._0024hGd(0, fightCmd.m_param1, fightCmd.m_param2);
				return;
			}
			throw new Exception("chooseCmd is unexpected");
		};
		return true;
	}

	private void _0024FVA(Battle4CutScene p1)
	{
		m_battle4CutScene = p1;
		m_battle4CutScene._0024FDd(m_skipAllAnimation);
	}

	private void _0024gVA()
	{
		m_battle4CutScene = null;
	}

	private void _0024GVA(Battle4CutScene p1)
	{
		m_battle4CutScene = p1;
		m_battle4CutScene._0024FDd(m_skipAllAnimation);
	}

	private void _0024hVA()
	{
		m_battle4CutScene = null;
	}

	private void _0024HVA(List<BattleCompFormationSetupBase.PlayerAndTeam> p1)
	{
	}

	private void _0024iVA(BattleTeamPlayer p1)
	{
	}

	private void _0024IVA(BattleTeamPlayer p1)
	{
	}

	private void _0024jVA()
	{
	}

	private void _0024JVA(bool p1)
	{
		m_compFight._0024jAd(BattleViewProcessType.Starting);
	}

	private void _0024kVA(bool p1)
	{
		m_compFight._0024jAd(BattleViewProcessType.BattleTurnStarting);
	}

	private void _0024KVA(BattleCamp p1, bool p2)
	{
		m_compFight._0024jAd(BattleViewProcessType.BattleCampActionStarting);
	}

	private void _0024lVA(BattleTeamBase p1, bool p2)
	{
		m_compFight._0024jAd(BattleViewProcessType.TeamActiving);
	}

	private void _0024LVA(BattleTeamBase p1, BattleTeamType p2, bool p3)
	{
		m_compFight._0024jAd(BattleViewProcessType.TeamTurnStarting);
	}

	private void _0024mVA(BattleTeamBase p1)
	{
		m_compFight._0024jAd(BattleViewProcessType.TeamTurnStarting);
	}

	private void _0024MVA(BattleTeamBase p1)
	{
	}

	private void _0024nVA(BattleTeamBase p1, bool p2)
	{
		m_compFight._0024jAd(BattleViewProcessType.TeamTurnEnding);
	}

	private void _0024NVA(BattleTeamBase p1)
	{
		m_compFight._0024jAd(BattleViewProcessType.TeamTurnEnding);
	}

	private void _0024oVA(bool p1)
	{
		m_compFight._0024jAd(BattleViewProcessType.BattleTurnEnding);
	}

	private void _0024OVA(List<ActionProcess> p1)
	{
		foreach (ActionProcess item in p1)
		{
			m_compProcessQueue._0024TEC(item);
		}
	}

	private void _0024pVA(BattleRecord p1, bool p2)
	{
		m_compFight._0024jAd(BattleViewProcessType.BattleEnding);
	}

	private void _0024PVA(BattleRecord p1)
	{
	}

	private void _0024qVA(BattleTeamBase p1)
	{
		if (m_owner._0024YDd() != null)
		{
			FightCmd fightCmd = m_owner._0024YDd()._0024fdd();
			if (fightCmd == null)
			{
				throw new Exception("fightCmd is unexpected");
			}
			m_compFight._0024JAd(fightCmd);
		}
	}

	protected void _0024QVA(BattleRecord p1)
	{
	}

	protected void _0024rVA()
	{
		FightCmd fightCmd = m_owner._0024YDd()._0024fdd();
		if (fightCmd != null)
		{
			m_owner._0024aed()._0024hGd(0, fightCmd.m_param1, fightCmd.m_param2);
			return;
		}
		throw new Exception("chooseCmd is unexpected");
	}
}
