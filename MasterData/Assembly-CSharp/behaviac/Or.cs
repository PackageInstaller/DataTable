using System.Collections.Generic;

namespace behaviac;

public class Or : ConditionBase
{
	private class OrTask : Selector.SelectorTask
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

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				EBTStatus eBTStatus = m_children.get_Item(i)._0024KD(p1);
				if (eBTStatus == EBTStatus.BT_SUCCESS)
				{
					return eBTStatus;
				}
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Or))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public override bool _0024GZc(Agent p1)
	{
		bool flag = true;
		for (int i = 0; i < m_children.Count; i++)
		{
			flag = m_children.get_Item(i)._0024GZc(p1);
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new OrTask();
	}
}
