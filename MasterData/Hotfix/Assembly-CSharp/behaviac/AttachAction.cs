using System.Collections.Generic;

namespace behaviac;

public class AttachAction : BehaviorNode
{
	public class ActionConfig
	{
		protected IInstanceMember m_opl;

		protected IInstanceMember m_opr1;

		protected IInstanceMember m_opr2;

		public EOperatorType m_operator;

		protected ActionConfig()
		{
		}

		public virtual bool load(List<property_t> properties)
		{
			for (int i = 0; i < properties.Count; i++)
			{
				property_t property_t2 = properties.get_Item(i);
				if (property_t2.name == "Opl")
				{
					if (StringUtils.IsValidString(property_t2.value))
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
				}
				else if (property_t2.name == "Opr1")
				{
					if (StringUtils.IsValidString(property_t2.value))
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
				}
				else if (property_t2.name == "Operator")
				{
					m_operator = OperationUtils.ParseOperatorType(property_t2.value);
				}
				else if (property_t2.name == "Opr2" && StringUtils.IsValidString(property_t2.value))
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
			return m_opl != null;
		}

		public bool Execute(Agent pAgent)
		{
			bool result = false;
			if (m_operator == EOperatorType.E_INVALID)
			{
				if (m_opl != null && m_opl is IMethod method)
				{
					method.Run(pAgent);
					result = true;
				}
			}
			else if (m_operator == EOperatorType.E_ASSIGN)
			{
				if (m_opl != null)
				{
					m_opl.SetValue(pAgent, m_opr2);
					result = true;
				}
			}
			else if (m_operator >= EOperatorType.E_ADD && m_operator <= EOperatorType.E_DIV)
			{
				if (m_opl != null)
				{
					m_opl.Compute(pAgent, m_opr1, m_opr2, m_operator);
					result = true;
				}
			}
			else if (m_operator >= EOperatorType.E_EQUAL && m_operator <= EOperatorType.E_LESSEQUAL && m_opl != null)
			{
				result = m_opl.Compare(pAgent, m_opr2, m_operator);
			}
			return result;
		}
	}

	protected ActionConfig m_ActionConfig;

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		m_ActionConfig.load(properties);
	}

	public override bool Evaluate(Agent pAgent)
	{
		bool flag = m_ActionConfig.Execute(pAgent);
		if (!flag)
		{
			EBTStatus childStatus = EBTStatus.BT_INVALID;
			flag = EBTStatus.BT_SUCCESS == update_impl(pAgent, childStatus);
		}
		return flag;
	}

	public virtual bool Evaluate(Agent pAgent, EBTStatus status)
	{
		bool flag = m_ActionConfig.Execute(pAgent);
		if (!flag)
		{
			EBTStatus childStatus = EBTStatus.BT_INVALID;
			flag = EBTStatus.BT_SUCCESS == update_impl(pAgent, childStatus);
		}
		return flag;
	}

	protected override BehaviorTask createTask()
	{
		return null;
	}
}
