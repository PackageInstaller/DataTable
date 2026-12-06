using System.Collections.Generic;

namespace behaviac;

public class ReferencedBehavior : BehaviorNode
{
	public class ReferencedBehaviorTask : SingeChildTask
	{
		private int m_nextStateId = -1;

		private BehaviorTreeTask m_subTree;

		protected override bool CheckPreconditions(Agent pAgent, bool bIsAlive)
		{
			return base.CheckPreconditions(pAgent, bIsAlive);
		}

		public override int GetNextStateId()
		{
			return m_nextStateId;
		}

		public override bool onevent(Agent pAgent, string eventName, Dictionary<uint, IInstantiatedVariable> eventPrams)
		{
			if (m_status == EBTStatus.BT_RUNNING && m_node.HasEvents() && !m_subTree.onevent(pAgent, eventName, eventPrams))
			{
				return false;
			}
			return true;
		}

		protected override bool onenter(Agent pAgent)
		{
			if (GetNode() is ReferencedBehavior referencedBehavior)
			{
				m_nextStateId = -1;
				string referencedTree = referencedBehavior.GetReferencedTree(pAgent);
				if (m_subTree == null || referencedTree != m_subTree.GetName())
				{
					if (m_subTree != null)
					{
						Workspace.Instance.DestroyBehaviorTreeTask(m_subTree, pAgent);
					}
					m_subTree = Workspace.Instance.CreateBehaviorTreeTask(referencedTree);
					referencedBehavior.SetTaskParams(pAgent, m_subTree);
				}
				else if (m_subTree != null)
				{
					m_subTree.reset(pAgent);
				}
				referencedBehavior.SetTaskParams(pAgent, m_subTree);
				return true;
			}
			return false;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
			base.onexit(pAgent, s);
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			if (GetNode() is ReferencedBehavior referencedBehavior)
			{
				EBTStatus eBTStatus = m_subTree.exec(pAgent);
				if (State.UpdateTransitions(pAgent, referencedBehavior, referencedBehavior.m_transitions, ref m_nextStateId, eBTStatus))
				{
					if (eBTStatus == EBTStatus.BT_RUNNING)
					{
						m_subTree.abort(pAgent);
					}
					eBTStatus = EBTStatus.BT_SUCCESS;
				}
				return eBTStatus;
			}
			return EBTStatus.BT_INVALID;
		}
	}

	protected List<Transition> m_transitions;

	protected IInstanceMember m_referencedBehaviorPath;

	protected IMethod m_taskMethod;

	private Task m_taskNode;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "ReferenceBehavior")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_referencedBehaviorPath = AgentMeta.ParseProperty(property_t2.value);
				}
				else
				{
					m_referencedBehaviorPath = AgentMeta.ParseMethod(property_t2.value);
				}
				string referencedTree = GetReferencedTree(null);
				bool flag = true;
				if (string.IsNullOrEmpty(referencedTree))
				{
					continue;
				}
				if (Config.PreloadBehaviors)
				{
					BehaviorTree behaviorTree = Workspace.Instance.LoadBehaviorTree(referencedTree);
					if (behaviorTree != null)
					{
						flag = behaviorTree.HasEvents();
					}
				}
				m_bHasEvents |= flag;
			}
			else if (property_t2.name == "Task")
			{
				m_taskMethod = AgentMeta.ParseMethod(property_t2.value);
			}
		}
	}

	public override void Attach(BehaviorNode pAttachment, bool bIsPrecondition, bool bIsEffector, bool bIsTransition)
	{
		if (bIsTransition)
		{
			if (m_transitions == null)
			{
				m_transitions = new List<Transition>();
			}
			Transition item = pAttachment as Transition;
			m_transitions.Add(item);
		}
		else
		{
			base.Attach(pAttachment, bIsPrecondition, bIsEffector, bIsTransition);
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is ReferencedBehavior))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new ReferencedBehaviorTask();
	}

	public virtual string GetReferencedTree(Agent pAgent)
	{
		if (m_referencedBehaviorPath != null)
		{
			return ((CInstanceMember<string>)m_referencedBehaviorPath).GetValue(pAgent);
		}
		return string.Empty;
	}

	public void SetTaskParams(Agent agent, BehaviorTreeTask treeTask)
	{
		if (m_taskMethod != null)
		{
			m_taskMethod.SetTaskParams(agent, treeTask);
		}
	}

	public Task RootTaskNode(Agent pAgent)
	{
		if (m_taskNode == null)
		{
			string referencedTree = GetReferencedTree(pAgent);
			BehaviorTree behaviorTree = Workspace.Instance.LoadBehaviorTree(referencedTree);
			if (behaviorTree != null && behaviorTree.GetChildrenCount() == 1)
			{
				BehaviorNode child = behaviorTree.GetChild(0);
				m_taskNode = child as Task;
			}
		}
		return m_taskNode;
	}
}
