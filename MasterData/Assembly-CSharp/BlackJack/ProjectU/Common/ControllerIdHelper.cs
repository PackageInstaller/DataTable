using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ControllerIdHelper
{
	public static IEnumerable<ControllerId> AllAttackCampPlayerControllerIds = new ControllerId[3]
	{
		ControllerId.ControllerId_AttackPlayer0,
		ControllerId.ControllerId_AttackPlayer1,
		ControllerId.ControllerId_AttackPlayer2
	};

	public static IEnumerable<ControllerId> AllDefendCampPlayerControllerIds = new ControllerId[3]
	{
		ControllerId.ControllerId_DefendPlayer0,
		ControllerId.ControllerId_DefendPlayer1,
		ControllerId.ControllerId_DefendPlayer2
	};

	public static BattleTeamType _0024Aeb(ControllerId _1)
	{
		switch (_1)
		{
		case ControllerId.ControllerId_AttackPlayer0:
		case ControllerId.ControllerId_AttackPlayer1:
		case ControllerId.ControllerId_AttackPlayer2:
			return BattleTeamType.TeamA;
		case ControllerId.ControllerId_DefendPlayer0:
		case ControllerId.ControllerId_DefendPlayer1:
		case ControllerId.ControllerId_DefendPlayer2:
			return BattleTeamType.TeamB;
		default:
			throw new Exception($"ControllerIdHelper::GetTeamTypeByControllerId error controllerId should player's Id");
		}
	}

	public static IEnumerable<ControllerId> _0024beb(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => AllAttackCampPlayerControllerIds, 
			BattleCamp.Defend => AllDefendCampPlayerControllerIds, 
			_ => throw new ArgumentException("battleCamp invalid"), 
		};
	}

	public static BattleCamp _0024Beb(ControllerId _1)
	{
		switch (_1)
		{
		case ControllerId.ControllerId_AttackPlayer0:
		case ControllerId.ControllerId_AttackPlayer1:
		case ControllerId.ControllerId_AttackPlayer2:
			return BattleCamp.Attack;
		case ControllerId.ControllerId_DefendPlayer0:
		case ControllerId.ControllerId_DefendPlayer1:
		case ControllerId.ControllerId_DefendPlayer2:
			return BattleCamp.Defend;
		default:
			throw new Exception($"ControllerIdHelper::GetBattleCampByControllerId error controllerId should player's Id");
		}
	}
}
