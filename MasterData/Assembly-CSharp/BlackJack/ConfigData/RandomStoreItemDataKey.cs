namespace BlackJack.ConfigData;

public class RandomStoreItemDataKey
{
	public int StoreId { get; set; }

	public int LevelZoneId { get; set; }

	public RandomStoreItemDataKey(int _1, int _1)
	{
		StoreId = _1;
		LevelZoneId = _1;
	}

	public override int GetHashCode()
	{
		return (StoreId << 24) | LevelZoneId;
	}

	public override bool Equals(object _1)
	{
		RandomStoreItemDataKey randomStoreItemDataKey = _1 as RandomStoreItemDataKey;
		if (StoreId == randomStoreItemDataKey.StoreId && LevelZoneId == randomStoreItemDataKey.LevelZoneId)
		{
			return true;
		}
		return false;
	}
}
