using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskConditonBranchNodeData : TaskBaseNodeData
{
	[ProtoMember(30201)]
	public List<TaskContentBaseData> conditionList { get; set; }

	[ProtoMember(30202)]
	public List<TaskContentBaseData> beforActionList { get; set; }

	[ProtoMember(30203)]
	public List<TaskContentBaseData> afterActionList { get; set; }

	[ProtoMember(30204)]
	public int isKeyPoint { get; set; }

	[ProtoMember(30205)]
	public MultiListData branchNodeList { get; set; }

	[ProtoMember(30206)]
	public List<TaskCondAfterActionData> taskCondAfterActionList { get; set; }
}
