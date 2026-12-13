using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StoreRedMarkType
{
	[OriginalName("StoreRedMarkType_None")]
	StoreRedMarkType_None,
	[OriginalName("StoreRedMarkType_Everyone")]
	StoreRedMarkType_Everyone,
	[OriginalName("StoreRedMarkType_PayingUser")]
	StoreRedMarkType_PayingUser
}
