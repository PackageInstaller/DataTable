using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class RechargeDataItem : IRechargeDataItem
{
	public ConfigDataRechargeStoreItemInfo Cfg;

	public double Price => Cfg.Price;

	public string CommodityID => Cfg.CommodityID;

	public string RegisterID => Cfg.GoodsRegisterId;

	public string Icon => Cfg.Icon;

	public int GotCrystalNums => Cfg.GotCrystalNums;

	public int FreeCrystalNums => Cfg.RepeatlyBoughtReward;

	public int FirstCrystalNums => Cfg.FirstBoughtReward;

	public int ID => Cfg.ID;
}
