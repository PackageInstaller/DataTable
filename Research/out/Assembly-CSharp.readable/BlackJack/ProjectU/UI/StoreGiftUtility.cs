using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class StoreGiftUtility
{
	public static readonly HashSet<StoreId> ShowFilterStoreIds = new HashSet<StoreId>
	{
		StoreId.StoreId_NewPlayerLimitGift,
		StoreId.StoreId_Gift,
		StoreId.StoreId_SpGift,
		StoreId.StoreId_EveryStore,
		StoreId.StoreId_BackGift,
		StoreId.StoreId_LevelGift
	};

	public static int GetValidGiftWareItems(StoreId p1, out List<GiftWareItemData> p2, HashSet<int> p3 = null, bool p4 = false)
	{
		p2 = new List<GiftWareItemData>();
		List<GiftWareItemData> p5 = new List<GiftWareItemData>();
		int num = 0 + GetFixedGiftItems(p1, out p5, p3, p4);
		if (!p4 && p5 != null)
		{
			p2.AddRange(p5);
		}
		List<GiftWareItemData> p6 = new List<GiftWareItemData>();
		int result = num + GetGiftStoreItems(p1, out p6, p3, p4);
		if (!p4 && p6 != null)
		{
			p2.AddRange(p6);
		}
		return result;
	}

	private static int GetGiftStoreItems(StoreId p1, out List<GiftWareItemData> p2, HashSet<int> p3 = null, bool p4 = false)
	{
		int num = 0;
		p2 = new List<GiftWareItemData>();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
		{
			if (p3 != null && !IsGiftStoreGoodsContainItem(item.Value, p3))
			{
				continue;
			}
			ConfigDataGiftStoreItemInfo value = item.Value;
			bool flag = value.GiftType == GiftType.GiftType_Item || value.GiftType == GiftType.GiftType_BackFlow || value.GiftType == GiftType.GiftType_Collection;
			if (!((value.StoreId == p1) & flag) || !GameStaticVar.gamePlayer._0024nyd(value) || !GameDoPay.CheckGoods(value.CommodityID))
			{
				continue;
			}
			GiftStoreItem giftStoreItem = GameStaticVar.gamePlayer._0024nae(value.ID);
			if (StoreGiftPanel.IsValidGiftGood(value, giftStoreItem, currServerTime, value.StoreId == StoreId.StoreId_NewPlayerLimitGift))
			{
				num++;
				if (!p4)
				{
					p2.Add(new GiftWareItemData
					{
						ItemCfg = value,
						StoreItem = giftStoreItem
					});
				}
			}
		}
		return num;
	}

	private static int GetFixedGiftItems(StoreId p1, out List<GiftWareItemData> p2, HashSet<int> p3 = null, bool p4 = false)
	{
		int num = 0;
		p2 = new List<GiftWareItemData>();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		StoreId fixedStoreIdByGift = GetFixedStoreIdByGift(p1);
		if (fixedStoreIdByGift == StoreId.StoreId_None)
		{
			return num;
		}
		if (p3 != null && fixedStoreIdByGift == StoreId.StoreId_GiftFree)
		{
			return num;
		}
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD((int)fixedStoreIdByGift);
		if (fixedStore == null)
		{
			return num;
		}
		foreach (FixedStoreItem item in fixedStore._0024qIb())
		{
			if ((p3 == null || IsItemContainFilterItem(item.Cfg.ItemId, p3)) && StoreGoldPanel.IsShouldShow(item))
			{
				num++;
				if (!p4)
				{
					p2.Add(new GiftWareItemData
					{
						ItemCfg = null,
						StoreItem = null,
						ItemGold = new GoldWareItemData
						{
							currencyType = item._0024tib(),
							info = item._0024Sib(),
							price = item._0024Tib(currServerTime),
							storeitemId = item._0024sib(),
							storeitemIdx = p2.Count,
							showrefresh = item._0024DIb(),
							refreshTime = item._0024eIb(),
							limittimes = item._0024Zib(),
							maxtimes = item._0024aIb(),
							refreshType = item.RefreshType,
							resetParam = item.ResetParam,
							lockedType = item.LockType,
							lockParam1 = item._0024jIb(),
							lockLevel = item._0024JIb(),
							normalprice = item._0024zib(),
							hasdiscount = item._0024Vib(currServerTime),
							itemrandom = null,
							itemfix = item
						}
					});
				}
			}
		}
		return num;
	}

	private static bool IsGiftStoreGoodsContainItem(ConfigDataGiftStoreItemInfo p1, HashSet<int> p2)
	{
		if (p1.Reward.Any((ItemInfo itemInfo) => IsItemContainFilterItem(itemInfo.ItemId, p2)))
		{
			return true;
		}
		if (p1.GiftType != GiftType.GiftType_Collection)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataCollectionParamInfo(p1.ID)?.AllChoices.Any((List<ItemInfo> source) => source.Any((ItemInfo itemInfo) => IsItemContainFilterItem(itemInfo.ItemId, p2))) ?? false;
	}

	private static bool IsItemContainFilterItem(int p1, HashSet<int> p2)
	{
		if (p2.Contains(p1))
		{
			return true;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return false;
		}
		if (configDataItemInfo.FunType == ItemFunType.ItemFunType_TreasureBox)
		{
			if (configDataItemInfo.FunParams.Count != 1 || ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(configDataItemInfo.FunParams.get_Item(0)) == null)
			{
				return false;
			}
			if (IsDropGroupContainItem(configDataItemInfo.FunParams.get_Item(0), p2))
			{
				return true;
			}
		}
		if (configDataItemInfo.FunType == ItemFunType.ItemFunType_SelfTreasureBox || configDataItemInfo.FunType == ItemFunType.ItemFunType_SelfSkinBox)
		{
			if (configDataItemInfo.FunParams.Count != 1)
			{
				return false;
			}
			return ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(configDataItemInfo.FunParams.get_Item(0))?.Items.Any((ItemInfo itemInfo) => p2.Contains(itemInfo.ItemId)) ?? false;
		}
		return false;
	}

	private static bool IsDropGroupContainItem(int p1, HashSet<int> p2)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1);
		if (configDataDropGroupInfo == null)
		{
			return false;
		}
		if (configDataDropGroupInfo.ShowItems == null || configDataDropGroupInfo.ShowItems.Count == 0)
		{
			foreach (int randomDropId in configDataDropGroupInfo.RandomDropIds)
			{
				ConfigDataRandomDropRewardInfo configDataRandomDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataRandomDropRewardInfo(randomDropId);
				if (configDataRandomDropRewardInfo != null && configDataRandomDropRewardInfo.ShowItems != null && configDataRandomDropRewardInfo.ShowItems.Any((ItemInfo itemInfo) => p2.Contains(itemInfo.ItemId)))
				{
					return true;
				}
			}
			foreach (int constantDropId in configDataDropGroupInfo.ConstantDropIds)
			{
				ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(constantDropId);
				if (configDataDropRewardInfo != null && configDataDropRewardInfo.DropRewards != null && configDataDropRewardInfo.DropRewards.Any((ItemInfo itemInfo) => p2.Contains(itemInfo.ItemId)))
				{
					return true;
				}
			}
		}
		else if (configDataDropGroupInfo.ShowItems != null && configDataDropGroupInfo.ShowItems.Any((ItemInfo itemInfo) => p2.Contains(itemInfo.ItemId)))
		{
			return true;
		}
		return false;
	}

	public static StoreId GetGiftStoreIdOfContainFilterItem(int p1)
	{
		HashSet<int> p2 = new HashSet<int> { p1 };
		foreach (StoreId showFilterStoreId in ShowFilterStoreIds)
		{
			if (GetValidGiftWareItems(showFilterStoreId, out var _, p2, p4: true) > 0)
			{
				return showFilterStoreId;
			}
		}
		return StoreId.StoreId_None;
	}

	public static int GetFilterIndexWhichContainItem(int p1)
	{
		return ConfigDataLoader.Instance.GetAllConfigDataGiftItemFilter().Values.ToList().FindIndex((ConfigDataGiftItemFilter configDataGiftItemFilter) => configDataGiftItemFilter.FilterItems.Select((FilterItem filterItem) => filterItem.ItemId).Contains(p1));
	}

	public static StoreId GetFixedStoreIdByGift(StoreId p1)
	{
		return p1 switch
		{
			StoreId.StoreId_EveryStore => StoreId.StoreId_GiftFree, 
			StoreId.StoreId_LevelGift => StoreId.StoreId_LevelGiftFree, 
			StoreId.StoreId_NewPlayerLimitGift => StoreId.StoreId_NewPlayerLimitGiftFree, 
			_ => StoreId.StoreId_None, 
		};
	}
}
