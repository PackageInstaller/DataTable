using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FightObjSourceType
{
	[ProtoEnum(Name = "FOST_WORLD")]
	FostWorld,
	[ProtoEnum(Name = "FOST_TASK")]
	FostTask
}
