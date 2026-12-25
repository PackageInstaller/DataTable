using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum PropertyShowType
{
	[OriginalName("PropertyShowType_ShowNum")]
	PropertyShowType_ShowNum,
	[OriginalName("PropertyShowType_ShowPercent")]
	PropertyShowType_ShowPercent,
	[OriginalName("PropertyShowType_ShowNunPercent")]
	PropertyShowType_ShowNunPercent,
	[OriginalName("PropertyShowType_ShowNunTenth")]
	PropertyShowType_ShowNunTenth,
	[OriginalName("PropertyShowType_ShowMinusPercent")]
	PropertyShowType_ShowMinusPercent,
	[OriginalName("PropertyShowType_ShowThousandred")]
	PropertyShowType_ShowThousandred
}
