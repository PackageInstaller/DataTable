using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GlobalEventEffectType
{
	[OriginalName("GlobalEventEffectType_None")]
	GlobalEventEffectType_None,
	[OriginalName("GlobalEventEffectType_DelegateMission")]
	GlobalEventEffectType_DelegateMission,
	[OriginalName("GlobalEventEffectType_Fortuitous")]
	GlobalEventEffectType_Fortuitous,
	[OriginalName("GlobalEventEffectType_OldRegion")]
	GlobalEventEffectType_OldRegion,
	[OriginalName("GlobalEventEffectType_WorldMapZone")]
	GlobalEventEffectType_WorldMapZone,
	[OriginalName("GlobalEventEffectType_Condition")]
	GlobalEventEffectType_Condition
}
