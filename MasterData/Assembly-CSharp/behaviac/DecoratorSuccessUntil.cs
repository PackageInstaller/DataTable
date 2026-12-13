using System.Collections.Generic;

namespace behaviac;

public class DecoratorSuccessUntil : DecoratorCount
{
	private class DecoratorSuccessUntilTask : DecoratorCountTask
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

		public override void _0024WYc(Agent _1)
		{
			m_n = 0;
		}

		protected override bool _0024YYc(Agent _1)
		{
			if (m_n == 0)
			{
				int num = _0024pe(_1);
				if (num == 0)
				{
					return false;
				}
				m_n = num;
			}
			return true;
		}

		protected override EBTStatus _0024bzc(EBTStatus _1)
		{
			if (m_n > 0)
			{
				m_n--;
				if (m_n == 0)
				{
					return EBTStatus.BT_FAILURE;
				}
				return EBTStatus.BT_SUCCESS;
			}
			if (m_n == -1)
			{
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_FAILURE;
		}
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorSuccessUntil))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new DecoratorSuccessUntilTask();
	}
}
