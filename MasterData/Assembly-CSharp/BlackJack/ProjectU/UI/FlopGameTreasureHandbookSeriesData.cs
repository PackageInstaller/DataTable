using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookSeriesData
{
	public int id;

	public FlopGameRewardState rewardState;

	public ConfigDataTearlessGateHandbookSeriesInfo seriesCfg;

	public List<FlopGameTreasureHandbookItemData> items;

	public string seriesName
	{
		get
		{
			if (seriesCfg == null)
			{
				return id.ToString();
			}
			return ConfigDataUtils._0024kGb(seriesCfg.NameStrKey);
		}
	}

	public string seriesStory
	{
		get
		{
			if (seriesCfg == null)
			{
				return string.Empty;
			}
			return ConfigDataUtils._0024kGb(seriesCfg.BackgroundStoryStrKey);
		}
	}

	public bool IsAnyItemOwned()
	{
		if (items != null && items.Count > 0)
		{
			for (int i = 0; i < items.Count; i++)
			{
				if (items.get_Item(i).isOwned)
				{
					return true;
				}
			}
		}
		return false;
	}
}
