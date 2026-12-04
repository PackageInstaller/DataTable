using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum PARAM_ORIGIN
{
	[OriginalName("PO_NONE")]
	PoNone,
	[OriginalName("PO_User_DEFAULT")]
	PoUserDefault,
	[OriginalName("PO_WEEK_MONTH_CARD")]
	PoWeekMonthCard
}
