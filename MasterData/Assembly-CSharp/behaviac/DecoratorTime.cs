using System.Collections.Generic;

namespace behaviac;

public class DecoratorTime : DecoratorNode
{
	private class DecoratorTimeTask : DecoratorTask
	{
		private double _0024lE;

		private double _0024LE;

		private long _0024mE;

		private int _0024ME;

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			DecoratorTimeTask decoratorTimeTask = (DecoratorTimeTask)p1;
			decoratorTimeTask._0024lE = _0024lE;
			decoratorTimeTask._0024LE = _0024LE;
			decoratorTimeTask._0024mE = _0024mE;
			decoratorTimeTask._0024ME = _0024ME;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("start");
			p1._0024bZc(p2, _0024lE);
			CSerializationID p3 = new CSerializationID("time");
			p1._0024bZc(p3, _0024LE);
			CSerializationID p4 = new CSerializationID("intstart");
			p1._0024bZc(p4, _0024mE);
			CSerializationID p5 = new CSerializationID("inttime");
			p1._0024bZc(p5, _0024ME);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		private double _0024Re(Agent p1)
		{
			return ((DecoratorTime)_0024rD())?._0024aaC(p1) ?? 0.0;
		}

		private int _0024se(Agent p1)
		{
			return ((DecoratorTime)_0024rD())?._0024AaC(p1) ?? 0;
		}

		protected override bool _0024TZc(Agent p1)
		{
			base._0024TZc(p1);
			if (Workspace.Instance.UseIntValue)
			{
				_0024mE = Workspace.Instance.IntValueSinceStartup;
				_0024ME = _0024se(p1);
				return _0024ME >= 0;
			}
			_0024lE = Workspace.Instance.DoubleValueSinceStartup;
			_0024LE = _0024Re(p1);
			return _0024LE >= 0.0;
		}

		protected override EBTStatus _0024wZc(EBTStatus p1)
		{
			if (Workspace.Instance.UseIntValue)
			{
				if (Workspace.Instance.IntValueSinceStartup - _0024mE >= _0024ME)
				{
					return EBTStatus.BT_SUCCESS;
				}
			}
			else if (Workspace.Instance.DoubleValueSinceStartup - _0024lE >= _0024LE)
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

	protected virtual double _0024aaC(Agent p1)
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

	protected virtual int _0024AaC(Agent p1)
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
		return new DecoratorTimeTask();
	}
}
