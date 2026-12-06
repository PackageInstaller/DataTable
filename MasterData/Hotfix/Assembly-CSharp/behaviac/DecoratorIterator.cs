using System.Collections.Generic;

namespace behaviac;

public class DecoratorIterator : DecoratorNode
{
	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Opl")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_opl = AgentMeta.ParseProperty(property_t2.value);
				}
			}
			else if (property_t2.name == "Opr")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_opr = AgentMeta.ParseProperty(property_t2.value);
				}
				else
				{
					m_opr = AgentMeta.ParseMethod(property_t2.value);
				}
			}
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is DecoratorIterator))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public bool IterateIt(Agent pAgent, int index, ref int count)
	{
		if (m_opl != null && m_opr != null)
		{
			count = m_opr.GetCount(pAgent);
			if (index >= 0 && index < count)
			{
				m_opl.SetValue(pAgent, m_opr, index);
				return true;
			}
		}
		return false;
	}

	protected override BehaviorTask createTask()
	{
		return null;
	}
}
