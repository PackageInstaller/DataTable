using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondCompleteTaskStepData : TaskConditionBaseData
{
	[ProtoMember(16671)]
	public int taskId { get; set; }

	[ProtoMember(16672)]
	public int stepId { get; set; }
}
