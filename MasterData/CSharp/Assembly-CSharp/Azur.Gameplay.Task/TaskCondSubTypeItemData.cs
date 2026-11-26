using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondSubTypeItemData : TaskConditionBaseData, ITaskCondSubItemData
{
	[ProtoMember(15501)]
	public long npcId { get; set; }

	[ProtoMember(15502)]
	public int itemType { get; set; }

	[ProtoMember(15503)]
	public long itemCount { get; set; }

	[ProtoMember(15504)]
	public int npcType { get; set; }

	[ProtoMember(15505)]
	public TaskNpcOverrideData createNpcData { get; set; }

	[ProtoMember(15506)]
	public int mapId { get; set; }

	[ProtoMember(15507)]
	public int itemBigType { get; set; }
}
