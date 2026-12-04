using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum USER_PARAM
{
	[OriginalName("U_P_None")]
	UPNone = 0,
	[OriginalName("U_P_STORE_REFRESH_COUNT")]
	UPStoreRefreshCount = 1,
	[OriginalName("U_P_DEFAULT")]
	UPDefault = 1900001
}
