using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskWaypointData
{
	[ProtoMember(1)]
	public int waypointId { get; set; }

	[ProtoMember(2)]
	public Vector3Data position { get; set; }

	[ProtoMember(3)]
	public Vector3Data scale { get; set; }

	[ProtoMember(4)]
	public double triggerRange { get; set; }

	[ProtoMember(5)]
	public int priority { get; set; }
}
