using Animancer;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class AIHumanoidLocomotionStartState : IState, IResetable
{
	private HumanoidBaseLayerFSM m_Fsm;

	private HumanoidFsmParameter m_Parameter;

	private AnimancerState m_StartState;

	private const float InterpSpeed = 10f;

	private ELocomotionTarget m_LocomotionTarget;

	private bool m_HasFinish;

	public AIHumanoidLocomotionStartState Init(HumanoidBaseLayerFSM fsm)
	{
		m_Fsm = fsm;
		m_Parameter = fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.05f)
	{
		m_StartState = null;
		UpdateBaseLayer(0f);
		m_LocomotionTarget = ELocomotionTarget.Idle;
		m_HasFinish = false;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			if (m_StartState != null && m_StartState.NormalizedTime > 1f)
			{
				m_HasFinish = true;
			}
			UpdateBaseLayer(deltaTime);
		}
	}

	public void OnExit()
	{
	}

	public void UpdateBaseLayer(float deltaTime)
	{
		bool bIsSprintState = m_Parameter.bIsSprintState;
		if (bIsSprintState)
		{
			m_LocomotionTarget = ELocomotionTarget.Sprint;
		}
		else if (m_Parameter.bShouldMove)
		{
			m_LocomotionTarget = ELocomotionTarget.Walk;
		}
		if (!m_Parameter.bIsOrientToMove)
		{
			return;
		}
		if (bIsSprintState)
		{
			if (m_Parameter.AIAnimationData.OrientMove1DSprintStart.Clip != null)
			{
				m_StartState = m_Parameter.BaseLayer.Play(m_Parameter.AIAnimationData.OrientMove1DSprintStart);
			}
		}
		else if (m_Parameter.CombatState != EAnimCombatState.Combat && m_Parameter.AIAnimationData.PatrolMoveStart.Clip != null)
		{
			m_StartState = m_Parameter.BaseLayer.Play(m_Parameter.AIAnimationData.PatrolMoveStart);
		}
	}

	public bool CheckTransition()
	{
		if (!m_Parameter.bShouldMove)
		{
			if (m_Parameter.LocomotionTarget != ELocomotionTarget.Idle)
			{
				m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStopState);
			}
			else
			{
				m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			}
			m_Parameter.bShouldLocomotionStart = true;
			m_Parameter.bShouldLocomotionStop = true;
			return true;
		}
		if (m_Parameter.bIsFallingState)
		{
			m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling);
			return true;
		}
		if (m_HasFinish && m_Parameter.bShouldMove)
		{
			m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion);
			return true;
		}
		if (m_StartState == null)
		{
			m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion);
			return true;
		}
		return false;
	}

	public void Reset()
	{
	}
}
