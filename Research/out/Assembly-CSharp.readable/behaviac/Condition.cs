using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class Condition : ConditionBase
{
	private class ConditionTask : _0024C
	{
		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			if (!((Condition)_0024rD())._0024GZc(p1))
			{
				return EBTStatus.BT_FAILURE;
			}
			return EBTStatus.BT_SUCCESS;
		}
	}

	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr;

	protected EOperatorType m_operator = EOperatorType.E_EQUAL;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Condition))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public override bool _0024GZc(Agent p1)
	{
		if (m_opl != null && m_opr != null)
		{
			return m_opl._0024Kzc(p1, m_opr, m_operator);
		}
		EBTStatus p2 = EBTStatus.BT_INVALID;
		return _0024LZc(p1, p2) == EBTStatus.BT_SUCCESS;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new ConditionTask();
	}
}
