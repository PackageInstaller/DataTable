using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondFractalPetCatchData : TaskConditionBaseData
{
	[ProtoMember(73902)]
	public int uniKey { get; set; }

	[ProtoMember(73903)]
	public TaskEnemiesOverrideData enemyData { get; set; }

	[ProtoMember(73904)]
	public List<int> storyIds { get; set; }
}
