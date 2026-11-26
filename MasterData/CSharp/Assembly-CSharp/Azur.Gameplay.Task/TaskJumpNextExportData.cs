using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskJumpNextExportData : TaskBaseNodeData
{
	[ProtoMember(30601)]
	public int nextId { get; set; }
}
