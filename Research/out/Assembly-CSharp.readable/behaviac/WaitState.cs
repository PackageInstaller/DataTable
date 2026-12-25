using System.Collections.Generic;

namespace behaviac;

public class WaitState : State
{
	private class WaitStateTask : StateTask
	{
		private double _0024oE;

		private double _0024OE;

		private long _0024pE;

		private int _0024PE;

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
			WaitStateTask waitStateTask = (WaitStateTask)p1;
			waitStateTask._0024oE = _0024oE;
			waitStateTask._0024OE = _0024OE;
			waitStateTask._0024pE = _0024pE;
			waitStateTask._0024PE = _0024PE;
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
			CSerializationID p2 = new CSerializationID("start");
			p1._0024bZc(p2, _0024oE);
			CSerializationID p3 = new CSerializationID("time");
			p1._0024bZc(p3, _0024OE);
			CSerializationID p4 = new CSerializationID("intstart");
			p1._0024bZc(p4, _0024pE);
			CSerializationID p5 = new CSerializationID("inttime");
			p1._0024bZc(p5, _0024PE);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		private double _0024Ve(Agent p1)
		{
			if (!(_0024rD() is WaitState waitState))
			{
				return 0.0;
			}
			return waitState._0024BaC(p1);
		}

		private int _0024we(Agent p1)
		{
			if (!(_0024rD() is WaitState waitState))
			{
				return 0;
			}
			return waitState._0024caC(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			m_nextStateId = -1;
			if (Workspace.Instance.UseIntValue)
			{
				_0024pE = Workspace.Instance.IntValueSinceStartup;
				_0024PE = _0024we(p1);
				return _0024PE >= 0;
			}
			_0024oE = Workspace.Instance.DoubleValueSinceStartup;
			_0024OE = _0024Ve(p1);
			return _0024OE >= 0.0;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			WaitState waitState = (WaitState)m_node;
			if (Workspace.Instance.UseIntValue)
			{
				if (Workspace.Instance.IntValueSinceStartup - _0024pE >= _0024PE)
				{
					waitState._0024Ue(p1, out m_nextStateId);
					return EBTStatus.BT_SUCCESS;
				}
			}
			else if (Workspace.Instance.DoubleValueSinceStartup - _0024oE >= _0024OE)
			{
				waitState._0024Ue(p1, out m_nextStateId);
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

	protected virtual double _0024BaC(Agent p1)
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

	protected virtual int _0024caC(Agent p1)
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
		return new WaitStateTask();
	}
}
