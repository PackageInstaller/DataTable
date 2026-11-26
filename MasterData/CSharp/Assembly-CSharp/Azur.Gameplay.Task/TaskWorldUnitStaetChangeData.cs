using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskWorldUnitStaetChangeData : TaskActionBaseData
{
	[ProtoMember(3101)]
	public int sceneId { get; set; }

	[ProtoMember(3102)]
	public int worldMapId { get; set; }

	[ProtoMember(3103)]
	public int worldMapObjType { get; set; }

	[ProtoMember(3104)]
	public int worldMapObjStateType { get; set; }
}
