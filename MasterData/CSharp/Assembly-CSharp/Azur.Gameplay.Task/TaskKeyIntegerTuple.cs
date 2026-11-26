using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskKeyIntegerTuple : TaskBaseCommonController
{
	[ProtoMember(600401)]
	public int key { get; set; }

	[ProtoMember(600402)]
	public int intvalue { get; set; }

	[ProtoMember(600403)]
	public long int64value { get; set; }

	[ProtoMember(600404)]
	public short int16value { get; set; }

	[ProtoMember(600405)]
	public byte int8value { get; set; }
}
