using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum ACTIVITY_STATE
{
	[OriginalName("NOT_START")]
	NotStart,
	[OriginalName("RUNNING")]
	Running,
	[OriginalName("END")]
	End,
	[OriginalName("CLOSED")]
	Closed
}
