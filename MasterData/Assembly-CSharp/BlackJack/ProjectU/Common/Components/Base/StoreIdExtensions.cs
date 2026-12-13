using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public static class StoreIdExtensions
{
	public static GameFunctionType? _0024SSB(this StoreId _1)
	{
		GameFunctionType? result = null;
		if (StoreId.StoreId_SnowPrestigeShop == _1)
		{
			result = GameFunctionType.GameFunctionType_SnowPrestigeShop;
		}
		else if (StoreId.StoreId_PlainPrestigeShop == _1)
		{
			result = GameFunctionType.GameFunctionType_PlainPrestigeShop;
		}
		else if (StoreId.StoreId_BorderPrestigeShop == _1)
		{
			result = GameFunctionType.GameFunctionType_BorderPrestigeShop;
		}
		else if (StoreId.StoreId_HomeStore == _1)
		{
			result = GameFunctionType.GameFunctionType_HomeStore;
		}
		else if (StoreId.StoreId_HomeJournalStore == _1)
		{
			result = GameFunctionType.GameFunctionType_HomeStore;
		}
		return result;
	}
}
