using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondBagCheckDefaultData : TaskConditionBaseData
{
	[ProtoMember(14001)]
	public long itemId { get; set; }

	[ProtoMember(14002)]
	public int startCount { get; set; }

	[ProtoMember(14003)]
	public int endCount { get; set; }
}
