using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskDeleteWorldController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskDeleteWorldController;

	[ProtoMember(530201)]
	public int npcDeleteType { get; set; }

	[ProtoMember(530202)]
	public List<TaskValueTuple> npcIdList { get; set; }

	[ProtoMember(530203)]
	public bool nowDelete { get; set; }

	[ProtoMember(530204)]
	public bool isAllTask { get; set; }
}
