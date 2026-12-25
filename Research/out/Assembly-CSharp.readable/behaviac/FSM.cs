using System;
using System.Collections.Generic;

namespace behaviac;

public class FSM : BehaviorNode
{
	public class FSMTask : CompositeTask
	{
		private int _0024NE = -1;

		public override void _0024OZc(BehaviorTask p1)
		{
			base._0024OZc(p1);
		}

		public override void _0024pZc(ISerializableNode p1)
		{
			base._0024pZc(p1);
		}

		public override void _0024PZc(ISerializableNode p1)
		{
			base._0024PZc(p1);
		}

		protected override bool _0024TZc(Agent p1)
		{
			FSM fSM = (FSM)m_node;
			m_activeChildIndex = 0;
			_0024NE = fSM.InitialId;
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
			_0024NE = -1;
			base._0024uZc(p1, p2);
		}

		private EBTStatus _0024te(Agent p1, EBTStatus p2)
		{
			bool flag = true;
			while (flag)
			{
				int num = -1;
				BehaviorTask behaviorTask = _0024zD(_0024NE);
				if (behaviorTask != null)
				{
					behaviorTask._0024KD(p1);
					if (behaviorTask is State.StateTask)
					{
						State.StateTask stateTask = (State.StateTask)behaviorTask;
						if (stateTask != null && stateTask.IsEndState)
						{
							return EBTStatus.BT_SUCCESS;
						}
					}
					num = behaviorTask._0024qZc();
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
			return p2;
		}

		protected override EBTStatus _0024SZc(Agent p1, EBTStatus p2)
		{
			return _0024tZc(p1, p2);
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			return _0024te(p1, p2);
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

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
			if (property_t2.name == "initialid")
			{
				_0024nE = Convert.ToInt32(property_t2.value);
			}
		}
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is FSM))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return new FSMTask();
	}
}
