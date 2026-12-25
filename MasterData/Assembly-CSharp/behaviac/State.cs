using System.Collections.Generic;

namespace behaviac;

public class State : BehaviorNode
{
	public class StateTask : LeafTask
	{
		protected int m_nextStateId = -1;

		public bool IsEndState => ((State)_0024rD()).IsEndState;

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

		public override int _0024qZc()
		{
			return m_nextStateId;
		}

		protected override bool _0024TZc(Agent p1)
		{
			m_nextStateId = -1;
			return true;
		}

		protected override void _0024uZc(Agent p1, EBTStatus p2)
		{
		}

		protected override EBTStatus _0024tZc(Agent p1, EBTStatus p2)
		{
			return ((State)_0024rD())._0024Ue(p1, out m_nextStateId);
		}
	}

	protected bool m_bIsEndState;

	protected IMethod m_method;

	protected List<Transition> m_transitions;

	public bool IsEndState => m_bIsEndState;

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	public override void _0024KZc(BehaviorNode p1, bool p2, bool p3, bool p4)
	{
		if (p4)
		{
			if (m_transitions == null)
			{
				m_transitions = new List<Transition>();
			}
			Transition item = p1 as Transition;
			m_transitions.Add(item);
		}
		else
		{
			base._0024KZc(p1, p2, p3, p4);
		}
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is State))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	public EBTStatus _0024ue(Agent p1)
	{
		EBTStatus result = EBTStatus.BT_RUNNING;
		if (m_method != null)
		{
			m_method._0024Dzc(p1);
		}
		else
		{
			result = _0024LZc(p1, EBTStatus.BT_RUNNING);
		}
		return result;
	}

	protected override BehaviorTask _0024HZc()
	{
		return new StateTask();
	}

	public EBTStatus _0024Ue(Agent p1, out int p2)
	{
		p2 = -1;
		EBTStatus eBTStatus = _0024ue(p1);
		if (m_bIsEndState)
		{
			eBTStatus = EBTStatus.BT_SUCCESS;
		}
		else if (_0024ve(p1, this, m_transitions, ref p2, eBTStatus))
		{
			eBTStatus = EBTStatus.BT_SUCCESS;
		}
		return eBTStatus;
	}

	public static bool _0024ve(Agent p1, BehaviorNode p2, List<Transition> p3, ref int p4, EBTStatus p5)
	{
		bool result = false;
		if (p3 != null)
		{
			for (int i = 0; i < p3.Count; i++)
			{
				Transition transition = p3.get_Item(i);
				if (transition._0024hZc(p1, p5))
				{
					p4 = transition.TargetStateId;
					transition._0024mZc(p1, Effector.EPhase.E_BOTH);
					result = true;
					break;
				}
			}
		}
		return result;
	}
}
