using System;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[Serializable]
[ProtoContract]
[ProtoInclude(530050, typeof(TaskTimeLockController))]
[ProtoInclude(530070, typeof(TaskClearWorldController))]
[ProtoInclude(530085, typeof(TaskDisableTransferItem))]
[ProtoInclude(530090, typeof(TaskDisableTransferController))]
[ProtoInclude(530100, typeof(TaskDisableSystemFunctionController))]
[ProtoInclude(530150, typeof(TaskDisableSystemFunctionByTaskBlockController))]
[ProtoInclude(530200, typeof(TaskDeleteWorldController))]
[ProtoInclude(530250, typeof(TaskTeamController))]
[ProtoInclude(530650, typeof(TaskForbidHeroController))]
[ProtoInclude(530300, typeof(TaskKiboTransferDataController))]
[ProtoInclude(530350, typeof(TaskCreateBattleUnitDataController))]
[ProtoInclude(530400, typeof(TaskNpcBubbleController))]
[ProtoInclude(530450, typeof(TaskNpcBubbleListController))]
[ProtoInclude(530500, typeof(TaskCoverBehaviorGraphController))]
[ProtoInclude(530550, typeof(TaskCreateBattleItemDataController))]
[ProtoInclude(530600, typeof(TaskWriteBehaviorTreeBlackboardController))]
[ProtoInclude(530700, typeof(TaskSwitchEnemyGroupCampDataController))]
[ProtoInclude(530800, typeof(TaskAreaController))]
[ProtoInclude(530850, typeof(TaskDisablePlayerInputController))]
[ProtoInclude(530900, typeof(TaskLockPlayerGaitController))]
[ProtoInclude(530950, typeof(TaskAdjustCameraParamController))]
[ProtoInclude(531000, typeof(TaskHudVisibleController))]
public class TaskBaseCommonController
{
	public virtual ETaskEntityDataProto dataType => ETaskEntityDataProto.TaskBaseCommonController;

	[ProtoMember(530001)]
	public int taskId { get; set; }

	[ProtoMember(530002)]
	public int nodeId { get; set; }

	[ProtoMember(530003)]
	public int[] overrideNodeIds { get; set; }

	[ProtoMember(530004)]
	public TaskSpatialScopeData spatialScope { get; set; }
}
