using System.Collections.Generic;

namespace behaviac;

public class Compute : BehaviorNode
{
	private class ComputeTask : LeafTask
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
			EBTStatus result = EBTStatus.BT_SUCCESS;
			Compute compute = (Compute)GetNode();
			if (compute.m_opl != null)
			{
				compute.m_opl.Compute(pAgent, compute.m_opr1, compute.m_opr2, compute.m_operator);
			}
			else
			{
				result = compute.update_impl(pAgent, childStatus);
			}
			return result;
		}
	}

	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr1;

	protected IInstanceMember m_opr2;

	protected EOperatorType m_operator;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Opl")
			{
				m_opl = AgentMeta.ParseProperty(property_t2.value);
			}
			else if (property_t2.name == "Operator")
			{
				m_operator = OperationUtils.ParseOperatorType(property_t2.value);
			}
			else if (property_t2.name == "Opr1")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_opr1 = AgentMeta.ParseProperty(property_t2.value);
				}
				else
				{
					m_opr1 = AgentMeta.ParseMethod(property_t2.value);
				}
			}
			else if (property_t2.name == "Opr2")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_opr2 = AgentMeta.ParseProperty(property_t2.value);
				}
				else
				{
					m_opr2 = AgentMeta.ParseMethod(property_t2.value);
				}
			}
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Compute))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return new ComputeTask();
	}
}
