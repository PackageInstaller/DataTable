using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class DropHelper
{
	public static List<ItemInfo> _0024SGb(int _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1);
		if (configDataDropGroupInfo == null)
		{
			return list;
		}
		foreach (int constantDropId in configDataDropGroupInfo.ConstantDropIds)
		{
			ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(constantDropId);
			if (configDataDropRewardInfo == null || configDataDropRewardInfo.DropType != DropType.DropType_Normal)
			{
				continue;
			}
			foreach (ItemInfo dropReward in configDataDropRewardInfo.DropRewards)
			{
				list.Add(dropReward.Copy());
			}
		}
		return list;
	}
}
