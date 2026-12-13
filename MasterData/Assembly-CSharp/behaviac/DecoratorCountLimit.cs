using System.Collections.Generic;

namespace behaviac;

public class DecoratorCountLimit : DecoratorCount
{
	private class DecoratorCountLimitTask : DecoratorCountTask
	{
		private bool _0024JE;

		public override void _0024TYc(BehaviorTask _1)
		{
			base._0024TYc(_1);
			((DecoratorCountLimitTask)_1)._0024JE = _0024JE;
		}

		public override void _0024uYc(ISerializableNode _1)
		{
			base._0024uYc(_1);
			CSerializationID cSerializationID = new CSerializationID("inited");
			_1._0024gYc(cSerializationID, _0024JE);
		}

		public override void _0024UYc(ISerializableNode _1)
		{
			base._0024UYc(_1);
		}

		protected override bool _0024YYc(Agent _1)
		{
			if ((m_node as DecoratorCountLimit)._0024Pe(_1))
			{
				_0024JE = false;
			}
			if (!_0024JE)
			{
				_0024JE = true;
				int n = _0024pe(_1);
				m_n = n;
			}
			if (m_n > 0)
			{
				m_n--;
				return true;
			}
			if (m_n == 0)
			{
				return false;
			}
			if (m_n == -1)
			{
				return true;
			}
			return false;
		}

		protected override EBTStatus _0024bzc(EBTStatus _1)
		{
			return _1;
		}
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is DecoratorCountLimit))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new DecoratorCountLimitTask();
	}

	public bool _0024Pe(Agent _1)
	{
		return _0024eD(_1);
	}
}
