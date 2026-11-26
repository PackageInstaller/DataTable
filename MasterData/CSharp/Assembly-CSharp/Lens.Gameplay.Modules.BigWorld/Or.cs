using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Decorator, "CombinedCondition/Or")]
[TaskIcon("{SkinColor}DecoratorIcon.png")]
[TaskDescription("顺序执行所有子节点，如果有Success则返回Success。否则返回Failed。")]
public class Or : CombinedCondition
{
	private bool anySuccess;

	public override void OnEnter()
	{
		base.OnEnter();
		anySuccess = false;
	}

	public override ETaskResult Execute(ETaskResult childResult)
	{
		anySuccess = anySuccess || childResult == ETaskResult.Successed;
		if (!anySuccess)
		{
			return ETaskResult.Failed;
		}
		return ETaskResult.Successed;
	}
}
