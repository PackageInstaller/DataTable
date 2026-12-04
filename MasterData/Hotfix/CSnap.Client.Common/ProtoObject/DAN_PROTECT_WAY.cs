using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum DAN_PROTECT_WAY
{
	[OriginalName("DAN_PROTECT_WAY_NONE")]
	None,
	[OriginalName("DAN_PROTECT_WAY_ITEM")]
	Item,
	[OriginalName("DAN_PROTECT_WAY_BUFF")]
	Buff
}
