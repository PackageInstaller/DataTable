using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

[Name("Any State", 0)]
[Description("The transitions of this node will be constantly checked. If any becomes true, that transition will take place. This is not a state.")]
[Color("b3ff7f")]
public class AnyState : FSMNode, IUpdatable, IGraphElement
{
	[Tooltip("If enabled, a transition to an already running state will not happen.")]
	public bool dontRetriggerStates;

	public override string name => "FROM ANY STATE";

	public override int maxInConnections => 0;

	public override int maxOutConnections => -1;

	public override bool allowAsPrime => false;

	public override void OnGraphStarted()
	{
		for (int i = 0; i < outConnections.Count; i++)
		{
			(outConnections.get_Item(i) as FSMConnection).EnableCondition(graphAgent, graphBlackboard);
		}
	}

	public override void OnGraphStoped()
	{
		for (int i = 0; i < outConnections.Count; i++)
		{
			(outConnections.get_Item(i) as FSMConnection).DisableCondition();
		}
	}

	void IUpdatable.Update()
	{
		if (outConnections.Count == 0)
		{
			return;
		}
		status = Status.Running;
		for (int i = 0; i < outConnections.Count; i++)
		{
			FSMConnection fSMConnection = (FSMConnection)outConnections.get_Item(i);
			ConditionTask condition = fSMConnection.condition;
			if (fSMConnection.isActive && condition != null && (!dontRetriggerStates || FSM.currentState != (FSMState)fSMConnection.targetNode || FSM.currentState.status != Status.Running))
			{
				if (condition.Check(graphAgent, graphBlackboard))
				{
					FSM.EnterState((FSMState)fSMConnection.targetNode, fSMConnection.transitionCallMode);
					fSMConnection.status = Status.Success;
					break;
				}
				fSMConnection.status = Status.Failure;
			}
		}
	}
}
