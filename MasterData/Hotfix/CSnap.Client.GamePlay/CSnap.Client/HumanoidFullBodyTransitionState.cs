using Animancer;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class HumanoidFullBodyTransitionState : IState, IResetable
{
	private HumanoidFullBodyLayerFSM m_Fsm;

	private HumanoidFsmParameter m_Parameter;

	private MotionTransition m_CurTrans;

	private bool m_HasFinished;

	private bool m_FastFinish;

	private EAnimCombatState m_CombatState;

	public HumanoidFullBodyTransitionState Init(HumanoidFullBodyLayerFSM fsm)
	{
		m_Fsm = fsm;
		m_Parameter = fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Reset();
		m_HasFinished = false;
		m_FastFinish = false;
		m_Parameter.bNeedIdleCombatTransition = false;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			if (m_Fsm.Parameter.GPUAnimPlayer.IsPlayDone(m_CurTrans))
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
			m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle, 0f);
			return true;
		}
		if (m_HasFinished)
		{
			m_Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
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
				Play(m_Parameter.AIAnimationData.Idle2CombatIdle);
			}
			else
			{
				m_FastFinish = true;
			}
		}
		else if (m_Parameter.AIAnimationData.CombatIdle2Idle.Clip != null)
		{
			Play(m_Parameter.AIAnimationData.CombatIdle2Idle);
		}
		else
		{
			m_FastFinish = true;
		}
	}

	public void OnExit()
	{
		Reset();
	}

	private void Play(MotionTransition trans)
	{
		m_CurTrans = trans;
		m_Parameter.GPUAnimPlayer.Play(trans);
	}

	public void Reset()
	{
		m_CurTrans = null;
	}
}
