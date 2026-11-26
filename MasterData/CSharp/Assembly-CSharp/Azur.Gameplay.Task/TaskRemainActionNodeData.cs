using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskRemainActionNodeData : TaskBaseNodeData
{
	[ProtoMember(30701)]
	public List<TaskContentBaseData> actionList { get; set; }

	[ProtoMember(30702)]
	public List<int> keepActiveNodeId { get; set; }
}
