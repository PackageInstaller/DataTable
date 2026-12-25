using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenBufType
{
	[OriginalName("SouShenBufType_None")]
	SouShenBufType_None,
	[OriginalName("SouShenBufType_NumericalFix")]
	SouShenBufType_NumericalFix,
	[OriginalName("SouShenBufType_TriggerEffect")]
	SouShenBufType_TriggerEffect,
	[OriginalName("SouShenBufType_AttachCardBufToSelf")]
	SouShenBufType_AttachCardBufToSelf,
	[OriginalName("SouShenBufType_DamageToOpponentMRWithMonsterCardMaxHP")]
	SouShenBufType_DamageToOpponentMRWithMonsterCardMaxHP,
	[OriginalName("SouShenBufType_DamageToOpponentWithMRBeDamaged")]
	SouShenBufType_DamageToOpponentWithMRBeDamaged,
	[OriginalName("SouShenBufType_CopyOpponentPlayedCardIntoHand")]
	SouShenBufType_CopyOpponentPlayedCardIntoHand,
	[OriginalName("SouShenBufType_CounterCard")]
	SouShenBufType_CounterCard,
	[OriginalName("SouShenBufType_GetEmptyManaCrystal")]
	SouShenBufType_GetEmptyManaCrystal,
	[OriginalName("SouShenBufType_PutRandomCardToHandBySamePlayCardCostAndSetCost")]
	SouShenBufType_PutRandomCardToHandBySamePlayCardCostAndSetCost,
	[OriginalName("SouShenBufType_DrawCardWhenFriendlyActorDoubleOrChaseAttack")]
	SouShenBufType_DrawCardWhenFriendlyActorDoubleOrChaseAttack,
	[OriginalName("SouShenBufType_FixSelfCardCost")]
	SouShenBufType_FixSelfCardCost,
	[OriginalName("SouShenBufType_Deathrattle")]
	SouShenBufType_Deathrattle,
	[OriginalName("SouShenBufType_AttachBufToCardOrTrigger")]
	SouShenBufType_AttachBufToCardOrTrigger,
	[OriginalName("SouShenBufType_AccumCardCostFix")]
	SouShenBufType_AccumCardCostFix
}
