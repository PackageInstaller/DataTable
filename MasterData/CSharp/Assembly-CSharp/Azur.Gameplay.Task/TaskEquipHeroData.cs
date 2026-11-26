using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskEquipHeroData : TaskActionBaseData
{
	[ProtoMember(2541)]
	public int heroId { get; set; }

	[ProtoMember(2542)]
	public int teamIndex { get; set; }
}
