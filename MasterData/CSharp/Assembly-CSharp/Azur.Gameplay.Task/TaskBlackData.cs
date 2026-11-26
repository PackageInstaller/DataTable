using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskBlackData : TaskActionBaseData
{
	[ProtoMember(2901)]
	public float fadeInTime { get; set; }

	[ProtoMember(2902)]
	public float fadeOutTime { get; set; }

	[ProtoMember(2903)]
	public bool isWhite { get; set; }

	[ProtoMember(2904)]
	public int dialogType { get; set; }

	[ProtoMember(2905)]
	public bool isContinuous { get; set; }

	[ProtoMember(2906)]
	public float duringTime { get; set; }

	[ProtoMember(2907)]
	public bool closeKiboLoading { get; set; }
}
