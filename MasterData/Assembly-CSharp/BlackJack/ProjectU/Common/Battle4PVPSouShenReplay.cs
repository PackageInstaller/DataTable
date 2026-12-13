using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPSouShenReplay : Battle4PVPSouShen
{
	public Battle4PVPSouShenReplay(BattleType _1, IPropertiesCalculaterPool _1 = null)
		: base(_1, _1)
	{
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupPVPSouShenCard4Replay(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}
}
