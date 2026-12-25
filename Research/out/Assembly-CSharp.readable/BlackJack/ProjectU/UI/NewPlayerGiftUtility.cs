using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class NewPlayerGiftUtility
{
	public static ILBOperationalActivityBase GetNewPlayerGiftActivityInfo()
	{
		return GameStaticVar.gamePlayer._0024VZD(OperationalActivityType.OperationalActivityType_PlayerLevelUp)?.FirstOrDefault((ILBOperationalActivityBase p1) => p1._0024Fke().ActivityClientType == OperationalActivityType.OperationalActivityType_PlayerLevelUp);
	}

	public static int SortForNewPlayerLimitGift(GiftWareItemData p1, GiftWareItemData p2)
	{
		if (p1.SellOut ^ p2.SellOut)
		{
			if (!p1.SellOut)
			{
				return -1;
			}
			return 1;
		}
		if (p1.CanBuy ^ p2.CanBuy)
		{
			if (!p1.CanBuy)
			{
				return 1;
			}
			return -1;
		}
		int playerBuyMinLevel = p1.PlayerBuyMinLevel;
		int playerBuyMinLevel2 = p2.PlayerBuyMinLevel;
		if (playerBuyMinLevel != playerBuyMinLevel2)
		{
			return playerBuyMinLevel.CompareTo(playerBuyMinLevel2);
		}
		int sort = p1.Sort;
		int sort2 = p2.Sort;
		if (sort != sort2)
		{
			return sort.CompareTo(sort2);
		}
		int num = (p1.IsFixStoreItem ? p1.ItemGold.itemfix.Cfg.ID : p1.ItemCfg.ID);
		int value = (p2.IsFixStoreItem ? p2.ItemGold.itemfix.Cfg.ID : p2.ItemCfg.ID);
		return num.CompareTo(value);
	}
}
