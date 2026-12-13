using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public class HeroSortCriteria
{
	public static event Func<int, int> funcOnCalcActorConditionFitCount;

	public static event Func<int, int> funcOnCalcActorConditionFitWeight;

	public static int OnSortByStarLevel(int _1, int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		IStaticActor staticActor = gamePlayer._0024qmD(_1);
		IStaticActor staticActor2 = gamePlayer._0024qmD(_1);
		int num = staticActor2._0024BFC().CompareTo(staticActor._0024BFC());
		if (num == 0)
		{
			num = staticActor2._0024bFC().CompareTo(staticActor._0024bFC());
		}
		if (num == 0)
		{
			num = _1.CompareTo(_1);
		}
		return num;
	}

	public static int OnSortByCondition(int _1, int _1)
	{
		IStaticActor staticActor = null;
		IStaticActor staticActor2 = null;
		int value = funcOnCalcActorConditionFitCount(_1);
		int num = funcOnCalcActorConditionFitCount(_1).CompareTo(value);
		if (num == 0)
		{
			if (staticActor == null)
			{
				GameStaticVar.gamePlayer._0024qmD(_1);
			}
			if (staticActor2 == null)
			{
				GameStaticVar.gamePlayer._0024qmD(_1);
			}
			int value2 = funcOnCalcActorConditionFitWeight(_1);
			num = funcOnCalcActorConditionFitWeight(_1).CompareTo(value2);
			if (num == 0)
			{
				num = _1.CompareTo(_1);
			}
		}
		return num;
	}
}
