using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskDisableTransferController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskDisableTransferController;

	[ProtoMember(530091)]
	public TaskDisableTransferItem[] transferItems { get; set; }

	[ProtoMember(530092)]
	public bool enableOnlyBeTraced { get; set; }
}
