using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BuffInfoMask
{
	[ProtoEnum(Name = "BuffInfoMask_None")]
	BuffInfoMaskNone,
	[ProtoEnum(Name = "BuffInfoMask_IsBreak")]
	BuffInfoMaskIsBreak
}
