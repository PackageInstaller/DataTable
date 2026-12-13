using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ActorSignRestraintHelper
{
	public static int _0024Ocb(ActorSign _1, BattleActorChar _1)
	{
		if (_1._0024bGC(FightLogicFlag.FightLogicFlag_IngoreRestrainedAsTarget))
		{
			return 0;
		}
		return ActorSignMultHelper.GetActorSignRestraint(_1, _1._0024cFC());
	}
}
