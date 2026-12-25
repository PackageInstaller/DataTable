using System.Collections.Generic;
using _0024a;

namespace behaviac;

public class SelectorLoop : BehaviorNode
{
	public class SelectorLoopTask : CompositeTask
	{
		protected override void _0024VZc(BehaviorTask p1)
		{
			base._0024VZc(p1);
		}

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			((SelectorLoopTask)p1).m_activeChildIndex = m_activeChildIndex;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("activeChild");
			p1._0024bZc(p2, m_activeChildIndex);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			m_activeChildIndex = -1;
			return base._0024TZc(p1);
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			base._0024uZc(p1, p2);
		}

		protected override EBTStatus _0024SZc(Agent p1, EBTStatus p2)
		{
			return _0024tZc(p1, p2);
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			int num = -1;
			switch (p2)
			{
			case EBTStatus.BT_SUCCESS:
				return EBTStatus.BT_SUCCESS;
			case EBTStatus.BT_FAILURE:
				num = m_activeChildIndex;
				break;
			}
			int num2 = -1;
			for (int i = num + 1; i < m_children.Count; i++)
			{
				if (((_0024a._0024B)m_children.get_Item(i)).PreconditionNode._0024KD(p1) == EBTStatus.BT_SUCCESS)
				{
					num2 = i;
					break;
				}
			}
			if (num2 != -1)
			{
				if (m_activeChildIndex != -1)
				{
					bool flag = m_activeChildIndex != num2;
					if (!flag)
					{
						SelectorLoop selectorLoop = (SelectorLoop)_0024rD();
						if (selectorLoop != null)
						{
							flag = selectorLoop.m_bResetChildren;
						}
					}
					if (flag)
					{
						((_0024a._0024B)m_children.get_Item(m_activeChildIndex))._0024pD(p1);
					}
				}
				for (int j = num2; j < m_children.Count; j++)
				{
					_0024a._0024B obj = (_0024a._0024B)m_children.get_Item(j);
					if (j > num2 && obj.PreconditionNode._0024KD(p1) != EBTStatus.BT_SUCCESS)
					{
						continue;
					}
					EBTStatus eBTStatus = obj.ActionNode._0024KD(p1);
					if (eBTStatus == EBTStatus.BT_RUNNING)
					{
						m_activeChildIndex = j;
						obj.m_status = EBTStatus.BT_RUNNING;
					}
					else
					{
						obj.m_status = eBTStatus;
						if (eBTStatus == EBTStatus.BT_FAILURE)
						{
							continue;
						}
					}
					return eBTStatus;
				}
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected bool m_bResetChildren;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "ResetChildren")
			{
				m_bResetChildren = property_t2.value == "true";
				break;
			}
		}
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is SelectorLoop))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public override bool _0024jZc()
	{
		return true;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new SelectorLoopTask();
	}
}
