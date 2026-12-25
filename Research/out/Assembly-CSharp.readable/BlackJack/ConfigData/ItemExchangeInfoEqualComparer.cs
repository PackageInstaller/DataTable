using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class ItemExchangeInfoEqualComparer : IEqualityComparer<ItemExchangeInfo>
{
	public bool Equals(ItemExchangeInfo p1, ItemExchangeInfo p2)
	{
		if (p1 == null || p2 == null)
		{
			return false;
		}
		if (p1.ItemType == p2.ItemType)
		{
			return p1.ItemId == p2.ItemId;
		}
		return false;
	}

	public int GetHashCode(ItemExchangeInfo p1)
	{
		return $"{p1.ItemType}{p1.ItemId}".GetHashCode();
	}
}
