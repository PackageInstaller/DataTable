using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaHelper
{
	public static int _0024RnB(int _1, List<int> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in _1)
		{
			num += _0024snB(_1, item);
		}
		return num;
	}

	public static int _0024snB(int _1, int _1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixInfo == null)
		{
			return 0;
		}
		ConfigDataBuddhaAffixLevelInfo levelData = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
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
