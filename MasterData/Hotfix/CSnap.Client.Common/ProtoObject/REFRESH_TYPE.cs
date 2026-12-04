using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum REFRESH_TYPE
{
	[OriginalName("R_T_DEFAULT")]
	RTDefault,
	[OriginalName("R_T_HOUR")]
	RTHour,
	[OriginalName("R_T_DAY")]
	RTDay,
	[OriginalName("R_T_WEEK")]
	RTWeek,
	[OriginalName("R_T_MONTH")]
	RTMonth,
	[OriginalName("R_T_YEAR")]
	RTYear
}
