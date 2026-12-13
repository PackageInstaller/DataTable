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

		public override void _0024Xuc(BehaviorTask _1)
		{
			base._0024Xuc(_1);
			WaitStateTask waitStateTask = (WaitStateTask)_1;
			waitStateTask._0024oE = _0024oE;
			waitStateTask._0024OE = _0024OE;
			waitStateTask._0024pE = _0024pE;
			waitStateTask._0024PE = _0024PE;
		}

		public override void _0024yuc(ISerializableNode _1)
		{
			base._0024yuc(_1);
			CSerializationID cSerializationID = new CSerializationID("start");
			_1._0024kuc(cSerializationID, _0024oE);
			CSerializationID cSerializationID2 = new CSerializationID("time");
			_1._0024kuc(cSerializationID2, _0024OE);
			CSerializationID cSerializationID3 = new CSerializationID("intstart");
			_1._0024kuc(cSerializationID3, _0024pE);
			CSerializationID cSerializationID4 = new CSerializationID("inttime");
			_1._0024kuc(cSerializationID4, _0024PE);
		}

		public override void _0024Yuc(ISerializableNode _1)
		{
			base._0024Yuc(_1);
		}

		private double _0024Ve(Agent _1)
		{
			if (!(_0024rD() is WaitState waitState))
			{
				return 0.0;
			}
			return waitState._0024KUc(_1);
		}

		private int _0024we(Agent _1)
		{
			if (!(_0024rD() is WaitState waitState))
			{
				return 0;
			}
			return waitState._0024lUc(_1);
		}

		protected override bool _0024CUc(Agent _1)
		{
			m_nextStateId = -1;
			if (Workspace.Instance.UseIntValue)
			{
				_0024pE = Workspace.Instance.IntValueSinceStartup;
				_0024PE = _0024we(_1);
				return _0024PE >= 0;
			}
			_0024oE = Workspace.Instance.DoubleValueSinceStartup;
			_0024OE = _0024Ve(_1);
			return _0024OE >= 0.0;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
		{
			WaitState waitState = (WaitState)m_node;
			if (Workspace.Instance.UseIntValue)
			{
				if (Workspace.Instance.IntValueSinceStartup - _0024pE >= _0024PE)
				{
					waitState._0024Ue(_1, out m_nextStateId);
					return EBTStatus.BT_SUCCESS;
				}
			}
			else if (Workspace.Instance.DoubleValueSinceStartup - _0024oE >= _0024OE)
			{
				waitState._0024Ue(_1, out m_nextStateId);
				return EBTStatus.BT_SUCCESS;
			}
			return EBTStatus.BT_RUNNING;
		}
	}

	protected IInstanceMember m_time;

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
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

	protected virtual double _0024KUc(Agent _1)
	{
		double result = 0.0;
		if (m_time != null)
		{
			if (m_time is CInstanceMember<double>)
			{
				result = ((CInstanceMember<double>)m_time)._0024XTc(_1);
			}
			else if (m_time is CInstanceMember<float>)
			{
				result = ((CInstanceMember<float>)m_time)._0024XTc(_1);
			}
			else if (m_time is CInstanceMember<int>)
			{
				result = ((CInstanceMember<int>)m_time)._0024XTc(_1);
			}
		}
		return result;
	}

	protected virtual int _0024lUc(Agent _1)
	{
		int result = 0;
		if (m_time != null && m_time is CInstanceMember<int>)
		{
			result = ((CInstanceMember<int>)m_time)._0024XTc(_1);
		}
		return result;
	}

	protected override BehaviorTask _0024Quc()
	{
		return new WaitStateTask();
	}
}
