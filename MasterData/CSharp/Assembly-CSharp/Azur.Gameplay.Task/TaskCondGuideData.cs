using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondGuideData : TaskConditionBaseData
{
	[ProtoMember(14501)]
	public int guideId { get; set; }
}
