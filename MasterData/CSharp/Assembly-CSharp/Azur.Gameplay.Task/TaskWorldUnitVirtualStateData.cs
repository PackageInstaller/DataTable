using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskWorldUnitVirtualStateData : TaskActionBaseData
{
	[ProtoMember(3151)]
	public int sceneId { get; set; }

	[ProtoMember(3152)]
	public int worldMapId { get; set; }

	[ProtoMember(3153)]
	public int worldMapSourceType { get; set; }

	[ProtoMember(3154)]
	public string virtualState { get; set; }

	[ProtoMember(3155)]
	public bool forcePlay { get; set; }
}
