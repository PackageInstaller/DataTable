using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum HomeBuildingFuncType
{
	[OriginalName("HomeBuildingFuncType_None")]
	HomeBuildingFuncType_None,
	[OriginalName("HomeBuildingFuncType_Regret")]
	HomeBuildingFuncType_Regret,
	[OriginalName("HomeBuildingFuncType_Mountain")]
	HomeBuildingFuncType_Mountain,
	[OriginalName("HomeBuildingFuncType_SecretsDailySweep")]
	HomeBuildingFuncType_SecretsDailySweep,
	[OriginalName("HomeBuildingFuncType_DelegateMission")]
	HomeBuildingFuncType_DelegateMission,
	[OriginalName("HomeBuildingFuncType_Prestige")]
	HomeBuildingFuncType_Prestige,
	[OriginalName("HomeBuildingFuncType_AddFoodRecipes")]
	HomeBuildingFuncType_AddFoodRecipes,
	[OriginalName("HomeBuildingFuncType_UnlockCookingSeasoning")]
	HomeBuildingFuncType_UnlockCookingSeasoning,
	[OriginalName("HomeBuildingFuncType_UnlockAutoFood")]
	HomeBuildingFuncType_UnlockAutoFood,
	[OriginalName("HomeBuildingFuncType_OldWorldCoin2")]
	HomeBuildingFuncType_OldWorldCoin2,
	[OriginalName("HomeBuildingFuncType_EnergyBoxIncMaxLimit")]
	HomeBuildingFuncType_EnergyBoxIncMaxLimit
}
