using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum MAIL_CATEGORY
{
	[OriginalName("M_C_NONE")]
	MCNone,
	[OriginalName("M_C_SYSTEM_Self")]
	MCSystemSelf,
	[OriginalName("M_C_Box")]
	MCBox,
	[OriginalName("M_C_UNION")]
	MCUnion
}
