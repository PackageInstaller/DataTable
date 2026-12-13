using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPSouShen : Battle4SouShenCard
{
	public Battle4PVPSouShen(BattleType _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetupPVPSouShenCard(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024wXC()
	{
		return new BattleCompFight4PVPSouShenCard(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompReferee _0024jyC()
	{
		return new BattleCompReferee4PVPSouShenCard(this);
	}

	public override long _0024rZC()
	{
		return m_compFormationSetup._0024XSC();
	}

	public override bool _0024XXC()
	{
		return false;
	}
}
