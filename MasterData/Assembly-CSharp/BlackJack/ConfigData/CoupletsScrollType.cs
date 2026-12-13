using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum CoupletsScrollType
{
	[OriginalName("CoupletsScrollType_Unknow")]
	CoupletsScrollType_Unknow,
	[OriginalName("CoupletsScrollType_TopScroll")]
	CoupletsScrollType_TopScroll,
	[OriginalName("CoupletsScrollType_RightScroll")]
	CoupletsScrollType_RightScroll,
	[OriginalName("CoupletsScrollType_LeftScroll")]
	CoupletsScrollType_LeftScroll
}
