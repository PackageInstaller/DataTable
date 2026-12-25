using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HomeSceneGiftRefreshType
{
	[OriginalName("HomeSceneGiftRefreshType_NoGift")]
	HomeSceneGiftRefreshType_NoGift,
	[OriginalName("HomeSceneGiftRefreshType_Fix")]
	HomeSceneGiftRefreshType_Fix,
	[OriginalName("HomeSceneGiftRefreshType_Rand")]
	HomeSceneGiftRefreshType_Rand
}
