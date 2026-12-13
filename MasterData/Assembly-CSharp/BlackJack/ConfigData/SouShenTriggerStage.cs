using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenTriggerStage
{
	[OriginalName("SouShenTriggerStage_None")]
	SouShenTriggerStage_None,
	[OriginalName("SouShenTriggerStage_TurnStart")]
	SouShenTriggerStage_TurnStart,
	[OriginalName("SouShenTriggerStage_TurnEnd")]
	SouShenTriggerStage_TurnEnd,
	[OriginalName("SouShenTriggerStage_SummonActor")]
	SouShenTriggerStage_SummonActor,
	[OriginalName("SouShenTriggerStage_TurnCycleStart")]
	SouShenTriggerStage_TurnCycleStart,
	[OriginalName("SouShenTriggerStage_TurnCycleEnd")]
	SouShenTriggerStage_TurnCycleEnd,
	[OriginalName("SouShenTriggerStage_AfterPlayCard")]
	SouShenTriggerStage_AfterPlayCard,
	[OriginalName("SouShenTriggerStage_AfterHeal")]
	SouShenTriggerStage_AfterHeal,
	[OriginalName("SouShenTriggerStage_AfterCastSkill")]
	SouShenTriggerStage_AfterCastSkill,
	[OriginalName("SouShenTriggerStage_AfterMonsterRefinerBeHit")]
	SouShenTriggerStage_AfterMonsterRefinerBeHit,
	[OriginalName("SouShenTriggerStage_OnActorDie")]
	SouShenTriggerStage_OnActorDie,
	[OriginalName("SouShenTriggerStage_All")]
	SouShenTriggerStage_All,
	[OriginalName("SouShenTriggerStage_PlayLastHandCard")]
	SouShenTriggerStage_PlayLastHandCard,
	[OriginalName("SouShenTriggerStage_DrawCardFromLibs")]
	SouShenTriggerStage_DrawCardFromLibs,
	[OriginalName("SouShenTriggerStage_SaveTheBestForLast")]
	SouShenTriggerStage_SaveTheBestForLast,
	[OriginalName("SouShenTriggerStage_GetHandCard")]
	SouShenTriggerStage_GetHandCard,
	[OriginalName("SouShenTriggerStage_Milling")]
	SouShenTriggerStage_Milling,
	[OriginalName("SouShenTriggerStage_AfterPlaySelfCard")]
	SouShenTriggerStage_AfterPlaySelfCard,
	[OriginalName("SouShenTriggerStage_BeAttacked")]
	SouShenTriggerStage_BeAttacked,
	[OriginalName("SouShenTriggerStage_BufOwnerDead")]
	SouShenTriggerStage_BufOwnerDead,
	[OriginalName("SouShenTriggerStage_MonsterRefinerBeAttacked")]
	SouShenTriggerStage_MonsterRefinerBeAttacked
}
