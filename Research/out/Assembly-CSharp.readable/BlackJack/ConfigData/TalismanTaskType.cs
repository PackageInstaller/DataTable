using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TalismanTaskType
{
	[OriginalName("TalismanTaskType_Unknow")]
	TalismanTaskType_Unknow,
	[OriginalName("TalismanTaskType_KillCount")]
	TalismanTaskType_KillCount,
	[OriginalName("TalismanTaskType_LingMaiIncreaseCount")]
	TalismanTaskType_LingMaiIncreaseCount,
	[OriginalName("TalismanTaskType_ActorActionEndWithoutMoveCount")]
	TalismanTaskType_ActorActionEndWithoutMoveCount,
	[OriginalName("TalismanTaskType_ActorMoveDistanceCount")]
	TalismanTaskType_ActorMoveDistanceCount,
	[OriginalName("TalismanTaskType_CastSkillGroupCount")]
	TalismanTaskType_CastSkillGroupCount,
	[OriginalName("TalismanTaskType_LingMaiGuanZhuCompare")]
	TalismanTaskType_LingMaiGuanZhuCompare,
	[OriginalName("TalismanTaskType_DamageFlagCount")]
	TalismanTaskType_DamageFlagCount
}
