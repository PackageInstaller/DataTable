using Animancer;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidLocomotionStartState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState StartState;

	private const float InterpSpeed = 10f;

	public HumanoidLocomotionStartState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.05f)
	{
		UpdateBaseLayer(0f);
		Parameter.IKController?.SetFootIkOpenState(Parameter.AnimationData.IkSetting.CoverEdgeFireState_IKSetting);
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
		Parameter.bShouldLocomotionStart = false;
		StartState = null;
	}

	public void UpdateBaseLayer(float deltaTime)
	{
		switch (Parameter.LocomotionTarget)
		{
		case ELocomotionTarget.Walk:
		{
			MixerTransition2D currentWalkAnim = AnimCommonUtil.GetCurrentWalkAnim(Parameter);
			if (currentWalkAnim != null && AnimancerUtilities.IsValid(currentWalkAnim))
			{
				StartState = Parameter.BaseLayer.Play(currentWalkAnim);
			}
			break;
		}
		case ELocomotionTarget.Sprint:
		case ELocomotionTarget.Gallop:
		{
			MixerTransition2D currentSprintStartAnim = AnimCommonUtil.GetCurrentSprintStartAnim(Parameter);
			if (currentSprintStartAnim != null && AnimancerUtilities.IsValid(currentSprintStartAnim))
			{
				StartState = Parameter.BaseLayer.Play(currentSprintStartAnim);
			}
			break;
		}
		}
		if (Parameter.bIsOrientToMove)
		{
			MixerState<float> mixerState = (MixerState<float>)StartState;
			float parameter = Mathf.MoveTowards(mixerState.Parameter, (float)Parameter.LocomotionTarget, 10f * Parameter.AnimationData.InterpSpeed.UnLockLocomotionInterpSpeed * Time.deltaTime);
			mixerState.Parameter = parameter;
		}
		else if (StartState != null)
		{
			MixerState<Vector2> mixerState2 = (MixerState<Vector2>)StartState;
			if (mixerState2 != null)
			{
				mixerState2.Parameter = new Vector2(Parameter.CurrentVelocity.x, Parameter.CurrentVelocity.y);
			}
		}
	}

	public bool CheckTransition()
	{
		if (AnimCommonUtil.AnimancerStateIsStopped(StartState, Parameter.locomotionStartEndTime))
		{
			Parameter.bShouldLocomotionStart = false;
		}
		Fsm.OwnerFSM.BoneLeanController.SetMoveLeanActive(Parameter.bShouldMove && Parameter.LocomotionTarget == ELocomotionTarget.Sprint);
		if (Fsm.BaseCheckTransition())
		{
			return true;
		}
		if (!Parameter.bShouldMove)
		{
			if (Parameter.LocomotionTarget == ELocomotionTarget.Walk)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			}
			else
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStopState, Parameter.AnimationData.LocomotionStopStateFadeTime.Locomotion_Stop_InTime);
			}
			Parameter.bShouldLocomotionStart = true;
			Parameter.bShouldLocomotionStop = true;
			return true;
		}
		if (Parameter.bIsFallingState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling);
			return true;
		}
		if ((!Parameter.bShouldLocomotionStart && Parameter.bShouldMove) || Parameter.bShouldTurn)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion);
			return true;
		}
		return false;
	}

	public void Reset()
	{
		StartState = null;
	}
}
