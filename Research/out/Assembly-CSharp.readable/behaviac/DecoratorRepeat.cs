using System.Collections.Generic;

namespace behaviac;

public class DecoratorRepeat : DecoratorCount
{
	private class DecoratorRepeatTask : DecoratorCountTask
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
			return EBTStatus.BT_INVALID;
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			DecoratorNode decoratorNode = (DecoratorNode)m_node;
			EBTStatus eBTStatus = EBTStatus.BT_INVALID;
			for (int i = 0; i < m_n; i++)
			{
				eBTStatus = m_root._0024lD(p1, p2);
				if (decoratorNode.m_bDecorateWhenChildEnds)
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
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public int _0024re(Agent p1)
	{
		return base._0024zZc(p1);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is DecoratorRepeat))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new DecoratorRepeatTask();
	}
}
