using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public class NewPlayerGiftUtility
{
	public static ILBOperationalActivityBase GetNewPlayerGiftActivityInfo()
	{
		return GameStaticVar.gamePlayer._0024TYD(OperationalActivityType.OperationalActivityType_PlayerLevelUp)?.FirstOrDefault((ILBOperationalActivityBase iLBOperationalActivityBase) => iLBOperationalActivityBase._0024QIe().ActivityClientType == OperationalActivityType.OperationalActivityType_PlayerLevelUp);
	}

	public static int SortForNewPlayerLimitGift(GiftWareItemData _1, GiftWareItemData _1)
	{
		if (_1.SellOut ^ _1.SellOut)
		{
			if (!_1.SellOut)
			{
				return -1;
			}
			return 1;
		}
		if (_1.CanBuy ^ _1.CanBuy)
		{
			if (!_1.CanBuy)
			{
				return 1;
			}
			return -1;
		}
		int playerBuyMinLevel = _1.PlayerBuyMinLevel;
		int playerBuyMinLevel2 = _1.PlayerBuyMinLevel;
		if (playerBuyMinLevel != playerBuyMinLevel2)
		{
			return playerBuyMinLevel.CompareTo(playerBuyMinLevel2);
		}
		int sort = _1.Sort;
		int sort2 = _1.Sort;
		if (sort != sort2)
		{
			return sort.CompareTo(sort2);
		}
		int num = (_1.IsFixStoreItem ? _1.ItemGold.itemfix.Cfg.ID : _1.ItemCfg.ID);
		int value = (_1.IsFixStoreItem ? _1.ItemGold.itemfix.Cfg.ID : _1.ItemCfg.ID);
		return num.CompareTo(value);
	}
}
