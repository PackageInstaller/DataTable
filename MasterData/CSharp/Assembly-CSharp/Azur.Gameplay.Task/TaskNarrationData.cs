using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskNarrationData : TaskActionBaseData
{
	[ProtoMember(2571)]
	public int dialogType { get; set; }

	[ProtoMember(2572)]
	public int narrationId { get; set; }

	[ProtoMember(2573)]
	public bool noBlock { get; set; }

	[ProtoMember(2574)]
	public bool isContinuous { get; set; }

	[ProtoMember(2575)]
	public float fadeInTime { get; set; }

	[ProtoMember(2576)]
	public float fadeOutTime { get; set; }
}
