using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SpecialCollectionItemType
{
	[OriginalName("SpecialCollectionItemType_None")]
	SpecialCollectionItemType_None,
	[OriginalName("SpecialCollectionItemType_HeadFrame")]
	SpecialCollectionItemType_HeadFrame,
	[OriginalName("SpecialCollectionItemType_Nameplate")]
	SpecialCollectionItemType_Nameplate,
	[OriginalName("SpecialCollectionItemType_Pet")]
	SpecialCollectionItemType_Pet,
	[OriginalName("SpecialCollectionItemType_EnchantmentScroll")]
	SpecialCollectionItemType_EnchantmentScroll
}
