using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ActorSignRestraintHelper
{
	public static int _0024TCb(ActorSign p1, BattleActorChar p2)
	{
		if (p2._0024xhC(FightLogicFlag.FightLogicFlag_IngoreRestrainedAsTarget))
		{
			return 0;
		}
		return ActorSignMultHelper.GetActorSignRestraint(p1, p2._0024XgC());
	}
}
