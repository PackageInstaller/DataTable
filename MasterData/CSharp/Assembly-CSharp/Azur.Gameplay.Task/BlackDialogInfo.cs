using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class BlackDialogInfo
{
	[ProtoMember(600101)]
	public string content { get; set; }

	[ProtoMember(600102)]
	public string speaker { get; set; }

	[ProtoMember(600103)]
	public float duration { get; set; }

	[ProtoMember(600104)]
	public int readId { get; set; }
}
