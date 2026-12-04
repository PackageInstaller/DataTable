using Animancer;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyLocomotionStartState : IState, IResetable
{
	private HumanoidFullBodyLayerFSM m_Fsm;

	private HumanoidFsmParameter m_Parameter;

	private const float InterpSpeed = 10f;

	private ELocomotionTarget m_LocomotionTarget;

	private bool m_HasFinish;

	private MotionTransition m_CurTrans;

	public HumanoidFullBodyLocomotionStartState Init(HumanoidFullBodyLayerFSM fsm)
	{
		m_Fsm = fsm;
		m_Parameter = fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.05f)
	{
		Reset();
		UpdateBaseLayer(0f);
		m_LocomotionTarget = ELocomotionTarget.Idle;
		m_HasFinish = false;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			if (m_CurTrans != null && m_Parameter.GPUAnimPlayer.IsPlayDone(m_CurTrans))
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
				Play(m_Parameter.AIAnimationData.OrientMove1DSprintStart);
			}
		}
		else if (m_Parameter.CombatState != EAnimCombatState.Combat && m_Parameter.AIAnimationData.PatrolMoveStart.Clip != null)
		{
			Play(m_Parameter.AIAnimationData.PatrolMoveStart);
		}
	}

	public bool CheckTransition()
	{
		if (!m_Parameter.bShouldMove)
		{
			if (m_Parameter.LocomotionTarget != ELocomotionTarget.Idle)
			{
				m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotionStopState);
			}
			else
			{
				m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
			}
			m_Parameter.bShouldLocomotionStart = true;
			m_Parameter.bShouldLocomotionStop = true;
			return true;
		}
		if (m_Fsm.GetIsInFalling())
		{
			m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseFalling);
			return true;
		}
		if (m_HasFinish && m_Parameter.bShouldMove)
		{
			m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotion);
			return true;
		}
		if (m_CurTrans == null)
		{
			m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotion);
			return true;
		}
		return false;
	}

	private void Play(MotionTransition clip)
	{
		m_CurTrans = clip;
		m_Parameter.GPUAnimPlayer.Play(clip);
	}

	public void Reset()
	{
		m_CurTrans = null;
	}
}
