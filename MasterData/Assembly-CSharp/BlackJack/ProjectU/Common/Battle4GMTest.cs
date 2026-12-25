using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4GMTest : Battle4MultiPlayer
{
	public Battle4GMTest(IPropertiesCalculaterPool p1 = null)
		: base(BattleType.BattleType_GMTest, p1)
	{
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetup4MultiPlayer(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}

	protected override BattleCompFightBase _0024aDd()
	{
		return new BattleCompFight4PVP(this, m_playerTeamInputTimeout);
	}

	public override bool _0024BDd()
	{
		return true;
	}
}
