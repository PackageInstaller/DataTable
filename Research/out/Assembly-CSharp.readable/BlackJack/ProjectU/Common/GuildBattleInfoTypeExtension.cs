namespace BlackJack.ProjectU.Common;

public static class GuildBattleInfoTypeExtension
{
	public static bool _0024gJb(this GuildBattleEntityInfoType p1)
	{
		if (p1 == GuildBattleEntityInfoType.Basic || p1 == GuildBattleEntityInfoType.Apply || p1 == GuildBattleEntityInfoType.Balance || p1 == GuildBattleEntityInfoType.Talent)
		{
			return true;
		}
		return false;
	}
}
