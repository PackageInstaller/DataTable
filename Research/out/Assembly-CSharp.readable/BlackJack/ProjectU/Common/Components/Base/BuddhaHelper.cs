using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaHelper
{
	public static int _0024aoB(int p1, List<int> p2)
	{
		if (p2 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in p2)
		{
			num += _0024AoB(p1, item);
		}
		return num;
	}

	public static int _0024AoB(int p1, int p2)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p2);
		if (configDataBuddhaAffixInfo == null)
		{
			return 0;
		}
		ConfigDataBuddhaAffixLevelInfo levelData = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
		if (levelData == null || levelData.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			return configDataBuddhaAffixInfo.DifficultyScore;
		}
		ConfigDataBuddhaChallengeScoreInfo configDataBuddhaChallengeScoreInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaChallengeScoreInfo(configDataBuddhaAffixInfo.DifficultyScore);
		if (configDataBuddhaChallengeScoreInfo == null)
		{
			return configDataBuddhaAffixInfo.DifficultyScore;
		}
		int num = configDataBuddhaChallengeScoreInfo.Level.FindIndex((int num2) => levelData.Level == num2);
		if (num >= configDataBuddhaChallengeScoreInfo.Score.Count || num < 0)
		{
			return configDataBuddhaAffixInfo.DifficultyScore;
		}
		return configDataBuddhaChallengeScoreInfo.Score.get_Item(num);
	}
}
