using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondShoppingData : TaskConditionBaseData
{
	[ProtoMember(15101)]
	public int npcId { get; set; }

	[ProtoMember(15102)]
	public int goodsId { get; set; }

	[ProtoMember(15103)]
	public int shopId { get; set; }

	[ProtoMember(15104)]
	public int buyCount { get; set; }
}
