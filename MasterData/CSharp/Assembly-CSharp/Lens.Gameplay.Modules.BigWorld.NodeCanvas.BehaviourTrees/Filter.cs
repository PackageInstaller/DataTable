using System.Collections;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Filter", 0)]
[Category("Decorators")]
[Description("过滤是否执行子节点，可以指定执行次数，或者每隔一段时间执行一次")]
[Icon("Filter", false, "")]
public class Filter : BTDecorator
{
	public enum FilterMode
	{
		LimitNumberOfTimes,
		CoolDown
	}

	public enum Policy
	{
		SuccessOrFailure,
		SuccessOnly,
		FailureOnly
	}

	[Tooltip("The mode to use.")]
	public FilterMode filterMode = FilterMode.CoolDown;

	[ShowIf("filterMode", 0, false)]
	[Name("Max Times", 0)]
	[Tooltip("The max ammount of times to allow the child to execute until the tree is completely restarted.")]
	public BBParameter<int> maxCount = 1;

	[ShowIf("filterMode", 0, false)]
	[Name("Increase Count When", 0)]
	[Tooltip("Only increase count if the selected status is returned from the child.")]
	public Policy policy;

	[ShowIf("filterMode", 1, false)]
	[Tooltip("The time to disallow execution for.")]
	public BBParameter<float> coolDownTime = 5f;

	[Name("Optional When Filtered", 0)]
	[Tooltip("If enabled, the Filter Decorator will return an Optional status when it is filtered. Otherwise it will return Failure.")]
	public bool inactiveWhenLimited = true;

	private int executedCount;

	private float currentTime;

	public override void OnGraphStoped()
	{
		executedCount = 0;
		currentTime = 0f;
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (decoratedConnection == null)
		{
			return Status.Optional;
		}
		switch (filterMode)
		{
		case FilterMode.CoolDown:
			if (currentTime > 0f)
			{
				if (!inactiveWhenLimited)
				{
					return Status.Failure;
				}
				return Status.Optional;
			}
			status = decoratedConnection.Execute(agent, blackboard);
			if (status == Status.Success || status == Status.Failure)
			{
				StartCoroutine(Cooldown());
			}
			break;
		case FilterMode.LimitNumberOfTimes:
			if (executedCount >= maxCount.value)
			{
				if (!inactiveWhenLimited)
				{
					return Status.Failure;
				}
				return Status.Optional;
			}
			status = decoratedConnection.Execute(agent, blackboard);
			if ((status == Status.Success && policy == Policy.SuccessOnly) || (status == Status.Failure && policy == Policy.FailureOnly) || ((status == Status.Success || status == Status.Failure) && policy == Policy.SuccessOrFailure))
			{
				executedCount++;
			}
			break;
		}
		return status;
	}

	private IEnumerator Cooldown()
	{
		for (currentTime = coolDownTime.value; currentTime > 0f; currentTime -= Time.deltaTime)
		{
			yield return null;
		}
	}
}
