using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HomeCookingSeasoningType
{
	[OriginalName("HomeCookingSeasoningType_NONE")]
	HomeCookingSeasoningType_NONE,
	[OriginalName("HomeCookingSeasoningType_RockSalt")]
	HomeCookingSeasoningType_RockSalt,
	[OriginalName("HomeCookingSeasoningType_Chili")]
	HomeCookingSeasoningType_Chili,
	[OriginalName("HomeCookingSeasoningType_SyrupSuger")]
	HomeCookingSeasoningType_SyrupSuger,
	[OriginalName("HomeCookingSeasoningType_MatureVinegar")]
	HomeCookingSeasoningType_MatureVinegar
}
