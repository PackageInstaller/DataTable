using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondNPCTriggerData : TaskConditionBaseData
{
	[ProtoMember(14801)]
	public int npcId { get; set; }

	[ProtoMember(14802)]
	public int checkNameType { get; set; }

	[ProtoMember(14803)]
	public int count { get; set; }

	[ProtoMember(14804)]
	public bool isGuild { get; set; }

	[ProtoMember(14805)]
	public bool rangeCheck { get; set; }

	[ProtoMember(14806)]
	public int rangeLength { get; set; }

	[ProtoMember(14807)]
	public int storyId { get; set; }

	[ProtoMember(14808)]
	public int storyTag { get; set; }

	[ProtoMember(14809)]
	public bool hasTime { get; set; }

	[ProtoMember(14810)]
	public int startTime { get; set; }

	[ProtoMember(14811)]
	public int endTime { get; set; }
}
