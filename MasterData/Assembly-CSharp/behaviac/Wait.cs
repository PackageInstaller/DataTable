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

		public override void _0024Xuc(BehaviorTask _1)
		{
			base._0024Xuc(_1);
			WaitTask waitTask = (WaitTask)_1;
			waitTask._0024dE = _0024dE;
			waitTask._0024DE = _0024DE;
			waitTask._0024eE = _0024eE;
			waitTask._0024EE = _0024EE;
		}

		public override void _0024yuc(ISerializableNode _1)
		{
			base._0024yuc(_1);
			CSerializationID cSerializationID = new CSerializationID("start");
			_1._0024kuc(cSerializationID, _0024dE);
			CSerializationID cSerializationID2 = new CSerializationID("time");
			_1._0024kuc(cSerializationID2, _0024DE);
			CSerializationID cSerializationID3 = new CSerializationID("intstart");
			_1._0024kuc(cSerializationID3, _0024eE);
			CSerializationID cSerializationID4 = new CSerializationID("inttime");
			_1._0024kuc(cSerializationID4, _0024EE);
		}

		public override void _0024Yuc(ISerializableNode _1)
		{
			base._0024Yuc(_1);
		}

		private double _0024he(Agent _1)
		{
			if (!(_0024rD() is Wait wait))
			{
				return 0.0;
			}
			return wait._0024gUc(_1);
		}

		private int _0024He(Agent _1)
		{
			if (!(_0024rD() is Wait wait))
			{
				return 0;
			}
			return wait._0024GUc(_1);
		}

		protected override bool _0024CUc(Agent _1)
		{
			if (Workspace.Instance.UseIntValue)
			{
				_0024eE = Workspace.Instance.IntValueSinceStartup;
				_0024EE = _0024He(_1);
				return _0024EE >= 0;
			}
			_0024dE = Workspace.Instance.DoubleValueSinceStartup;
			_0024DE = _0024he(_1);
			return _0024DE >= 0.0;
		}

		protected override void _0024dUc(Agent _1, EBTStatus _1)
		{
		}

		protected override EBTStatus _0024cUc(Agent _1, EBTStatus _1)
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

	protected virtual double _0024gUc(Agent _1)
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

	protected virtual int _0024GUc(Agent _1)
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
		return new WaitTask();
	}
}
