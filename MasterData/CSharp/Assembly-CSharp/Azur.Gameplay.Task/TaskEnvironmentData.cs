using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskEnvironmentData : TaskActionBaseData
{
	[ProtoMember(1200)]
	public long toTime { get; set; }
}
