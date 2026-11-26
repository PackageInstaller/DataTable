using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondDungeonData : TaskConditionBaseData
{
	[ProtoMember(14401)]
	public int dungeonId { get; set; }

	[ProtoMember(14402)]
	public int dungeonGroupId { get; set; }

	[ProtoMember(14403)]
	public bool isOver { get; set; }

	[ProtoMember(14404)]
	public int count { get; set; }

	[ProtoMember(14405)]
	public bool gotoDungeon { get; set; }
}
