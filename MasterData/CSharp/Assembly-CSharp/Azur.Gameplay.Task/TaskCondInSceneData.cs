using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondInSceneData : TaskConditionBaseData
{
	[ProtoMember(16401)]
	public int sceneId { get; set; }

	[ProtoMember(16402)]
	public float earlyBlackSeconds { get; set; }
}
