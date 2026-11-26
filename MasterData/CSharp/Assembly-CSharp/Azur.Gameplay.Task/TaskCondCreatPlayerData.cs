using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondCreatPlayerData : TaskConditionBaseData
{
	[ProtoMember(15941)]
	public int saveData { get; set; }
}
