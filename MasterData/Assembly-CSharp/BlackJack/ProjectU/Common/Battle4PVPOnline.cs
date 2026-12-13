namespace BlackJack.ProjectU.Common;

public class Battle4PVPOnline : BattleBase
{
	public Battle4PVPOnline(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetup4MultiPlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4PVE(this, m_playerTeamInputTimeout);
	}

	public override bool _0024Zcd()
	{
		return false;
	}
}
