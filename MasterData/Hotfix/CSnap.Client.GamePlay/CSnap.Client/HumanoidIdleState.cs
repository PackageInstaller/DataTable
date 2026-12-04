using Animancer;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class HumanoidIdleState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState idleState;

	private bool bIsDead;

	private bool bIsRaiseGun;

	private bool bIsReload;

	private bool transToRotate;

	public HumanoidIdleState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeInTime)
	{
		if (!CheckStateTransition())
		{
			Parameter.BaseLayerCanBeOverride = true;
			bIsRaiseGun = Parameter.bIsRaisingGun;
			bIsReload = Parameter.bIsReloadState;
			bIsDead = Parameter.bIsDead;
			transToRotate = false;
			idleState = Parameter.BaseLayer.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Idle, fadeInTime);
			Parameter.CurrentLocomotionAnim = ELocomotionTarget.Idle;
			Parameter.bShouldLocomotionStart = true;
			Parameter.IKController?.SetFootIkOpenState(Parameter.AnimationData.IkSetting.IdleState_IKSetting);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckStateTransition())
		{
			UpdateBaseLayer();
		}
	}

	public void OnExit()
	{
		if (!transToRotate)
		{
			Parameter.BaseLayerCanBeOverride = false;
		}
	}

	private bool CheckStateTransition()
	{
		if (!Parameter.bShouldLocomotionStart)
		{
			Parameter.bShouldLocomotionStart = true;
		}
		if (Parameter.bIsDead)
		{
			bIsDead = Parameter.bIsDead;
			Parameter.BaseLayer.Stop();
			return true;
		}
		if (Parameter.bIsRepelState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseRepel);
			return true;
		}
		if (Parameter.bIsFallingState || (Parameter.AirState != EAirState.Grounded && !Parameter.bAirStateIsLanding))
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling, Parameter.AnimationData.IdleStateFadeTime.Idle_Falling_InTime);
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
		if (Parameter.rotateInfoStruct.CharacterRotateType != ECharacterRotateType.None && Parameter.bIsFireState)
		{
			transToRotate = true;
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdleRotate, 0.05f);
			return true;
		}
		return false;
	}

	public void UpdateBaseLayer()
	{
		if (bIsRaiseGun != Parameter.bIsRaisingGun)
		{
			bIsRaiseGun = Parameter.bIsRaisingGun;
			float fadeDuration = 0.15f;
			if (!bIsRaiseGun)
			{
				fadeDuration = 0.35f;
			}
			idleState = Parameter.BaseLayer.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Idle, fadeDuration);
		}
		if (bIsReload != Parameter.bIsReloadState)
		{
			bIsReload = Parameter.bIsReloadState;
			if (!bIsReload)
			{
				idleState = Parameter.BaseLayer.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Idle, 0.35f);
			}
		}
		if (bIsDead != Parameter.bIsDead)
		{
			bIsDead = Parameter.bIsDead;
			if (!bIsDead)
			{
				idleState = Parameter.BaseLayer.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Idle, 0f, FadeMode.FromStart);
			}
		}
		if (idleState != null && idleState.IsStopped)
		{
			idleState = Parameter.BaseLayer.Play(Parameter.HumanAnimData.GetWeaponAndChaAnim().Idle, 0.15f);
		}
	}

	public float CalculateYawDifference(float yaw1, float yaw2)
	{
		float num = yaw2 - yaw1;
		if (num > 180f)
		{
			num -= 360f;
		}
		else if (num < -180f)
		{
			num += 360f;
		}
		return num;
	}

	public void Reset()
	{
		idleState = null;
	}
}
