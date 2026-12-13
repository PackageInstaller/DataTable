namespace BlackJack.ProjectU.Common;

public static class GuildBattleInfoTypeExtension
{
	public static bool _0024XIb(this GuildBattleEntityInfoType _1)
	{
		if (_1 == GuildBattleEntityInfoType.Basic || _1 == GuildBattleEntityInfoType.Apply || _1 == GuildBattleEntityInfoType.Balance || _1 == GuildBattleEntityInfoType.Talent)
		{
			return true;
		}
		return false;
	}
}
