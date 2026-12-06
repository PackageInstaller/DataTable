using Google.Protobuf.Reflection;

namespace BProto.V;

public enum ANTIADDI_TYPE
{
	[OriginalName("NONE")]
	None,
	[OriginalName("GUEST")]
	Guest,
	[OriginalName("TEENAGER")]
	Teenager,
	[OriginalName("ADULT")]
	Adult
}
