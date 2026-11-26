using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCoverBehaviorGraphController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskCoverBehaviorGraphController;

	[ProtoMember(530501)]
	public List<TaskCoverTBPData> TBPDataLists { get; set; }
}
