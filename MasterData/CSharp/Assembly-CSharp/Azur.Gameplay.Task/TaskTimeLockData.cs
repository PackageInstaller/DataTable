using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskTimeLockData : TaskActionBaseData
{
	[ProtoMember(2421)]
	public float lockTime { get; set; }

	[ProtoMember(2422)]
	public int lockScene { get; set; }

	[ProtoMember(2423)]
	public float maskTime { get; set; }
}
