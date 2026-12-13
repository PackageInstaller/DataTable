using System.Collections.Generic;

namespace BlackJack.ConfigData;

public static class ConfigDataBossChallengeExRankRewardInfoHelper
{
	public static Dictionary<int, List<int>> entryId2RankRewardMailIds = new Dictionary<int, List<int>>();

	public static int GetMailId(int _1, int _1)
	{
		if (!entryId2RankRewardMailIds.TryGetValue(_1, out var value))
		{
			return 0;
		}
		if (_1 > value.Count)
		{
			return 0;
		}
		return value.get_Item(_1);
	}

	public static int GetMaxRankCount(int _1)
	{
		if (!entryId2RankRewardMailIds.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value.Count;
	}
}
