using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskNpcBubbleItem
{
	[ProtoMember(600601)]
	public int npcId { get; set; }

	[ProtoMember(600602)]
	public int textId { get; set; }

	[ProtoMember(600603)]
	public float duration { get; set; }
}
