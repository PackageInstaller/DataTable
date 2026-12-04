using Animancer;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class AIHumanoidIdleState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private bool bIsRaiseGun;

	private AnimancerState m_IdleState;

	public AIHumanoidIdleState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeInTime)
	{
		m_IdleState = null;
		UpdateBaseLayer();
		Parameter.bShouldLocomotionStart = true;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition(deltaTime))
		{
			UpdateBaseLayer();
		}
	}

	private bool CheckTransition(float deltaTime)
	{
		bool bNeedIdleCombatTransition = Parameter.bNeedIdleCombatTransition;
		if (Parameter.bIsRepelState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseRepel);
			return true;
		}
		if (Parameter.bIsStun)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseStun);
			return true;
		}
		if (Parameter.bIsFlying)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.Fly, 0f);
			return true;
		}
		if (Parameter.bShouldMove)
		{
			if (Parameter.bShouldLocomotionStart)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStartState);
			}
			else
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion);
			}
			return true;
		}
		if (Parameter.bIsFallingState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling);
			return true;
		}
		if (Mathf.Abs(Parameter.YawDelta) > 10f * deltaTime)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdleRotate, 0.1f);
			return true;
		}
		if (bNeedIdleCombatTransition)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.Transition, 0f);
			return true;
		}
		return false;
	}

	public void OnExit()
	{
	}

	public void UpdateBaseLayer()
	{
		_ = Parameter.AIAnimationData.Idle == null;
		if (Parameter.BaseLayer != null)
		{
			if (Parameter.CombatState == EAnimCombatState.Combat && Parameter.AIAnimationData.CombatIdle != null)
			{
				m_IdleState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.CombatIdle, 0.25f);
			}
			else if (Parameter.AIAnimationData.Idle != null)
			{
				m_IdleState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.Idle, 0.25f);
			}
		}
	}

	public void Reset()
	{
		m_IdleState = null;
	}
}
