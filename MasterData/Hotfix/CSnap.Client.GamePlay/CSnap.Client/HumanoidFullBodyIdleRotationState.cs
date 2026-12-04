using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyIdleRotationState : IState, IResetable
{
	private HumanoidFullBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private bool bIsRaiseGun;

	private float animSpeedFactor = 5f;

	private float animDurationFactor = 1f;

	private AnimationClip turnClip;

	private AnimationClip curClip;

	public HumanoidFullBodyIdleRotationState Init(HumanoidFullBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeInTime)
	{
		Reset();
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
		Reset();
	}

	private void UpdateBaseLayer(float deltaTime)
	{
		float num = Mathf.Clamp(Mathf.Abs(Parameter.YawDelta / animSpeedFactor), 0.5f, 1.2f);
		float num2 = Mathf.Clamp(Mathf.Abs(animDurationFactor / Parameter.YawDelta), 0f, 0.3f);
		Parameter.BaseLayerCanBeOverride = false;
		if (turnClip != null && curClip != null && Parameter.GPUAnimPlayer.IsPlayingAndNotEnding(curClip))
		{
			Play(turnClip, num2, num);
		}
		EAnimCombatState combatState = Parameter.CombatState;
		if (!(Parameter.AIAnimationData != null))
		{
			return;
		}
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
			Play(turnClip, num, num2);
		}
		else
		{
			Play(turnClip, 1f, 0.05f);
		}
	}

	private bool CheckStateTransition()
	{
		if (Parameter.bIsRepelState)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseRepel);
			return true;
		}
		if (Parameter.bIsStun)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseStun);
			return true;
		}
		if (Parameter.bShouldMove)
		{
			if (Parameter.bShouldLocomotionStart)
			{
				if (Parameter.LocomotionTarget == ELocomotionTarget.Walk)
				{
					Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotion);
				}
				else
				{
					Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotionStartState);
				}
				return true;
			}
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotion);
			return true;
		}
		if (Parameter.bIsFallingState || (Parameter.AirState != EAirState.Grounded && Parameter.bAirStateIsLanding))
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseFalling, 0.3f);
			return true;
		}
		if (curClip != null && !Parameter.GPUAnimPlayer.IsPlayingAndNotEnding(curClip))
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
			return true;
		}
		if (curClip == null)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
			return true;
		}
		return false;
	}

	private void Play(AnimationClip clip, float animSpeed, float fadeTime)
	{
		if (!(curClip == clip) || !Parameter.GPUAnimPlayer.IsPlayingAndNotEnding(clip))
		{
			curClip = clip;
			Parameter.GPUAnimPlayer.Play(curClip, animSpeed, fadeTime);
		}
	}

	public void Reset()
	{
		curClip = null;
	}
}
