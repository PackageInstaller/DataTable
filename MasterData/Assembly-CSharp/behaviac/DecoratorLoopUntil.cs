using System.Collections.Generic;

namespace behaviac;

public class DecoratorLoopUntil : DecoratorCount
{
	private class DecoratorLoopUntilTask : DecoratorCountTask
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
			if (m_n > 0)
			{
				m_n--;
			}
			if (m_n == 0)
			{
				return EBTStatus.BT_SUCCESS;
			}
			if (((DecoratorLoopUntil)_0024rD()).m_until)
			{
				if (_1 == EBTStatus.BT_SUCCESS)
				{
					return EBTStatus.BT_SUCCESS;
				}
			}
			else if (_1 == EBTStatus.BT_FAILURE)
			{
				return EBTStatus.BT_FAILURE;
			}
			return EBTStatus.BT_RUNNING;
		}
	}

	protected bool m_until;

	public DecoratorLoopUntil()
	{
		m_until = true;
	}

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Until")
			{
				if (property_t2.value == "true")
				{
					m_until = true;
				}
				else if (property_t2.value == "false")
				{
					m_until = false;
				}
			}
		}
	}

	protected override BehaviorTask _0024Quc()
	{
		return new DecoratorLoopUntilTask();
	}
}
