using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskEquipPetData : TaskActionBaseData
{
	[ProtoMember(2551)]
	public int petConfigId { get; set; }

	[ProtoMember(2552)]
	public int teamIndex { get; set; }
}
