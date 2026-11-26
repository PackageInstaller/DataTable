using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskPlayerRotateData : TaskActionBaseData
{
	[ProtoMember(3531)]
	public int rotateMode { get; set; }

	[ProtoMember(3532)]
	public float targetAngle { get; set; }

	[ProtoMember(3533)]
	public Vector3Data targetPosition { get; set; }

	[ProtoMember(3534)]
	public TaskPlayWorldCameraItemTargetNPCData targetNpc { get; set; }
}
