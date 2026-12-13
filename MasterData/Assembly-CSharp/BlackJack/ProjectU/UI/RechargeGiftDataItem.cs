using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class RechargeGiftDataItem : IRechargeDataItem
{
	public ConfigDataGiftStoreItemInfo Cfg;

	public GiftStoreItem storeitem;

	public double Price => Cfg.Price;

	public string CommodityID => Cfg.CommodityID;

	public string RegisterID => Cfg.GoodsRegisterId;

	public string Icon => Cfg.BigAdvertisingImage;

	public int GotCrystalNums
	{
		get
		{
			if (Cfg.Reward.Count <= 0)
			{
				return 0;
			}
			return Cfg.Reward.get_Item(0).Count;
		}
	}

	public int FreeCrystalNums
	{
		get
		{
			if (Cfg.Reward.Count <= 1)
			{
				return 0;
			}
			return Cfg.Reward.get_Item(1).Count;
		}
	}

	public int FirstCrystalNums => -1;

	public int ID => Cfg.ID;
}
