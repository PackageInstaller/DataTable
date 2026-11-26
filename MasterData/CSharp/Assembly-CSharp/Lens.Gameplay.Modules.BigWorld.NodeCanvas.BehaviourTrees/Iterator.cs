using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Iterate", 0)]
[Category("Decorators")]
[Description("迭代一个列表，并为列表中的每个元素执行其子项一次。保持迭代，直到满足终止策略或迭代整个列表，在这种情况下，将返回最后一个迭代子项状态。")]
[Icon("List", false, "")]
public class Iterator : BTDecorator
{
	public enum TerminationConditions
	{
		None,
		FirstSuccess,
		FirstFailure
	}

	[RequiredField]
	[BlackboardOnly]
	[Tooltip("The list to iterate.")]
	public BBParameter<IList> targetList;

	[BlackboardOnly]
	[Name("Current Element", 0)]
	[Tooltip("Store the currently iterated list element in a variable.")]
	public BBObjectParameter current;

	[BlackboardOnly]
	[Name("Current Index", 0)]
	[Tooltip("Store the currently iterated list index in a variable.")]
	public BBParameter<int> storeIndex;

	[Name("Termination Policy", 0)]
	[Tooltip("The condition for when to terminate the iteration and return status.")]
	public TerminationConditions terminationCondition;

	[Tooltip("The maximum allowed iterations. Leave at -1 to iterate the whole list.")]
	public BBParameter<int> maxIteration = -1;

	[Tooltip("Should the iteration start from the begining after the Iterator node resets?")]
	public bool resetIndex = true;

	private int currentIndex;

	private IList list
	{
		get
		{
			if (targetList == null)
			{
				return null;
			}
			return targetList.value;
		}
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		if (list == null || list.Count == 0)
		{
			return Status.Failure;
		}
		for (int i = currentIndex; i < list.Count; i++)
		{
			current.value = list.get_Item(i);
			storeIndex.value = i;
			status = decoratedConnection.Execute(agent, blackboard);
			if (status == Status.Success && terminationCondition == TerminationConditions.FirstSuccess)
			{
				return Status.Success;
			}
			if (status == Status.Failure && terminationCondition == TerminationConditions.FirstFailure)
			{
				return Status.Failure;
			}
			if (status == Status.Running)
			{
				currentIndex = i;
				return Status.Running;
			}
			if (currentIndex == list.Count - 1 || currentIndex == maxIteration.value - 1)
			{
				if (resetIndex)
				{
					currentIndex = 0;
				}
				return status;
			}
			decoratedConnection.Reset();
			currentIndex++;
		}
		return Status.Running;
	}

	protected override void OnReset()
	{
		if (resetIndex)
		{
			currentIndex = 0;
		}
	}
}
