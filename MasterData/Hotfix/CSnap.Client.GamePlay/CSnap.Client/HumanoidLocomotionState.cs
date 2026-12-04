using System;
using Animancer;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidLocomotionState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private const float SprintMoveFadeDuration = 0.15f;

	private const float TurnMoveFadeDuration = 0.15f;

	private const float InterpSpeed = 10f;

	private AnimancerState LocomotionState;

	private AnimancerState turnState;

	private int currentTurnDirection;

	private bool IsLockState;

	public HumanoidLocomotionState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeInTime)
	{
		UpdateBaseLayer(fadeInTime);
		Parameter.IKController?.SetFootIkOpenState(Parameter.AnimationData.IkSetting.LocomotionState_IKSetting);
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			UpdateBaseLayer(deltaTime);
		}
	}

	public void OnExit()
	{
		LocomotionState = null;
	}

	public bool CheckTransition()
	{
		Fsm.OwnerFSM.BoneLeanController.SetMoveLeanActive(Parameter.bShouldMove && (Parameter.LocomotionTarget == ELocomotionTarget.Sprint || Parameter.LocomotionTarget == ELocomotionTarget.Gallop));
		if (Fsm.BaseCheckTransition())
		{
			return true;
		}
		if (!Parameter.bShouldMove)
		{
			if (Parameter.CurrentLocomotionAnim == ELocomotionTarget.Walk)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			}
			else
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStopState, Parameter.AnimationData.LocomotionStopStateFadeTime.Locomotion_Stop_InTime);
			}
			Parameter.bShouldLocomotionStop = true;
			return true;
		}
		if (Parameter.bIsFallingState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling);
			return true;
		}
		return false;
	}

	private void SetCurrentLocomotionAnim(ELocomotionTarget locomotionTarget)
	{
		Parameter.CurrentLocomotionAnim = locomotionTarget;
	}

	private void OnWalk()
	{
		SetCurrentLocomotionAnim(ELocomotionTarget.Walk);
	}

	private void OnSprint()
	{
		SetCurrentLocomotionAnim(ELocomotionTarget.Sprint);
	}

	private void OnGallop()
	{
		SetCurrentLocomotionAnim(ELocomotionTarget.Gallop);
	}

	public void UpdateBaseLayer(float deltaTime)
	{
		if (Parameter.bIsOrientToMove)
		{
			if (IsLockState)
			{
				IsLockState = false;
				PlaySprint();
			}
		}
		else
		{
			if (!IsLockState)
			{
				IsLockState = true;
			}
			switch (Parameter.LocomotionTarget)
			{
			case ELocomotionTarget.Idle:
			case ELocomotionTarget.Walk:
			{
				MixerTransition2D currentWalkAnim = AnimCommonUtil.GetCurrentWalkAnim(Parameter);
				if (currentWalkAnim != null && AnimancerUtilities.IsValid(currentWalkAnim))
				{
					float num = -1f;
					if (Parameter.AnimLocomotionTarget != Parameter.LocomotionTarget && LocomotionState != null && LocomotionState.IsPlaying)
					{
						Parameter.AnimLocomotionTarget = Parameter.LocomotionTarget;
						num = LocomotionState.NormalizedTime;
					}
					LocomotionState = Parameter.BaseLayer.Play(currentWalkAnim, 0.15f);
					if (num > 0f)
					{
						LocomotionState.NormalizedTime = num;
					}
					if (Parameter.CurrentLocomotionAnim != Parameter.LocomotionTarget)
					{
						OnWalk();
					}
				}
				break;
			}
			case ELocomotionTarget.Sprint:
			case ELocomotionTarget.Gallop:
				if (Parameter.bShouldTurn)
				{
					bool flag = currentTurnDirection != 0 && currentTurnDirection != Parameter.turnDirection;
					if ((Parameter.bUseLowLevelAnim | flag) || AnimCommonUtil.AnimancerStateIsStopped(turnState, Parameter.locomotionStartEndTime))
					{
						turnState = null;
						currentTurnDirection = 0;
						Parameter.bShouldTurn = false;
						Parameter.turnDirection = 0;
						PlaySprint();
						break;
					}
					MotionTransition motionTransition = null;
					switch ((ETurnDirection)Parameter.turnDirection)
					{
					case ETurnDirection.F2B:
						motionTransition = Parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint_F2B;
						break;
					case ETurnDirection.B2F:
						motionTransition = Parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint_B2F;
						break;
					case ETurnDirection.L2R:
						motionTransition = Parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint_L2R;
						break;
					case ETurnDirection.R2L:
						motionTransition = Parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint_R2L;
						break;
					}
					if (motionTransition != null)
					{
						turnState = Parameter.BaseLayer.Play(motionTransition, 0.15f);
						currentTurnDirection = Parameter.turnDirection;
					}
				}
				else
				{
					turnState = null;
					currentTurnDirection = 0;
					PlaySprint();
				}
				break;
			}
		}
		if (Parameter.bIsOrientToMove)
		{
			MixerState<float> mixerState = (MixerState<float>)LocomotionState;
			float parameter = Mathf.MoveTowards(mixerState.Parameter, (float)Parameter.LocomotionTarget, 10f * Parameter.AnimationData.InterpSpeed.UnLockLocomotionInterpSpeed * deltaTime);
			mixerState.Parameter = parameter;
		}
		else if (LocomotionState is MixerState<Vector2> mixerState2)
		{
			mixerState2.Parameter = new Vector2(Parameter.CurrentVelocity.x, Parameter.CurrentVelocity.y);
		}
	}

	private void PlaySprint()
	{
		MixerTransition2D transition = (Parameter.bIsGallopState ? Parameter.HumanAnimData.GetWeaponAndChaAnim().Gallop : Parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint);
		float fadeDuration = 0.15f;
		float num = -1f;
		if (Parameter.AnimLocomotionTarget != Parameter.LocomotionTarget && LocomotionState != null && LocomotionState.IsPlaying)
		{
			Parameter.AnimLocomotionTarget = Parameter.LocomotionTarget;
			num = LocomotionState.NormalizedTime;
		}
		LocomotionState = Parameter.BaseLayer.Play(transition, fadeDuration);
		if (num > 0f)
		{
			LocomotionState.NormalizedTime = num;
		}
		if (Parameter.CurrentLocomotionAnim != Parameter.LocomotionTarget)
		{
			LocomotionState.Events.OnEnd = (Parameter.bIsGallopState ? new Action(OnGallop) : new Action(OnSprint));
		}
	}

	public void Reset()
	{
		LocomotionState = null;
		turnState = null;
	}
}
