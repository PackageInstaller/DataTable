using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Category("Composites")]
[Description("根据概率选择一个节点执行，如果该节点成功则返回成功，否则选择另一个节点执行。\n全部失败时返回失败，或者“直接失败权重”被随机到。")]
[Icon("ProbabilitySelector", false, "")]
[Color("b3ff7f")]
public class ProbabilitySelector : BTComposite
{
	[AutoSortWithChildrenConnections]
	[Tooltip("The weights of the children.")]
	public List<BBParameter<float>> childWeights;

	[Tooltip("该节点直接失败的权重")]
	public BBParameter<float> failChance;

	private bool[] indexFailed;

	private float[] tmpWeights;

	private float tmpFailWeight;

	private float tmpTotal;

	private float tmpDice;

	public bool withoutRepeat;

	private int lastIdx = -1;

	public BBParameter<int> repeatMaxCount = 0;

	private int curRepeatCount;

	public override void OnChildConnected(int index)
	{
		if (childWeights == null)
		{
			childWeights = new List<BBParameter<float>>();
		}
		if (childWeights.Count < outConnections.Count)
		{
			childWeights.Insert(index, new BBParameter<float>
			{
				value = 1f,
				bb = graphBlackboard
			});
		}
	}

	public override void OnCreate(Graph assignedGraph)
	{
		base.OnCreate(assignedGraph);
		lastIdx = -1;
		curRepeatCount = 0;
	}

	public override void OnChildDisconnected(int index)
	{
		childWeights.RemoveAt(index);
	}

	public override void OnGraphStarted()
	{
		OnReset();
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (status == Status.Resting)
		{
			tmpDice = Random.value;
			tmpFailWeight = failChance.value;
			tmpTotal = tmpFailWeight;
			for (int i = 0; i < childWeights.Count; i++)
			{
				float value = childWeights.get_Item(i).value;
				if (!withoutRepeat || i != lastIdx || curRepeatCount < repeatMaxCount.value)
				{
					tmpTotal += value;
				}
				tmpWeights[i] = value;
			}
		}
		float num = tmpFailWeight / tmpTotal;
		if (tmpDice < num)
		{
			return Status.Failure;
		}
		for (int j = 0; j < outConnections.Count; j++)
		{
			if (indexFailed[j] || (withoutRepeat && lastIdx == j && curRepeatCount >= repeatMaxCount.value))
			{
				continue;
			}
			num += tmpWeights[j] / tmpTotal;
			if (!(tmpDice <= num))
			{
				continue;
			}
			status = outConnections.get_Item(j).Execute(agent, blackboard);
			if (status == Status.Success || status == Status.Running)
			{
				if (withoutRepeat && status == Status.Success)
				{
					if (lastIdx == j)
					{
						curRepeatCount++;
					}
					else
					{
						curRepeatCount = 0;
					}
					lastIdx = j;
				}
				return status;
			}
			if (status == Status.Failure)
			{
				indexFailed[j] = true;
				tmpTotal -= tmpWeights[j];
				return Status.Running;
			}
			if (status == Status.Resting)
			{
				return Status.Running;
			}
		}
		return Status.Failure;
	}

	protected override void OnReset()
	{
		tmpWeights = new float[outConnections.Count];
		indexFailed = new bool[outConnections.Count];
	}
}
