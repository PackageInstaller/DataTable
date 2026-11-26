using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum RHDGetType
{
	[ProtoEnum(Name = "RHD_NONE")]
	RhdNone,
	[ProtoEnum(Name = "RHD_PICK")]
	RhdPick,
	[ProtoEnum(Name = "RHD_TALK")]
	RhdTalk
}
