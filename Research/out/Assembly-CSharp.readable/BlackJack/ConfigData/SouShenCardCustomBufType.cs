using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenCardCustomBufType
{
	[OriginalName("SouShenCardCustomBufType_None")]
	SouShenCardCustomBufType_None,
	[OriginalName("SouShenCardCustomBufType_AddCardBuf")]
	SouShenCardCustomBufType_AddCardBuf,
	[OriginalName("SouShenCardCustomBufType_AddBattleBuf")]
	SouShenCardCustomBufType_AddBattleBuf,
	[OriginalName("SouShenCardCustomBufType_RandomGroundBuf")]
	SouShenCardCustomBufType_RandomGroundBuf,
	[OriginalName("SouShenCardCustomBufType_ExchangeHandCard")]
	SouShenCardCustomBufType_ExchangeHandCard,
	[OriginalName("SouShenCardCustomBufType_CustomConfigData")]
	SouShenCardCustomBufType_CustomConfigData,
	[OriginalName("SouShenCardCustomBufType_RemainNumCardWhenEnd")]
	SouShenCardCustomBufType_RemainNumCardWhenEnd,
	[OriginalName("SouShenCardCustomBufType_LossHpWhenActorDead")]
	SouShenCardCustomBufType_LossHpWhenActorDead,
	[OriginalName("SouShenCardCustomBufType_FirstActorCharge")]
	SouShenCardCustomBufType_FirstActorCharge
}
