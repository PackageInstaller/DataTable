using Animancer;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidUpperBodyFireAndZoomState : IState, IResetable
{
	private HumanoidUpperBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private readonly float fireRateRange = 1.1f;

	private AnimancerState aimState;

	private AnimancerState weaponFireState;

	private AnimancerState fingerFireState;

	private bool hasFingerFireAnim;

	public HumanoidUpperBodyFireAndZoomState Init(HumanoidUpperBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		hasFingerFireAnim = Parameter.HumanAnimData.GetRoleCommonAnim().FingerFire != null && Parameter.HumanAnimData.GetRoleCommonAnim().FingerFire.Clip != null;
		if (!CheckStateTransition())
		{
			UpdateUpperBodyLayer(0f);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckStateTransition())
		{
			UpdateUpperBodyLayer(deltaTime);
		}
	}

	private void UpdateUpperBodyLayer(float deltaTime)
	{
		FWeaponAnim weaponAnim = Parameter.HumanAnimData.GetWeaponAnim();
		if (Parameter.bIsRaisingGun && (weaponFireState == null || !weaponFireState.IsPlaying || (!weaponFireState.IsLooping && weaponFireState.NormalizedTime >= 1f)))
		{
			if (!Parameter.bShouldMove)
			{
				Parameter.UpperLayerShouldPlayFullBody = true;
				aimState = AnimCommonUtil.PlayCurrentAimAnim(Parameter);
			}
			else
			{
				Parameter.UpperLayerShouldPlayFullBody = false;
				if (Parameter.bShouldLandLocomotionStart)
				{
					MixerTransition2D currentLandWalkStartAnim = AnimCommonUtil.GetCurrentLandWalkStartAnim(Parameter);
					aimState = Parameter.UpperBodyLayer.Play(currentLandWalkStartAnim);
				}
				else
				{
					MixerTransition2D currentWalkAnim = AnimCommonUtil.GetCurrentWalkAnim(Parameter);
					if (currentWalkAnim != null && AnimancerUtilities.IsValid(currentWalkAnim))
					{
						aimState = Parameter.UpperBodyLayer.Play(currentWalkAnim);
					}
				}
				if (aimState != null && aimState is MixerState<Vector2> mixerState && Parameter.BaseLayer.CurrentState is MixerState<Vector2> mixerState2)
				{
					mixerState.Parameter = mixerState2.Parameter;
				}
			}
		}
		if (AnimCommonUtil.HasFireLoopAnim(Parameter))
		{
			CheckPlayFireWithLoop(weaponAnim);
		}
		else
		{
			CheckPlayFire();
		}
		if (weaponFireState != null)
		{
			if (!weaponFireState.IsLooping && weaponFireState.NormalizedTime >= 1f)
			{
				weaponFireState.Layer.StartFade(0f);
				weaponFireState = null;
			}
		}
		else
		{
			Parameter.bIsFireWalk = false;
		}
		if (!hasFingerFireAnim)
		{
			return;
		}
		if (Parameter.bIsFireState)
		{
			if (fingerFireState == null || fingerFireState.IsStopped)
			{
				MotionTransition fingerFireAnim = AnimCommonUtil.GetFingerFireAnim(Parameter);
				fingerFireState = Parameter.UpperBodyLayerAdditive_03.Play(fingerFireAnim, 0.1f);
			}
		}
		else if (fingerFireState != null && fingerFireState.IsPlaying && fingerFireState.Clip != null)
		{
			fingerFireState.Time = 0f;
			fingerFireState.Stop();
		}
	}

	private bool ShouldCheckFireAnim()
	{
		return Parameter.CurrentFrameShotType > ECurrentFrameShotType.None;
	}

	private bool ShouldSwitchFireAnim()
	{
		if (!Parameter.bIsFireEnd)
		{
			if (Parameter.CurrentFrameShotType == ECurrentFrameShotType.None && weaponFireState != null && weaponFireState.IsPlaying)
			{
				if (!Parameter.bIsFireWalk || Parameter.bShouldMove)
				{
					if (!Parameter.bIsFireWalk)
					{
						return Parameter.bShouldMove;
					}
					return false;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private void CheckPlayFire()
	{
		if (ShouldCheckFireAnim())
		{
			BasePlayFire();
		}
		else if (ShouldSwitchFireAnim())
		{
			BasePlayFire(weaponFireState.NormalizedTime);
		}
	}

	private void CheckPlayFireWithLoop(FWeaponAnim fWeaponAnim)
	{
		if (ShouldCheckFireAnim())
		{
			float num = Parameter.CurrentFireTime - Parameter.LastFireTime;
			float num2 = Mathf.Max(fWeaponAnim.Fire_Loop_Interval, 0.001f);
			if (num >= num2 * fireRateRange)
			{
				BasePlayFire();
			}
			else
			{
				float speed = Mathf.Clamp(num2 / num, 0f, 10f);
				BasePlayLoopFire(fWeaponAnim, speed);
			}
		}
		else if (ShouldSwitchFireAnim())
		{
			if (!weaponFireState.IsLooping)
			{
				BasePlayFire(weaponFireState.NormalizedTime);
			}
			else
			{
				BasePlayLoopFire(fWeaponAnim, weaponFireState.Speed, weaponFireState.NormalizedTime);
			}
		}
		CheckFireEnd();
	}

	private void BasePlayFire(float normalizedTime = -1f)
	{
		MotionTransition currentFireAnim = AnimCommonUtil.GetCurrentFireAnim(Parameter, out var fireAnimShouldPlayFullBody);
		Parameter.bIsFireWalk = !fireAnimShouldPlayFullBody;
		Parameter.bIsFireEnd = false;
		Parameter.UpperLayerShouldPlayFullBody = fireAnimShouldPlayFullBody;
		if (currentFireAnim != null && currentFireAnim.IsValid)
		{
			weaponFireState = Parameter.UpperBodyLayer.Play(currentFireAnim, 0f, FadeMode.FromStart);
		}
		if (normalizedTime > 0f && weaponFireState != null)
		{
			weaponFireState.NormalizedTime = normalizedTime;
		}
	}

	private void BasePlayLoopFire(FWeaponAnim fWeaponAnim, float speed, float normalizedTime = -1f)
	{
		MotionTransition currentFireLoopAnim = AnimCommonUtil.GetCurrentFireLoopAnim(Parameter, fWeaponAnim, out var startTime, out var fireAnimShouldPlayFullBody);
		Parameter.bIsFireWalk = !fireAnimShouldPlayFullBody;
		Parameter.bIsFireEnd = false;
		Parameter.UpperLayerShouldPlayFullBody = fireAnimShouldPlayFullBody;
		if (weaponFireState == null || !weaponFireState.IsLooping)
		{
			_ = weaponFireState;
			weaponFireState = Parameter.UpperBodyLayer.Play(currentFireLoopAnim, 0f, FadeMode.FromStart);
			weaponFireState.Time = startTime;
		}
		else if (weaponFireState.Clip != currentFireLoopAnim.Clip)
		{
			float normalizedTime2 = weaponFireState.NormalizedTime;
			weaponFireState = Parameter.UpperBodyLayer.Play(currentFireLoopAnim, 0.1f);
			weaponFireState.NormalizedTime = normalizedTime2;
		}
		if (weaponFireState != null && weaponFireState.IsPlaying && weaponFireState.IsLooping)
		{
			weaponFireState.Speed = speed;
		}
		if (normalizedTime > 0f && weaponFireState != null)
		{
			weaponFireState.NormalizedTime = normalizedTime;
		}
	}

	private void CheckFireEnd()
	{
		if (!Parameter.bIsFireState && weaponFireState != null && weaponFireState.IsPlaying && weaponFireState.IsLooping)
		{
			PlayFireEnd();
		}
	}

	private void PlayFireEnd()
	{
		MotionTransition currentFireEndAnim = AnimCommonUtil.GetCurrentFireEndAnim(Parameter);
		if (currentFireEndAnim != null && currentFireEndAnim.IsValid)
		{
			weaponFireState = Parameter.UpperBodyLayer.Play(currentFireEndAnim, 0.1f);
			Parameter.bIsFireEnd = true;
		}
	}

	public void OnExit()
	{
		if (fingerFireState != null && fingerFireState.IsPlaying && fingerFireState.Clip != null)
		{
			fingerFireState.Time = 0f;
			fingerFireState.Stop();
			fingerFireState = null;
		}
		if (!Parameter.bIsReloadState)
		{
			Parameter.UpperLayerShouldPlayFullBody = false;
			CheckFireEnd();
		}
		Parameter.bIsFireWalk = false;
		weaponFireState = null;
	}

	public bool CheckStateTransition()
	{
		if (Parameter.bIsDead)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.None);
			return true;
		}
		if (Parameter.bIsReloadState)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.Reload);
			return true;
		}
		if (!Parameter.bIsRaisingGun)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.None);
			return true;
		}
		return false;
	}

	public void Reset()
	{
		aimState = null;
		weaponFireState = null;
		fingerFireState = null;
		hasFingerFireAnim = false;
	}
}
