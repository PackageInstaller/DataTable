using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public static class ClimbTowerDifficultyHelper
{
	public static int _0024KGb(int _1, int _1, int _1)
	{
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(_1);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			return _1;
		}
		if (!configDataClimbTowerDifficultyInfo.m_treasureCardDropEvent2ProduceCount.TryGetValue(_1, out var value))
		{
			return _1;
		}
		_1 += value;
		if (_1 < 1)
		{
			return 1;
		}
		return _1;
	}

	public static int _0024lGb(int _1, int _1, int _1)
	{
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(_1);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			return _1;
		}
		if (!configDataClimbTowerDifficultyInfo.m_treasureCardStoreEvent2Count.TryGetValue(_1, out var value))
		{
			return _1;
		}
		_1 += value;
		if (_1 < 1)
		{
			return 1;
		}
		return _1;
	}

	public static int _0024LGb(int _1, int _1, int _1)
	{
		ConfigDataClimbTowerDifficultyInfo configDataClimbTowerDifficultyInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerDifficultyInfo(_1);
		if (configDataClimbTowerDifficultyInfo == null)
		{
			return _1;
		}
		if (!configDataClimbTowerDifficultyInfo.m_treasureCardStoreEvent2Price.TryGetValue(_1, out var value))
		{
			return _1;
		}
		if (value <= 0)
		{
			return _1;
		}
		return _1 + (int)Math.Floor((double)_1 * 1.0 * (double)value / 10000.0);
	}
}
