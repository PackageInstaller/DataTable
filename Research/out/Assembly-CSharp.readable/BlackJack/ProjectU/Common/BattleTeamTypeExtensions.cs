namespace BlackJack.ProjectU.Common;

public static class BattleTeamTypeExtensions
{
	public static bool _0024cYA(this BattleTeamType p1)
	{
		if (p1 != BattleTeamType.TeamA)
		{
			return p1 == BattleTeamType.TeamANpc;
		}
		return true;
	}

	public static bool _0024CYA(this BattleTeamType p1)
	{
		if (p1 != BattleTeamType.TeamB)
		{
			return p1 == BattleTeamType.TeamBNpc;
		}
		return true;
	}

	public static bool _0024dYA(this BattleTeamType p1)
	{
		if (p1 != BattleTeamType.TeamC)
		{
			return p1 == BattleTeamType.TeamCNpc;
		}
		return true;
	}
}
