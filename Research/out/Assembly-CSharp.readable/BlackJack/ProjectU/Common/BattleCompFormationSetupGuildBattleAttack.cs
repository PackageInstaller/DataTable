using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetupGuildBattleAttack : BattleCompFormationSetup4MultiPlayerPVE
{
	public BattleCompFormationSetupGuildBattleAttack(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2)
		: base(p1, p2, p3: false)
	{
	}
}
