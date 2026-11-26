using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract(SkipConstructor = true)]
[ProtoInclude(1100, typeof(TaskActionBaseData))]
[ProtoInclude(15800, typeof(TaskConditionBaseData))]
public class TaskContentBaseData
{
	[ProtoMember(1001)]
	public int conditionId { get; set; }

	[ProtoMember(1002)]
	public int contentType { get; set; }

	[ProtoMember(1003)]
	public int index { get; set; }
}
