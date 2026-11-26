using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskEndExportData : TaskBaseNodeData
{
	[ProtoMember(30301)]
	public bool isHasAfterTask { get; set; }

	[ProtoMember(30302)]
	public bool isOpenPage { get; set; }

	[ProtoMember(30303)]
	public List<TaskContentBaseData> beforActionList { get; set; }
}
