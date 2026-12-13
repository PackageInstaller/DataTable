using System;
using System.Collections.Generic;

namespace behaviac;

public class FSM : BehaviorNode
{
	public class FSMTask : CompositeTask
	{
		private int _0024NE = -1;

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

		protected override bool _0024YYc(Agent _1)
		{
			FSM fSM = (FSM)m_node;
			m_activeChildIndex = 0;
			_0024NE = fSM.InitialId;
			return true;
		}

		protected override void _0024zYc(Agent _1, EBTStatus _1)
		{
			_0024NE = -1;
			base._0024zYc(_1, _1);
		}

		private EBTStatus _0024te(Agent _1, EBTStatus _1)
		{
			bool flag = true;
			while (flag)
			{
				int num = -1;
				BehaviorTask behaviorTask = _0024zD(_0024NE);
				if (behaviorTask != null)
				{
					behaviorTask._0024KD(_1);
					if (behaviorTask is State.StateTask)
					{
						State.StateTask stateTask = (State.StateTask)behaviorTask;
						if (stateTask != null && stateTask.IsEndState)
						{
							return EBTStatus.BT_SUCCESS;
						}
					}
					num = behaviorTask._0024vYc();
				}
				if (num < 0)
				{
					flag = false;
				}
				else
				{
					_0024NE = num;
				}
			}
			return _1;
		}

		protected override EBTStatus _0024XYc(Agent _1, EBTStatus _1)
		{
			return _0024yYc(_1, _1);
		}

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			return _0024te(_1, _1);
		}
	}

	private int _0024nE = -1;

	public int InitialId
	{
		get
		{
			return _0024nE;
		}
		set
		{
			_0024nE = value;
		}
	}

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "initialid")
			{
				_0024nE = Convert.ToInt32(property_t2.value);
			}
		}
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is FSM))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	protected override BehaviorTask _0024MYc()
	{
		return new FSMTask();
	}
}
