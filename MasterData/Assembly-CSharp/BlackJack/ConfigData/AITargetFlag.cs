using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum AITargetFlag
{
	[OriginalName("AITargetFlag_None")]
	AITargetFlag_None,
	[OriginalName("AITargetFlag_AttackFlyAndQingKung")]
	AITargetFlag_AttackFlyAndQingKung,
	[OriginalName("AITargetFlag_AttackFly")]
	AITargetFlag_AttackFly,
	[OriginalName("AITargetFlag_FirstHpMax")]
	AITargetFlag_FirstHpMax,
	[OriginalName("AITargetFlag_FirstHpMix")]
	AITargetFlag_FirstHpMix,
	[OriginalName("AITargetFlag_FirstDamageHighest")]
	AITargetFlag_FirstDamageHighest,
	[OriginalName("AITargetFlag_FirstFurthest")]
	AITargetFlag_FirstFurthest,
	[OriginalName("AITargetFlag_FirstNearest")]
	AITargetFlag_FirstNearest,
	[OriginalName("AITargetFlag_FirstHpValueMax")]
	AITargetFlag_FirstHpValueMax,
	[OriginalName("AITargetFlag_FirstHpValueMin")]
	AITargetFlag_FirstHpValueMin,
	[OriginalName("AITargetFlag_FirstDebuffNumMax")]
	AITargetFlag_FirstDebuffNumMax,
	[OriginalName("AITargetFlag_FirstAttackHighest")]
	AITargetFlag_FirstAttackHighest,
	[OriginalName("AITargetFlag_FirstSpiritHighest")]
	AITargetFlag_FirstSpiritHighest,
	[OriginalName("AITargetFlag_FirstAttackAndSpiritHighest")]
	AITargetFlag_FirstAttackAndSpiritHighest
}
