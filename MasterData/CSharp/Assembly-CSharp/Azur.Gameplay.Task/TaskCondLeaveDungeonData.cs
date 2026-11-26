using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondLeaveDungeonData : TaskConditionBaseData
{
	[ProtoMember(16031)]
	public int dungeonId { get; set; }

	[ProtoMember(16032)]
	public int dungeonGroupId { get; set; }

	[ProtoMember(16033)]
	public bool isOver { get; set; }

	[ProtoMember(16034)]
	public int count { get; set; }

	[ProtoMember(16035)]
	public bool gotoDungeon { get; set; }
}
