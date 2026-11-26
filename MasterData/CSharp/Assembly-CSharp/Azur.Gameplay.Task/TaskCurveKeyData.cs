using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCurveKeyData
{
	[ProtoMember(602201)]
	public float time { get; set; }

	[ProtoMember(602202)]
	public float value { get; set; }

	[ProtoMember(602203)]
	public float inSlope { get; set; }

	[ProtoMember(602204)]
	public float outSlope { get; set; }
}
