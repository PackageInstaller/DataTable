namespace BlackJack.ProjectU.Common;

public sealed class BattleTeamTypeRelationship
{
	public static bool _0024fyA(BattleActorBase _1)
	{
		if (!(_1 is BattleActorFacilitie) && !(_1 is BattleActorGroundBuf) && !(_1 is BattleActorWeatherBuf))
		{
			return _1 is BattleActorEnclosureBuf;
		}
		return true;
	}

	public static bool _0024FyA(BattleActorBase _1, BattleActorBase _1)
	{
		return _0024gyA(_1._0024kbC(), _1._0024kbC());
	}

	public static bool _0024gyA(BattleTeamType _1, BattleTeamType _1)
	{
		if (_1 == _1)
		{
			return true;
		}
		if (_1 == BattleTeamType.TeamA && _1 == BattleTeamType.TeamANpc)
		{
			return true;
		}
		if (_1 == BattleTeamType.TeamANpc && _1 == BattleTeamType.TeamA)
		{
			return true;
		}
		if (_1 == BattleTeamType.TeamB && _1 == BattleTeamType.TeamBNpc)
		{
			return true;
		}
		if (_1 == BattleTeamType.TeamBNpc && _1 == BattleTeamType.TeamB)
		{
			return true;
		}
		if (_1 == BattleTeamType.TeamC && _1 == BattleTeamType.TeamCNpc)
		{
			return true;
		}
		if (_1 == BattleTeamType.TeamCNpc && _1 == BattleTeamType.TeamC)
		{
			return true;
		}
		return false;
	}
}
