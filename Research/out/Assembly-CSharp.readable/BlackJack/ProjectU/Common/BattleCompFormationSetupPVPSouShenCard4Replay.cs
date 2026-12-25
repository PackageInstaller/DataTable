using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPVPSouShenCard4Replay : BattleCompFormationSetupPVPSouShenCard
{
	public BattleCompFormationSetupPVPSouShenCard4Replay(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024WyC()
	{
		return true;
	}
}
