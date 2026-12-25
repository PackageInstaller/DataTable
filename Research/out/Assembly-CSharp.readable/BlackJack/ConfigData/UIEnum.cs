using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum UIEnum
{
	[OriginalName("UIEnum_CharacterList")]
	UIEnum_CharacterList,
	[OriginalName("UIEnum_SelectCard")]
	UIEnum_SelectCard,
	[OriginalName("UIEnum_Bag")]
	UIEnum_Bag,
	[OriginalName("UIEnum_Store")]
	UIEnum_Store,
	[OriginalName("UIEnum_Destiny")]
	UIEnum_Destiny,
	[OriginalName("UIEnum_MountainRiver")]
	UIEnum_MountainRiver
}
