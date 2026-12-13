using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XiyouEffectType
{
	[OriginalName("XiyouEffectType_None")]
	XiyouEffectType_None,
	[OriginalName("XiyouEffectType_ChangeGold")]
	XiyouEffectType_ChangeGold,
	[OriginalName("XiyouEffectType_ChangePackCoin")]
	XiyouEffectType_ChangePackCoin,
	[OriginalName("XiyouEffectType_RecoverHp")]
	XiyouEffectType_RecoverHp,
	[OriginalName("XiyouEffectType_GetCardRandom")]
	XiyouEffectType_GetCardRandom,
	[OriginalName("XiyouEffectType_GetCard")]
	XiyouEffectType_GetCard,
	[OriginalName("XiyouEffectType_RemoveCard")]
	XiyouEffectType_RemoveCard,
	[OriginalName("XiyouEffectType_CopyCardFromCardGroup")]
	XiyouEffectType_CopyCardFromCardGroup,
	[OriginalName("XiyouEffectType_ChangeHpLimit")]
	XiyouEffectType_ChangeHpLimit
}
