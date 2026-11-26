using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ActivityTimeType
{
	[ProtoEnum(Name = "ATT_NORAML")]
	AttNoraml,
	[ProtoEnum(Name = "ATT_CYCLE")]
	AttCycle
}
