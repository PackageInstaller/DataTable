using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPSouShen : Battle4SouShenCard
{
	public Battle4PVPSouShen(BattleType p1, IPropertiesCalculaterPool p2 = null)
		: base(p1, p2)
	{
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupPVPSouShenCard(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4PVPSouShenCard(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompReferee _0024nDd()
	{
		return new BattleCompReferee4PVPSouShenCard(this);
	}

	public override long _0024vfd()
	{
		return m_compFormationSetup._0024AYC();
	}

	public override bool _0024BDd()
	{
		return false;
	}
}
