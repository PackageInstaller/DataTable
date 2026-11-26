using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class ClearWorldParameterData
{
	[ProtoMember(520251)]
	public int selectType { get; set; }

	[ProtoMember(520252)]
	public int rangeType { get; set; }

	[ProtoMember(520253)]
	public Vector3Data selectPosition { get; set; }

	[ProtoMember(520254)]
	public Vector3Data rangeSize { get; set; }

	[ProtoMember(520255)]
	public long selectNpcId { get; set; }
}
