using System.Collections.Generic;

namespace behaviac;

public class Sequence : BehaviorNode
{
	public class SequenceTask : CompositeTask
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
			m_activeChildIndex = 0;
			return true;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
			base._0024dUc(_1, _1);
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			return (m_node as Sequence)._0024Ne(_1, _1, ref m_activeChildIndex, m_children);
		}
	}

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is Sequence))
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
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	public EBTStatus _0024Ne(Agent _1, EBTStatus _1, ref int _1, List<BehaviorTask> _1)
	{
		EBTStatus eBTStatus = _1;
		while (true)
		{
			if (eBTStatus == EBTStatus.BT_RUNNING)
			{
				BehaviorTask behaviorTask = _1.get_Item(_1);
				if (_0024oe(_1))
				{
					return EBTStatus.BT_FAILURE;
				}
				eBTStatus = behaviorTask._0024KD(_1);
			}
			if (eBTStatus != EBTStatus.BT_SUCCESS)
			{
				return eBTStatus;
			}
			_1++;
			if (_1 >= _1.Count)
			{
				break;
			}
			eBTStatus = EBTStatus.BT_RUNNING;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public bool _0024oe(Agent _1)
	{
		return _0024eD(_1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new SequenceTask();
	}
}
