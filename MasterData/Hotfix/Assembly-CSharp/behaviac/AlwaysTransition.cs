using System.Collections.Generic;

namespace behaviac;

internal class AlwaysTransition : Transition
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

	protected override void load(int version, string agentType, List<property_t> properties)
	{
		base.load(version, agentType, properties);
		for (int i = 0; i < properties.Count; i++)
		{
			property_t property_t2 = properties.get_Item(i);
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

	public override bool IsValid(Agent pAgent, BehaviorTask pTask)
	{
		if (!(pTask.GetNode() is AlwaysTransition))
		{
			return false;
		}
		return base.IsValid(pAgent, pTask);
	}

	protected override BehaviorTask createTask()
	{
		return null;
	}

	public override bool Evaluate(Agent pAgent, EBTStatus status)
	{
		if (m_transitionPhase == ETransitionPhase.ETP_Always)
		{
			return true;
		}
		if (status == EBTStatus.BT_SUCCESS && (m_transitionPhase == ETransitionPhase.ETP_Success || m_transitionPhase == ETransitionPhase.ETP_Exit))
		{
			return true;
		}
		if (status == EBTStatus.BT_FAILURE && (m_transitionPhase == ETransitionPhase.ETP_Failure || m_transitionPhase == ETransitionPhase.ETP_Exit))
		{
			return true;
		}
		return false;
	}
}
