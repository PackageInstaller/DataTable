using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenEffectType
{
	[OriginalName("SouShenEffectType_None")]
	SouShenEffectType_None = 0,
	[OriginalName("SouShenEffectType_AttachActorBuf")]
	SouShenEffectType_AttachActorBuf = 1,
	[OriginalName("SouShenEffectType_RandomCardCostFix")]
	SouShenEffectType_RandomCardCostFix = 2,
	[OriginalName("SouShenEffectType_DrawCard")]
	SouShenEffectType_DrawCard = 3,
	[OriginalName("SouShenEffectType_SpecifyDrawCard")]
	SouShenEffectType_SpecifyDrawCard = 4,
	[OriginalName("SouShenEffectType_PutCardIntoHand")]
	SouShenEffectType_PutCardIntoHand = 5,
	[OriginalName("SouShenEffectType_CastSkill")]
	SouShenEffectType_CastSkill = 6,
	[OriginalName("SouShenEffectType_AttachCardBuf")]
	SouShenEffectType_AttachCardBuf = 7,
	[OriginalName("SouShenEffectType_AddManaPoint")]
	SouShenEffectType_AddManaPoint = 8,
	[OriginalName("SouShenEffectType_MonsterPouch")]
	SouShenEffectType_MonsterPouch = 9,
	[OriginalName("SouShenEffectType_MinionDissuade")]
	SouShenEffectType_MinionDissuade = 10,
	[OriginalName("SouShenEffectType_GainCardBySkillKillNum")]
	SouShenEffectType_GainCardBySkillKillNum = 13,
	[OriginalName("SouShenEffectType_CopyActorWithCost")]
	SouShenEffectType_CopyActorWithCost = 14,
	[OriginalName("SouShenEffectType_RandomCopyCardFromDeck")]
	SouShenEffectType_RandomCopyCardFromDeck = 15,
	[OriginalName("SouShenEffectType_RandomCopyCardFromAll")]
	SouShenEffectType_RandomCopyCardFromAll = 16,
	[OriginalName("SouShenEffectType_RedrawAllHandCard")]
	SouShenEffectType_RedrawAllHandCard = 17,
	[OriginalName("SouShenEffectType_TakeOpponentHandCardByMaxCostAndPutIntoLib")]
	SouShenEffectType_TakeOpponentHandCardByMaxCostAndPutIntoLib = 18,
	[OriginalName("SouShenEffectType_PutCardIntoLib")]
	SouShenEffectType_PutCardIntoLib = 19,
	[OriginalName("SouShenEffectType_GetCardFromPool")]
	SouShenEffectType_GetCardFromPool = 20,
	[OriginalName("SouShenEffectType_DisperseMonsterTalentBuf")]
	SouShenEffectType_DisperseMonsterTalentBuf = 21,
	[OriginalName("SouShenEffectType_Discover")]
	SouShenEffectType_Discover = 22,
	[OriginalName("SouShenEffectType_AddDrawCardNum")]
	SouShenEffectType_AddDrawCardNum = 23,
	[OriginalName("SouShenEffectType_SetHandCardMax")]
	SouShenEffectType_SetHandCardMax = 24,
	[OriginalName("SouShenEffectType_SetManaPointMax")]
	SouShenEffectType_SetManaPointMax = 25,
	[OriginalName("SouShenEffectType_AttachCardBufToCharacter")]
	SouShenEffectType_AttachCardBufToCharacter = 26
}
