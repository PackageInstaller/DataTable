using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondSubItemData : TaskConditionBaseData, ITaskCondSubItemData
{
	[ProtoMember(15401)]
	public long npcId { get; set; }

	[ProtoMember(15404)]
	public int npcType { get; set; }

	[ProtoMember(15405)]
	public TaskNpcOverrideData createNpcData { get; set; }

	[ProtoMember(15406)]
	public int mapId { get; set; }

	[ProtoMember(15407)]
	public int itemBigType { get; set; }

	[ProtoMember(15408)]
	public List<TaskSubItemData> itemDatas { get; set; }
}
