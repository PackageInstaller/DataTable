using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskPlayWorldCameraItemData
{
	[ProtoMember(600901)]
	public int cfgId { get; set; }

	[ProtoMember(600902)]
	public float blendTime { get; set; }

	[ProtoMember(600903)]
	public int targetType { get; set; }

	[ProtoMember(600904)]
	public TaskPlayWorldCameraItemTargetNPCData targetNpcData { get; set; }
}
