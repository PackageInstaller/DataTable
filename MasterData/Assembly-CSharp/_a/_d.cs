using System.Collections.Generic;
using behaviac;

namespace _0024a;

internal class _0024d : Transition
{
	public enum ETransitionPhase
	{
		ETP_Always,
		ETP_Success,
		ETP_Failure,
		ETP_Exit
	}

	protected ETransitionPhase m_transitionPhase;

	public ETransitionPhase TransitionPhase
	{
		get
		{
			return m_transitionPhase;
		}
		set
		{
			m_transitionPhase = value;
		}
	}

	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			property_t property_t2 = _1.get_Item(i);
			if (property_t2.name == "TransitionPhase")
			{
				if (property_t2.value == "ETP_Exit")
				{
					m_transitionPhase = ETransitionPhase.ETP_Exit;
				}
				else if (property_t2.value == "ETP_Success")
				{
					m_transitionPhase = ETransitionPhase.ETP_Success;
				}
				else if (property_t2.value == "ETP_Failure")
				{
					m_transitionPhase = ETransitionPhase.ETP_Failure;
				}
				else if (property_t2.value == "ETP_Always")
				{
					m_transitionPhase = ETransitionPhase.ETP_Always;
				}
			}
		}
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is _0024d))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return null;
	}

	public override bool _0024quc(Agent _1, EBTStatus _1)
	{
		if (m_transitionPhase == ETransitionPhase.ETP_Always)
		{
			return true;
		}
		if (_1 == EBTStatus.BT_SUCCESS && (m_transitionPhase == ETransitionPhase.ETP_Success || m_transitionPhase == ETransitionPhase.ETP_Exit))
		{
			return true;
		}
		if (_1 == EBTStatus.BT_FAILURE && (m_transitionPhase == ETransitionPhase.ETP_Failure || m_transitionPhase == ETransitionPhase.ETP_Exit))
		{
			return true;
		}
		return false;
	}
}
internal class _0024D : Transition
{
	protected override void _0024puc(int _1, string _1, List<property_t> _1)
	{
		base._0024puc(_1, _1, _1);
	}

	public override bool _0024Ruc(Agent _1, BehaviorTask _1)
	{
		if (!(_1._0024rD() is _0024D))
		{
			return false;
		}
		return base._0024Ruc(_1, _1);
	}

	protected override BehaviorTask _0024Quc()
	{
		return null;
	}

	public override bool _0024quc(Agent _1, EBTStatus _1)
	{
		return true;
	}
}
