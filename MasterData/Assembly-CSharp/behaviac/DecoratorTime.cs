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

		public override void _0024Xuc(BehaviorTask _1)
		{
			base._0024Xuc(_1);
			DecoratorTimeTask decoratorTimeTask = (DecoratorTimeTask)_1;
			decoratorTimeTask._0024lE = _0024lE;
			decoratorTimeTask._0024LE = _0024LE;
			decoratorTimeTask._0024mE = _0024mE;
			decoratorTimeTask._0024ME = _0024ME;
		}

		public override void _0024yuc(ISerializableNode _1)
		{
			base._0024yuc(_1);
			CSerializationID cSerializationID = new CSerializationID("start");
			_1._0024kuc(cSerializationID, _0024lE);
			CSerializationID cSerializationID2 = new CSerializationID("time");
			_1._0024kuc(cSerializationID2, _0024LE);
			CSerializationID cSerializationID3 = new CSerializationID("intstart");
			_1._0024kuc(cSerializationID3, _0024mE);
			CSerializationID cSerializationID4 = new CSerializationID("inttime");
			_1._0024kuc(cSerializationID4, _0024ME);
		}

		public override void _0024Yuc(ISerializableNode _1)
		{
			base._0024Yuc(_1);
		}

		private double _0024Re(Agent _1)
		{
			return ((DecoratorTime)_0024rD())?._0024jUc(_1) ?? 0.0;
		}

		private int _0024se(Agent _1)
		{
			return ((DecoratorTime)_0024rD())?._0024JUc(_1) ?? 0;
		}

		protected override bool _0024CUc(Agent _1)
		{
			base._0024CUc(_1);
			if (Workspace.Instance.UseIntValue)
			{
				_0024mE = Workspace.Instance.IntValueSinceStartup;
				_0024ME = _0024se(_1);
				return _0024ME >= 0;
			}
			_0024lE = Workspace.Instance.DoubleValueSinceStartup;
			_0024LE = _0024Re(_1);
			return _0024LE >= 0.0;
		}

		protected override EBTStatus _0024fUc(EBTStatus _1)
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

	protected virtual double _0024jUc(Agent _1)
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

	protected virtual int _0024JUc(Agent _1)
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
		return new DecoratorTimeTask();
	}
}
