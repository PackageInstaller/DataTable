using Google.Protobuf.Reflection;

namespace ProtoObject;

public enum MailContentParamType
{
	[OriginalName("M_C_P_NONE")]
	MCPNone,
	[OriginalName("M_C_P_ItemExpired")]
	MCPItemExpired,
	[OriginalName("M_C_P_Activity")]
	MCPActivity,
	[OriginalName("M_C_P_LotteryTable")]
	MCPLotteryTable
}
