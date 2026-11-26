using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskAreaController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskAreaController;

	[ProtoMember(530801)]
	public int areaID { get; set; }
}
