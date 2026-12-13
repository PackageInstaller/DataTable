namespace BlackJack.ProjectU.Common;

public static class GuildMemberInfoHelper
{
	public static int _0024yIb(this GuildMemberInfo _1, GuildMemberInfo _1)
	{
		if (_1 == null && _1 == null)
		{
			DebugUtility._0024Pdb("GuildMemberInfoHelper::IsMoreActivity all null memberInfo");
			return 0;
		}
		if (_1 == null)
		{
			DebugUtility._0024Pdb("GuildMemberInfoHelper::IsMoreActivity lhs null memberInfo");
			return -1;
		}
		if (_1 == null)
		{
			DebugUtility._0024Pdb("GuildMemberInfoHelper::IsMoreActivity rhs null memberInfo");
			return 1;
		}
		if (_1.ActivityPoint > _1.ActivityPoint)
		{
			return 1;
		}
		if (_1.ActivityPoint < _1.ActivityPoint)
		{
			return -1;
		}
		if (_1.Summary == null && _1.Summary == null)
		{
			DebugUtility._0024Pdb("GuildMemberInfoHelper::IsMoreActivity all null summary info");
			return 0;
		}
		if (_1.Summary == null)
		{
			DebugUtility._0024Pdb("GuildMemberInfoHelper::IsMoreActivity lhs null summary info");
			return -1;
		}
		if (_1.Summary == null)
		{
			DebugUtility._0024Pdb("GuildMemberInfoHelper::IsMoreActivity rhs null summary info");
			return 1;
		}
		if (_1.Summary.AllCharBattlePower > _1.Summary.AllCharBattlePower)
		{
			return 1;
		}
		if (_1.Summary.AllCharBattlePower < _1.Summary.AllCharBattlePower)
		{
			return -1;
		}
		return string.CompareOrdinal(_1.UserId, _1.UserId);
	}
}
