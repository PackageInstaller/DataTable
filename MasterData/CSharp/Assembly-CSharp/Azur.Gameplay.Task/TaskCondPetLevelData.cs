using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondPetLevelData : TaskConditionBaseData
{
	[ProtoMember(15901)]
	public int petId { get; set; }

	[ProtoMember(15902)]
	public int count { get; set; }
}
