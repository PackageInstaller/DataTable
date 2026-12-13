using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum StoreType
{
	[OriginalName("StoreType_None")]
	StoreType_None,
	[OriginalName("StoreType_Fixed")]
	StoreType_Fixed,
	[OriginalName("StoreType_Random")]
	StoreType_Random,
	[OriginalName("StoreType_Recharge")]
	StoreType_Recharge,
	[OriginalName("StoreType_Gift")]
	StoreType_Gift,
	[OriginalName("StoreType_Privilege")]
	StoreType_Privilege,
	[OriginalName("StoreType_Exchange")]
	StoreType_Exchange
}
