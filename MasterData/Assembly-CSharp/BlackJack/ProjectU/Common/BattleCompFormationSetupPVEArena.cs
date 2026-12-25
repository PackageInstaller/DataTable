using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupPVEArena : BattleCompFormationSetup4MultiPlayerPVE
{
	public BattleCompFormationSetupPVEArena(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, bool p3)
		: base(p1, p2, p3)
	{
	}
}
