using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PlayerStoryStopOp
{
	[ProtoEnum(Name = "END")]
	End = 1,
	[ProtoEnum(Name = "SKIP")]
	Skip
}
