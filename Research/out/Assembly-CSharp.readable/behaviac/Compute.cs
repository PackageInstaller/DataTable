using System.Collections.Generic;

namespace behaviac;

public class Compute : BehaviorNode
{
	private class ComputeTask : LeafTask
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
			EBTStatus result = EBTStatus.BT_SUCCESS;
			Compute compute = (Compute)_0024rD();
			if (compute.m_opl != null)
			{
				compute.m_opl._0024lzc(p1, compute.m_opr1, compute.m_opr2, compute.m_operator);
			}
			else
			{
				result = compute._0024LZc(p1, p2);
			}
			return result;
		}
	}

	protected IInstanceMember m_opl;

	protected IInstanceMember m_opr1;

	protected IInstanceMember m_opr2;

	protected EOperatorType m_operator;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "Opl")
			{
				m_opl = AgentMeta._0024vB(property_t2.value);
			}
			else if (property_t2.name == "Operator")
			{
				m_operator = OperationUtils._0024rc(property_t2.value);
			}
			else if (property_t2.name == "Opr1")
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
			else if (property_t2.name == "Opr2")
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
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Compute))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new ComputeTask();
	}
}
