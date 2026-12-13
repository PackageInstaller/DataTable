using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public struct GoldWareItemData
{
	public ItemInfo info;

	public int price;

	public CurrencyType currencyType;

	public int storeitemId;

	public int storeitemIdx;

	public bool showrefresh;

	public DateTime refreshTime;

	public int limittimes;

	public int maxtimes;

	public StoreItemRefreshType refreshType;

	public int resetParam;

	public StoreItemUnlockType lockedType;

	public int lockParam1;

	public int lockLevel;

	public int normalprice;

	public bool hasdiscount;

	public RandomStoreItem itemrandom;

	public FixedStoreItem itemfix;

	public bool sellout
	{
		get
		{
			if (itemfix != null)
			{
				return itemfix._0024wHb();
			}
			if (itemrandom != null)
			{
				return itemrandom.Bought;
			}
			return false;
		}
	}

	public bool IsLevelGift
	{
		get
		{
			if (itemfix != null && itemfix.Cfg != null)
			{
				return itemfix.Cfg.StoreID == StoreId.StoreId_LevelGiftFree;
			}
			return false;
		}
	}

	public bool IsNewPlayerLimitGiftFree
	{
		get
		{
			if (itemfix != null && itemfix.Cfg != null)
			{
				return itemfix.Cfg.StoreID == StoreId.StoreId_NewPlayerLimitGiftFree;
			}
			return false;
		}
	}
}
