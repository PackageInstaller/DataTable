using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenAchieveType
{
	[OriginalName("SouShenAchieveType_None")]
	SouShenAchieveType_None,
	[OriginalName("SouShenAchieveType_ExploreEvent")]
	SouShenAchieveType_ExploreEvent,
	[OriginalName("SouShenAchieveType_ExploreChar")]
	SouShenAchieveType_ExploreChar,
	[OriginalName("SouShenAchieveType_Collect")]
	SouShenAchieveType_Collect,
	[OriginalName("SouShenAchieveType_CardBattle")]
	SouShenAchieveType_CardBattle,
	[OriginalName("SouShenAchieveType_BossChallenge")]
	SouShenAchieveType_BossChallenge
}
