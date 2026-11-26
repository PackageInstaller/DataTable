using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskKeepAreaMarkData : TaskActionBaseData
{
	[ProtoMember(1801)]
	public int birthId { get; set; }

	[ProtoMember(1802)]
	public int sceneId { get; set; }

	[ProtoMember(1803)]
	public int triggerType { get; set; }

	[ProtoMember(1804)]
	public bool isGuide { get; set; }

	[ProtoMember(1805)]
	public long targetId { get; set; }

	[ProtoMember(1806)]
	public Vector3Data targetPos { get; set; }

	[ProtoMember(1807)]
	public bool isNeedShowRange { get; set; }

	[ProtoMember(1808)]
	public double showRange { get; set; }

	[ProtoMember(1809)]
	public double triggerRange { get; set; }

	[ProtoMember(1810)]
	public bool inRangeShowGuide { get; set; }
}
