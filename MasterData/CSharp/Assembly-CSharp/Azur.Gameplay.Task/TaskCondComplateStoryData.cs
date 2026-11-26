using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondComplateStoryData : TaskConditionBaseData
{
	[ProtoMember(14201)]
	public int storyId { get; set; }

	[ProtoMember(14202)]
	public int storyTag { get; set; }

	[ProtoMember(14203)]
	public bool autoPlay { get; set; }

	[ProtoMember(14204)]
	public bool isDefault { get; set; }

	[ProtoMember(14205)]
	public float delayTime { get; set; }

	[ProtoMember(14206)]
	public float count { get; set; }
}
