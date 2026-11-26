using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapChangeStatusReason
{
	[ProtoEnum(Name = "WMCSR_NORMAL")]
	WmcsrNormal,
	[ProtoEnum(Name = "WMCSR_DIE")]
	WmcsrDie
}
