using System.Collections.Generic;

namespace behaviac;

public class BehaviorTreeTask : SingeChildTask
{
	private Dictionary<uint, IInstantiatedVariable> m_localVars = new Dictionary<uint, IInstantiatedVariable>();

	private List<BehaviorTask> m_states;

	public Dictionary<uint, IInstantiatedVariable> LocalVars => m_localVars;

	internal void SetVariable<VariableType>(string variableName, VariableType value)
	{
		uint key = Utils.MakeVariableId(variableName);
		if (LocalVars.ContainsKey(key))
		{
			((CVariable<VariableType>)LocalVars.get_Item(key))?.SetValue(null, value);
		}
	}

	internal void AddVariables(Dictionary<uint, IInstantiatedVariable> vars)
	{
		if (vars == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, IInstantiatedVariable> var in vars)
		{
			LocalVars.set_Item(var.Key, var.Value);
		}
	}

	public override void Init(BehaviorNode node)
	{
		base.Init(node);
		if (m_node != null)
		{
			((BehaviorTree)m_node).InstantiatePars(LocalVars);
		}
	}

	public override void Clear()
	{
		m_root = null;
		if (m_node != null)
		{
			((BehaviorTree)m_node).UnInstantiatePars(LocalVars);
		}
		base.Clear();
	}

	public void SetRootTask(BehaviorTask pRoot)
	{
		addChild(pRoot);
	}

	public void CopyTo(BehaviorTreeTask target)
	{
		copyto(target);
	}

	public void Save(ISerializableNode node)
	{
	}

	public void Load(ISerializableNode node)
	{
		load(node);
	}

	public string GetName()
	{
		return (m_node as BehaviorTree).GetName();
	}

	public EBTStatus resume(Agent pAgent, EBTStatus status)
	{
		return resume_branch(pAgent, status);
	}

	protected override bool onenter(Agent pAgent)
	{
		pAgent.LogJumpTree(GetName());
		return true;
	}

	protected override void onexit(Agent pAgent, EBTStatus s)
	{
		pAgent.ExcutingTreeTask = null;
		pAgent.LogReturnTree(GetName());
		base.onexit(pAgent, s);
	}

	public BehaviorTask GetChildById(int nodeId)
	{
		if (m_states != null && m_states.Count > 0)
		{
			for (int i = 0; i < m_states.Count; i++)
			{
				BehaviorTask behaviorTask = m_states.get_Item(i);
				if (behaviorTask.GetId() == nodeId)
				{
					return behaviorTask;
				}
			}
		}
		return null;
	}

	protected override EBTStatus update_current(Agent pAgent, EBTStatus childStatus)
	{
		pAgent.ExcutingTreeTask = this;
		BehaviorTree behaviorTree = (BehaviorTree)m_node;
		EBTStatus eBTStatus = EBTStatus.BT_RUNNING;
		if (behaviorTree.IsFSM)
		{
			return update(pAgent, childStatus);
		}
		return base.update_current(pAgent, childStatus);
	}

	protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
	{
		if (childStatus != EBTStatus.BT_RUNNING)
		{
			return childStatus;
		}
		return base.update(pAgent, childStatus);
	}
}
