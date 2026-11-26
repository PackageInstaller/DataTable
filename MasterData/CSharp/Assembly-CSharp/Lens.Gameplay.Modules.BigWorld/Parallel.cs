using System.Collections.Generic;
using Lens.Gameplay.BehaviorTree;

namespace Lens.Gameplay.Modules.BigWorld;

[Task(ETaskType.Composite, "Composite/Parallel")]
[TaskIcon("{SkinColor}ParallelIcon.png")]
[TaskDescription("所有子节点按顺序运行一次。所有子节点运行完成后，全部Success则返回Success，否则Failed。")]
public class Parallel : CompositeTask
{
	private bool hasFailure;

	private List<ETaskResult> executingResults;

	public override bool CanRunParallelChildren()
	{
		return true;
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (executingResults == null)
		{
			executingResults = new List<ETaskResult>();
		}
		for (int i = 0; i < children.Count; i++)
		{
			if (i >= executingResults.Count)
			{
				executingResults.Add(ETaskResult.None);
			}
			else
			{
				executingResults.set_Item(i, ETaskResult.None);
			}
		}
		childIndex = 0;
		hasFailure = false;
	}

	public override ETaskResult Execute(ETaskResult result)
	{
		executingResults.set_Item(childIndex, result);
		if (result == ETaskResult.Running)
		{
			return ETaskResult.Running;
		}
		hasFailure = hasFailure || result == ETaskResult.Failed;
		for (int i = 0; i < children.Count; i++)
		{
			if (executingResults.get_Item(i) == ETaskResult.Running)
			{
				return ETaskResult.Running;
			}
		}
		if (hasFailure)
		{
			return ETaskResult.Failed;
		}
		return ETaskResult.Successed;
	}

	public override bool MoveNext()
	{
		childIndex++;
		while (childIndex < children.Count && executingResults.get_Item(childIndex) != ETaskResult.None && executingResults.get_Item(childIndex) != ETaskResult.Running)
		{
			childIndex++;
		}
		return childIndex < children.Count;
	}
}
