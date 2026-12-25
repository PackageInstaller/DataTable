using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BagType
{
	[OriginalName("BagType_None")]
	BagType_None,
	[OriginalName("BagType_CharacterFragment")]
	BagType_CharacterFragment,
	[OriginalName("BagType_Item")]
	BagType_Item,
	[OriginalName("BagType_EnchantmentScroll")]
	BagType_EnchantmentScroll,
	[OriginalName("BagType_Soul")]
	BagType_Soul,
	[OriginalName("BagType_Special")]
	BagType_Special
}
