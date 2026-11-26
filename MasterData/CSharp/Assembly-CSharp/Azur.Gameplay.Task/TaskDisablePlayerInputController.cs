using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskDisablePlayerInputController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskDisablePlayerInputController;

	[ProtoMember(530851)]
	public int inputMask { get; set; }
}
