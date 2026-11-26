using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskDisableSystemFunctionController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskDisableSystemFunctionController;

	[ProtoMember(530101)]
	public int[] systemIds { get; set; }

	[ProtoMember(530102)]
	public bool enableOnlyBeTraced { get; set; }
}
