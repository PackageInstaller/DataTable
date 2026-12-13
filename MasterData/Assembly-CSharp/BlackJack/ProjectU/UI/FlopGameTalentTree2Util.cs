using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public static class FlopGameTalentTree2Util
{
	public static int GetTotalLevelProgressRewardId(int _1)
	{
		foreach (ConfigDataProgressRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataProgressRewardInfo().Values)
		{
			if (value.ProgressRewardType == ProgressRewardType.ProgressRewardType_TearlessGateFaBaoFacultyTotalLevel)
			{
				return value.ID;
			}
		}
		return 0;
	}

	public static int GetTotalLevelRewardDropId(int _1)
	{
		ConfigDataProgressRewardInfo configDataProgressRewardInfo = null;
		foreach (ConfigDataProgressRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataProgressRewardInfo().Values)
		{
			if (value.ProgressRewardType == ProgressRewardType.ProgressRewardType_TearlessGateFaBaoFacultyTotalLevel)
			{
				configDataProgressRewardInfo = value;
				break;
			}
		}
		if (configDataProgressRewardInfo != null)
		{
			List<int> list = new List<int>(configDataProgressRewardInfo.Progress);
			List<int> list2 = new List<int>(configDataProgressRewardInfo.Rewards);
			int num = list.IndexOf(_1);
			if (list2.IsIndexValid(num))
			{
				return list2.get_Item(num);
			}
		}
		return 0;
	}
}
