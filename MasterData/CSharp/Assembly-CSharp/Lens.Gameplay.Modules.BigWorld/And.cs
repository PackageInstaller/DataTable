using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Decorator, "CombinedCondition/And")]
[TaskIcon("{SkinColor}DecoratorIcon.png")]
[TaskDescription("顺序执行所有子节点，如果全部为Success则返回Success。否则返回Failed。")]
public class And : CombinedCondition
{
	private bool hasFailed;

	public override void OnEnter()
	{
		base.OnEnter();
		hasFailed = false;
	}

	public override ETaskResult Execute(ETaskResult childResult)
	{
		hasFailed = hasFailed || childResult == ETaskResult.Failed;
		if (!hasFailed)
		{
			return ETaskResult.Successed;
		}
		return ETaskResult.Failed;
	}
}
