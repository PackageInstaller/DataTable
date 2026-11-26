using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondPamiLetterData : TaskConditionBaseData
{
	[ProtoMember(16691)]
	public int letterId { get; set; }

	[ProtoMember(16692)]
	public int replyTeamId { get; set; }

	[ProtoMember(16693)]
	public int replyId { get; set; }

	[ProtoMember(16694)]
	public int count { get; set; }
}
