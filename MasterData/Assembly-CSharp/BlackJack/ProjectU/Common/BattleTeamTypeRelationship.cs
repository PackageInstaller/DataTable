namespace BlackJack.ProjectU.Common;

public sealed class BattleTeamTypeRelationship
{
	public static bool _0024GyA(BattleActorBase _1)
	{
		if (!(_1 is BattleActorFacilitie) && !(_1 is BattleActorGroundBuf) && !(_1 is BattleActorWeatherBuf))
		{
			return _1 is BattleActorEnclosureBuf;
		}
		return true;
	}

	public static bool _0024hyA(BattleActorBase _1, BattleActorBase _1)
	{
		return _0024HyA(_1._0024gFC(), _1._0024gFC());
	}

	public static bool _0024HyA(BattleTeamType _1, BattleTeamType _1)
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
