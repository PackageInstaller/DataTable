using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Decorator, "Decorator/ReturnFailure")]
[TaskIcon("{SkinColor}ReturnFailureIcon.png")]
[TaskDescription("子节点不在Running时，返回失败。")]
public class ReturnFailure : DecoratorTask
{
	public override ETaskResult Execute(ETaskResult result)
	{
		if (result == ETaskResult.Running)
		{
			return ETaskResult.Running;
		}
		return ETaskResult.Failed;
	}
}
