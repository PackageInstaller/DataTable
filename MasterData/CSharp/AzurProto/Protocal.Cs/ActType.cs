using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ActType
{
	[ProtoEnum(Name = "EAT_NONE")]
	EatNone,
	[ProtoEnum(Name = "EAT_LOSE")]
	EatLose,
	[ProtoEnum(Name = "EAT_WIN")]
	EatWin,
	[ProtoEnum(Name = "EAT_QUIT")]
	EatQuit
}
