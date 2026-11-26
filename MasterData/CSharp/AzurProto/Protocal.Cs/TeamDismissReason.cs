using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TeamDismissReason
{
	[ProtoEnum(Name = "TDR_NONE")]
	TdrNone,
	[ProtoEnum(Name = "TDR_OVERTIME")]
	TdrOvertime
}
