using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondStoryOpenTaskData : TaskConditionBaseData
{
	[ProtoMember(15201)]
	public int npcId { get; set; }

	[ProtoMember(15202)]
	public int storyId { get; set; }

	[ProtoMember(15203)]
	public int storyTag { get; set; }

	[ProtoMember(15204)]
	public bool isNowCreate { get; set; }

	[ProtoMember(15205)]
	public TaskNpcOverrideData npcData { get; set; }

	[ProtoMember(15206)]
	public bool isRangeCheck { get; set; }

	[ProtoMember(15207)]
	public int rangeLength { get; set; }

	[ProtoMember(15208)]
	public bool hasTime { get; set; }

	[ProtoMember(15209)]
	public int startTime { get; set; }

	[ProtoMember(15210)]
	public int endTime { get; set; }

	[ProtoMember(15211)]
	public bool isJumpDay { get; set; }

	[ProtoMember(15212)]
	public int jumpDay { get; set; }

	[ProtoMember(15213)]
	public int sceneId { get; set; }
}
