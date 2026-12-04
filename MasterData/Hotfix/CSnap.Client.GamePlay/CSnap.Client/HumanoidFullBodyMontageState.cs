using System;
using Animancer;
using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyMontageState : StateBase
{
	private HumanoidFullBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	public MotionTransition montage;

	public bool isLoop;

	public float duration;

	private float m_fadeDuration = 0.2f;

	public Action OnActionEnd;

	public bool WontExit;

	public HumanoidFullBodyMontageState Init(HumanoidFullBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public override void OnEnter(float fadeinTime = 0f)
	{
		base.OnEnter(fadeinTime);
		Parameter.GPUAnimPlayer.Play(montage);
		Parameter.GPUAnimPlayer.OnEnd = OnActionEnd;
	}

	public override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		if (Parameter.bIsDead || WontExit || (!Parameter.GPUAnimPlayer.IsPlayDone(montage) && !(elapsedTime > duration)))
		{
			return;
		}
		if (Fsm.Parameter.AnimDataInterface != null)
		{
			Fsm.OwnerFSM.MonoUpdateAnimationData(deltaTime);
			if (Fsm.Parameter.IsUseGPUAnim)
			{
				Fsm.OwnerFSM.UpdateAnimationData(EAnimDataUpdateType.UpdateGPUSkin);
			}
			else
			{
				Fsm.OwnerFSM.UpdateAnimationData(Fsm.OwnerFSM.mAnimDataUpdateType);
			}
		}
		CheckTransition(deltaTime);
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
		Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
		return true;
	}

	public override void OnExit()
	{
		if (!WontExit)
		{
			Parameter.FullBodyMontageLayer_01?.StartFade(0f, m_fadeDuration);
			Parameter.FullBodyMontageLayer_02?.StartFade(0f, m_fadeDuration);
			Parameter.FullBodyMontageLayer_03?.StartFade(0f, m_fadeDuration);
		}
	}
}
