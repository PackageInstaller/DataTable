using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ActivityUIEnum
{
	[OriginalName("ActivityUIEnum_CharacterList")]
	ActivityUIEnum_CharacterList,
	[OriginalName("ActivityUIEnum_SelectCard")]
	ActivityUIEnum_SelectCard,
	[OriginalName("ActivityUIEnum_Bag")]
	ActivityUIEnum_Bag,
	[OriginalName("ActivityUIEnum_Store")]
	ActivityUIEnum_Store,
	[OriginalName("ActivityUIEnum_Destiny")]
	ActivityUIEnum_Destiny,
	[OriginalName("ActivityUIEnum_MountainRiver")]
	ActivityUIEnum_MountainRiver
}
