using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskOpenBookData : TaskActionBaseData
{
	[ProtoMember(2801)]
	public int bookId { get; set; }

	[ProtoMember(2802)]
	public bool persist { get; set; }
}
