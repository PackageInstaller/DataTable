using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
[ProtoInclude(30800, typeof(TaskBaseNodeData))]
public class TaskNodeData
{
	[ProtoMember(30901)]
	public int nodeMember { get; set; }
}
