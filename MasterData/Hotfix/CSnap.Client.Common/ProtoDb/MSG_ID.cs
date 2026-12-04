using Google.Protobuf.Reflection;

namespace ProtoDb;

public enum MSG_ID
{
	[OriginalName("MSG_NONE")]
	MsgNone = 0,
	[OriginalName("MSG_LD_DBOperator")]
	MsgLdDboperator = 500,
	[OriginalName("MSG_DL_DBOperator")]
	MsgDlDboperator = 501
}
