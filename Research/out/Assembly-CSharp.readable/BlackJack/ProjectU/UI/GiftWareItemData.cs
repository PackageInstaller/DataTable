using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public struct GiftWareItemData
{
	public ConfigDataGiftStoreItemInfo ItemCfg;

	public GiftStoreItem StoreItem;

	public GoldWareItemData ItemGold;

	public Action ActionOnRefreshGiftNewState;

	public bool IsFixStoreItem => ItemCfg == null;

	public DateTime StartSaleTime
	{
		get
		{
			if (IsFixStoreItem)
			{
				return DateTime.MinValue;
			}
			return ItemCfg.ShowStartDateTime;
		}
	}

	public DateTime EndSaleTime
	{
		get
		{
			if (IsFixStoreItem && ItemGold.itemfix.Cfg.StoreID == StoreId.StoreId_NewPlayerLimitGiftFree)
			{
				DateTime dateTime = ItemGold.itemfix.ShowEndTime;
				if (ItemGold.itemfix._0024IIb() == StoreItemUnlockType.StoreItemUnlockType_NewPlayer)
				{
					int num = ItemGold.itemfix._0024jIb();
					DateTime dateTime2 = GameStaticVar.gamePlayer._0024FJD(GameStaticVar.gamePlayer._0024eJD()).AddDays(num);
					dateTime = ((dateTime2.CompareTo(dateTime) < 0) ? dateTime2 : dateTime);
				}
				return dateTime;
			}
			if (ItemCfg != null && ItemCfg.StoreId == StoreId.StoreId_NewPlayerLimitGift)
			{
				DateTime dateTime3 = ItemCfg.ShowEndDateTime;
				if (ItemCfg.StoreItemUnlockType == StoreItemUnlockType.StoreItemUnlockType_NewPlayer)
				{
					int storeItemUnlockParam = ItemCfg.StoreItemUnlockParam1;
					DateTime dateTime4 = GameStaticVar.gamePlayer._0024FJD(GameStaticVar.gamePlayer._0024eJD()).AddDays(storeItemUnlockParam);
					dateTime3 = ((dateTime4.CompareTo(dateTime3) < 0) ? dateTime4 : dateTime3);
				}
				return dateTime3;
			}
			if (IsFixStoreItem)
			{
				return ItemGold.itemfix.ShowEndTime;
			}
			if (ItemCfg.GiftType == GiftType.GiftType_BackFlow)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow);
				if (iLBOperationalActivityBase != null)
				{
					if (ItemCfg.ShowEndDateTime < iLBOperationalActivityBase._0024hke())
					{
						return ItemCfg.ShowEndDateTime;
					}
					return iLBOperationalActivityBase._0024hke();
				}
			}
			return ItemCfg.ShowEndDateTime;
		}
	}

	public bool HasEndSaleTime
	{
		get
		{
			if ((IsFixStoreItem && ItemGold.itemfix.Cfg.StoreID == StoreId.StoreId_NewPlayerLimitGiftFree) || (ItemCfg != null && ItemCfg.StoreId == StoreId.StoreId_NewPlayerLimitGift))
			{
				return true;
			}
			if (IsFixStoreItem)
			{
				return false;
			}
			if (ItemCfg.GiftType == GiftType.GiftType_BackFlow)
			{
				if (GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_BackFlow) == null)
				{
					return false;
				}
				return true;
			}
			if (!string.IsNullOrEmpty(ItemCfg.ShowEndTime))
			{
				return ItemCfg.ShowEndDateTime != DateTime.MaxValue;
			}
			return false;
		}
	}

	public int BoughtCount
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.itemfix._0024Zib();
			}
			if (StoreItem != null)
			{
				return StoreItem.BoughtNum;
			}
			return 0;
		}
	}

	public string Name
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ConfigDataUtils._0024Shb(ItemGold.itemfix.Cfg.NameStrKey);
			}
			return ConfigDataUtils._0024Shb(ItemCfg.NameStrKey);
		}
	}

	public double Price
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.price;
			}
			return ItemCfg.Price;
		}
	}

	public string Icon
	{
		get
		{
			if (IsFixStoreItem)
			{
				return UIUtility.GetItemIcon(ItemGold.info.ItemId, ItemGold.info.ItemType);
			}
			return ItemCfg.BigAdvertisingImage;
		}
	}

	public StoreItemRefreshType RefreshType
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.refreshType;
			}
			return ItemCfg.StoreItemRefreshType;
		}
	}

	public int RefreshParam
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.resetParam;
			}
			return ItemCfg.StoreItemRefreshParam;
		}
	}

	public int MaxCount
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.maxtimes;
			}
			return ItemCfg.Count;
		}
	}

	public bool CanBuy
	{
		get
		{
			DateTime currServerTime = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GetCurrServerTime();
			if (StartSaleTime > currServerTime)
			{
				return false;
			}
			if (EndSaleTime > currServerTime)
			{
				if (IsFixStoreItem)
				{
					if (ItemGold.sellout)
					{
						return false;
					}
				}
				else
				{
					ConfigDataGiftStoreItemInfo p = null;
					GiftStoreItem p2 = null;
					if (StoreGiftWareItem.IsGiftItemSellOut(StoreItem, ItemCfg, ref p, ref p2))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
	}

	public bool SellOut
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.sellout;
			}
			ConfigDataGiftStoreItemInfo p = null;
			GiftStoreItem p2 = null;
			return StoreGiftWareItem.IsGiftItemSellOut(StoreItem, ItemCfg, ref p, ref p2);
		}
	}

	public int Sort
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.itemfix.Cfg.UISort;
			}
			return ItemCfg.Sort;
		}
	}

	public int PlayerBuyMinLevel
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.itemfix.Cfg.PlayerBuyMinLevel;
			}
			return ItemCfg.PlayerBuyMinLevel;
		}
	}

	public bool IsLevelGift
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.IsLevelGift;
			}
			return ItemCfg.StoreId == StoreId.StoreId_LevelGift;
		}
	}

	public bool IsNewPlayerLimitGift
	{
		get
		{
			if (IsFixStoreItem)
			{
				return ItemGold.IsNewPlayerLimitGiftFree;
			}
			return ItemCfg.StoreId == StoreId.StoreId_NewPlayerLimitGift;
		}
	}
}
