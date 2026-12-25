using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HomeBuildingType
{
	[OriginalName("HomeBuildingType_None")]
	HomeBuildingType_None,
	[OriginalName("HomeBuildingType_FlowerPool")]
	HomeBuildingType_FlowerPool,
	[OriginalName("HomeBuildingType_Plant")]
	HomeBuildingType_Plant,
	[OriginalName("HomeBuildingType_Cook")]
	HomeBuildingType_Cook,
	[OriginalName("HomeBuildingType_WareHouse")]
	HomeBuildingType_WareHouse,
	[OriginalName("HomeBuildingType_Store")]
	HomeBuildingType_Store,
	[OriginalName("HomeBuildingType_Regret")]
	HomeBuildingType_Regret,
	[OriginalName("HomeBuildingType_SecretsDailySweep")]
	HomeBuildingType_SecretsDailySweep,
	[OriginalName("HomeBuildingType_DelegateMission")]
	HomeBuildingType_DelegateMission,
	[OriginalName("HomeBuildingType_Prestige")]
	HomeBuildingType_Prestige,
	[OriginalName("HomeBuildingType_Mountain")]
	HomeBuildingType_Mountain,
	[OriginalName("HomeBuildingType_Travel")]
	HomeBuildingType_Travel,
	[OriginalName("HomeBuildingType_MusicGame")]
	HomeBuildingType_MusicGame,
	[OriginalName("HomeBuildingType_MusicChange")]
	HomeBuildingType_MusicChange
}
