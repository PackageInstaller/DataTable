using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskConditionNodeData : TaskBaseNodeData
{
	public const bool isCondition = true;

	[ProtoMember(30101)]
	public List<TaskContentBaseData> conditionList { get; set; }

	[ProtoMember(30102)]
	public List<TaskContentBaseData> beforActionList { get; set; }

	[ProtoMember(30103)]
	public List<TaskContentBaseData> afterActionList { get; set; }

	[ProtoMember(30104)]
	public int isKeyPoint { get; set; }

	[ProtoMember(30105)]
	public List<TaskCondAfterActionData> taskCondAfterActionList { get; set; }
}
