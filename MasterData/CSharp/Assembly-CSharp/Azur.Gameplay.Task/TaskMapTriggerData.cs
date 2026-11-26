using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskMapTriggerData
{
	[ProtoMember(512101)]
	public int birthId { get; set; }

	[ProtoMember(512102)]
	public int sceneId { get; set; }

	[ProtoMember(512103)]
	public int triggerType { get; set; }

	[ProtoMember(512104)]
	public bool isGuide { get; set; }

	[ProtoMember(512105)]
	public long targetId { get; set; }

	[ProtoMember(512106)]
	public Vector3Data targetPos { get; set; }

	[ProtoMember(512107)]
	public bool isNeedShowRange { get; set; }

	[ProtoMember(512108)]
	public double showRange { get; set; }

	[ProtoMember(512109)]
	public double triggerRange { get; set; }

	[ProtoMember(512110)]
	public bool inRangeShowGuide { get; set; }

	[ProtoMember(512111)]
	public bool isNeedMerge { get; set; }

	[ProtoMember(512112)]
	public int mergeId { get; set; }

	[ProtoMember(512113)]
	public bool isClientCreate { get; set; }

	[ProtoMember(512114)]
	public List<long> clientTargets { get; set; }

	[ProtoMember(512115)]
	public List<TaskWaypointData> waypoints { get; set; }
}
