using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum OperationalActivityBigType
{
	[OriginalName("OperationalActivityBigType_None")]
	OperationalActivityBigType_None,
	[OriginalName("OperationalActivityBigType_Benefits")]
	OperationalActivityBigType_Benefits,
	[OriginalName("OperationalActivityBigType_Limit")]
	OperationalActivityBigType_Limit,
	[OriginalName("OperationalActivityBigType_Hot")]
	OperationalActivityBigType_Hot,
	[OriginalName("OperationalActivityBigType_HotSale")]
	OperationalActivityBigType_HotSale
}
