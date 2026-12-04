using Animancer;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class AIHumanoidFullBodyTransitionState : IState, IResetable
{
	private HumanoidBaseLayerFSM m_Fsm;

	private HumanoidFsmParameter m_Parameter;

	private AnimancerState m_TransitionState;

	private bool m_HasFinished;

	private bool m_FastFinish;

	private EAnimCombatState m_CombatState;

	public AIHumanoidFullBodyTransitionState Init(HumanoidBaseLayerFSM fsm)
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
		m_Parameter.bNeedIdleCombatTransition = false;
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
			m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle, 0f);
			return true;
		}
		if (m_HasFinished)
		{
			m_Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			return true;
		}
		return false;
	}

	private void UpdateBaseLayer()
	{
		m_CombatState = m_Parameter.IdleCombatTransitionState;
		if (m_CombatState == EAnimCombatState.Combat)
		{
			if (m_Parameter.AIAnimationData.Idle2CombatIdle.Clip != null)
			{
				m_TransitionState = m_Parameter.BaseLayer.Play(m_Parameter.AIAnimationData.Idle2CombatIdle);
			}
			else
			{
				m_FastFinish = true;
			}
		}
		else if (m_Parameter.AIAnimationData.CombatIdle2Idle.Clip != null)
		{
			m_TransitionState = m_Parameter.BaseLayer.Play(m_Parameter.AIAnimationData.CombatIdle2Idle);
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
