using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyIdleState : IState, IResetable
{
	private HumanoidFullBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private bool bIsRaiseGun;

	private AnimationClip curClip;

	public HumanoidFullBodyIdleState Init(HumanoidFullBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeInTime)
	{
		Reset();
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
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseRepel);
			return true;
		}
		if (Parameter.bIsStun)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseStun);
			return true;
		}
		if (Parameter.bIsFlying)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.Fly, 0f);
			return true;
		}
		if (Parameter.bShouldMove)
		{
			if (Parameter.bShouldLocomotionStart)
			{
				Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotionStartState);
			}
			else
			{
				Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotion);
			}
			return true;
		}
		if (Fsm.GetIsInFalling())
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseFalling);
			return true;
		}
		if (Mathf.Abs(Parameter.YawDelta) > 10f * deltaTime)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdleRotate, 0.1f);
			return true;
		}
		if (bNeedIdleCombatTransition)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.Transition, 0f);
			return true;
		}
		return false;
	}

	public void OnExit()
	{
		Reset();
	}

	public void UpdateBaseLayer()
	{
		_ = Parameter.AIAnimationData.Idle == null;
		if (Parameter.CombatState == EAnimCombatState.Combat && Parameter.AIAnimationData.CombatIdle != null)
		{
			Play(Parameter.AIAnimationData.CombatIdle, 0.25f);
		}
		else if (Parameter.AIAnimationData.Idle != null)
		{
			Play(Parameter.AIAnimationData.Idle, 0.25f);
		}
	}

	private void Play(AnimationClip clip, float fadeDuration)
	{
		if (!(curClip == clip) || !Parameter.GPUAnimPlayer.IsPlayingAndNotEnding(clip))
		{
			curClip = clip;
			Parameter.GPUAnimPlayer.Play(curClip, fadeDuration);
		}
	}

	public void Reset()
	{
		curClip = null;
	}
}
