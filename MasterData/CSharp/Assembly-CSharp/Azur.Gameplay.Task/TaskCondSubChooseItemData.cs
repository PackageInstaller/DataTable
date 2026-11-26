using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondSubChooseItemData : TaskConditionBaseData, ITaskCondSubItemData
{
	[ProtoMember(15301)]
	public long npcId { get; set; }

	[ProtoMember(15302)]
	public int itemType { get; set; }

	[ProtoMember(15303)]
	public List<int> itemIds { get; set; }

	[ProtoMember(15304)]
	public long itemCount { get; set; }

	[ProtoMember(15305)]
	public int npcType { get; set; }

	[ProtoMember(15306)]
	public TaskNpcOverrideData createNpcData { get; set; }

	[ProtoMember(15307)]
	public int mapId { get; set; }

	[ProtoMember(15308)]
	public int itemBigType { get; set; }
}
