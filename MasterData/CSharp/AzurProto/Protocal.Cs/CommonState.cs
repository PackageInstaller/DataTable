using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CommonState
{
	[ProtoEnum(Name = "CS_NONE")]
	CsNone,
	[ProtoEnum(Name = "CS_ACCEPT")]
	CsAccept,
	[ProtoEnum(Name = "CS_FINISH")]
	CsFinish
}
