namespace BlackJack.ProjectU.Common;

public sealed class BattleTeamTypeRelationship
{
	public static bool _0024AYA(BattleActorBase p1)
	{
		if (!(p1 is BattleActorFacilitie) && !(p1 is BattleActorGroundBuf) && !(p1 is BattleActorWeatherBuf))
		{
			return p1 is BattleActorEnclosureBuf;
		}
		return true;
	}

	public static bool _0024bYA(BattleActorBase p1, BattleActorBase p2)
	{
		return _0024BYA(p1._0024BGC(), p2._0024BGC());
	}

	public static bool _0024BYA(BattleTeamType p1, BattleTeamType p2)
	{
		if (p1 == p2)
		{
			return true;
		}
		if (p1 == BattleTeamType.TeamA && p2 == BattleTeamType.TeamANpc)
		{
			return true;
		}
		if (p1 == BattleTeamType.TeamANpc && p2 == BattleTeamType.TeamA)
		{
			return true;
		}
		if (p1 == BattleTeamType.TeamB && p2 == BattleTeamType.TeamBNpc)
		{
			return true;
		}
		if (p1 == BattleTeamType.TeamBNpc && p2 == BattleTeamType.TeamB)
		{
			return true;
		}
		if (p1 == BattleTeamType.TeamC && p2 == BattleTeamType.TeamCNpc)
		{
			return true;
		}
		if (p1 == BattleTeamType.TeamCNpc && p2 == BattleTeamType.TeamC)
		{
			return true;
		}
		return false;
	}
}
