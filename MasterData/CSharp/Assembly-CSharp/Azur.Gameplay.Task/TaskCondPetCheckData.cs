using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondPetCheckData : TaskConditionBaseData
{
	[ProtoMember(16141)]
	public long petId { get; set; }
}
