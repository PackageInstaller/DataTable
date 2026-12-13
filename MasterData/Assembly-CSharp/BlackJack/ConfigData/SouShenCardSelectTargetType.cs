using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenCardSelectTargetType
{
	[OriginalName("SouShenCardSelectTargetType_NoTarget")]
	SouShenCardSelectTargetType_NoTarget,
	[OriginalName("SouShenCardSelectTargetType_OnlySouShenActor")]
	SouShenCardSelectTargetType_OnlySouShenActor,
	[OriginalName("SouShenCardSelectTargetType_OnlyRefiner")]
	SouShenCardSelectTargetType_OnlyRefiner,
	[OriginalName("SouShenCardSelectTargetType_OnlyActorSummonedByMonsterCard")]
	SouShenCardSelectTargetType_OnlyActorSummonedByMonsterCard
}
