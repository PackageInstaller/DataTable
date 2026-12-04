using Animancer;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidLocomotionStopState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState StopState;

	public HumanoidLocomotionStopState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.05f)
	{
		Parameter.stopUpdateVelocityInterp = true;
		Parameter.IKController?.SetFootIkOpenState(Parameter.AnimationData.IkSetting.CoverEdgeFireState_IKSetting);
		ELocomotionTarget currentLocomotionAnim = Parameter.CurrentLocomotionAnim;
		MixerTransition2D transition = ((currentLocomotionAnim == ELocomotionTarget.Sprint || currentLocomotionAnim != ELocomotionTarget.Gallop) ? AnimCommonUtil.GetCurrentSprintStopAnim(Parameter) : AnimCommonUtil.GetCurrentGallopStopAnim(Parameter));
		StopState = Parameter.BaseLayer.Play(transition);
		Parameter.bShouldLocomotionStart = true;
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			UpdateBaseLayer();
		}
	}

	public void OnExit()
	{
		Parameter.stopUpdateVelocityInterp = false;
		Parameter.bShouldLocomotionStop = true;
		StopState = null;
	}

	public void UpdateBaseLayer()
	{
		if (Parameter.bIsOrientToMove)
		{
			((MixerState<float>)StopState).Parameter = (float)Parameter.LocomotionTarget;
		}
		else if (StopState != null)
		{
			MixerState<Vector2> mixerState = (MixerState<Vector2>)StopState;
			if (mixerState != null)
			{
				mixerState.Parameter = Parameter.CurrentVelocity;
			}
		}
	}

	public bool CheckTransition()
	{
		if (StopState != null && StopState.IsValid && (!StopState.IsPlaying || StopState.NormalizedTime >= 1f))
		{
			Parameter.bShouldLocomotionStop = false;
		}
		Fsm.OwnerFSM.BoneLeanController.SetMoveLeanActive(leanEnabled: false);
		if (Fsm.BaseCheckTransition())
		{
			return true;
		}
		if (!Parameter.bShouldLocomotionStop && !Parameter.bShouldMove)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle, Parameter.AnimationData.LocomotionStateFadeTime.Locomotion_Idle_InTime);
			Parameter.bShouldLocomotionStart = true;
			return true;
		}
		if (Parameter.bIsFallingState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling);
			return true;
		}
		if (Parameter.bShouldLocomotionStart && Parameter.bShouldMove)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStartState, Parameter.AnimationData.LocomotionStartStateFadeTime.Locomotion_Start_InTime);
			Parameter.bShouldLocomotionStart = true;
			return true;
		}
		return false;
	}

	public void Reset()
	{
		StopState = null;
	}
}
