using Animancer;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class AIHumanoidIdleRotationState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private bool bIsRaiseGun;

	private float animSpeedFactor = 5f;

	private float animDurationFactor = 1f;

	private AnimancerState currentState;

	private AnimationClip turnClip;

	public AIHumanoidIdleRotationState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeInTime)
	{
		currentState = null;
		turnClip = null;
		Parameter.bShouldLocomotionStart = true;
		UpdateBaseLayer(0f);
	}

	public void OnUpdate(float deltaTime)
	{
		if (CheckStateTransition())
		{
			UpdateBaseLayer(deltaTime);
		}
	}

	public void OnExit()
	{
	}

	private void UpdateBaseLayer(float deltaTime)
	{
		float speed = Mathf.Clamp(Mathf.Abs(Parameter.YawDelta / animSpeedFactor), 0.5f, 1.2f);
		float fadeDuration = Mathf.Clamp(Mathf.Abs(animDurationFactor / Parameter.YawDelta), 0f, 0.3f);
		Parameter.BaseLayerCanBeOverride = false;
		if (turnClip != null && currentState != null && currentState.IsPlayingAndNotEnding())
		{
			currentState = Parameter.BaseLayer.Play(turnClip, fadeDuration);
			currentState.Speed = speed;
		}
		EAnimCombatState combatState = Parameter.CombatState;
		if (Parameter.AIAnimationData != null)
		{
			if (Parameter.YawDelta < 0f)
			{
				if (combatState == EAnimCombatState.Combat || Parameter.AIAnimationData.PatrolTurnLeft.Clip == null)
				{
					if (Parameter.YawDelta < -90f)
					{
						turnClip = Parameter.AIAnimationData.IdleTurnLeft180;
					}
					else
					{
						turnClip = Parameter.AIAnimationData.IdleTurnLeft90;
					}
				}
				else
				{
					turnClip = Parameter.AIAnimationData.PatrolTurnLeft.Clip;
				}
			}
			else if (Parameter.YawDelta > 0f)
			{
				if (combatState == EAnimCombatState.Combat || Parameter.AIAnimationData.PatrolTurnRight.Clip == null)
				{
					if (Parameter.YawDelta > 90f)
					{
						turnClip = Parameter.AIAnimationData.IdleTurnRight180;
					}
					else
					{
						turnClip = Parameter.AIAnimationData.IdleTurnRight90;
					}
				}
				else
				{
					turnClip = Parameter.AIAnimationData.PatrolTurnRight.Clip;
				}
			}
			if ((bool)turnClip)
			{
				currentState = Parameter.BaseLayer.Play(turnClip, fadeDuration);
				currentState.Speed = speed;
			}
			else
			{
				Parameter.BaseLayer.Play(Parameter.AIAnimationData.Idle, 0.05f);
			}
		}
		else
		{
			Parameter.BaseLayerCanBeOverride = true;
			Parameter.BaseLayer.Play(Parameter.AIAnimationData.Idle, 0.05f);
		}
	}

	private bool CheckStateTransition()
	{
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
		if (Parameter.bShouldMove)
		{
			if (Parameter.bShouldLocomotionStart)
			{
				if (Parameter.LocomotionTarget == ELocomotionTarget.Walk)
				{
					Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion);
				}
				else
				{
					Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStartState);
				}
				return true;
			}
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion);
			return true;
		}
		if (Parameter.bIsFallingState || (Parameter.AirState != EAirState.Grounded && Parameter.bAirStateIsLanding))
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling, 0.3f);
			return true;
		}
		if (currentState != null && !currentState.IsPlayingAndNotEnding())
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			return true;
		}
		if (currentState == null)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			return true;
		}
		return false;
	}

	public void Reset()
	{
	}
}
