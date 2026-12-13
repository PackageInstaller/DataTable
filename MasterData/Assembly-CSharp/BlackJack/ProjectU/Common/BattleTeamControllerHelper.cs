using System;

namespace BlackJack.ProjectU.Common;

public class BattleTeamControllerHelper
{
	public const int RealPlayerControllerCountMax = 6;

	public const int RealPlayerControllerCountMaxOfSingleSide = 3;

	public static ControllerId _0024aeb(BattleCamp _1, int _1)
	{
		switch (_1)
		{
		case BattleCamp.Attack:
			switch (_1)
			{
			case 0:
				return ControllerId.ControllerId_AttackPlayer0;
			case 1:
				return ControllerId.ControllerId_AttackPlayer1;
			case 2:
				return ControllerId.ControllerId_AttackPlayer2;
			}
			break;
		case BattleCamp.Defend:
			switch (_1)
			{
			case 0:
				return ControllerId.ControllerId_DefendPlayer0;
			case 1:
				return ControllerId.ControllerId_DefendPlayer1;
			case 2:
				return ControllerId.ControllerId_DefendPlayer2;
			}
			break;
		}
		throw new IndexOutOfRangeException("battleCamp or teamIndex invalid");
	}
}
