using Google.Protobuf.Reflection;

namespace ProtoDb;

public enum DB_OPERATOR
{
	[OriginalName("DB_OP_NONE")]
	DbOpNone,
	[OriginalName("DB_OP_SELECT")]
	DbOpSelect,
	[OriginalName("DB_OP_INSERT")]
	DbOpInsert,
	[OriginalName("DB_OP_UPDATE")]
	DbOpUpdate,
	[OriginalName("DB_OP_DELETE")]
	DbOpDelete,
	[OriginalName("DB_OP_REPLACE")]
	DbOpReplace
}
