using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondActiveNPCTriggerData : TaskConditionBaseData
{
	[ProtoMember(15951)]
	public long createNpcId { get; set; }

	[ProtoMember(15952)]
	public TaskBaseOverrideData npcData { get; set; }

	[ProtoMember(15953)]
	public bool isNowCreate { get; set; }

	[ProtoMember(15954)]
	public int rangeLength { get; set; }

	[ProtoMember(15955)]
	public bool isRangeCheck { get; set; }

	[ProtoMember(15956)]
	public int storyId { get; set; }

	[ProtoMember(15957)]
	public int storyTag { get; set; }

	[ProtoMember(15958)]
	public bool hasTime { get; set; }

	[ProtoMember(15959)]
	public int startTime { get; set; }

	[ProtoMember(15960)]
	public int endTime { get; set; }

	[ProtoMember(15961)]
	public int interactID { get; set; }

	[ProtoMember(15962)]
	public bool isContinuous { get; set; }
}
