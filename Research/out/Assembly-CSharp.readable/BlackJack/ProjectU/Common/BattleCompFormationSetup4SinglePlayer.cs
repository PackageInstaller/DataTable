using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetup4SinglePlayer : BattleCompFormationSetupBase
{
	public BattleCompFormationSetup4SinglePlayer(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		if (m_playerInitFormations.Count != 1)
		{
			DebugUtility._0024WDb("BattleCompFormationSetup4SinglePlayer::Init fail m_playerInitFormations.Count != 1");
			return false;
		}
		PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = m_playerInitFormations.get_Item(0);
		if (playerTeamBattleFormationInfo.m_battleCamp != BattleCamp.Attack)
		{
			DebugUtility._0024WDb("BattleCompFormationSetup4SinglePlayer::Init fail playerInitFormation.m_battleCamp != BattleCamp.Attack");
			return false;
		}
		if (playerTeamBattleFormationInfo.m_controllerId != ControllerId.ControllerId_AttackPlayer0)
		{
			DebugUtility._0024WDb("BattleCompFormationSetup4SinglePlayer::Init fail playerInitFormation.m_controllerId != ControllerId.ControllerId_AttackPlayer0");
			return false;
		}
		return true;
	}

	public override bool _0024pyC(BattleTeamPlayer p1)
	{
		return _0024tMA(p1) >= _0024ZYC();
	}

	public override bool _0024PyC(BattleTeamPlayer p1)
	{
		return _0024tMA(p1, p2: true) >= 3;
	}

	protected override List<BattleTeamPlayer> _0024qyC()
	{
		if (m_curWorkingTeamList.Count == 0 && m_attackPlayerTeamList.Count > 0)
		{
			return new List<BattleTeamPlayer> { m_attackPlayerTeamList.get_Item(0) };
		}
		return null;
	}

	protected override bool _0024QyC(BattleTeamPlayer p1)
	{
		if (p1._0024VHA()._0024cYA())
		{
			if (_0024tMA(p1) <= _0024ZYC())
			{
				return _0024tMA(p1) >= m_compBasicCtx._0024yeC().AttackTeamFormationMin;
			}
			return false;
		}
		if (p1._0024VHA()._0024CYA())
		{
			if (_0024tMA(p1) <= _0024azC())
			{
				return _0024tMA(p1) >= m_compBasicCtx._0024yeC().DefendTeamFormationMin;
			}
			return false;
		}
		return false;
	}
}
