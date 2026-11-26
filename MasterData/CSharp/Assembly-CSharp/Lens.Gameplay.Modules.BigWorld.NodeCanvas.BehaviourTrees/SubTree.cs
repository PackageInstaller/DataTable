using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

[Name("Sub Tree", 0)]
[Description("Executes a sub Behaviour Tree. The status of the root node in the SubTree will be returned.")]
[Icon("BT", false, "")]
[DropReferenceType(typeof(BehaviourTree))]
public class SubTree : BTNodeNested<BehaviourTree>
{
	[SerializeField]
	[ExposeField]
	private BBParameter<BehaviourTree> _subTree;

	[SerializeField]
	[ExposeField]
	[Name("变量实时同步到子树", 0)]
	private BBParameter<bool> _variablesSyncAlways = false;

	[NonSerialized]
	private bool m_waitingForInstance;

	[NonSerialized]
	private bool m_started;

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
				if (!this.TryStartSubGraph(agent))
				{
					m_waitingForInstance = this.IsInstancePending();
					if (currentInstance != null && currentInstance.serializationHalted)
					{
						m_waitingForInstance = false;
						return Status.Failure;
					}
					if (!m_waitingForInstance)
					{
						return Status.Failure;
					}
					return Status.Running;
				}
				m_waitingForInstance = false;
				m_started = true;
				if (_variablesSyncAlways.value && currentInstance != null)
				{
					this.TryBindWritableMappedVariables();
				}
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
				if (!this.TryStartSubGraph(agent))
				{
					if (currentInstance != null)
					{
						_ = currentInstance.serializationHalted;
						return Status.Failure;
					}
					return Status.Failure;
				}
				m_started = true;
				if (_variablesSyncAlways.value && currentInstance != null)
				{
					this.TryBindWritableMappedVariables();
				}
			}
		}
		if (currentInstance == null)
		{
			return Status.Running;
		}
		currentInstance.UpdateGraph(graph.deltaTime);
		if (currentInstance.repeat && currentInstance.rootStatus != Status.Running)
		{
			this.TryReadAndUnbindMappedVariables();
			this.TryUnbindWritableMappedVariables();
		}
		return currentInstance.rootStatus;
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
