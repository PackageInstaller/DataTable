using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskSwitchEnemyGroupCampData : TaskActionBaseData
{
	[ProtoMember(3471)]
	public List<long> enemyGroupCreateIds { get; set; }

	[ProtoMember(3472)]
	public int switchType { get; set; }
}
