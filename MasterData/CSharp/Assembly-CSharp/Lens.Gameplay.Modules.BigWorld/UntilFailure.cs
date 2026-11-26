using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Decorator, "Decorator/UntilFailure")]
[TaskIcon("{SkinColor}UntilFailureIcon.png")]
[TaskDescription("子节点返回失败时，返回成功。否则返回Running")]
public class UntilFailure : DecoratorTask
{
	public override ETaskResult Execute(ETaskResult result)
	{
		if (result != ETaskResult.Failed)
		{
			return ETaskResult.Running;
		}
		return ETaskResult.Successed;
	}
}
