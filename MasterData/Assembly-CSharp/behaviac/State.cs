using System.Collections.Generic;

namespace behaviac;

public class State : BehaviorNode
{
	public class StateTask : LeafTask
	{
		protected int m_nextStateId = -1;

		public bool IsEndState => ((State)_0024rD()).IsEndState;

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

		public override int _0024vYc()
		{
			return m_nextStateId;
		}

		protected override bool _0024YYc(Agent _1)
		{
			m_nextStateId = -1;
			return true;
		}

		protected override void _0024zYc(Agent _1, EBTStatus _1)
		{
		}

		protected override EBTStatus _0024yYc(Agent _1, EBTStatus _1)
		{
			return ((State)_0024rD())._0024Ue(_1, out m_nextStateId);
		}
	}

	protected bool m_bIsEndState;

	protected IMethod m_method;

	protected List<Transition> m_transitions;

	public bool IsEndState => m_bIsEndState;

	protected override void _0024lYc(int _1, string _1, List<property_t> _1)
	{
		base._0024lYc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "Method")
			{
				m_method = AgentMeta._0024wB(property_t2.value);
			}
			else if (property_t2.name == "IsEndState")
			{
				m_bIsEndState = property_t2.value == "true";
			}
		}
	}

	public override void _0024PYc(BehaviorNode _1, bool _1, bool _1, bool _1)
	{
		if (_1)
		{
			if (m_transitions == null)
			{
				m_transitions = new List<Transition>();
			}
			Transition item = _1 as Transition;
			m_transitions.Add(item);
		}
		else
		{
			base._0024PYc(_1, _1, _1, _1);
		}
	}

	public override bool _0024NYc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is State))
		{
			return false;
		}
		return base._0024NYc(_1, _1);
	}

	public EBTStatus _0024ue(Agent _1)
	{
		EBTStatus result = EBTStatus.BT_RUNNING;
		if (m_method != null)
		{
			m_method._0024Iyc(_1);
		}
		else
		{
			result = _0024QYc(_1, EBTStatus.BT_RUNNING);
		}
		return result;
	}

	protected override BehaviorTask _0024MYc()
	{
		return new StateTask();
	}

	public EBTStatus _0024Ue(Agent _1, out int _1)
	{
		_1 = -1;
		EBTStatus eBTStatus = _0024ue(_1);
		if (m_bIsEndState)
		{
			eBTStatus = EBTStatus.BT_SUCCESS;
		}
		else if (_0024ve(_1, this, m_transitions, ref _1, eBTStatus))
		{
			eBTStatus = EBTStatus.BT_SUCCESS;
		}
		return eBTStatus;
	}

	public static bool _0024ve(Agent _1, BehaviorNode _1, List<Transition> _1, ref int _1, EBTStatus _1)
	{
		bool result = false;
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				Transition transition = _1.get_Item(i);
				if (transition._0024mYc(_1, _1))
				{
					_1 = transition.TargetStateId;
					transition._0024rYc(_1, Effector.EPhase.E_BOTH);
					result = true;
					break;
				}
			}
		}
		return result;
	}
}
