using System.Collections.Generic;

namespace behaviac;

public class Task : BehaviorNode
{
	public const string LOCAL_TASK_PARAM_PRE = "_$local_task_param_$_";

	protected IMethod m_task;

	protected bool m_bHTN;

	public bool IsHTN => m_bHTN;

	public int FindMethodIndex(Method method)
	{
		for (int i = 0; i < GetChildrenCount(); i++)
		{
			if (GetChild(i) == method)
			{
				return i;
			}
		}
		return -1;
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Task))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new TaskTask();
	}

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Prototype")
			{
				m_task = AgentMeta.ParseMethod(property_t2.value);
			}
			else if (property_t2.name == "IsHTN")
			{
				m_bHTN = property_t2.value == "true";
			}
		}
	}
}
