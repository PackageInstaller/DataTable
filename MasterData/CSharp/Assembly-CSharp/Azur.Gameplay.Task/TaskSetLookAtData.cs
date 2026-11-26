using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskSetLookAtData : TaskActionBaseData
{
	[ProtoMember(2501)]
	public int selectType { get; set; }

	[ProtoMember(2502)]
	public Vector3Data selectPosition { get; set; }

	[ProtoMember(2503)]
	public long selectNpcId { get; set; }

	[ProtoMember(2504)]
	public int sceneId { get; set; }

	[ProtoMember(2505)]
	public bool cameraMove { get; set; }

	[ProtoMember(2506)]
	public float animTime { get; set; }

	[ProtoMember(2507)]
	public Vector3Data finalAngle { get; set; }

	[ProtoMember(2509)]
	public TaskCurveData cameraCurveData { get; set; }

	[ProtoMember(2510)]
	public bool playTurnAnimation { get; set; }
}
