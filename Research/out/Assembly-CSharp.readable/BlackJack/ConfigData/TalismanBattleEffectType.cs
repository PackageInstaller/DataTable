using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TalismanBattleEffectType
{
	[OriginalName("TalismanBattleEffectType_Unknow")]
	TalismanBattleEffectType_Unknow,
	[OriginalName("TalismanBattleEffectType_BaseAddDamageRate")]
	TalismanBattleEffectType_BaseAddDamageRate,
	[OriginalName("TalismanBattleEffectType_SingleAddDamageRate")]
	TalismanBattleEffectType_SingleAddDamageRate,
	[OriginalName("TalismanBattleEffectType_NextAddDamageRate")]
	TalismanBattleEffectType_NextAddDamageRate,
	[OriginalName("TalismanBattleEffectType_AttachBuf")]
	TalismanBattleEffectType_AttachBuf,
	[OriginalName("TalismanBattleEffectType_NextTurnBaseAddDamageRate")]
	TalismanBattleEffectType_NextTurnBaseAddDamageRate,
	[OriginalName("TalismanBattleEffectType_AddDamageCount")]
	TalismanBattleEffectType_AddDamageCount,
	[OriginalName("TalismanBattleEffectType_SetDamageRate")]
	TalismanBattleEffectType_SetDamageRate,
	[OriginalName("TalismanBattleEffectType_ChangeActorAndSkillSign")]
	TalismanBattleEffectType_ChangeActorAndSkillSign,
	[OriginalName("TalismanBattleEffectType_InheritModifyDamageRate")]
	TalismanBattleEffectType_InheritModifyDamageRate,
	[OriginalName("TalismanBattleEffectType_SkipAddDamageRate")]
	TalismanBattleEffectType_SkipAddDamageRate,
	[OriginalName("TalismanBattleEffectType_NextTurnInitAddDamageRate")]
	TalismanBattleEffectType_NextTurnInitAddDamageRate,
	[OriginalName("TalismanBattleEffectType_MaxDamageRate")]
	TalismanBattleEffectType_MaxDamageRate,
	[OriginalName("TalismanBattleEffectType_NextGenderAddDamageRate")]
	TalismanBattleEffectType_NextGenderAddDamageRate
}
