using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public static class KillEffectHelper
{
	public static bool IsStoreOpen(this ConfigDataCharacterKillEffectInfo _1)
	{
		foreach (GiftInfo sellInGiftInfo in _1.SellInGiftInfos)
		{
			if (WindowJump.IsStoreOpen(sellInGiftInfo.GiftStoreId, _1: false, sellInGiftInfo.GiftItemId))
			{
				return true;
			}
		}
		return false;
	}

	public static GiftInfo FirstJumpStoreInfo(this ConfigDataCharacterKillEffectInfo _1)
	{
		foreach (GiftInfo sellInGiftInfo in _1.SellInGiftInfos)
		{
			if (WindowJump.IsStoreOpen(sellInGiftInfo.GiftStoreId, _1: false, sellInGiftInfo.GiftItemId))
			{
				return sellInGiftInfo;
			}
		}
		return null;
	}
}
