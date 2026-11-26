using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondPlayingData : TaskConditionBaseData
{
	[ProtoMember(16021)]
	public int playingId { get; set; }

	[ProtoMember(16022)]
	public Vector3Data point { get; set; }

	[ProtoMember(16023)]
	public bool isOver { get; set; }
}
