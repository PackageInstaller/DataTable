using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4PVPSouShenReplay : Battle4PVPSouShen
{
	public Battle4PVPSouShenReplay(BattleType p1, IPropertiesCalculaterPool p2 = null)
		: base(p1, p2)
	{
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupPVPSouShenCard4Replay(this, m_playerTeamInitFormations, m_formationConfirmTimeout);
	}
}
