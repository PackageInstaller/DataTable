using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum JourneyTaskType
{
	[ProtoEnum(Name = "JTY_linearTask")]
	JTYlinearTask,
	[ProtoEnum(Name = "JTY_parallelism")]
	JTYparallelism
}
