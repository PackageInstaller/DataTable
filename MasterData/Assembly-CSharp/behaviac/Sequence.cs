using System.Collections.Generic;

namespace behaviac;

public class Sequence : BehaviorNode
{
	public class SequenceTask : CompositeTask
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
			m_activeChildIndex = 0;
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			base._0024uZc(p1, p2);
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			return (m_node as Sequence)._0024Ne(p1, p2, ref m_activeChildIndex, m_children);
		}
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is Sequence))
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
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	public EBTStatus _0024Ne(Agent p1, EBTStatus p2, ref int p3, List<BehaviorTask> p4)
	{
		EBTStatus eBTStatus = p2;
		while (true)
		{
			if (eBTStatus == EBTStatus.BT_RUNNING)
			{
				BehaviorTask behaviorTask = p4.get_Item(p3);
				if (_0024oe(p1))
				{
					return EBTStatus.BT_FAILURE;
				}
				eBTStatus = behaviorTask._0024KD(p1);
			}
			if (eBTStatus != EBTStatus.BT_SUCCESS)
			{
				return eBTStatus;
			}
			p3++;
			if (p3 >= p4.Count)
			{
				break;
			}
			eBTStatus = EBTStatus.BT_RUNNING;
		}
		return EBTStatus.BT_SUCCESS;
	}

	public bool _0024oe(Agent p1)
	{
		return _0024eD(p1);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new SequenceTask();
	}
}
