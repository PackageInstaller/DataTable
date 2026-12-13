using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPSouShen : Battle4SouShenCard
{
	public Battle4PVPSouShen(BattleType _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupPVPSouShenCard(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4PVPSouShenCard(this, m_playerTeamInputTimeout);
	}

	protected override BattleCompReferee _0024lCd()
	{
		return new BattleCompReferee4PVPSouShenCard(this);
	}

	public override long _0024ted()
	{
		return m_compFormationSetup._0024aXC();
	}

	public override bool _0024Zcd()
	{
		return false;
	}
}
