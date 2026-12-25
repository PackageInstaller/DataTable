using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class FlopGameCollectionTabData
{
	public int tabId;

	public ConfigDataTearlessGateCollectionGroup tabCfg;

	public List<FlopGameCollectionSeriesData> series;

	public string tabName
	{
		get
		{
			if (tabCfg == null)
			{
				return tabId.ToString();
			}
			return tabCfg.Name;
		}
	}

	public bool ShowRedpoint()
	{
		if (series == null || series.Count < 1)
		{
			return false;
		}
		for (int i = 0; i < series.Count; i++)
		{
			FlopGameCollectionSeriesData flopGameCollectionSeriesData = series.get_Item(i);
			if (flopGameCollectionSeriesData.rewardState == FlopGameRewardState.CanGet)
			{
				return true;
			}
			if (flopGameCollectionSeriesData.items == null || flopGameCollectionSeriesData.items.Count <= 0)
			{
				continue;
			}
			for (int j = 0; j < flopGameCollectionSeriesData.items.Count; j++)
			{
				if (flopGameCollectionSeriesData.items.get_Item(j).rewardState == FlopGameRewardState.CanGet)
				{
					return true;
				}
			}
		}
		return false;
	}
}
