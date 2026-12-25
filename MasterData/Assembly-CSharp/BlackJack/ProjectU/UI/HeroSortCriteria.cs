using System;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public class HeroSortCriteria
{
	public static event Func<int, int> funcOnCalcActorConditionFitCount;

	public static event Func<int, int> funcOnCalcActorConditionFitWeight;

	public static int OnSortByStarLevel(int p1, int p2)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		IStaticActor staticActor = gamePlayer._0024snD(p1);
		IStaticActor staticActor2 = gamePlayer._0024snD(p2);
		int num = staticActor2._0024xgC().CompareTo(staticActor._0024xgC());
		if (num == 0)
		{
			num = staticActor2._0024WgC().CompareTo(staticActor._0024WgC());
		}
		if (num == 0)
		{
			num = p1.CompareTo(p2);
		}
		return num;
	}

	public static int OnSortByCondition(int p1, int p2)
	{
		IStaticActor staticActor = null;
		IStaticActor staticActor2 = null;
		int value = funcOnCalcActorConditionFitCount(p1);
		int num = funcOnCalcActorConditionFitCount(p2).CompareTo(value);
		if (num == 0)
		{
			if (staticActor == null)
			{
				GameStaticVar.gamePlayer._0024snD(p1);
			}
			if (staticActor2 == null)
			{
				GameStaticVar.gamePlayer._0024snD(p2);
			}
			int value2 = funcOnCalcActorConditionFitWeight(p1);
			num = funcOnCalcActorConditionFitWeight(p2).CompareTo(value2);
			if (num == 0)
			{
				num = p1.CompareTo(p2);
			}
		}
		return num;
	}
}
