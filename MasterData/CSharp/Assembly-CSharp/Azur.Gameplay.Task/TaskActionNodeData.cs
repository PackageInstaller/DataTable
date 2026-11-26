using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskActionNodeData : TaskBaseNodeData
{
	public const bool isCondition = false;

	[ProtoMember(30001)]
	public List<TaskContentBaseData> actionList { get; set; }

	[ProtoMember(30002)]
	public int isKeyPoint { get; set; }
}
