using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("强制操作任务", 0)]
[Category("关卡Action/任务")]
public class Flow_Action_ForceChangeLevelMissionState : Flow_Action_Base
{
	[Header("任务ID")]
	public long MissionId;

	[Header("操作类型")]
	public FlowEnum_LevelMissionState TargetState = FlowEnum_LevelMissionState.Clear;

	[Header("参数，大于0表示在挂起时清空进度")]
	public int IntParam = 1;

	public override string name
	{
		get
		{
			switch (TargetState)
			{
			case FlowEnum_LevelMissionState.Success:
				return $"任务【{MissionId}】强制成功";
			case FlowEnum_LevelMissionState.Failure:
				return $"任务【{MissionId}】强制失败";
			case FlowEnum_LevelMissionState.HangingUp:
				if (IntParam > 0)
				{
					return $"挂起任务【{MissionId}】并清空进度";
				}
				return $"挂起任务【{MissionId}】并保留进度";
			case FlowEnum_LevelMissionState.HangingUpEnd:
				return $"唤醒任务【{MissionId}】";
			default:
				return $"任务【{MissionId}】强制移除";
			}
		}
	}
}
