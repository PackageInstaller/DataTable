using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskHudVisibleController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskHudVisibleController;

	[ProtoMember(531002)]
	public int hideMask { get; set; }
}
