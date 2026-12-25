using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class RandomStoreData
{
	public Dictionary<RandomStoreItemDataKey, List<RandomStoreItemData>> Stores = new Dictionary<RandomStoreItemDataKey, List<RandomStoreItemData>>();
}
