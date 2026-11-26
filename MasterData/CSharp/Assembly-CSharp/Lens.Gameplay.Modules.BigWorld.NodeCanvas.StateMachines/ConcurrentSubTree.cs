using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.StateMachines;

[Name("Parallel Sub Behaviour Tree", -1)]
[Description("Execute a Sub Behaviour Tree in parallel and for as long as this FSM is running.")]
[Category("SubGraphs")]
[Color("ff64cb")]
public class ConcurrentSubTree : FSMNodeNested<BehaviourTree>, IUpdatable, IGraphElement
{
	[SerializeField]
	[ExposeField]
	[Name("Parallel Tree", 0)]
	protected BBParameter<BehaviourTree> _subTree;

	[NonSerialized]
	private bool m_waitingForInstance;

	[NonSerialized]
	private bool m_started;

	public override string name => base.name.ToUpper();

	public override int maxInConnections => 0;

	public override int maxOutConnections => 0;

	public override bool allowAsPrime => false;

	public override BehaviourTree subGraph
	{
		get
		{
			return _subTree.value;
		}
		set
		{
			_subTree.value = value;
		}
	}

	public override BBParameter subGraphParameter => _subTree;

	public override void OnGraphStarted()
	{
		m_waitingForInstance = false;
		m_started = false;
		if (subGraph == null)
		{
			return;
		}
		if (this.IsInstancePending())
		{
			status = Status.Running;
			m_waitingForInstance = true;
			return;
		}
		if (GraphAsyncSubGraphSwitch.Enabled)
		{
			BehaviourTree behaviourTree = currentInstance ?? subGraph;
			if (behaviourTree.serializationHalted)
			{
				status = Status.Failure;
				m_started = true;
				return;
			}
			if (behaviourTree.primeNode == null)
			{
				status = Status.Optional;
				m_started = true;
				return;
			}
		}
		status = Status.Running;
		if (!this.TryStartSubGraph(graphAgent, OnSubGraphFinish))
		{
			if (this.IsInstancePending())
			{
				m_waitingForInstance = true;
				return;
			}
			m_started = true;
			if (status == Status.Running)
			{
				status = Status.Failure;
			}
		}
		else
		{
			m_started = true;
		}
	}

	private void OnSubGraphFinish(bool success)
	{
		if (status == Status.Running)
		{
			status = (success ? Status.Success : Status.Failure);
		}
	}

	void IUpdatable.Update()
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
			if (!this.TryStartSubGraph(graphAgent, OnSubGraphFinish))
			{
				if (this.IsInstancePending())
				{
					m_waitingForInstance = true;
					return;
				}
				m_started = true;
				if (status == Status.Running)
				{
					status = Status.Failure;
				}
				return;
			}
			m_started = true;
		}
		if (m_started && status == Status.Running)
		{
			this.TryUpdateSubGraph();
		}
	}

	public override void OnGraphStoped()
	{
		m_waitingForInstance = false;
		m_started = false;
	}
}
