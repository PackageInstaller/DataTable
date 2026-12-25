using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public interface IStore
{
	bool HasValidGoods(int p1, ref string p2);

	StoreId GetStoreID();

	int GoodsCount();
}
