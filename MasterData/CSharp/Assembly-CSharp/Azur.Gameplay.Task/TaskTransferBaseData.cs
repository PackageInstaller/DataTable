using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskTransferBaseData : TaskActionBaseData
{
	[ProtoMember(2301)]
	public long transferPointId { get; set; }

	[ProtoMember(2302)]
	public long second { get; set; }

	[ProtoMember(2303)]
	public int showType { get; set; }

	[ProtoMember(2304)]
	public float fadeInTime { get; set; }

	[ProtoMember(2305)]
	public float fadeOutTime { get; set; }

	[ProtoMember(2306)]
	public bool isContinuous { get; set; }
}
