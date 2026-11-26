using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondPlayableStepData : TaskConditionBaseData
{
	[ProtoMember(16651)]
	public int createNpcId { get; set; }

	[ProtoMember(16652)]
	public int playableID { get; set; }

	[ProtoMember(16653)]
	public int sceneID { get; set; }

	[ProtoMember(16654)]
	public int step { get; set; }
}
