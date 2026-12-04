using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum THINKING_DATA_TYPE_ENUM
{
	[OriginalName("BOOL")]
	Bool,
	[OriginalName("STRING")]
	String,
	[OriginalName("INT")]
	Int,
	[OriginalName("FLOAT")]
	Float,
	[OriginalName("LIST")]
	List,
	[OriginalName("MAP")]
	Map
}
