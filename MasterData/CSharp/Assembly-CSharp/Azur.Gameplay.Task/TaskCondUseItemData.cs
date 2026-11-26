using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondUseItemData : TaskConditionBaseData
{
	[ProtoMember(15701)]
	public int itemId { get; set; }

	[ProtoMember(15702)]
	public int itemCount { get; set; }

	[ProtoMember(15703)]
	public int subType { get; set; }
}
