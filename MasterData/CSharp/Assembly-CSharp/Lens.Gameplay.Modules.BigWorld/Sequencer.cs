using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Composite, "Composite/Sequencer")]
[TaskIcon("{SkinColor}SequenceIcon.png")]
[TaskDescription("顺序执行所有子节点，如果有Failed则中断执行返回Failed。否则返回Success。")]
public class Sequencer : CompositeTask
{
	public override void OnEnter()
	{
		base.OnEnter();
		childIndex = 0;
	}

	public override ETaskResult Execute(ETaskResult result)
	{
		if (result == ETaskResult.Failed || result == ETaskResult.Running)
		{
			return result;
		}
		return ETaskResult.Successed;
	}

	public override bool MoveNext()
	{
		if (lastResult == ETaskResult.Failed || lastResult == ETaskResult.Running)
		{
			return false;
		}
		childIndex++;
		return childIndex < children.Count;
	}
}
