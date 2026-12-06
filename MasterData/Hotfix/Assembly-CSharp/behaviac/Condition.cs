using System.Collections.Generic;

namespace behaviac;

public class Condition : ConditionBase
{
	private class ConditionTask : ConditionBaseTask
	{
		public override void copyto(BehaviorTask target)
		{
			base.copyto(target);
		}

		public override void save(ISerializableNode node)
		{
			base.save(node);
		}

		public override void load(ISerializableNode node)
		{
			base.load(node);
		}

		protected override bool onenter(Agent pAgent)
		{
			return true;
		}

		protected override void onexit(Agent pAgent, EBTStatus s)
		{
		}

		protected override EBTStatus update(Agent pAgent, EBTStatus childStatus)
		{
			if (!((Condition)GetNode()).Evaluate(pAgent))
			{
				return EBTStatus.BT_FAILURE;
			}
			return EBTStatus.BT_SUCCESS;
		}
	}

	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr;

	protected EOperatorType m_operator = EOperatorType.E_EQUAL;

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
				else
				{
					m_opl = AgentMeta.ParseMethod(property_t2.value);
				}
			}
			else if (property_t2.name == "Operator")
			{
				m_operator = OperationUtils.ParseOperatorType(property_t2.value);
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
		if (!(pTask.GetNode() is Condition))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public override bool Evaluate(Agent pAgent)
	{
		if (m_opl != null && m_opr != null)
		{
			return m_opl.Compare(pAgent, m_opr, m_operator);
		}
		EBTStatus childStatus = EBTStatus.BT_INVALID;
		return update_impl(pAgent, childStatus) == EBTStatus.BT_SUCCESS;
	}

	protected override BehaviorTask createTask()
	{
		return new ConditionTask();
	}
}
