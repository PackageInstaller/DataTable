using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskDeleteItemData : TaskActionBaseData
{
	[ProtoMember(1501)]
	public int bagType { get; set; }

	[ProtoMember(1502)]
	public long itemId { get; set; }

	[ProtoMember(1503)]
	public int itemCount { get; set; }
}
