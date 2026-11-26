using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Decorator, "Decorator/ReturnSuccess")]
[TaskIcon("{SkinColor}ReturnSuccessIcon.png")]
[TaskDescription("子节点不在Running时，返回成功。")]
public class ReturnSuccess : DecoratorTask
{
	public override ETaskResult Execute(ETaskResult result)
	{
		if (result == ETaskResult.Running)
		{
			return ETaskResult.Running;
		}
		return ETaskResult.Successed;
	}
}
