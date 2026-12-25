using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XiyouRewardType
{
	[OriginalName("XiyouRewardType_None")]
	XiyouRewardType_None,
	[OriginalName("XiyouRewardType_Gold")]
	XiyouRewardType_Gold,
	[OriginalName("XiyouRewardType_CardPack")]
	XiyouRewardType_CardPack,
	[OriginalName("XiyouRewardType_Relic")]
	XiyouRewardType_Relic,
	[OriginalName("XiyouRewardType_RelicChest")]
	XiyouRewardType_RelicChest,
	[OriginalName("XiyouRewardType_PackCoin")]
	XiyouRewardType_PackCoin
}
