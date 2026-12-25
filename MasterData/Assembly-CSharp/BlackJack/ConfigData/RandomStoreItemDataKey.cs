namespace BlackJack.ConfigData;

public class RandomStoreItemDataKey
{
	public int StoreId { get; set; }

	public int LevelZoneId { get; set; }

	public RandomStoreItemDataKey(int p1, int p2)
	{
		StoreId = p1;
		LevelZoneId = p2;
	}

	public override int GetHashCode()
	{
		return (StoreId << 24) | LevelZoneId;
	}

	public override bool Equals(object p1)
	{
		RandomStoreItemDataKey randomStoreItemDataKey = p1 as RandomStoreItemDataKey;
		if (StoreId == randomStoreItemDataKey.StoreId && LevelZoneId == randomStoreItemDataKey.LevelZoneId)
		{
			return true;
		}
		return false;
	}
}
