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
		StoreId.StoreId_BackGift,
		StoreId.StoreId_LevelGift
	};

	public static int GetValidGiftWareItems(StoreId _1, out List<GiftWareItemData> _1, HashSet<int> _1 = null, bool _1 = false)
	{
		_1 = new List<GiftWareItemData>();
		List<GiftWareItemData> _2 = new List<GiftWareItemData>();
		int num = 0 + GetFixedGiftItems(_1, out _2, _1, _1);
		if (!_1 && _2 != null)
		{
			_1.AddRange(_2);
		}
		List<GiftWareItemData> _3 = new List<GiftWareItemData>();
		int result = num + GetGiftStoreItems(_1, out _3, _1, _1);
		if (!_1 && _3 != null)
		{
			_1.AddRange(_3);
		}
		return result;
	}

	private static int GetGiftStoreItems(StoreId _1, out List<GiftWareItemData> _1, HashSet<int> _1 = null, bool _1 = false)
	{
		int num = 0;
		_1 = new List<GiftWareItemData>();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo())
		{
			if (_1 != null && !IsGiftStoreGoodsContainItem(item.Value, _1))
			{
				continue;
			}
			ConfigDataGiftStoreItemInfo value = item.Value;
			bool flag = value.GiftType == GiftType.GiftType_Item || value.GiftType == GiftType.GiftType_BackFlow || value.GiftType == GiftType.GiftType_Collection;
			if (!((value.StoreId == _1) & flag) || !GameStaticVar.gamePlayer._0024GSd(value) || !GameDoPay.CheckGoods(value.CommodityID))
			{
				continue;
			}
			GiftStoreItem giftStoreItem = GameStaticVar.gamePlayer._0024TTD(value.ID);
			if (StoreGiftPanel.IsValidGiftGood(value, giftStoreItem, currServerTime, value.StoreId == StoreId.StoreId_NewPlayerLimitGift))
			{
				num++;
				if (!_1)
				{
					_1.Add(new GiftWareItemData
					{
						ItemCfg = value,
						StoreItem = giftStoreItem
					});
				}
			}
		}
		return num;
	}

	private static int GetFixedGiftItems(StoreId _1, out List<GiftWareItemData> _1, HashSet<int> _1 = null, bool _1 = false)
	{
		int num = 0;
		_1 = new List<GiftWareItemData>();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		StoreId fixedStoreIdByGift = GetFixedStoreIdByGift(_1);
		if (fixedStoreIdByGift == StoreId.StoreId_None)
		{
			return num;
		}
		if (_1 != null && fixedStoreIdByGift == StoreId.StoreId_GiftFree)
		{
			return num;
		}
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024nOD((int)fixedStoreIdByGift);
		if (fixedStore == null)
		{
			return num;
		}
		foreach (FixedStoreItem item in fixedStore._0024Hib())
		{
			if ((_1 == null || IsItemContainFilterItem(item.Cfg.ItemId, _1)) && StoreGoldPanel.IsShouldShow(item))
			{
				num++;
				if (!_1)
				{
					_1.Add(new GiftWareItemData
					{
						ItemCfg = null,
						StoreItem = null,
						ItemGold = new GoldWareItemData
						{
							currencyType = item._0024KHb(),
							info = item._0024kHb(),
							price = item._0024lHb(currServerTime),
							storeitemId = item._0024JHb(),
							storeitemIdx = _1.Count,
							showrefresh = item._0024vHb(),
							refreshTime = item._0024VHb(),
							limittimes = item._0024rHb(),
							maxtimes = item._0024RHb(),
							refreshType = item.RefreshType,
							resetParam = item.ResetParam,
							lockedType = item.LockType,
							lockParam1 = item._0024Aib(),
							lockLevel = item._0024bib(),
							normalprice = item._0024QHb(),
							hasdiscount = item._0024nHb(currServerTime),
							itemrandom = null,
							itemfix = item
						}
					});
				}
			}
		}
		return num;
	}

	private static bool IsGiftStoreGoodsContainItem(ConfigDataGiftStoreItemInfo _1, HashSet<int> _1)
	{
		if (_1.Reward.Any((ItemInfo itemInfo) => IsItemContainFilterItem(itemInfo.ItemId, _1)))
		{
			return true;
		}
		if (_1.GiftType != GiftType.GiftType_Collection)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataCollectionParamInfo(_1.ID)?.AllChoices.Any((List<ItemInfo> source) => source.Any((ItemInfo itemInfo) => IsItemContainFilterItem(itemInfo.ItemId, _1))) ?? false;
	}

	private static bool IsItemContainFilterItem(int _1, HashSet<int> _1)
	{
		if (_1.Contains(_1))
		{
			return true;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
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
			if (IsDropGroupContainItem(configDataItemInfo.FunParams.get_Item(0), _1))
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
			return ConfigDataLoader.Instance.GetConfigDataTreasureBoxItemInfo(configDataItemInfo.FunParams.get_Item(0))?.Items.Any((ItemInfo itemInfo) => _1.Contains(itemInfo.ItemId)) ?? false;
		}
		return false;
	}

	private static bool IsDropGroupContainItem(int _1, HashSet<int> _1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(_1);
		if (configDataDropGroupInfo == null)
		{
			return false;
		}
		if (configDataDropGroupInfo.ShowItems == null || configDataDropGroupInfo.ShowItems.Count == 0)
		{
			foreach (int randomDropId in configDataDropGroupInfo.RandomDropIds)
			{
				ConfigDataRandomDropRewardInfo configDataRandomDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataRandomDropRewardInfo(randomDropId);
				if (configDataRandomDropRewardInfo != null && configDataRandomDropRewardInfo.ShowItems != null && configDataRandomDropRewardInfo.ShowItems.Any((ItemInfo itemInfo) => _1.Contains(itemInfo.ItemId)))
				{
					return true;
				}
			}
			foreach (int constantDropId in configDataDropGroupInfo.ConstantDropIds)
			{
				ConfigDataDropRewardInfo configDataDropRewardInfo = ConfigDataLoader.Instance.GetConfigDataDropRewardInfo(constantDropId);
				if (configDataDropRewardInfo != null && configDataDropRewardInfo.DropRewards != null && configDataDropRewardInfo.DropRewards.Any((ItemInfo itemInfo) => _1.Contains(itemInfo.ItemId)))
				{
					return true;
				}
			}
		}
		else if (configDataDropGroupInfo.ShowItems != null && configDataDropGroupInfo.ShowItems.Any((ItemInfo itemInfo) => _1.Contains(itemInfo.ItemId)))
		{
			return true;
		}
		return false;
	}

	public static StoreId GetGiftStoreIdOfContainFilterItem(int _1)
	{
		HashSet<int> hashSet = new HashSet<int> { _1 };
		foreach (StoreId showFilterStoreId in ShowFilterStoreIds)
		{
			if (GetValidGiftWareItems(showFilterStoreId, out var _, hashSet, _1: true) > 0)
			{
				return showFilterStoreId;
			}
		}
		return StoreId.StoreId_None;
	}

	public static int GetFilterIndexWhichContainItem(int _1)
	{
		return ConfigDataLoader.Instance.GetAllConfigDataGiftItemFilter().Values.ToList().FindIndex((ConfigDataGiftItemFilter configDataGiftItemFilter) => configDataGiftItemFilter.FilterItems.Select((FilterItem filterItem) => filterItem.ItemId).Contains(_1));
	}

	public static StoreId GetFixedStoreIdByGift(StoreId _1)
	{
		return _1 switch
		{
			StoreId.StoreId_SpGift => StoreId.StoreId_GiftFree, 
			StoreId.StoreId_LevelGift => StoreId.StoreId_LevelGiftFree, 
			StoreId.StoreId_NewPlayerLimitGift => StoreId.StoreId_NewPlayerLimitGiftFree, 
			_ => StoreId.StoreId_None, 
		};
	}
}
