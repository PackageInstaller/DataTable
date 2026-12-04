using Animancer;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class AIHumanoidUpperBodyTransitionState : IState, IResetable
{
	private HumanoidUpperBodyLayerFSM m_Fsm;

	private HumanoidFsmParameter m_Parameter;

	private AnimancerState m_TransitionState;

	private bool m_HasFinished;

	private bool m_FastFinish;

	private bool m_IsAim;

	public AIHumanoidUpperBodyTransitionState Init(HumanoidUpperBodyLayerFSM fsm)
	{
		m_Fsm = fsm;
		m_Parameter = fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		m_TransitionState = null;
		m_HasFinished = false;
		m_FastFinish = false;
		UpdateBaseLayer();
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			AnimancerState transitionState = m_TransitionState;
			if (transitionState != null && transitionState.NormalizedTime > 1f)
			{
				m_HasFinished = true;
			}
			UpdateBaseLayer();
		}
	}

	private bool CheckTransition()
	{
		if (m_FastFinish)
		{
			if (m_Parameter.AimState == EAnimAimState.Aim)
			{
				m_Fsm.TransitionState(EHumanoidUpperBodyLayerState.ZoomAndFire, 0f);
			}
			else
			{
				m_Fsm.TransitionState(EHumanoidUpperBodyLayerState.None, 0f);
			}
			return true;
		}
		if (m_HasFinished)
		{
			if (m_Parameter.AimState == EAnimAimState.Aim)
			{
				m_Fsm.TransitionState(EHumanoidUpperBodyLayerState.ZoomAndFire);
			}
			else
			{
				m_Fsm.TransitionState(EHumanoidUpperBodyLayerState.None);
			}
			return true;
		}
		return false;
	}

	private void UpdateBaseLayer()
	{
		m_IsAim = m_Parameter.AimState == EAnimAimState.Aim;
		if (m_IsAim)
		{
			if (m_Parameter.AIAnimationData.UpperIdle2AimTransition.Clip != null)
			{
				m_TransitionState = m_Parameter.UpperBodyLayer.Play(m_Parameter.AIAnimationData.UpperIdle2AimTransition);
			}
			else
			{
				m_FastFinish = true;
			}
		}
		else if (m_Parameter.AIAnimationData.Aim2UpperIdleTransition.Clip != null)
		{
			m_TransitionState = m_Parameter.UpperBodyLayer.Play(m_Parameter.AIAnimationData.Aim2UpperIdleTransition);
		}
		else
		{
			m_FastFinish = true;
		}
	}

	public void OnExit()
	{
	}

	public void Reset()
	{
	}
}
