using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class StarCrystalUtils
{
	private static List<BagItem> nonefavoritems;

	public static void GetStarCrystalItems(ref List<BagItem> p1, StarCrystalSlotType p2)
	{
		p1.Clear();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> item in ConfigDataLoader.Instance.GetAllConfigDataStarCrystalCondense())
		{
			if (p2 == StarCrystalSlotType.StarCrystalSlotType_None || p2 == item.Value.SlotType)
			{
				BagItem bagItem = projectUPlayerContext.GamePlayer._0024liD<BagItem>(ItemType.ItemType_Material, item.Value.ConsumeItemID);
				if (bagItem != null)
				{
					p1.Add(bagItem);
				}
			}
		}
	}

	public static void GetAllStarCrystalItems(ref List<BagItem> p1, ref List<int> p2, StarCrystalSlotType p3)
	{
		p1.Clear();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> cfg in ConfigDataLoader.Instance.GetAllConfigDataStarCrystalCondense())
		{
			if (cfg.Value.SlotType == p3 && !p1.Exists((BagItem bagItem4) => bagItem4.m_itemId == cfg.Value.ConsumeItemID))
			{
				BagItem bagItem = projectUPlayerContext.GamePlayer._0024liD<BagItem>(ItemType.ItemType_Material, cfg.Value.ConsumeItemID);
				BagItem item = ((bagItem != null) ? bagItem : new BagItem(ItemType.ItemType_Material, cfg.Value.ConsumeItemID, 0));
				p1.Add(item);
			}
		}
		if (p1.Count > 1)
		{
			p1.Sort((BagItem bagItem4, BagItem bagItem5) => -(bagItem4.ItemConfig.Rarity - bagItem5.ItemConfig.Rarity));
		}
		if (nonefavoritems == null)
		{
			nonefavoritems = new List<BagItem>();
		}
		nonefavoritems.Clear();
		foreach (int item3 in p2)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item3);
			if (configDataItemInfo != null)
			{
				BagItem bagItem2 = projectUPlayerContext.GamePlayer._0024liD<BagItem>(configDataItemInfo.ItemType, configDataItemInfo.ID);
				if (bagItem2 != null)
				{
					nonefavoritems.Add(bagItem2);
				}
			}
		}
		nonefavoritems.Sort((BagItem bagItem4, BagItem bagItem5) => -(bagItem4.ItemConfig.Rarity - bagItem5.ItemConfig.Rarity));
		p1.AddRange(nonefavoritems);
		nonefavoritems.Clear();
		foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> cfg2 in ConfigDataLoader.Instance.GetAllConfigDataStarCrystalCondense())
		{
			if (cfg2.Value.SlotType != p3 && !nonefavoritems.Exists((BagItem bagItem4) => bagItem4.m_itemId == cfg2.Value.ConsumeItemID) && !p1.Exists((BagItem bagItem4) => bagItem4.m_itemId == cfg2.Value.ConsumeItemID))
			{
				BagItem bagItem3 = projectUPlayerContext.GamePlayer._0024liD<BagItem>(ItemType.ItemType_Material, cfg2.Value.ConsumeItemID);
				BagItem item2 = ((bagItem3 != null) ? bagItem3 : new BagItem(ItemType.ItemType_Material, cfg2.Value.ConsumeItemID, 0));
				nonefavoritems.Add(item2);
			}
		}
		if (nonefavoritems.Count > 1)
		{
			nonefavoritems.Sort((BagItem bagItem4, BagItem bagItem5) => -(bagItem4.ItemConfig.Rarity - bagItem5.ItemConfig.Rarity));
		}
		p1.AddRange(nonefavoritems);
	}

	public static void GetStarCrystalItemCfgs(ref List<ConfigDataItemInfo> p1, StarCrystalSlotType p2)
	{
		p1.Clear();
		foreach (KeyValuePair<int, ConfigDataStarCrystalCondense> item in ConfigDataLoader.Instance.GetAllConfigDataStarCrystalCondense())
		{
			if (p2 == item.Value.SlotType)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Value.ConsumeItemID);
				if (configDataItemInfo != null)
				{
					p1.Add(configDataItemInfo);
				}
			}
		}
	}
}
