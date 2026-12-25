using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenCardEffectSelectType
{
	[OriginalName("SouShenCardEffectSelectType_None")]
	SouShenCardEffectSelectType_None,
	[OriginalName("SouShenCardEffectSelectType_MaxPhysicAttackEnemy")]
	SouShenCardEffectSelectType_MaxPhysicAttackEnemy,
	[OriginalName("SouShenCardEffectSelectType_MaxMagicAttackEnemy")]
	SouShenCardEffectSelectType_MaxMagicAttackEnemy,
	[OriginalName("SouShenCardEffectSelectType_MaxAttackEnemy")]
	SouShenCardEffectSelectType_MaxAttackEnemy,
	[OriginalName("SouShenCardEffectSelectType_MinHpEnemy")]
	SouShenCardEffectSelectType_MinHpEnemy,
	[OriginalName("SouShenCardEffectSelectType_MaxHpEnemy")]
	SouShenCardEffectSelectType_MaxHpEnemy,
	[OriginalName("SouShenCardEffectSelectType_MinHpPercentEnemy")]
	SouShenCardEffectSelectType_MinHpPercentEnemy,
	[OriginalName("SouShenCardEffectSelectType_MaxHpPercentEnemy")]
	SouShenCardEffectSelectType_MaxHpPercentEnemy,
	[OriginalName("SouShenCardEffectSelectType_MoreTargetCount")]
	SouShenCardEffectSelectType_MoreTargetCount,
	[OriginalName("SouShenCardEffectSelectType_SuitablePlayCharacterPos")]
	SouShenCardEffectSelectType_SuitablePlayCharacterPos
}
