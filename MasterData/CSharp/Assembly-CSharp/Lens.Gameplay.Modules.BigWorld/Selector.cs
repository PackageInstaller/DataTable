using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Composite, "Composite/Selector")]
[TaskIcon("{SkinColor}SelectorIcon.png")]
[TaskDescription("顺序执行所有子节点，如果有Success则中断执行返回Success。否则返回Failed。")]
public class Selector : CompositeTask
{
	private bool hasSuccess;

	public override void OnEnter()
	{
		base.OnEnter();
		childIndex = 0;
		hasSuccess = false;
	}

	public override ETaskResult Execute(ETaskResult result)
	{
		if (result == ETaskResult.Successed)
		{
			hasSuccess = true;
		}
		switch (result)
		{
		case ETaskResult.Running:
			return ETaskResult.Running;
		case ETaskResult.Aborted:
			if (childIndex == children.Count - 1)
			{
				hasSuccess = true;
			}
			break;
		}
		if (!hasSuccess)
		{
			return ETaskResult.Failed;
		}
		return ETaskResult.Successed;
	}

	public override bool MoveNext()
	{
		if (hasSuccess || lastResult == ETaskResult.Running)
		{
			return false;
		}
		childIndex++;
		return childIndex < children.Count;
	}
}
