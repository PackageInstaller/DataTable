using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TalismanEffectConditionType
{
	[OriginalName("TalismanEffectConditionType_Unknow")]
	TalismanEffectConditionType_Unknow,
	[OriginalName("TalismanEffectConditionType_FormationSameSign")]
	TalismanEffectConditionType_FormationSameSign,
	[OriginalName("TalismanEffectConditionType_FormationCareerCount")]
	TalismanEffectConditionType_FormationCareerCount,
	[OriginalName("TalismanEffectConditionType_FormationCareerTypeCompare")]
	TalismanEffectConditionType_FormationCareerTypeCompare
}
