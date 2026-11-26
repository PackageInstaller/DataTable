using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondEntityStatusData : TaskConditionBaseData
{
	[ProtoMember(16011)]
	public int sceneId { get; set; }

	[ProtoMember(16012)]
	public int npcId { get; set; }

	[ProtoMember(16013)]
	public int status { get; set; }
}
