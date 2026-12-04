using Animancer;
using Entitas;

namespace CSnap.Client;

public class AIHumanoidLocomotionEndState : IState, IResetable
{
	private HumanoidBaseLayerFSM m_Fsm;

	private HumanoidFsmParameter m_Parameter;

	private AnimancerState m_StopState;

	private ELocomotionTarget m_LocomotionTarget;

	private bool m_HasFinished;

	public AIHumanoidLocomotionEndState Init(HumanoidBaseLayerFSM fsm)
	{
		m_Fsm = fsm;
		m_Parameter = fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.05f)
	{
		m_StopState = null;
		m_LocomotionTarget = m_Parameter.LocomotionTarget;
		switch (m_LocomotionTarget)
		{
		case ELocomotionTarget.Walk:
			if (m_Parameter.AIAnimationData.PatrolMoveEnd.Clip != null)
			{
				m_StopState = m_Parameter.BaseLayer.Play(m_Parameter.AIAnimationData.PatrolMoveEnd);
			}
			break;
		case ELocomotionTarget.Sprint:
			if (m_Parameter.AIAnimationData.OrientMove1DSprintEnd.Clip != null)
			{
				m_StopState = m_Parameter.BaseLayer.Play(m_Parameter.AIAnimationData.OrientMove1DSprintEnd);
			}
			break;
		}
		m_HasFinished = false;
		m_Parameter.bShouldLocomotionStart = true;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			AnimancerState stopState = m_StopState;
			if (stopState != null && stopState.NormalizedTime > 1f)
			{
				m_HasFinished = true;
			}
			UpdateBaseLayer();
		}
	}

	public void OnExit()
	{
		m_StopState = null;
	}

	public void UpdateBaseLayer()
	{
		if (m_StopState != null)
		{
			return;
		}
		m_LocomotionTarget = m_Parameter.LocomotionTarget;
		switch (m_LocomotionTarget)
		{
		case ELocomotionTarget.Walk:
			if (m_Parameter.AIAnimationData.PatrolMoveEnd.Clip != null)
			{
				m_StopState = m_Parameter.BaseLayer.Play(m_Parameter.AIAnimationData.PatrolMoveEnd);
			}
			break;
		case ELocomotionTarget.Sprint:
			if (m_Parameter.AIAnimationData.OrientMove1DSprintEnd.Clip != null)
			{
				m_StopState = m_Parameter.BaseLayer.Play(m_Parameter.AIAnimationData.OrientMove1DSprintEnd);
			}
			break;
		}
	}

	public bool CheckTransition()
	{
		if (m_HasFinished && !m_Parameter.bShouldMove)
		{
			m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			return true;
		}
		if (m_Parameter.bIsFallingState)
		{
			m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling);
			return true;
		}
		if (m_Parameter.bShouldLocomotionStart && m_Parameter.bShouldMove)
		{
			m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStartState);
			return true;
		}
		if (m_StopState == null)
		{
			if (m_Parameter.bShouldMove)
			{
				m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion);
			}
			else
			{
				m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			}
		}
		return false;
	}

	public void Reset()
	{
	}
}
