namespace BlackJack.ProjectU.Common;

public class Battle4PVPOnline : BattleBase
{
	public Battle4PVPOnline(IPropertiesCalculaterPool p1 = null)
		: base(p1)
	{
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetup4MultiPlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4PVE(this, m_playerTeamInputTimeout);
	}

	public override bool _0024BDd()
	{
		return false;
	}
}
