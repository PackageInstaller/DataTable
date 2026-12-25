using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TalismanTriggerTimeType
{
	[OriginalName("TalismanTriggerTimeType_Unknow")]
	TalismanTriggerTimeType_Unknow,
	[OriginalName("TalismanTriggerTimeType_AddDamageRate")]
	TalismanTriggerTimeType_AddDamageRate,
	[OriginalName("TalismanTriggerTimeType_AddDamageRateCount")]
	TalismanTriggerTimeType_AddDamageRateCount,
	[OriginalName("TalismanTriggerTimeType_EnemyDead")]
	TalismanTriggerTimeType_EnemyDead,
	[OriginalName("TalismanTriggerTimeType_FormationConfirm")]
	TalismanTriggerTimeType_FormationConfirm,
	[OriginalName("TalismanTriggerTimeType_OnActorOnHit")]
	TalismanTriggerTimeType_OnActorOnHit,
	[OriginalName("TalismanTriggerTimeType_BatchActionEnd")]
	TalismanTriggerTimeType_BatchActionEnd,
	[OriginalName("TalismanTriggerTimeType_BeforeAddDamageRate")]
	TalismanTriggerTimeType_BeforeAddDamageRate,
	[OriginalName("TalismanTriggerTimeType_CastSkillCount")]
	TalismanTriggerTimeType_CastSkillCount,
	[OriginalName("TalismanTriggerTimeType_SingleActionEnd")]
	TalismanTriggerTimeType_SingleActionEnd
}
