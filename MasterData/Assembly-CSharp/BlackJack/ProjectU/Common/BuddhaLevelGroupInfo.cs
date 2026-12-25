using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaLevelGroupInfo
{
	public Dictionary<int, BuddhaLevelInfo> LevelId2Infos = new Dictionary<int, BuddhaLevelInfo>();

	public ConfigDataBuddhaLevelGroupInfo Config;

	private readonly int _0024qBA;

	public int Id => _0024qBA;

	public BuddhaLevelGroupInfo(int p1)
	{
		_0024qBA = p1;
		Config = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(p1);
	}

	public int _0024igb()
	{
		int num = 0;
		foreach (KeyValuePair<int, BuddhaLevelInfo> levelId2Info in LevelId2Infos)
		{
			if (num < levelId2Info.Value.HighestDifficulty)
			{
				num = levelId2Info.Value.HighestDifficulty;
			}
		}
		return num;
	}

	public int _0024Igb()
	{
		int num = 0;
		foreach (KeyValuePair<int, BuddhaLevelInfo> levelId2Info in LevelId2Infos)
		{
			if (num < levelId2Info.Value.Score)
			{
				num = levelId2Info.Value.Score;
			}
		}
		return num;
	}
}
