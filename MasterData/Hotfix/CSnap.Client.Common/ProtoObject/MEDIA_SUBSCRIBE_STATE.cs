using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum MEDIA_SUBSCRIBE_STATE
{
	[OriginalName("MSS_None")]
	MssNone,
	[OriginalName("MSS_Complete")]
	MssComplete,
	[OriginalName("MSS_Receive")]
	MssReceive
}
