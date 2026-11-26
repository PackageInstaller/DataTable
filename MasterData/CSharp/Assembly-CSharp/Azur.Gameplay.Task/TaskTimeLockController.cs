using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskTimeLockController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskTimeLockController;

	[ProtoMember(530051)]
	public float lockTime { get; set; }

	[ProtoMember(530052)]
	public int lockSceneId { get; set; }

	[ProtoMember(530053)]
	public float maskTime { get; set; }
}
