using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskDisableSystemFunctionByTaskBlockController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskDisableSystemFunctionByTaskBlockController;

	[ProtoMember(530151)]
	public int blockId { get; set; }

	[ProtoMember(530152)]
	public bool enableOnlyBeTraced { get; set; }
}
