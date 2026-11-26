using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum NestCoopSummonType
{
	[ProtoEnum(Name = "NCST_NONE")]
	NcstNone,
	[ProtoEnum(Name = "NCST_PLAYER")]
	NcstPlayer,
	[ProtoEnum(Name = "NCST_NPC")]
	NcstNpc,
	[ProtoEnum(Name = "NCST_CLAM")]
	NcstClam,
	[ProtoEnum(Name = "NCST_TOWER")]
	NcstTower
}
