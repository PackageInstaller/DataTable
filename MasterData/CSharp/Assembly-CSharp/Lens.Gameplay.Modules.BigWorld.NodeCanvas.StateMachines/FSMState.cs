using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

[Color("ff6d53")]
public abstract class FSMState : FSMNode, IState
{
	public enum TransitionEvaluationMode
	{
		CheckContinuously,
		CheckAfterStateFinished,
		CheckManually
	}

	[SerializeField]
	private TransitionEvaluationMode _transitionEvaluation;

	private bool _hasInit;

	public override bool allowAsPrime => true;

	public override bool canSelfConnect => true;

	public override int maxInConnections => -1;

	public override int maxOutConnections => -1;

	public TransitionEvaluationMode transitionEvaluation
	{
		get
		{
			return _transitionEvaluation;
		}
		set
		{
			_transitionEvaluation = value;
		}
	}

	public FSMConnection[] GetTransitions()
	{
		FSMConnection[] array = new FSMConnection[outConnections.Count];
		for (int i = 0; i < outConnections.Count; i++)
		{
			array[i] = (FSMConnection)outConnections.get_Item(i);
		}
		return array;
	}

	public void Finish()
	{
		Finish(Status.Success);
	}

	public void Finish(bool inSuccess)
	{
		Finish(inSuccess ? Status.Success : Status.Failure);
	}

	public void Finish(Status status)
	{
		base.status = status;
	}

	public override void OnGraphPaused()
	{
		if (status == Status.Running)
		{
			OnPause();
		}
	}

	protected override bool CanConnectFromSource(Node sourceNode)
	{
		if (IsChildOf(sourceNode))
		{
			return false;
		}
		return true;
	}

	protected override bool CanConnectToTarget(Node targetNode)
	{
		if (IsParentOf(targetNode))
		{
			return false;
		}
		return true;
	}

	protected sealed override Status OnExecute(Component agent, IBlackboard bb)
	{
		if (!_hasInit)
		{
			_hasInit = true;
			OnInit();
		}
		if (status == Status.Resting)
		{
			status = Status.Running;
			for (int i = 0; i < outConnections.Count; i++)
			{
				((FSMConnection)outConnections.get_Item(i)).EnableCondition(agent, bb);
			}
			OnEnter();
		}
		else
		{
			bool flag = transitionEvaluation == TransitionEvaluationMode.CheckContinuously;
			bool flag2 = transitionEvaluation == TransitionEvaluationMode.CheckAfterStateFinished && status != Status.Running;
			if (flag | flag2)
			{
				CheckTransitions();
			}
			if (status == Status.Running)
			{
				OnUpdate();
			}
		}
		return status;
	}

	public bool CheckTransitions()
	{
		for (int i = 0; i < outConnections.Count; i++)
		{
			FSMConnection fSMConnection = (FSMConnection)outConnections.get_Item(i);
			ConditionTask condition = fSMConnection.condition;
			if (fSMConnection.isActive)
			{
				if ((condition != null && condition.Check(graphAgent, graphBlackboard)) || (condition == null && status != Status.Running))
				{
					FSM.EnterState((FSMState)fSMConnection.targetNode, fSMConnection.transitionCallMode);
					fSMConnection.status = Status.Success;
					return true;
				}
				fSMConnection.status = Status.Failure;
			}
		}
		return false;
	}

	protected sealed override void OnReset()
	{
		for (int i = 0; i < outConnections.Count; i++)
		{
			((FSMConnection)outConnections.get_Item(i)).DisableCondition();
		}
		OnExit();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnEnter()
	{
	}

	protected virtual void OnUpdate()
	{
	}

	protected virtual void OnExit()
	{
	}

	protected virtual void OnPause()
	{
	}
}
