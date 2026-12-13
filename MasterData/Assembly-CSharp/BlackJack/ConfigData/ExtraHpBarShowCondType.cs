using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ExtraHpBarShowCondType
{
	[OriginalName("ExtraHpBarShowCondType_None")]
	ExtraHpBarShowCondType_None,
	[OriginalName("ExtraHpBarShowCondType_ExtraHpBarCount")]
	ExtraHpBarShowCondType_ExtraHpBarCount,
	[OriginalName("ExtraHpBarShowCondType_MainHpBarPercent")]
	ExtraHpBarShowCondType_MainHpBarPercent,
	[OriginalName("ExtraHpBarShowCondType_SecondHpBarPercent")]
	ExtraHpBarShowCondType_SecondHpBarPercent
}
