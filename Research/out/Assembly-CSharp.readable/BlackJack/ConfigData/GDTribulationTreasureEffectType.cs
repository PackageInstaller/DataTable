using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum GDTribulationTreasureEffectType
{
	[OriginalName("GDTribulationTreasureEffectType_Unknow")]
	GDTribulationTreasureEffectType_Unknow,
	[OriginalName("GDTribulationTreasureEffectType_Buffer")]
	GDTribulationTreasureEffectType_Buffer,
	[OriginalName("GDTribulationTreasureEffectType_Assist")]
	GDTribulationTreasureEffectType_Assist,
	[OriginalName("GDTribulationTreasureEffectType_Skill")]
	GDTribulationTreasureEffectType_Skill
}
