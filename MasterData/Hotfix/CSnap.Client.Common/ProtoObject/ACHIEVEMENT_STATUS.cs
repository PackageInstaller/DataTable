using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum ACHIEVEMENT_STATUS
{
	[OriginalName("INIT")]
	Init,
	[OriginalName("COMPLETED")]
	Completed,
	[OriginalName("REWARDED")]
	Rewarded
}
