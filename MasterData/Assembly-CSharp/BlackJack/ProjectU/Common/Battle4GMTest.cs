using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4GMTest : Battle4MultiPlayer
{
	public Battle4GMTest(IPropertiesCalculaterPool _1 = null)
		: base(BattleType.BattleType_GMTest, _1)
	{
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetup4MultiPlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024ycd()
	{
		return new BattleCompFight4PVP(this, m_playerTeamInputTimeout);
	}

	public override bool _0024Zcd()
	{
		return true;
	}
}
