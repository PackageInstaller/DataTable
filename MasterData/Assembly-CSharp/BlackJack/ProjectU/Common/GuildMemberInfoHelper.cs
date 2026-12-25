namespace BlackJack.ProjectU.Common;

public static class GuildMemberInfoHelper
{
	public static int _0024GJb(this GuildMemberInfo p1, GuildMemberInfo p2)
	{
		if (p1 == null && p2 == null)
		{
			DebugUtility._0024WDb("GuildMemberInfoHelper::IsMoreActivity all null memberInfo");
			return 0;
		}
		if (p1 == null)
		{
			DebugUtility._0024WDb("GuildMemberInfoHelper::IsMoreActivity lhs null memberInfo");
			return -1;
		}
		if (p2 == null)
		{
			DebugUtility._0024WDb("GuildMemberInfoHelper::IsMoreActivity rhs null memberInfo");
			return 1;
		}
		if (p1.ActivityPoint > p2.ActivityPoint)
		{
			return 1;
		}
		if (p1.ActivityPoint < p2.ActivityPoint)
		{
			return -1;
		}
		if (p1.Summary == null && p2.Summary == null)
		{
			DebugUtility._0024WDb("GuildMemberInfoHelper::IsMoreActivity all null summary info");
			return 0;
		}
		if (p1.Summary == null)
		{
			DebugUtility._0024WDb("GuildMemberInfoHelper::IsMoreActivity lhs null summary info");
			return -1;
		}
		if (p2.Summary == null)
		{
			DebugUtility._0024WDb("GuildMemberInfoHelper::IsMoreActivity rhs null summary info");
			return 1;
		}
		if (p1.Summary.AllCharBattlePower > p2.Summary.AllCharBattlePower)
		{
			return 1;
		}
		if (p1.Summary.AllCharBattlePower < p2.Summary.AllCharBattlePower)
		{
			return -1;
		}
		return string.CompareOrdinal(p1.UserId, p2.UserId);
	}
}
