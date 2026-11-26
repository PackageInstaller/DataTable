using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondAreaTriggerData : TaskConditionBaseData
{
	[ProtoMember(16351)]
	public int createNpcId { get; set; }

	[ProtoMember(16352)]
	public int configId { get; set; }

	[ProtoMember(16353)]
	public int count { get; set; }

	[ProtoMember(16354)]
	public int storyId { get; set; }

	[ProtoMember(16355)]
	public int storyTag { get; set; }

	[ProtoMember(16356)]
	public int extraModuleType { get; set; }

	[ProtoMember(16357)]
	public int cameraShakeConfigId { get; set; }

	[ProtoMember(16358)]
	public float cameraShakeBattleDecayFactor { get; set; }

	[ProtoMember(16359)]
	public List<MediaPackPosProto> mediaPackPositions { get; set; }

	[ProtoMember(16360)]
	public bool hideTraceInfo { get; set; }
}
