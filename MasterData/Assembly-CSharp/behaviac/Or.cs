using System.Collections.Generic;

namespace behaviac;

public class Or : ConditionBase
{
	private class OrTask : Selector.SelectorTask
	{
		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
		}

		public override void _0024uYc(ISerializableNode _1)
		{
			base._0024uYc(_1);
		}

		public override void _0024UYc(ISerializableNode _1)
		{
			base._0024UYc(_1);
		}

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			for (int i = 0; i < m_children.Count; i++)
			{
				EBTStatus eBTStatus = m_children.get_Item(i)._0024KD(_1);
				if (eBTStatus == EBTStatus.BT_SUCCESS)
				{
					return eBTStatus;
				}
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Or))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	public override bool _0024LYc(Agent _1)
	{
		bool flag = true;
		for (int i = 0; i < m_children.Count; i++)
		{
			flag = m_children.get_Item(i)._0024LYc(_1);
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	protected override BehaviorTask _0024MYc()
	{
		return new OrTask();
	}
}
