using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class ItemExchangeInfoEqualComparer : IEqualityComparer<ItemExchangeInfo>
{
	public bool Equals(ItemExchangeInfo _1, ItemExchangeInfo _1)
	{
		if (_1 == null || _1 == null)
		{
			return false;
		}
		if (_1.ItemType == _1.ItemType)
		{
			return _1.ItemId == _1.ItemId;
		}
		return false;
	}

	public int GetHashCode(ItemExchangeInfo _1)
	{
		return $"{_1.ItemType}{_1.ItemId}".GetHashCode();
	}
}
