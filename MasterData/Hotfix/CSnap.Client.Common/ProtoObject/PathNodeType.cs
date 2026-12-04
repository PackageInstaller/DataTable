using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum PathNodeType
{
	[OriginalName("PathNodeNone")]
	PathNodeNone,
	[OriginalName("OffLink")]
	OffLink
}
