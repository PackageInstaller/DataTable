using System.Collections.Generic;

namespace behaviac;

public class IfElse : BehaviorNode
{
	private class IfElseTask : CompositeTask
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
			m_activeChildIndex = -1;
			if (m_children.Count == 3)
			{
				return true;
			}
			return false;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			base._0024uZc(p1, p2);
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			EBTStatus eBTStatus = EBTStatus.BT_INVALID;
			if (p2 == EBTStatus.BT_SUCCESS || p2 == EBTStatus.BT_FAILURE)
			{
				eBTStatus = p2;
			}
			if (m_activeChildIndex == -1)
			{
				BehaviorTask behaviorTask = m_children.get_Item(0);
				if (eBTStatus == EBTStatus.BT_INVALID)
				{
					eBTStatus = behaviorTask._0024KD(p1);
				}
				switch (eBTStatus)
				{
				case EBTStatus.BT_SUCCESS:
					m_activeChildIndex = 1;
					break;
				case EBTStatus.BT_FAILURE:
					m_activeChildIndex = 2;
					break;
				}
				if (m_activeChildIndex != -1)
				{
					return m_children.get_Item(m_activeChildIndex)._0024KD(p1);
				}
				return EBTStatus.BT_RUNNING;
			}
			return p2;
		}
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is IfElse))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new IfElseTask();
	}
}
