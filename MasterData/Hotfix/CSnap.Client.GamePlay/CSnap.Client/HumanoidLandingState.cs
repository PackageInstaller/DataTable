using Animancer;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidLandingState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState LandState;

	private const float PostSoundLandHeight = 0.5f;

	private float fadeInTime = 0.1f;

	public HumanoidLandingState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		Parameter.IKController?.SetFootIkOpenState(newState: false);
		if (LandState != null)
		{
			return;
		}
		if (Parameter.bShouldMove)
		{
			Parameter.bShouldLandLocomotionStart = true;
		}
		switch (Parameter.LocomotionTarget)
		{
		case ELocomotionTarget.Walk:
		{
			MixerTransition2D currentLandWalkStartAnim = AnimCommonUtil.GetCurrentLandWalkStartAnim(Parameter);
			if (currentLandWalkStartAnim != null && AnimancerUtilities.IsValid(currentLandWalkStartAnim))
			{
				LandState = Parameter.BaseLayer.Play(currentLandWalkStartAnim, currentLandWalkStartAnim.FadeDuration, FadeMode.FromStart);
				Parameter.CurrentLocomotionAnim = ELocomotionTarget.Walk;
			}
			break;
		}
		case ELocomotionTarget.Sprint:
		case ELocomotionTarget.Gallop:
		{
			MixerTransition2D currentLandSprintStartAnim = AnimCommonUtil.GetCurrentLandSprintStartAnim(Parameter);
			if (currentLandSprintStartAnim != null && AnimancerUtilities.IsValid(currentLandSprintStartAnim))
			{
				LandState = Parameter.BaseLayer.Play(currentLandSprintStartAnim, currentLandSprintStartAnim.FadeDuration, FadeMode.FromStart);
				Parameter.CurrentLocomotionAnim = ELocomotionTarget.Sprint;
			}
			break;
		}
		case ELocomotionTarget.Idle:
		{
			MotionTransition motionTransition = ((Parameter.AirState == EAirState.Landing_Base) ? Parameter.HumanAnimData.GetWeaponAndChaAnim().Land_Low : Parameter.HumanAnimData.GetWeaponAndChaAnim().Land);
			if (motionTransition != null && AnimancerUtilities.IsValid(motionTransition))
			{
				LandState = Parameter.BaseLayer.Play(motionTransition, 0.15f, FadeMode.FromStart);
				Parameter.CurrentLocomotionAnim = ELocomotionTarget.Idle;
			}
			break;
		}
		}
		PostLandEvent();
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckStateTransition())
		{
			if (Parameter.bShouldLandLocomotionStart && LandState is MixerState<Vector2> mixerState)
			{
				mixerState.Parameter = new Vector2(Parameter.CurrentVelocity.x, Parameter.CurrentVelocity.y);
			}
			if (LandState != null)
			{
				LandState.Speed = Parameter.MoveSpeedAnimRate;
			}
		}
	}

	public void OnExit()
	{
		if (Parameter.bShouldLandLocomotionStart)
		{
			Parameter.bShouldLandLocomotionStart = false;
		}
		LandState = null;
	}

	public bool CheckStateTransition()
	{
		if (Fsm.BaseCheckTransition())
		{
			return true;
		}
		if (Parameter.bIsFallingState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling);
			return true;
		}
		if (Parameter.AirState == EAirState.Grounded || Parameter.bAirStateIsLanding)
		{
			if (Parameter.CurrentLocomotionAnim != Parameter.LocomotionTarget)
			{
				TryExitLanding();
				return true;
			}
			if (LandState == null)
			{
				TryExitLanding();
				return true;
			}
			float remainTimeThreshold = ((Parameter.CurrentLocomotionAnim == ELocomotionTarget.Sprint) ? Parameter.locomotionStartEndTime : 0f);
			if (AnimCommonUtil.AnimancerStateIsStopped(LandState, remainTimeThreshold))
			{
				TryExitLanding();
				return true;
			}
		}
		return false;
	}

	private void TryExitLanding()
	{
		if (Parameter.bShouldMove)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion, fadeInTime);
		}
		else if (Parameter.CurrentLocomotionAnim == ELocomotionTarget.Sprint || Parameter.CurrentLocomotionAnim == ELocomotionTarget.Gallop)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStopState, fadeInTime);
		}
		else
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle, fadeInTime);
		}
	}

	private void PostLandEvent()
	{
		if (Parameter.LastLandHeight >= 0.5f)
		{
			string landSound = AudioSetting.GetLandSound(Parameter.mWorld, Parameter.mEntityId, Parameter.mSoundEffectIndex);
			if (landSound != "")
			{
				AudioUtil.PostEvent(Parameter.mWorld, Parameter.mEntityId, landSound);
			}
		}
		CameraUtil.PostLandEvent(Parameter.mWorld, Parameter.mEntityId, Parameter.AirState, (byte)Parameter.LocomotionTarget, Parameter.LastLandHeight);
	}

	public void Reset()
	{
		LandState = null;
	}
}
