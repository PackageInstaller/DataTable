using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondWorldUnitVirtualStateData : TaskConditionBaseData
{
	[ProtoMember(16661)]
	public int sceneId { get; set; }

	[ProtoMember(16662)]
	public int worldMapId { get; set; }

	[ProtoMember(16663)]
	public int worldMapSourceType { get; set; }

	[ProtoMember(16664)]
	public string virtualState { get; set; }

	[ProtoMember(16665)]
	public int createNpcId { get; set; }
}
