using System.Collections.Generic;

namespace BlackJack.ConfigData;

public static class ConfigDataBossChallengeExRankRewardInfoHelper
{
	public static Dictionary<int, List<int>> entryId2RankRewardMailIds = new Dictionary<int, List<int>>();

	public static int GetMailId(int p1, int p2)
	{
		if (!entryId2RankRewardMailIds.TryGetValue(p1, out var value))
		{
			return 0;
		}
		if (p2 > value.Count)
		{
			return 0;
		}
		return value.get_Item(p2);
	}

	public static int GetMaxRankCount(int p1)
	{
		if (!entryId2RankRewardMailIds.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value.Count;
	}
}
