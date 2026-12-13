namespace BlackJack.ProjectU.Common;

public class Battle4PVPOnline : BattleBase
{
	public Battle4PVPOnline(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetup4MultiPlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4PVE(this, m_playerTeamInputTimeout);
	}

	public override bool _0024XXC()
	{
		return false;
	}
}
