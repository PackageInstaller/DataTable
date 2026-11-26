using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskStrValueTuple
{
	[ProtoMember(600801)]
	public int argKey1 { get; set; }

	[ProtoMember(600802)]
	public string argParam { get; set; }
}
