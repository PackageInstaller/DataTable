using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondGuidedAchievementsData : TaskConditionBaseData
{
	[ProtoMember(15921)]
	public int achievId { get; set; }
}
