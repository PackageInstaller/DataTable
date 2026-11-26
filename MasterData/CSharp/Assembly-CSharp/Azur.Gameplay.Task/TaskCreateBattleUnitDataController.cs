using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCreateBattleUnitDataController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskCreateBattleUnitController;

	[ProtoMember(530351)]
	public List<TaskEnemiesOverrideData> enemiesDatas { get; set; }
}
