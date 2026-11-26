using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Sub FSM", 0)]
[Description("Executes a sub FSM. Returns Running while the sub FSM is active. If a Success or Failure State is selected, then it will return Success or Failure as soon as the Nested FSM enters that state at which point the sub FSM will also be stoped. If the sub FSM ends otherwise, this node will return Success.")]
[Icon("FSM", false, "")]
[DropReferenceType(typeof(FSM))]
public class NestedFSM : BTNodeNested<FSM>
{
	[SerializeField]
	[ExposeField]
	[Name("Sub FSM", 0)]
	private BBParameter<FSM> _nestedFSM;

	[HideInInspector]
	public string successState;

	[HideInInspector]
	public string failureState;

	[NonSerialized]
	private bool m_waitingForInstance;

	[NonSerialized]
	private bool m_started;

	public override FSM subGraph
	{
		get
		{
			return _nestedFSM.value;
		}
		set
		{
			_nestedFSM.value = value;
		}
	}

	public override BBParameter subGraphParameter => _nestedFSM;

	protected override Status OnExecute(Component agent, IBlackboard blackboard)
	{
		if (m_waitingForInstance)
		{
			if (this.IsInstancePending())
			{
				return Status.Running;
			}
			m_waitingForInstance = false;
		}
		if (this.IsInstancePending())
		{
			m_waitingForInstance = true;
			return Status.Running;
		}
		if (GraphAsyncSubGraphSwitch.Enabled)
		{
			if (subGraph == null)
			{
				m_waitingForInstance = false;
				return Status.Optional;
			}
			if (!m_started)
			{
				if (currentInstance != null && currentInstance.serializationHalted)
				{
					m_waitingForInstance = false;
					return Status.Failure;
				}
				if ((currentInstance ?? subGraph).primeNode == null)
				{
					m_waitingForInstance = false;
					return Status.Optional;
				}
				status = Status.Running;
				if (!this.TryStartSubGraph(agent, OnFSMFinish))
				{
					m_waitingForInstance = this.IsInstancePending();
					if (currentInstance != null && currentInstance.serializationHalted)
					{
						m_waitingForInstance = false;
						status = Status.Failure;
					}
					if (!m_waitingForInstance)
					{
						status = Status.Failure;
					}
					return status;
				}
				m_waitingForInstance = false;
				m_started = true;
			}
			if (currentInstance == null || currentInstance.serializationHalted)
			{
				return Status.Failure;
			}
			if (currentInstance.primeNode == null)
			{
				return Status.Optional;
			}
		}
		else
		{
			if (subGraph == null || subGraph.primeNode == null)
			{
				return Status.Optional;
			}
			if (!m_started)
			{
				status = Status.Running;
				this.TryStartSubGraph(agent, OnFSMFinish);
				m_started = true;
			}
		}
		if (currentInstance == null || status != Status.Running)
		{
			return status;
		}
		currentInstance.UpdateGraph(graph.deltaTime);
		if (!string.IsNullOrEmpty(successState) && currentInstance.currentStateName == successState)
		{
			currentInstance.Stop();
			return Status.Success;
		}
		if (!string.IsNullOrEmpty(failureState) && currentInstance.currentStateName == failureState)
		{
			currentInstance.Stop(success: false);
			return Status.Failure;
		}
		return status;
	}

	private void OnFSMFinish(bool success)
	{
		if (status == Status.Running)
		{
			status = (success ? Status.Success : Status.Failure);
		}
	}

	protected override void OnReset()
	{
		m_waitingForInstance = false;
		m_started = false;
		if (currentInstance != null)
		{
			currentInstance.Stop();
		}
	}

	public override void OnGraphStoped()
	{
		m_waitingForInstance = false;
		m_started = false;
	}
}
