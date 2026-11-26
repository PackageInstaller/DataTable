using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCreateBattleItemDataController : TaskBaseCommonController
{
	public override ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskCreateBattleItemController;

	[ProtoMember(530551)]
	public List<TaskCreateBattleItemData> ItemDataLists { get; set; }
}
