using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCameraGazeData : TaskActionBaseData
{
	[ProtoMember(3331)]
	public int lookAtMode { get; set; }

	[ProtoMember(3332)]
	public TaskPlayWorldCameraItemTargetNPCData lookAtTargetNpc { get; set; }

	[ProtoMember(3333)]
	public float lookAtHeightOffset { get; set; }

	[ProtoMember(3334)]
	public Vector3Data lookAtWorldPosition { get; set; }

	[ProtoMember(3341)]
	public int lookAtWorldSceneId { get; set; }

	[ProtoMember(3335)]
	public float boomArmLength { get; set; }

	[ProtoMember(3336)]
	public float boomArmHeight { get; set; }

	[ProtoMember(3337)]
	public float boomYawDegrees { get; set; }

	[ProtoMember(3338)]
	public float enterDuration { get; set; }

	[ProtoMember(3339)]
	public float sustainDuration { get; set; }

	[ProtoMember(3340)]
	public float exitDuration { get; set; }

	[ProtoMember(3342)]
	public int enterBlendStyle { get; set; }

	[ProtoMember(3343)]
	public int exitBlendStyle { get; set; }

	[ProtoMember(3344)]
	public bool returnToOrigin { get; set; } = true;

	[ProtoMember(3345)]
	public float protectRadius { get; set; } = 1f;

	[ProtoMember(3346)]
	public float exitBoomYawDegrees { get; set; } = -30f;

	[ProtoMember(3347)]
	public float exitBoomArmHeight { get; set; } = 0.5f;
}
