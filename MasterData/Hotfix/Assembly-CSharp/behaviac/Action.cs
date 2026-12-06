using System.Collections.Generic;

namespace behaviac;

public class Action : BehaviorNode
{
	private class ActionTask : LeafTask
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
			return ((Action)GetNode()).Execute(pAgent, childStatus);
		}
	}

	protected IMethod m_method;

	protected IMethod m_resultFunctor;

	protected EBTStatus m_resultOption;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
			if (property_t2.name == "Method")
			{
				if (!string.IsNullOrEmpty(property_t2.value))
				{
					m_method = AgentMeta.ParseMethod(property_t2.value);
				}
			}
			else if (property_t2.name == "ResultOption")
			{
				if (property_t2.value == "BT_INVALID")
				{
					m_resultOption = EBTStatus.BT_INVALID;
				}
				else if (property_t2.value == "BT_FAILURE")
				{
					m_resultOption = EBTStatus.BT_FAILURE;
				}
				else if (property_t2.value == "BT_RUNNING")
				{
					m_resultOption = EBTStatus.BT_RUNNING;
				}
				else
				{
					m_resultOption = EBTStatus.BT_SUCCESS;
				}
			}
			else if (property_t2.name == "ResultFunctor" && !string.IsNullOrEmpty(property_t2.value))
			{
				m_resultFunctor = AgentMeta.ParseMethod(property_t2.value);
			}
		}
	}

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is Action))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	public EBTStatus Execute(Agent pAgent, EBTStatus childStatus)
	{
		EBTStatus eBTStatus = EBTStatus.BT_SUCCESS;
		if (m_method != null)
		{
			if (m_resultOption != EBTStatus.BT_INVALID)
			{
				m_method.Run(pAgent);
				return m_resultOption;
			}
			if (m_resultFunctor != null)
			{
				return ((TValue<EBTStatus>)m_resultFunctor.GetIValue(pAgent, m_method)).value;
			}
			return ((TValue<EBTStatus>)m_method.GetIValue(pAgent)).value;
		}
		return update_impl(pAgent, childStatus);
	}

	protected override BehaviorTask createTask()
	{
		return new ActionTask();
	}
}
