namespace BlackJack.ProjectU.UI;

public interface IRechargeDataItem
{
	double Price { get; }

	string CommodityID { get; }

	string RegisterID { get; }

	string Icon { get; }

	int GotCrystalNums { get; }

	int FreeCrystalNums { get; }

	int FirstCrystalNums { get; }

	int ID { get; }
}
