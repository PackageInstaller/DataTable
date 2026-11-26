using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondCompleteTaskData : TaskConditionBaseData
{
	[ProtoMember(14301)]
	public string checkNameType { get; set; }

	[ProtoMember(14302)]
	public int taskId { get; set; }
}
