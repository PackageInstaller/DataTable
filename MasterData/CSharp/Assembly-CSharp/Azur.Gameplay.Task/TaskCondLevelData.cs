using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondLevelData : TaskConditionBaseData
{
	[ProtoMember(14701)]
	public int level { get; set; }
}
