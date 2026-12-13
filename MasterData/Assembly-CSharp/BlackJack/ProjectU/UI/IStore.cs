using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public interface IStore
{
	bool HasValidGoods(int _1, ref string _1);

	StoreId GetStoreID();

	int GoodsCount();
}
