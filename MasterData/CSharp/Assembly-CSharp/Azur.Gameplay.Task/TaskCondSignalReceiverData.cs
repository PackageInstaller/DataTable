using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondSignalReceiverData : TaskConditionBaseData
{
	[ProtoMember(16101)]
	public int signalType { get; set; }

	[ProtoMember(16102)]
	public int npcId { get; set; }
}
