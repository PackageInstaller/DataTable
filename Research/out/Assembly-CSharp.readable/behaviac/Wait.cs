using System.Collections.Generic;

namespace behaviac;

public class Wait : BehaviorNode
{
	private class WaitTask : LeafTask
	{
		private double _0024dE;

		private double _0024DE;

		private long _0024eE;

		private int _0024EE;

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			WaitTask waitTask = (WaitTask)p1;
			waitTask._0024dE = _0024dE;
			waitTask._0024DE = _0024DE;
			waitTask._0024eE = _0024eE;
			waitTask._0024EE = _0024EE;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("start");
			p1._0024bZc(p2, _0024dE);
			CSerializationID p3 = new CSerializationID("time");
			p1._0024bZc(p3, _0024DE);
			CSerializationID p4 = new CSerializationID("intstart");
			p1._0024bZc(p4, _0024eE);
			CSerializationID p5 = new CSerializationID("inttime");
			p1._0024bZc(p5, _0024EE);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		private double _0024he(Agent p1)
		{
			if (!(_0024rD() is Wait wait))
			{
				return 0.0;
			}
			return wait._0024xZc(p1);
		}

		private int _0024He(Agent p1)
		{
			if (!(_0024rD() is Wait wait))
			{
				return 0;
			}
			return wait._0024XZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			if (Workspace.Instance.UseIntValue)
			{
				_0024eE = Workspace.Instance.IntValueSinceStartup;
				_0024EE = _0024He(p1);
				return _0024EE >= 0;
			}
			_0024dE = Workspace.Instance.DoubleValueSinceStartup;
			_0024DE = _0024he(p1);
			return _0024DE >= 0.0;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			if (Workspace.Instance.UseIntValue)
			{
				if (Workspace.Instance.IntValueSinceStartup - _0024eE >= _0024EE)
				{
					return EBTStatus.BT_SUCCESS;
				}
			}
			else if (Workspace.Instance.DoubleValueSinceStartup - _0024dE >= _0024DE)
			{
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_RUNNING;
		}
	}

	protected IInstanceMember m_time;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "Time")
			{
				if (property_t2.value.IndexOf('(') == -1)
				{
					m_time = AgentMeta._0024vB(property_t2.value);
				}
				else
				{
					m_time = AgentMeta._0024wB(property_t2.value);
				}
			}
		}
	}

	protected virtual double _0024xZc(Agent p1)
	{
		double result = 0.0;
		if (m_time != null)
		{
			if (m_time is CInstanceMember<double>)
			{
				result = ((CInstanceMember<double>)m_time)._0024Ozc(p1);
			}
			else if (m_time is CInstanceMember<float>)
			{
				result = ((CInstanceMember<float>)m_time)._0024Ozc(p1);
			}
			else if (m_time is CInstanceMember<int>)
			{
				result = ((CInstanceMember<int>)m_time)._0024Ozc(p1);
			}
		}
		return result;
	}

	protected virtual int _0024XZc(Agent p1)
	{
		int result = 0;
		if (m_time != null && m_time is CInstanceMember<int>)
		{
			result = ((CInstanceMember<int>)m_time)._0024Ozc(p1);
		}
		return result;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new WaitTask();
	}
}
