using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenActiveCondType
{
	[OriginalName("SouShenActiveCondType_None")]
	SouShenActiveCondType_None,
	[OriginalName("SouShenActiveCondType_SelfHpPercent")]
	SouShenActiveCondType_SelfHpPercent,
	[OriginalName("SouShenActiveCondType_SelfLastTurnBeDamaged")]
	SouShenActiveCondType_SelfLastTurnBeDamaged,
	[OriginalName("SouShenActiveCondType_HaveHandCards")]
	SouShenActiveCondType_HaveHandCards
}
