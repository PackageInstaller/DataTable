using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskSwitchEnemyGroupCampDataController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskSwitchEnemyGroupCampController;

	[ProtoMember(530701)]
	public List<long> enemyGroupCreateIds { get; set; }

	[ProtoMember(530702)]
	public int switchType { get; set; }
}
