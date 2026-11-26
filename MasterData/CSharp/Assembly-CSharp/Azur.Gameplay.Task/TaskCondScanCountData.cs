using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondScanCountData : TaskConditionBaseData
{
	[ProtoMember(16501)]
	public int delayTime { get; set; }

	[ProtoMember(16502)]
	public TaskSpatialScopeData spatialScope { get; set; }
}
