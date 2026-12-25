namespace BlackJack.ProjectU.Common;

public static class BattleCampHelper
{
	public static BattleCamp _0024gEb(BattleTeamType p1)
	{
		switch (p1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamANpc:
			return BattleCamp.Attack;
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamBNpc:
			return BattleCamp.Defend;
		default:
			return BattleCamp.Neutral;
		}
	}

	public static BattleTeamType _0024GEb(BattleCamp p1)
	{
		if (p1 != BattleCamp.Attack)
		{
			return BattleTeamType.TeamA;
		}
		return BattleTeamType.TeamB;
	}
}
