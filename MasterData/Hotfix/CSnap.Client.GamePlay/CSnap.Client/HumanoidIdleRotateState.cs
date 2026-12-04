using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class HumanoidIdleRotateState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private float animSpeedFactor = 5f;

	private float animDurationFactor = 1f;

	private bool transToIdle;

	public HumanoidIdleRotateState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeInTime)
	{
		UpdateBaseLayer(0f);
		transToIdle = false;
		Parameter.BaseLayerCanBeOverride = true;
		Parameter.bShouldLocomotionStart = true;
		Parameter.IKController?.SetFootIkOpenState(Parameter.AnimationData.IkSetting.IdleState_IKSetting);
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckStateTransition())
		{
			UpdateBaseLayer(deltaTime);
		}
	}

	public void OnExit()
	{
		if (!transToIdle)
		{
			Parameter.BaseLayerCanBeOverride = false;
		}
	}

	private void UpdateBaseLayer(float deltaTime)
	{
		AnimCommonUtil.PlayIdleRotateOnBaseLayer(Parameter);
	}

	private bool CheckStateTransition()
	{
		if (Parameter.bIsDead)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			return true;
		}
		if (Parameter.bIsRepelState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseRepel);
			return true;
		}
		if (Parameter.bShouldLocomotionStart && Parameter.bShouldMove)
		{
			if (Parameter.LocomotionTarget == ELocomotionTarget.Walk)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotion);
			}
			else
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStartState, Parameter.AnimationData.LocomotionStartStateFadeTime.Locomotion_Start_InTime);
			}
			return true;
		}
		if (Parameter.bIsFallingState || (Parameter.AirState != EAirState.Grounded && !Parameter.bAirStateIsLanding))
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling, Parameter.AnimationData.IdleStateFadeTime.Idle_Falling_InTime);
			return true;
		}
		if (Parameter.rotateInfoStruct.CharacterRotateType == ECharacterRotateType.None)
		{
			transToIdle = true;
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			return true;
		}
		return false;
	}

	public void Reset()
	{
	}
}
