namespace BlackJack.ProjectU.Common;

public static class BattleCampHelper
{
	public static BattleCamp _0024Aeb(BattleTeamType _1)
	{
		switch (_1)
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

	public static BattleTeamType _0024beb(BattleCamp _1)
	{
		if (_1 != BattleCamp.Attack)
		{
			return BattleTeamType.TeamA;
		}
		return BattleTeamType.TeamB;
	}
}
