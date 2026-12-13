using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum InnerPowerType
{
	[OriginalName("InnerPowerType_Unknow")]
	InnerPowerType_Unknow,
	[OriginalName("InnerPowerType_Shen")]
	InnerPowerType_Shen,
	[OriginalName("InnerPowerType_Mo")]
	InnerPowerType_Mo,
	[OriginalName("InnerPowerType_Xun")]
	InnerPowerType_Xun,
	[OriginalName("InnerPowerType_Lie")]
	InnerPowerType_Lie,
	[OriginalName("InnerPowerType_Hun")]
	InnerPowerType_Hun
}
