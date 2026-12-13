using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public static class GamePlotUtil
{
	public static readonly Dictionary<int, int> StorySumItemId2EntryId = new Dictionary<int, int>();

	public static int GetTabCatalogInfoIdByTabIdx(int _1)
	{
		return ConfigDataLoader.Instance.GetAllConfigDataStorySumEntryInfo().Values.ElementAtOrDefault(_1).ID;
	}

	public static int GetEntryIdByStorySumItemId(int _1)
	{
		if (!StorySumItemId2EntryId.ContainsKey(_1))
		{
			foreach (ConfigDataStorySumEntryInfo entryInfo in ConfigDataLoader.Instance.GetAllConfigDataStorySumEntryInfo().Values)
			{
				foreach (int dirId in entryInfo.DirIds)
				{
					ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(dirId);
					if (configDataStorySumCatalogInfo.ItemIds.Count > 0)
					{
						configDataStorySumCatalogInfo.ItemIds.ForEach((int key) =>
						{
							StorySumItemId2EntryId.Add(key, entryInfo.ID);
						});
					}
					else
					{
						if (configDataStorySumCatalogInfo.ChildIds.Count <= 0)
						{
							continue;
						}
						foreach (int childId in configDataStorySumCatalogInfo.ChildIds)
						{
							ConfigDataStorySumCatalogInfo configDataStorySumCatalogInfo2 = ConfigDataLoader.Instance.GetConfigDataStorySumCatalogInfo(childId);
							if (configDataStorySumCatalogInfo2.ItemIds.Count > 0)
							{
								configDataStorySumCatalogInfo2.ItemIds.ForEach((int key) =>
								{
									StorySumItemId2EntryId.Add(key, entryInfo.ID);
								});
							}
						}
					}
				}
			}
		}
		StorySumItemId2EntryId.TryGetValue(_1, out var value);
		return value;
	}
}
