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

		public virtual bool _0024ruc(List<property_t> _1)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				property_t property_t2 = _1.get_Item(i);
				if (property_t2.name == "Opl")
				{
					if (StringUtils._0024XC(property_t2.value))
					{
						if (property_t2.value.IndexOf('(') == -1)
						{
							m_opl = AgentMeta._0024vB(property_t2.value);
						}
						else
						{
							m_opl = AgentMeta._0024wB(property_t2.value);
						}
					}
				}
				else if (property_t2.name == "Opr1")
				{
					if (StringUtils._0024XC(property_t2.value))
					{
						if (property_t2.value.IndexOf('(') == -1)
						{
							m_opr1 = AgentMeta._0024vB(property_t2.value);
						}
						else
						{
							m_opr1 = AgentMeta._0024wB(property_t2.value);
						}
					}
				}
				else if (property_t2.name == "Operator")
				{
					m_operator = OperationUtils._0024rc(property_t2.value);
				}
				else if (property_t2.name == "Opr2" && StringUtils._0024XC(property_t2.value))
				{
					if (property_t2.value.IndexOf('(') == -1)
					{
						m_opr2 = AgentMeta._0024vB(property_t2.value);
					}
					else
					{
						m_opr2 = AgentMeta._0024wB(property_t2.value);
					}
				}
			}
			return m_opl != null;
		}

		public bool _0024hd(Agent _1)
		{
			bool result = false;
			if (m_operator == EOperatorType.E_INVALID)
			{
				if (m_opl != null && m_opl is IMethod method)
				{
					method._0024MTc(_1);
					result = true;
				}
			}
			else if (m_operator == EOperatorType.E_ASSIGN)
			{
				if (m_opl != null)
				{
					m_opl._0024STc(_1, m_opr2);
					result = true;
				}
			}
			else if (m_operator >= EOperatorType.E_ADD && m_operator <= EOperatorType.E_DIV)
			{
				if (m_opl != null)
				{
					m_opl._0024uTc(_1, m_opr1, m_opr2, m_operator);
					result = true;
				}
			}
			else if (m_operator >= EOperatorType.E_EQUAL && m_operator <= EOperatorType.E_LESSEQUAL && m_opl != null)
			{
				result = m_opl._0024TTc(_1, m_opr2, m_operator);
			}
			return result;
		}
	}

	protected ActionConfig m_ActionConfig;

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		m_ActionConfig._0024ruc(_1);
	}

	public override bool _0024Puc(Agent _1)
	{
		bool flag = m_ActionConfig._0024hd(_1);
		if (!flag)
		{
			EBTStatus eBTStatus = EBTStatus.BT_INVALID;
			flag = EBTStatus.BT_SUCCESS == _0024Uuc(_1, eBTStatus);
		}
		return flag;
	}

	public virtual bool _0024quc(Agent _1, EBTStatus _1)
	{
		bool flag = m_ActionConfig._0024hd(_1);
		if (!flag)
		{
			EBTStatus eBTStatus = EBTStatus.BT_INVALID;
			flag = EBTStatus.BT_SUCCESS == _0024Uuc(_1, eBTStatus);
		}
		return flag;
	}

	protected override BehaviorTask _0024Quc()
	{
		return null;
	}
}
