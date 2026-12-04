using Animancer;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyLocomotionEndState : IState, IResetable
{
	private HumanoidFullBodyLayerFSM m_Fsm;

	private HumanoidFsmParameter m_Parameter;

	private ELocomotionTarget m_LocomotionTarget;

	private bool m_HasFinished;

	private MotionTransition m_CurTrans;

	public HumanoidFullBodyLocomotionEndState Init(HumanoidFullBodyLayerFSM fsm)
	{
		m_Fsm = fsm;
		m_Parameter = fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.05f)
	{
		Reset();
		m_LocomotionTarget = m_Parameter.LocomotionTarget;
		switch (m_LocomotionTarget)
		{
		case ELocomotionTarget.Walk:
			if (m_Parameter.AIAnimationData.PatrolMoveEnd.Clip != null)
			{
				Play(m_Parameter.AIAnimationData.PatrolMoveEnd);
			}
			break;
		case ELocomotionTarget.Sprint:
			if (m_Parameter.AIAnimationData.OrientMove1DSprintEnd.Clip != null)
			{
				Play(m_Parameter.AIAnimationData.OrientMove1DSprintEnd);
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
			if (m_Parameter.GPUAnimPlayer.IsPlayDone(m_CurTrans))
			{
				m_HasFinished = true;
			}
			UpdateBaseLayer();
		}
	}

	public void OnExit()
	{
		Reset();
	}

	public void UpdateBaseLayer()
	{
		m_LocomotionTarget = m_Parameter.LocomotionTarget;
		switch (m_LocomotionTarget)
		{
		case ELocomotionTarget.Walk:
			if (m_Parameter.AIAnimationData.PatrolMoveEnd.Clip != null)
			{
				Play(m_Parameter.AIAnimationData.PatrolMoveEnd);
			}
			break;
		case ELocomotionTarget.Sprint:
			if (m_Parameter.AIAnimationData.OrientMove1DSprintEnd.Clip != null)
			{
				Play(m_Parameter.AIAnimationData.OrientMove1DSprintEnd);
			}
			break;
		}
	}

	public bool CheckTransition()
	{
		if (m_HasFinished && !m_Parameter.bShouldMove)
		{
			m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
			return true;
		}
		if (m_Fsm.GetIsInFalling())
		{
			m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseFalling);
			return true;
		}
		if (m_Parameter.bShouldLocomotionStart && m_Parameter.bShouldMove)
		{
			m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotionStartState);
			return true;
		}
		if (m_CurTrans == null)
		{
			if (m_Parameter.bShouldMove)
			{
				m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotion);
			}
			else
			{
				m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
			}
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
