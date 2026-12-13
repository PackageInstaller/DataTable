using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public struct StoreExchangeItemData2
{
	public int index;

	public bool useItem;

	public ItemInfo goodsItemInfo;

	public List<ItemInfo> materialItemInfos;

	public int currentExchangeTimes;

	public int maxLimitExchangeTimes;

	public StoreItemRefreshType refreshType;

	public StoreItemUnlockType lockedType;

	public int lockParam1;

	public int lockLevel;

	public bool isUnlock;

	public bool satisfy;

	public FixedStoreItem itemfix;

	public bool sellout
	{
		get
		{
			if (itemfix != null)
			{
				return itemfix._0024THb();
			}
			return false;
		}
	}
}
