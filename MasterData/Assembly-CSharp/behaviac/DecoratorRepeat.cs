using System.Collections.Generic;

namespace behaviac;

public class DecoratorRepeat : DecoratorCount
{
	private class DecoratorRepeatTask : DecoratorCountTask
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

		protected override EBTStatus _0024fUc(EBTStatus _1)
		{
			return EBTStatus.BT_INVALID;
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			DecoratorNode decoratorNode = (DecoratorNode)m_node;
			EBTStatus eBTStatus = EBTStatus.BT_INVALID;
			for (int i = 0; i < m_n; i++)
			{
				eBTStatus = m_root._0024lD(_1, _1);
				if (decoratorNode.m_bDecorateWhenChildEnds)
				{
					while (eBTStatus == EBTStatus.BT_RUNNING)
					{
						eBTStatus = base._0024cUc(_1, _1);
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

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public int _0024re(Agent _1)
	{
		return base._0024iUc(_1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorRepeat))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return new DecoratorRepeatTask();
	}
}
