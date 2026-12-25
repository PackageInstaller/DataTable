using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ClimbTowerDifficultyHelper
{
	public static int _0024Qhb(int p1, int p2, int p3)
	{
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(p1);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			return p3;
		}
		if (!configDataClimbTowerDifficultyInfo.m_treasureCardDropEvent2ProduceCount.TryGetValue(p2, out var value))
		{
			return p3;
		}
		p3 += value;
		if (p3 < 1)
		{
			return 1;
		}
		return p3;
	}

	public static int _0024rhb(int p1, int p2, int p3)
	{
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(p1);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			return p3;
		}
		if (!configDataClimbTowerDifficultyInfo.m_treasureCardStoreEvent2Count.TryGetValue(p2, out var value))
		{
			return p3;
		}
		p3 += value;
		if (p3 < 1)
		{
			return 1;
		}
		return p3;
	}

	public static int _0024Rhb(int p1, int p2, int p3)
	{
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(p1);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			return p3;
		}
		if (!configDataClimbTowerDifficultyInfo.m_treasureCardStoreEvent2Price.TryGetValue(p2, out var value))
		{
			return p3;
		}
		if (value <= 0)
		{
			return p3;
		}
		return p3 + (int)Math.Floor((double)p3 * 1.0 * (double)value / 10000.0);
	}
}
