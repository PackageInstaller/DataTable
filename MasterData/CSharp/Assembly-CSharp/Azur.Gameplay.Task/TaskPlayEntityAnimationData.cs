using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskPlayEntityAnimationData : TaskActionBaseData
{
	[ProtoMember(3541)]
	public int targetType { get; set; }

	[ProtoMember(3542)]
	public TaskPlayWorldCameraItemTargetNPCData targetNpc { get; set; }

	[ProtoMember(3545)]
	public string animName { get; set; }

	[ProtoMember(3546)]
	public bool crossfade { get; set; }

	[ProtoMember(3547)]
	public float crossfadeTime { get; set; }

	[ProtoMember(3548)]
	public bool waitAnimationEnd { get; set; }

	[ProtoMember(3549)]
	public float waitTime { get; set; }

	[ProtoMember(3550)]
	public bool needAutoStop { get; set; }
}
