using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskLockPlayerGaitController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskLockPlayerGaitController;

	[ProtoMember(530901)]
	public bool lockWalk { get; set; }
}
