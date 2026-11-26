using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Category("Composites")]
[Description("基于Condition Task，运行左或者右的子节点，比较快。")]
[Icon("Condition", false, "")]
[Color("b3ff7f")]
public class BinarySelector : BTNode, ITaskAssignable<ConditionTask>, ITaskAssignable, IGraphElement
{
	[Tooltip("如果为True，调节点会每帧重新评估")]
	public bool dynamic;

	[SerializeField]
	private ConditionTask _condition;

	private int succeedIndex;

	public override int maxOutConnections => 2;

	public override Alignment2x2 commentsAlignment => Alignment2x2.Right;

	public override string name => base.name.ToUpper();

	public Task task
	{
		get
		{
			return condition;
		}
		set
		{
			condition = (ConditionTask)value;
		}
	}

	private ConditionTask condition
	{
		get
		{
			return _condition;
		}
		set
		{
			_condition = value;
		}
	}

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (condition == null || outConnections.Count < 2)
		{
			return Status.Optional;
		}
		if (status == Status.Resting)
		{
			condition.Enable(agent, blackboard);
		}
		if (dynamic || status == Status.Resting)
		{
			int num = succeedIndex;
			succeedIndex = ((!condition.Check(agent, blackboard)) ? 1 : 0);
			if (succeedIndex != num)
			{
				outConnections.get_Item(num).Reset();
			}
		}
		return outConnections.get_Item(succeedIndex).Execute(agent, blackboard);
	}

	protected override void OnReset()
	{
		if (condition != null)
		{
			condition.Disable();
		}
	}
}
