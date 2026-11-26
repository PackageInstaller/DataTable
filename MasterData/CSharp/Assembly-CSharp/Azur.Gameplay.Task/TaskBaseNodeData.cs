using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
[ProtoInclude(30000, typeof(TaskActionNodeData))]
[ProtoInclude(30100, typeof(TaskConditionNodeData))]
[ProtoInclude(30200, typeof(TaskConditonBranchNodeData))]
[ProtoInclude(30300, typeof(TaskEndExportData))]
[ProtoInclude(30400, typeof(TaskFailConditionNodeData))]
[ProtoInclude(30500, typeof(TaskForceConditonNodeData))]
[ProtoInclude(30600, typeof(TaskJumpNextExportData))]
[ProtoInclude(30700, typeof(TaskRemainActionNodeData))]
public class TaskBaseNodeData : TaskNodeData
{
	[ProtoMember(30801)]
	public long nodeText { get; set; }

	[ProtoMember(30802)]
	public int id { get; set; }

	[ProtoMember(30803)]
	public int nodeType { get; set; }

	[ProtoMember(30804)]
	public List<int> prevNodeIdList { get; set; }

	[ProtoMember(30805)]
	public List<int> nextNodeIdList { get; set; }

	[ProtoMember(30806)]
	public int infoTaskId { get; set; }

	[ProtoMember(30807)]
	public int infoNodeId { get; set; }

	[ProtoMember(30808)]
	public bool showActWait { get; set; }

	[ProtoMember(30809)]
	public int actWaitEnd { get; set; }

	[ProtoMember(30810)]
	public List<int> waitTypes { get; set; }

	[ProtoMember(30811)]
	public bool disableTaskBarAnim { get; set; }
}
