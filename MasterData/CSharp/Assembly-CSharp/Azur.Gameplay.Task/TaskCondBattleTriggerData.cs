using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondBattleTriggerData : TaskConditionBaseData
{
	[ProtoMember(14101)]
	public int spawnerId { get; set; }

	[ProtoMember(14102)]
	public int npcId { get; set; }

	[ProtoMember(14103)]
	public int checkNameType { get; set; }

	[ProtoMember(14104)]
	public int count { get; set; }

	[ProtoMember(14105)]
	public bool isGuild { get; set; }
}
