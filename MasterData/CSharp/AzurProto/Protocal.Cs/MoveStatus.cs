using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MoveStatus
{
	[ProtoEnum(Name = "MS_TRANSFER")]
	MsTransfer = 1,
	[ProtoEnum(Name = "MS_JUMP")]
	MsJump,
	[ProtoEnum(Name = "MS_DODGE")]
	MsDodge,
	[ProtoEnum(Name = "MS_RUN")]
	MsRun,
	[ProtoEnum(Name = "MS_WALK")]
	MsWalk
}
