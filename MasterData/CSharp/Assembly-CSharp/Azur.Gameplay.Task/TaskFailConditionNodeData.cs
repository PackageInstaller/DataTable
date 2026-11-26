using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskFailConditionNodeData : TaskBaseNodeData
{
	[ProtoMember(30401)]
	public List<TaskContentBaseData> conditionList { get; set; }

	[ProtoMember(30402)]
	public int isKeyPoint { get; set; }

	[ProtoMember(30403)]
	public List<int> failNodeIdList { get; set; }
}
