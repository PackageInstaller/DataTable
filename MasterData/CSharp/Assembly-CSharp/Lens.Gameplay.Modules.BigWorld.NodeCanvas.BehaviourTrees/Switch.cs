using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework.Internal;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Category("Composites")]
[Description("根据提供的Int或者Enum选择所运行的子节点，并且返回该子节点的运行结果")]
[Icon("IndexSwitcher", false, "")]
[Color("b3ff7f")]
public class Switch : BTComposite
{
	public enum CaseSelectionMode
	{
		IndexBased,
		EnumBased
	}

	public enum OutOfRangeMode
	{
		ReturnFailure,
		LoopIndex
	}

	[Tooltip("当为True时，'case'改变时若当前子节点处于Running状态，该子节点会立刻被打断并且运行新的子节点")]
	public bool dynamic;

	[Tooltip("The selection mode used.")]
	public CaseSelectionMode selectionMode;

	[ShowIf("selectionMode", 0, false)]
	public BBParameter<int> intCase;

	[ShowIf("selectionMode", 0, false)]
	public OutOfRangeMode outOfRangeMode = OutOfRangeMode.LoopIndex;

	[ShowIf("selectionMode", 1, false)]
	[BlackboardOnly]
	public BBObjectParameter enumCase = new BBObjectParameter(typeof(Enum));

	private Dictionary<int, int> enumCasePairing;

	private int current;

	private int runningIndex;

	public override void OnGraphStarted()
	{
		if (selectionMode != CaseSelectionMode.EnumBased)
		{
			return;
		}
		object value = enumCase.value;
		if (value != null)
		{
			enumCasePairing = new Dictionary<int, int>();
			Array values = Enum.GetValues(value.GetType());
			for (int i = 0; i < values.Length; i++)
			{
				enumCasePairing.set_Item((int)values.GetValue(i), i);
			}
		}
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (outConnections.Count == 0)
		{
			return Status.Optional;
		}
		if (status == Status.Resting || dynamic)
		{
			if (selectionMode == CaseSelectionMode.IndexBased)
			{
				current = intCase.value;
				if (outOfRangeMode == OutOfRangeMode.LoopIndex)
				{
					current = Mathf.Abs(current) % outConnections.Count;
				}
			}
			else
			{
				current = enumCasePairing.get_Item((int)enumCase.value);
			}
			if (runningIndex != current)
			{
				outConnections.get_Item(runningIndex).Reset();
			}
			if (current < 0 || current >= outConnections.Count)
			{
				return Status.Failure;
			}
		}
		status = outConnections.get_Item(current).Execute(agent, blackboard);
		if (status == Status.Running)
		{
			runningIndex = current;
		}
		return status;
	}
}
