using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondActiveSpecialNPCTriggerChestItemData
{
	[ProtoMember(16321)]
	public int itemId { get; set; }

	[ProtoMember(16322)]
	public int itemCount { get; set; }
}
