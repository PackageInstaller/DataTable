using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class Condition : ConditionBase
{
	private class ConditionTask : _0024C
	{
		public override void _0024Xuc(BehaviorTask _1)
		{
			base._0024Xuc(_1);
		}

		public override void _0024yuc(ISerializableNode _1)
		{
			base._0024yuc(_1);
		}

		public override void _0024Yuc(ISerializableNode _1)
		{
			base._0024Yuc(_1);
		}

		protected override bool _0024CUc(Agent _1)
		{
			return true;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			if (!((Condition)_0024rD())._0024Puc(_1))
			{
				return EBTStatus.BT_FAILURE;
			}
			return EBTStatus.BT_SUCCESS;
		}
	}

	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr;

	protected EOperatorType m_operator = EOperatorType.E_EQUAL;

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Opl")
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
			else if (property_t2.name == "Operator")
			{
				m_operator = OperationUtils._0024rc(property_t2.value);
			}
			else if (property_t2.name == "Opr")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_opr = AgentMeta._0024vB(property_t2.value);
				}
				else
				{
					m_opr = AgentMeta._0024wB(property_t2.value);
				}
			}
		}
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Condition))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	public override bool _0024Puc(Agent _1)
	{
		if (m_opl != null && m_opr != null)
		{
			return m_opl._0024TTc(_1, m_opr, m_operator);
		}
		EBTStatus eBTStatus = EBTStatus.BT_INVALID;
		return _0024Uuc(_1, eBTStatus) == EBTStatus.BT_SUCCESS;
	}

	protected override BehaviorTask _0024Quc()
	{
		return new ConditionTask();
	}
}
