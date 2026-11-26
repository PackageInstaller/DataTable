using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskActiveMetadata
{
	[ProtoMember(512207)]
	public List<TaskContentBaseData> openReqContent = new List<TaskContentBaseData>();

	[ProtoMember(512208)]
	public List<TaskBaseNodeData> nodes = new List<TaskBaseNodeData>();

	[ProtoMember(512209)]
	public List<TaskBaseNodeData> nextNodes = new List<TaskBaseNodeData>();

	[ProtoMember(512210)]
	public List<TaskBaseNodeData> remainNodes = new List<TaskBaseNodeData>();

	[ProtoMember(512211)]
	public List<TaskNpcOperatioData> operatios = new List<TaskNpcOperatioData>();

	[ProtoMember(512212)]
	public List<TaskBaseOverrideData> createNpcData = new List<TaskBaseOverrideData>();

	[ProtoMember(512213)]
	public List<TaskBaseCommonController> commonControllerData = new List<TaskBaseCommonController>();

	[ProtoMember(512214)]
	public List<TaskNodeStaticBaseData> otherData = new List<TaskNodeStaticBaseData>();

	[ProtoMember(512201)]
	public int rootNodeId { get; set; }

	[ProtoMember(512202)]
	public ulong taskId { get; set; }

	[ProtoMember(512203)]
	public string mainTaskName { get; set; }

	[ProtoMember(512204)]
	public string mainTaskDesc { get; set; }

	[ProtoMember(512205)]
	public int endNodeId { get; set; }

	[ProtoMember(512206)]
	public bool isNPCOperate { get; set; }
}
