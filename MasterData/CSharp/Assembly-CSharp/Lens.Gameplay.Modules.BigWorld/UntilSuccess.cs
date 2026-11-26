using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Decorator, "Decorator/UntilSuccess")]
[TaskIcon("{SkinColor}UntilSuccessIcon.png")]
[TaskDescription("子节点返回成功时，返回成功。否则返回Running")]
public class UntilSuccess : DecoratorTask
{
	public override ETaskResult Execute(ETaskResult result)
	{
		if (result != ETaskResult.Successed)
		{
			return ETaskResult.Running;
		}
		return ETaskResult.Successed;
	}
}
