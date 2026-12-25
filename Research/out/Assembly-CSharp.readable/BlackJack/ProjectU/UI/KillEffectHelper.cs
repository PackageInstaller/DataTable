using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public static class KillEffectHelper
{
	public static bool IsStoreOpen(this ConfigDataCharacterKillEffectInfo p1)
	{
		foreach (GiftInfo sellInGiftInfo in p1.SellInGiftInfos)
		{
			if (WindowJump.IsStoreOpen(sellInGiftInfo.GiftStoreId, p2: false, sellInGiftInfo.GiftItemId))
			{
				return true;
			}
		}
		return false;
	}

	public static GiftInfo FirstJumpStoreInfo(this ConfigDataCharacterKillEffectInfo p1)
	{
		foreach (GiftInfo sellInGiftInfo in p1.SellInGiftInfos)
		{
			if (WindowJump.IsStoreOpen(sellInGiftInfo.GiftStoreId, p2: false, sellInGiftInfo.GiftItemId))
			{
				return sellInGiftInfo;
			}
		}
		return null;
	}
}
