using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum BanpickOperatorType
{
	[OriginalName("BanpickOperatorType_FirstHand")]
	BanpickOperatorType_FirstHand,
	[OriginalName("BanpickOperatorType_SecondHand")]
	BanpickOperatorType_SecondHand
}
