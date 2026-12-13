using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class FlopGameTreasureHandbookTabData
{
	public class ProgressSlotData
	{
		public int key;

		public int value;

		public FlopGameRewardState rewardState;
	}

	public int id;

	public int progress;

	public ConfigDataTearlessGateHandbookChapterInfo tabCfg;

	public List<FlopGameTreasureHandbookSeriesData> series;

	public List<ProgressSlotData> slots;

	public string tabName
	{
		get
		{
			if (tabCfg == null)
			{
				return id.ToString();
			}
			return tabCfg.HandbookName;
		}
	}

	public ProgressSlotData GetSlotData(int _1)
	{
		if (slots != null && _1 >= 0 && _1 < slots.Count)
		{
			return slots.get_Item(_1);
		}
		return null;
	}

	public float GetProgressPercent(int _1)
	{
		if (_1 > 0 && slots != null && slots.Count > 0)
		{
			float num = 1f / (float)slots.Count;
			float num2 = 0f;
			for (int i = 0; i < slots.Count; i++)
			{
				if (_1 <= slots.get_Item(i).key)
				{
					if ((float)slots.get_Item(i).key > num2)
					{
						return (((float)_1 - num2) / ((float)slots.get_Item(i).key - num2) + (float)i) * num;
					}
					return (float)i * num;
				}
				num2 = slots.get_Item(i).key;
			}
			return 1f;
		}
		return 0f;
	}

	public bool ShowRedpoint()
	{
		if (series == null || series.Count < 1)
		{
			return false;
		}
		if (slots != null && slots.Count > 0)
		{
			for (int i = 0; i < slots.Count; i++)
			{
				if (slots.get_Item(i).rewardState == FlopGameRewardState.CanGet)
				{
					return true;
				}
			}
		}
		for (int j = 0; j < series.Count; j++)
		{
			FlopGameTreasureHandbookSeriesData flopGameTreasureHandbookSeriesData = series.get_Item(j);
			if (flopGameTreasureHandbookSeriesData.rewardState == FlopGameRewardState.CanGet)
			{
				return true;
			}
			if (flopGameTreasureHandbookSeriesData.items == null || flopGameTreasureHandbookSeriesData.items.Count <= 0)
			{
				continue;
			}
			for (int k = 0; k < flopGameTreasureHandbookSeriesData.items.Count; k++)
			{
				if (flopGameTreasureHandbookSeriesData.items.get_Item(k).rewardState == FlopGameRewardState.CanGet)
				{
					return true;
				}
			}
		}
		return false;
	}
}
