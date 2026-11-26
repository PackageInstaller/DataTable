using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Task;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("任务完成信号", 0)]
[Description("发出任务完成的信号")]
public class TaskCompleteAction : CommonOneBaseAction
{
	[SerializeField]
	[Name("完成信号", 0)]
	public TaskConditionSignal Signal;

	[SerializeField]
	[Name("任务ID(填-1对所有任务有效)", 0)]
	public BBParameter<int> TaskId = -1;

	protected override bool OnPlay()
	{
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.CommonConditionSignal, VarList.Get() < (int)Signal < TaskId.value);
		return true;
	}
}
