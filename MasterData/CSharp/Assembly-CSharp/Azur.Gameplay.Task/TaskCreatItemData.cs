using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCreatItemData : TaskActionBaseData
{
	[ProtoMember(1300)]
	public int bagType { get; set; }

	[ProtoMember(1302)]
	public long itemId { get; set; }

	[ProtoMember(1303)]
	public int itemCount { get; set; }

	[ProtoMember(1304)]
	public bool suppressObtainItemFlymsg { get; set; }
}
