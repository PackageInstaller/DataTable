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

	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
		for (int i = 0; i < p3.Count; i++)
		{
			property_t property_t2 = p3.get_Item(i);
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

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is _0024d))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return null;
	}

	public override bool _0024hZc(Agent p1, EBTStatus p2)
	{
		if (m_transitionPhase == ETransitionPhase.ETP_Always)
		{
			return true;
		}
		if (p2 == EBTStatus.BT_SUCCESS && (m_transitionPhase == ETransitionPhase.ETP_Success || m_transitionPhase == ETransitionPhase.ETP_Exit))
		{
			return true;
		}
		if (p2 == EBTStatus.BT_FAILURE && (m_transitionPhase == ETransitionPhase.ETP_Failure || m_transitionPhase == ETransitionPhase.ETP_Exit))
		{
			return true;
		}
		return false;
	}
}
internal class _0024D : Transition
{
	protected override void _0024gZc(int p1, string p2, List<property_t> p3)
	{
		base._0024gZc(p1, p2, p3);
	}

	public override bool _0024IZc(Agent p1, BehaviorTask p2)
	{
		if (!(p2._0024rD() is _0024D))
		{
			return false;
		}
		return base._0024IZc(p1, p2);
	}

	protected override BehaviorTask _0024HZc()
	{
		return null;
	}

	public override bool _0024hZc(Agent p1, EBTStatus p2)
	{
		return true;
	}
}
