using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum MiniGameActivityType
{
	[OriginalName("MiniGameActivityType_Unknow")]
	MiniGameActivityType_Unknow,
	[OriginalName("MiniGameActivityType_XianJianActivity")]
	MiniGameActivityType_XianJianActivity,
	[OriginalName("MiniGameActivityType_SpringFestivalActivity")]
	MiniGameActivityType_SpringFestivalActivity
}
