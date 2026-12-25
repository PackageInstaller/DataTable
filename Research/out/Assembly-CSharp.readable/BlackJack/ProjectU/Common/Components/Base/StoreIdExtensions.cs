using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public static class StoreIdExtensions
{
	public static GameFunctionType? _0024wuB(this StoreId p1)
	{
		GameFunctionType? result = null;
		if (StoreId.StoreId_SnowPrestigeShop == p1)
		{
			result = GameFunctionType.GameFunctionType_SnowPrestigeShop;
		}
		else if (StoreId.StoreId_PlainPrestigeShop == p1)
		{
			result = GameFunctionType.GameFunctionType_PlainPrestigeShop;
		}
		else if (StoreId.StoreId_BorderPrestigeShop == p1)
		{
			result = GameFunctionType.GameFunctionType_BorderPrestigeShop;
		}
		else if (StoreId.StoreId_HomeStore == p1)
		{
			result = GameFunctionType.GameFunctionType_HomeStore;
		}
		else if (StoreId.StoreId_HomeJournalStore == p1)
		{
			result = GameFunctionType.GameFunctionType_HomeStore;
		}
		return result;
	}
}
