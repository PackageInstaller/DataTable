using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XiyouShopItemType
{
	[OriginalName("XiyouShopItemType_None")]
	XiyouShopItemType_None,
	[OriginalName("XiyouShopItemType_CardPack")]
	XiyouShopItemType_CardPack,
	[OriginalName("XiyouShopItemType_Relic")]
	XiyouShopItemType_Relic,
	[OriginalName("XiyouShopItemType_CustomizeCard")]
	XiyouShopItemType_CustomizeCard,
	[OriginalName("XiyouShopItemType_RemoveCard")]
	XiyouShopItemType_RemoveCard
}
