using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskValueTuple : TaskBaseCommonController
{
	[ProtoMember(600201)]
	public int argKey1 { get; set; }

	[ProtoMember(600202)]
	public int argKey2 { get; set; }

	[ProtoMember(600203)]
	public int argKey3 { get; set; }

	[ProtoMember(600204)]
	public int argKey4 { get; set; }

	[ProtoMember(600205)]
	public int argKey5 { get; set; }
}
