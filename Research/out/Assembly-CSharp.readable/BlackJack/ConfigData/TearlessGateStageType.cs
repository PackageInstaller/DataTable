using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TearlessGateStageType
{
	[OriginalName("TearlessGateStageType_None")]
	TearlessGateStageType_None,
	[OriginalName("TearlessGateStageType_EnterLayer")]
	TearlessGateStageType_EnterLayer,
	[OriginalName("TearlessGateStageType_RevealGrid")]
	TearlessGateStageType_RevealGrid,
	[OriginalName("TearlessGateStageType_UseItemBefore")]
	TearlessGateStageType_UseItemBefore,
	[OriginalName("TearlessGateStageType_DamageBefore")]
	TearlessGateStageType_DamageBefore,
	[OriginalName("TearlessGateStageType_DamageAfter")]
	TearlessGateStageType_DamageAfter,
	[OriginalName("TearlessGateStageType_MonsterSelfDead")]
	TearlessGateStageType_MonsterSelfDead,
	[OriginalName("TearlessGateStageType_MonsterDead")]
	TearlessGateStageType_MonsterDead,
	[OriginalName("TearlessGateStageType_MonsterDeadAfter")]
	TearlessGateStageType_MonsterDeadAfter,
	[OriginalName("TearlessGateStageType_UseItemAfter")]
	TearlessGateStageType_UseItemAfter,
	[OriginalName("TearlessGateStageType_UseFaBaoItemBefore")]
	TearlessGateStageType_UseFaBaoItemBefore,
	[OriginalName("TearlessGateStageType_UseFaBaoItemAfter")]
	TearlessGateStageType_UseFaBaoItemAfter,
	[OriginalName("TearlessGateStageType_MonsterOnDamageAfter")]
	TearlessGateStageType_MonsterOnDamageAfter,
	[OriginalName("TearlessGateStageType_BuyStoreItem")]
	TearlessGateStageType_BuyStoreItem,
	[OriginalName("TearlessGateStageType_EndLayer")]
	TearlessGateStageType_EndLayer,
	[OriginalName("TearlessGateStageType_PerfectExploration")]
	TearlessGateStageType_PerfectExploration
}
