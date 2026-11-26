using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondPlayableIsFinishData : TaskConditionBaseData
{
	[ProtoMember(16611)]
	public int createNpcId { get; set; }

	[ProtoMember(16612)]
	public int playableID { get; set; }

	[ProtoMember(16613)]
	public int sceneID { get; set; }

	[ProtoMember(16614)]
	public bool hideTraceInfoDuringPlayable { get; set; }
}
