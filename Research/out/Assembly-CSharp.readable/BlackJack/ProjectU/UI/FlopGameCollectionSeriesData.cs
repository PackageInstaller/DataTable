using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class FlopGameCollectionSeriesData
{
	public int id;

	public FlopGameRewardState rewardState;

	public ConfigDataTearlessGateCollectionSeries seriesCfg;

	public List<FlopGameCollectionItemData> items;

	public int missionId
	{
		get
		{
			if (seriesCfg == null)
			{
				return 0;
			}
			return seriesCfg.CompleteCondition;
		}
	}

	public ConfigDataMissionInfo missionCfg
	{
		get
		{
			if (seriesCfg == null)
			{
				return null;
			}
			return ConfigDataLoader.Instance.GetConfigDataMissionInfo(seriesCfg.CompleteCondition);
		}
	}

	public string seriesName
	{
		get
		{
			if (seriesCfg == null)
			{
				return id.ToString();
			}
			return seriesCfg.Name;
		}
	}

	public int GetTotalRow()
	{
		if (items == null || items.Count <= 5)
		{
			return 1;
		}
		return (items.Count - 1) / 5 + 1;
	}

	public static int GetTitleDummyCount()
	{
		return 0;
	}

	public int GetTailDummyCount()
	{
		if (items == null || items.Count < 1)
		{
			return 5;
		}
		int count = items.Count;
		return ((count - 1) / 5 + 1) * 5 - count;
	}
}
