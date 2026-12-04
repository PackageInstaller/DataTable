using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public enum OSID_TYPE
{
	[OriginalName("OSID_TYPE_NULL")]
	Null,
	[OriginalName("OSID_TYPE_ANDROID")]
	Android,
	[OriginalName("OSID_TYPE_IOS")]
	Ios
}
