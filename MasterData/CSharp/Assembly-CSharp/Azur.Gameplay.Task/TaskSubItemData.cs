using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskSubItemData
{
	[ProtoMember(600501)]
	public int itemId { get; set; }

	[ProtoMember(600502)]
	public int count { get; set; }
}
