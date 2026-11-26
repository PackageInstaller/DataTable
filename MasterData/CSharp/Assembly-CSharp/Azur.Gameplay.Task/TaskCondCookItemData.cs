using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondCookItemData : TaskConditionBaseData
{
	[ProtoMember(16681)]
	public int cookId { get; set; }

	[ProtoMember(16682)]
	public int cookCount { get; set; }
}
