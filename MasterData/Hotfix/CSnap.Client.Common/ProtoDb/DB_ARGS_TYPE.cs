using Google.Protobuf.Reflection;

namespace ProtoDb;

public enum DB_ARGS_TYPE
{
	[OriginalName("D_A_T_NONE")]
	DATNone,
	[OriginalName("D_A_T_INT")]
	DATInt,
	[OriginalName("D_A_T_BIGINT")]
	DATBigint,
	[OriginalName("D_A_T_VARCHAR")]
	DATVarchar,
	[OriginalName("D_A_T_BLOB")]
	DATBlob,
	[OriginalName("D_A_T_FLOAT64")]
	DATFloat64
}
