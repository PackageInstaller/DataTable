using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum ACTIVITY_TIME_TYPE
{
	[OriginalName("ATT_NONE")]
	AttNone,
	[OriginalName("ATT_ABSOLUTE_TIME")]
	AttAbsoluteTime,
	[OriginalName("ATT_CREATE_ROLE")]
	AttCreateRole,
	[OriginalName("ATT_LOCAL_TIME")]
	AttLocalTime,
	[OriginalName("ATT_USER_SYSTEM")]
	AttUserSystem
}
