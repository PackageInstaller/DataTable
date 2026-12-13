using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TalismanBattleEffectCoefType
{
	[OriginalName("TalismanBattleEffectCoefType_Unknow")]
	TalismanBattleEffectCoefType_Unknow,
	[OriginalName("TalismanBattleEffectCoefType_FormationCareer")]
	TalismanBattleEffectCoefType_FormationCareer,
	[OriginalName("TalismanBattleEffectCoefType_TargetDistance")]
	TalismanBattleEffectCoefType_TargetDistance,
	[OriginalName("TalismanBattleEffectCoefType_ActorTakeDamageCount")]
	TalismanBattleEffectCoefType_ActorTakeDamageCount,
	[OriginalName("TalismanBattleEffectCoefType_NearbyActorCount")]
	TalismanBattleEffectCoefType_NearbyActorCount
}
