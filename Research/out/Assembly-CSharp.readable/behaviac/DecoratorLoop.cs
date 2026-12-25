using System.Collections.Generic;

namespace behaviac;

public class DecoratorLoop : DecoratorCount
{
	private class DecoratorLoopTask : DecoratorCountTask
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

		protected override EBTStatus _0024wZc(EBTStatus p1)
		{
			if (m_n > 0)
			{
				m_n--;
				if (m_n == 0)
				{
					return EBTStatus.BT_SUCCESS;
				}
				return EBTStatus.BT_RUNNING;
			}
			if (m_n == -1)
			{
				return EBTStatus.BT_RUNNING;
			}
			return EBTStatus.BT_SUCCESS;
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			DecoratorLoop decoratorLoop = (DecoratorLoop)m_node;
			if (decoratorLoop.m_bDoneWithinFrame)
			{
				EBTStatus eBTStatus = EBTStatus.BT_INVALID;
				for (int i = 0; i < m_n; i++)
				{
					eBTStatus = m_root._0024lD(p1, p2);
					if (decoratorLoop.m_bDecorateWhenChildEnds)
					{
						while (eBTStatus == EBTStatus.BT_RUNNING)
						{
							eBTStatus = base._0024tZc(p1, p2);
						}
					}
					if (eBTStatus == EBTStatus.BT_FAILURE)
					{
						return EBTStatus.BT_FAILURE;
					}
				}
				return EBTStatus.BT_SUCCESS;
			}
			return base._0024tZc(p1, p2);
		}
	}

	protected bool m_bDoneWithinFrame;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "DoneWithinFrame" && property_t2.value == "true")
			{
				m_bDoneWithinFrame = true;
			}
		}
	}

	public int _0024Qe(Agent p1)
	{
		return base._0024zZc(p1);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is DecoratorLoop))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new DecoratorLoopTask();
	}
}
