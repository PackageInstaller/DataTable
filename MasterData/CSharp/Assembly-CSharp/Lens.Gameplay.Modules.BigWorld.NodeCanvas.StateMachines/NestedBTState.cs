using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

[Name("Sub BehaviourTree", 0)]
[Description("Execute a Behaviour Tree OnEnter. OnExit that Behavior Tree will be stoped or paused based on the relevant specified setting. You can optionaly specify a Success Event and a Failure Event which will be sent when the BT's root node status returns either of the two. If so, use alongside with a CheckEvent on a transition.")]
[DropReferenceType(typeof(BehaviourTree))]
[Icon("BT", false, "")]
public class NestedBTState : FSMStateNested<BehaviourTree>
{
	public enum BTExecutionMode
	{
		Once,
		Repeat
	}

	public enum BTExitMode
	{
		StopAndRestart,
		PauseAndResume
	}

	[SerializeField]
	[ExposeField]
	[Name("Sub Tree", 0)]
	private BBParameter<BehaviourTree> _nestedBT;

	[Tooltip("What will happen to the BT when this state exits.")]
	public BTExitMode exitMode;

	[Tooltip("Sould the BT repeat?")]
	public BTExecutionMode executionMode = BTExecutionMode.Repeat;

	[DimIfDefault]
	[Tooltip("The event to send when the BT finish in Success.")]
	public string successEvent;

	[DimIfDefault]
	[Tooltip("The event to send when the BT finish in Failure.")]
	public string failureEvent;

	[NonSerialized]
	private bool m_waitingForInstance;

	[NonSerialized]
	private bool m_started;

	public override BehaviourTree subGraph
	{
		get
		{
			return _nestedBT.value;
		}
		set
		{
			_nestedBT.value = value;
		}
	}

	public override BBParameter subGraphParameter => _nestedBT;

	protected override void OnEnter()
	{
		m_waitingForInstance = false;
		m_started = false;
		if (subGraph == null)
		{
			Finish(inSuccess: false);
			return;
		}
		currentInstance = (BehaviourTree)this.CheckInstance();
		if (!StartNestedBT())
		{
			if (this.IsInstancePending())
			{
				m_waitingForInstance = true;
			}
			else
			{
				Finish(inSuccess: false);
			}
		}
		else
		{
			m_started = true;
			OnUpdate();
		}
	}

	private bool StartNestedBT()
	{
		if (currentInstance == null || this.IsInstancePending() || currentInstance.serializationHalted || currentInstance.primeNode == null)
		{
			return false;
		}
		currentInstance.repeat = executionMode == BTExecutionMode.Repeat;
		currentInstance.updateInterval = 0f;
		return this.TryStartSubGraph(graph.agent, OnFinish);
	}

	protected override void OnUpdate()
	{
		if (m_waitingForInstance)
		{
			if (this.IsInstancePending())
			{
				return;
			}
			m_waitingForInstance = false;
			if (status != Status.Running || m_started)
			{
				return;
			}
			if (!StartNestedBT())
			{
				Finish(inSuccess: false);
				return;
			}
			m_started = true;
		}
		if (status == Status.Running && m_started && !(currentInstance == null))
		{
			currentInstance.UpdateGraph(graph.deltaTime);
			if (!string.IsNullOrEmpty(successEvent) && currentInstance.rootStatus == Status.Success)
			{
				currentInstance.Stop();
			}
			if (!string.IsNullOrEmpty(failureEvent) && currentInstance.rootStatus == Status.Failure)
			{
				currentInstance.Stop(success: false);
			}
		}
	}

	private void OnFinish(bool success)
	{
		if (status == Status.Running)
		{
			this.TryReadAndUnbindMappedVariables();
			if (!string.IsNullOrEmpty(successEvent) & success)
			{
				SendEvent(successEvent);
			}
			if (!string.IsNullOrEmpty(failureEvent) && !success)
			{
				SendEvent(failureEvent);
			}
			Finish(success);
		}
	}

	protected override void OnExit()
	{
		m_waitingForInstance = false;
		m_started = false;
		if (currentInstance != null)
		{
			if (status == Status.Running)
			{
				this.TryReadAndUnbindMappedVariables();
			}
			if (exitMode == BTExitMode.StopAndRestart)
			{
				currentInstance.Stop();
			}
			else
			{
				currentInstance.Pause();
			}
		}
	}
}
