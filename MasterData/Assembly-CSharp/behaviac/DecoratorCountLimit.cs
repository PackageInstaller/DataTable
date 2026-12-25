using System.Collections.Generic;

namespace behaviac;

public class DecoratorCountLimit : DecoratorCount
{
	private class DecoratorCountLimitTask : DecoratorCountTask
	{
		private bool _0024JE;

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			((DecoratorCountLimitTask)p1)._0024JE = _0024JE;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("inited");
			p1._0024bZc(p2, _0024JE);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			if ((m_node as DecoratorCountLimit)._0024Pe(p1))
			{
				_0024JE = false;
			}
			if (!_0024JE)
			{
				_0024JE = true;
				int n = _0024pe(p1);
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

		protected override EBTStatus _0024wZc(EBTStatus p1)
		{
			return p1;
		}
	}

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is DecoratorCountLimit))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new DecoratorCountLimitTask();
	}

	public bool _0024Pe(Agent p1)
	{
		return _0024eD(p1);
	}
}
