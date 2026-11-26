using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskDelayData : TaskActionBaseData
{
	[ProtoMember(3451)]
	public float delayTime { get; set; }
}
