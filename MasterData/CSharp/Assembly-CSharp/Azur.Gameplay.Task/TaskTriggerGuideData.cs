using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskTriggerGuideData : TaskActionBaseData
{
	[ProtoMember(2401)]
	public int guideId { get; set; }
}
