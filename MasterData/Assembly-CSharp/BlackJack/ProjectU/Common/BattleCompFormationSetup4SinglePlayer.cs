using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetup4SinglePlayer : BattleCompFormationSetupBase
{
	public BattleCompFormationSetup4SinglePlayer(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		if (m_playerInitFormations.Count != 1)
		{
			DebugUtility._0024Pdb("BattleCompFormationSetup4SinglePlayer::Init fail m_playerInitFormations.Count != 1");
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_playerInitFormations.get_Item(0);
		if (playerTeamBattleFormationInfo.m_battleCamp != BattleCamp.Attack)
		{
			DebugUtility._0024Pdb("BattleCompFormationSetup4SinglePlayer::Init fail playerInitFormation.m_battleCamp != BattleCamp.Attack");
			return false;
		}
		if (playerTeamBattleFormationInfo.m_controllerId != ControllerId.ControllerId_AttackPlayer0)
		{
			DebugUtility._0024Pdb("BattleCompFormationSetup4SinglePlayer::Init fail playerInitFormation.m_controllerId != ControllerId.ControllerId_AttackPlayer0");
			return false;
		}
		return true;
	}

	public override bool _0024mSC(BattleTeamPlayer _1)
	{
		return _0024YmA(_1) >= _0024WtC();
	}

	public override bool _0024MSC(BattleTeamPlayer _1)
	{
		return _0024YmA(_1, _1: true) >= 3;
	}

	protected override List<BattleTeamPlayer> _0024nSC()
	{
		if (m_curWorkingTeamList.Count == 0 && m_attackPlayerTeamList.Count > 0)
		{
			return new List<BattleTeamPlayer> { m_attackPlayerTeamList.get_Item(0) };
		}
		return null;
	}

	protected override bool _0024NSC(BattleTeamPlayer _1)
	{
		if (_1._0024kHA()._0024GyA())
		{
			if (_0024YmA(_1) <= _0024WtC())
			{
				return _0024YmA(_1) >= m_compBasicCtx._0024hzc().AttackTeamFormationMin;
			}
			return false;
		}
		if (_1._0024kHA()._0024hyA())
		{
			if (_0024YmA(_1) <= _0024xtC())
			{
				return _0024YmA(_1) >= m_compBasicCtx._0024hzc().DefendTeamFormationMin;
			}
			return false;
		}
		return false;
	}
}
