using System.Collections.Generic;

namespace behaviac;

public class Or : ConditionBase
{
	private class OrTask : Selector.SelectorTask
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

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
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

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Or))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	public override bool _0024Puc(Agent _1)
	{
		bool flag = true;
		for (int i = 0; i < m_children.Count; i++)
		{
			flag = m_children.get_Item(i)._0024Puc(_1);
			if (flag)
			{
				break;
			}
		}
		return flag;
	}

	protected override BehaviorTask _0024Quc()
	{
		return new OrTask();
	}
}
