using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum OperateSnackBagType
{
	[ProtoEnum(Name = "OSBT_SUB")]
	OsbtSub,
	[ProtoEnum(Name = "OSBT_ADD")]
	OsbtAdd,
	[ProtoEnum(Name = "OSBT_CHANGE_LOC")]
	OsbtChangeLoc
}
