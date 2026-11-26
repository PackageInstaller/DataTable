using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

[Name("Sub FSM", 0)]
[Description("Execute a sub FSM OnEnter, and Stop that FSM OnExit. This state is Finished only when and if the sub FSM is finished as well.")]
[DropReferenceType(typeof(FSM))]
[Icon("FSM", false, "")]
public class NestedFSMState : FSMStateNested<FSM>
{
	public enum FSMExitMode
	{
		StopAndRestart,
		PauseAndResume
	}

	[SerializeField]
	[ExposeField]
	[Name("Sub FSM", 0)]
	private BBParameter<FSM> _nestedFSM;

	[Tooltip("What will happen to the sub FSM when this state exits.")]
	public FSMExitMode exitMode;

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

	protected override void OnEnter()
	{
		m_waitingForInstance = false;
		m_started = false;
		if (subGraph == null)
		{
			Finish(inSuccess: false);
		}
		else if (!this.TryStartSubGraph(graphAgent, Finish))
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
			if (!this.TryStartSubGraph(graphAgent, Finish))
			{
				Finish(inSuccess: false);
				return;
			}
			m_started = true;
		}
		if (status == Status.Running && m_started && !(currentInstance == null))
		{
			currentInstance.UpdateGraph(graph.deltaTime);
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
			if (exitMode == FSMExitMode.StopAndRestart)
			{
				currentInstance.Stop();
			}
			else
			{
				currentInstance.Pause();
			}
		}
	}

	public override void OnGraphStoped()
	{
		m_waitingForInstance = false;
		m_started = false;
	}
}
