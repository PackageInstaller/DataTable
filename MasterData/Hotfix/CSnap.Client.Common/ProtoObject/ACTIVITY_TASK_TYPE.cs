using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum ACTIVITY_TASK_TYPE
{
	[OriginalName("ATT_None")]
	AttNone,
	[OriginalName("ATT_Day")]
	AttDay,
	[OriginalName("ATT_Cumulative")]
	AttCumulative
}
