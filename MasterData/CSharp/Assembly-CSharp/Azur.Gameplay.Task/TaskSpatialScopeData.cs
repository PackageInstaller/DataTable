using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskSpatialScopeData
{
	[ProtoMember(1)]
	public bool enabled { get; set; }

	[ProtoMember(2)]
	public int sceneId { get; set; }

	[ProtoMember(3)]
	public int shapeType { get; set; }

	[ProtoMember(4)]
	public int areaId { get; set; }

	[ProtoMember(5)]
	public Vector3Data position { get; set; }

	[ProtoMember(6)]
	public Vector3Data scale { get; set; }
}
