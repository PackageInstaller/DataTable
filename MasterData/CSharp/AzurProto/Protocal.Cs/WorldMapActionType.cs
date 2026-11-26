using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapActionType
{
	[ProtoEnum(Name = "WMAT_JUMP")]
	WmatJump = 1,
	[ProtoEnum(Name = "WMAT_DASH")]
	WmatDash,
	[ProtoEnum(Name = "WMAT_SKILL")]
	WmatSkill
}
