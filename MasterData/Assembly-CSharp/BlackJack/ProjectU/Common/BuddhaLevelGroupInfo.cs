using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BuddhaLevelGroupInfo
{
	public Dictionary<int, BuddhaLevelInfo> LevelId2Infos = new Dictionary<int, BuddhaLevelInfo>();

	public ConfigDataBuddhaLevelGroupInfo Config;

	private readonly int _0024vbA;

	public int Id => _0024vbA;

	public BuddhaLevelGroupInfo(int _1)
	{
		_0024vbA = _1;
		Config = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(_1);
	}

	public int _0024AFb()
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

	public int _0024bFb()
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
