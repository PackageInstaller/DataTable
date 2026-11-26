using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class MediaPackPosProto
{
	[ProtoMember(1)]
	public string mediaPackName { get; set; }

	[ProtoMember(2)]
	public Vector3Data pos { get; set; }

	[ProtoMember(3)]
	public float playDuration { get; set; }

	[ProtoMember(4)]
	public bool loopPlay { get; set; }
}
