namespace BlackJack.ProjectU.Common;

public static class BattleTeamTypeExtensions
{
	public static bool _0024iyA(this BattleTeamType _1)
	{
		if (_1 != BattleTeamType.TeamA)
		{
			return _1 == BattleTeamType.TeamANpc;
		}
		return true;
	}

	public static bool _0024IyA(this BattleTeamType _1)
	{
		if (_1 != BattleTeamType.TeamB)
		{
			return _1 == BattleTeamType.TeamBNpc;
		}
		return true;
	}

	public static bool _0024jyA(this BattleTeamType _1)
	{
		if (_1 != BattleTeamType.TeamC)
		{
			return _1 == BattleTeamType.TeamCNpc;
		}
		return true;
	}
}
