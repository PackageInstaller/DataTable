using System.Collections.Generic;

namespace behaviac;

public class DecoratorLoop : DecoratorCount
{
	private class DecoratorLoopTask : DecoratorCountTask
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

		protected override EBTStatus _0024bzc(EBTStatus _1)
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

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			DecoratorLoop decoratorLoop = (DecoratorLoop)m_node;
			if (decoratorLoop.m_bDoneWithinFrame)
			{
				EBTStatus eBTStatus = EBTStatus.BT_INVALID;
				for (int i = 0; i < m_n; i++)
				{
					eBTStatus = m_root._0024lD(_1, _1);
					if (decoratorLoop.m_bDecorateWhenChildEnds)
					{
						while (eBTStatus == EBTStatus.BT_RUNNING)
						{
							eBTStatus = base._0024yYc(_1, _1);
						}
					}
					if (eBTStatus == EBTStatus.BT_FAILURE)
					{
						return EBTStatus.BT_FAILURE;
					}
				}
				return EBTStatus.BT_SUCCESS;
			}
			return base._0024yYc(_1, _1);
		}
	}

	protected bool m_bDoneWithinFrame;

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "DoneWithinFrame" && property_t2.value == "true")
			{
				m_bDoneWithinFrame = true;
			}
		}
	}

	public int _0024Qe(Agent _1)
	{
		return base._0024ezc(_1);
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorLoop))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new DecoratorLoopTask();
	}
}
