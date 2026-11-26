using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMonsterSettleType
{
	[ProtoEnum(Name = "WMST_NORMAL")]
	WmstNormal,
	[ProtoEnum(Name = "WMST_ROUNDS")]
	WmstRounds
}
