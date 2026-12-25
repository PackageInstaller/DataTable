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

		public virtual bool _0024iZc(List<property_t> p1)
		{
			for (int i = 0; i < p1.Count; i++)
			{
				property_t property_t2 = p1.get_Item(i);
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

		public bool _0024hd(Agent p1)
		{
			bool result = false;
			if (m_operator == EOperatorType.E_INVALID)
			{
				if (m_opl != null && m_opl is IMethod method)
				{
					method._0024Dzc(p1);
					result = true;
				}
			}
			else if (m_operator == EOperatorType.E_ASSIGN)
			{
				if (m_opl != null)
				{
					m_opl._0024Jzc(p1, m_opr2);
					result = true;
				}
			}
			else if (m_operator >= EOperatorType.E_ADD && m_operator <= EOperatorType.E_DIV)
			{
				if (m_opl != null)
				{
					m_opl._0024lzc(p1, m_opr1, m_opr2, m_operator);
					result = true;
				}
			}
			else if (m_operator >= EOperatorType.E_EQUAL && m_operator <= EOperatorType.E_LESSEQUAL && m_opl != null)
			{
				result = m_opl._0024Kzc(p1, m_opr2, m_operator);
			}
			return result;
		}
	}

	protected ActionConfig m_ActionConfig;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		m_ActionConfig._0024iZc(p3);
	}

	public override bool _0024GZc(Agent p1)
	{
		bool flag = m_ActionConfig._0024hd(p1);
		if (!flag)
		{
			EBTStatus p2 = EBTStatus.BT_INVALID;
			flag = EBTStatus.BT_SUCCESS == _0024LZc(p1, p2);
		}
		return flag;
	}

	public virtual bool _0024hZc(Agent p1, EBTStatus p2)
	{
		bool flag = m_ActionConfig._0024hd(p1);
		if (!flag)
		{
			EBTStatus p3 = EBTStatus.BT_INVALID;
			flag = EBTStatus.BT_SUCCESS == _0024LZc(p1, p3);
		}
		return flag;
	}

	protected override BehaviorTask _0024HZc()
	{
		return null;
	}
}
