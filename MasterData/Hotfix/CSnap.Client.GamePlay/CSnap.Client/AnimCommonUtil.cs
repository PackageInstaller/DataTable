#define LOG_PUBLISH
using System.Collections.Generic;
using Animancer;
using CSnap.Core;
using CSnap.Math;
using CSnap.Performance;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class AnimCommonUtil
{
	public enum EAnimancerStateType
	{
		NotValid,
		Playing,
		Stopped
	}

	private const int defaultAnimUpdateCount = 1;

	public static void PlayerGetQualityUpdateFrequency(bool isLocalRoleEntity, int distanceLOD, out int updateFrequency)
	{
		updateFrequency = 1;
		if (isLocalRoleEntity)
		{
			updateFrequency = 0;
		}
		else if (QualityManager.HasInit)
		{
			updateFrequency = MonoSingleton<QualityManager>.Instance.GetPlayerAnimUpdateFrequency(distanceLOD);
		}
	}

	public static EAnimancerStateType GetAnimancerStateType(AnimancerState state, float remainTimeThreshold)
	{
		if (state != null && state.IsValid)
		{
			if (state.Length - state.Time <= remainTimeThreshold)
			{
				return EAnimancerStateType.Stopped;
			}
			return EAnimancerStateType.Playing;
		}
		return EAnimancerStateType.NotValid;
	}

	public static bool AnimancerStateIsStopped(AnimancerState state, float remainTimeThreshold = 0.05f)
	{
		return GetAnimancerStateType(state, remainTimeThreshold) == EAnimancerStateType.Stopped;
	}

	public static void MonsterGetQualityUpdateFrequency(int distanceLOD, out int updateFrequency)
	{
		updateFrequency = 1;
		if (QualityManager.HasInit)
		{
			updateFrequency = MonoSingleton<QualityManager>.Instance.GetMonsterAnimUpdateFrequency(distanceLOD);
		}
	}

	public static EHitType GetHitType(Entity entity, World world, ApplyDamageInfo damageInfo, float lightHitThreshold, float heavyHitThresholdPercent)
	{
		if (damageInfo.DamageNum < lightHitThreshold)
		{
			return EHitType.None;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, entity.ID, EPropertyEnum.MaxHealth, (GamePlayTagContainerCfg)null, (List<BDRaisePropertyValue>)null, 1f);
		EHitType eHitType = (((float)damageInfo.DamageNum / finalPropertyValue >= heavyHitThresholdPercent) ? EHitType.HeavyHit : EHitType.LightHit);
		if (HitTypeMask.HitMaskHasEnum(damageInfo.HitTypeMask, EFireColliderHardness.Weak))
		{
			eHitType &= EHitType.WeakShot;
		}
		return eHitType;
	}

	public static void StopAndResetAnim(Animation animation)
	{
		if (animation == null)
		{
			return;
		}
		AnimationState animationState = null;
		foreach (AnimationState item in animation)
		{
			if (item.enabled)
			{
				animationState = item;
			}
		}
		if (animationState != null)
		{
			animationState.time = 0f;
			animation.Sample();
		}
		animation.Stop();
	}

	public static bool HasFireLoopAnim(HumanoidFsmParameter parameter)
	{
		FWeaponAnim weaponAnim = parameter.HumanAnimData.GetWeaponAnim();
		if (weaponAnim.Fire_Loop_Interval <= 0f)
		{
			return false;
		}
		if (weaponAnim.Fire_Loop.Clip != null)
		{
			return weaponAnim.Fire_End.Clip != null;
		}
		return false;
	}

	public static DeathAnimInfo GetDeathAnimInfo(Entity entity)
	{
		return entity?.GetComponent<AnimationDataComponent, Game>().CurDeathAnimInfo ?? default(DeathAnimInfo);
	}

	public static float3 RedirectToNearestCardinalDirectionFloat3(float3 hitFromDir, bool useEightDirections = false)
	{
		if (hitFromDir.Equals(float3.zero))
		{
			return float3.zero;
		}
		hitFromDir.y = 0f;
		hitFromDir = math.normalize(hitFromDir);
		float num = math.dot(hitFromDir, float3.forward);
		float num2 = math.dot(hitFromDir, float3.back);
		float num3 = math.dot(hitFromDir, float3.left);
		float num4 = math.dot(hitFromDir, float3.right);
		if (useEightDirections)
		{
			float3 float5 = float3.forward + float3.left;
			float3 float6 = float3.forward + float3.right;
			float3 float7 = float3.back + float3.left;
			float3 float8 = float3.back + float3.right;
			float3 y = math.normalize(float5);
			float3 y2 = math.normalize(float6);
			float3 y3 = math.normalize(float7);
			float3 y4 = math.normalize(float8);
			float num5 = math.dot(hitFromDir, y);
			float num6 = math.dot(hitFromDir, y2);
			float num7 = math.dot(hitFromDir, y3);
			float num8 = math.dot(hitFromDir, y4);
			float num9 = Mathf.Max(num, num2, num3, num4, num5, num6, num7, num8);
			if (num9 == num)
			{
				return float3.forward;
			}
			if (num9 == num2)
			{
				return float3.back;
			}
			if (num9 == num3)
			{
				return float3.left;
			}
			if (num9 == num4)
			{
				return float3.right;
			}
			if (num9 == num5)
			{
				return float5;
			}
			if (num9 == num6)
			{
				return float6;
			}
			if (num9 == num7)
			{
				return float7;
			}
			return float8;
		}
		float num10 = Mathf.Max(num, num2, num3, num4);
		if (num10 == num)
		{
			return float3.forward;
		}
		if (num10 == num2)
		{
			return float3.back;
		}
		if (num10 == num3)
		{
			return float3.left;
		}
		return float3.right;
	}

	public static MixerTransition2D GetCurrentDeathAnim(HumanoidFsmParameter parameter)
	{
		FRoleCommonAnim roleCommonAnim = parameter.HumanAnimData.GetRoleCommonAnim();
		if (!parameter.deathAnimInfo.Init)
		{
			return roleCommonAnim.NormalDeath;
		}
		if (parameter.deathAnimInfo.HitGroup != EHitGroup.Head)
		{
			return roleCommonAnim.NormalDeath;
		}
		return roleCommonAnim.WeaknessDeath;
	}

	public static MotionTransition GetCurrentReloadAnim(HumanoidFsmParameter parameter)
	{
		if (parameter.bIsShotGunReload)
		{
			switch (parameter.ShotGunReloadState)
			{
			case EShotGunReloadState.Reload_ThrowingShellWindow:
				return parameter.HumanAnimData.GetWeaponAnim().SgReloadThrowingShellWindow;
			case EShotGunReloadState.TiltGunBody:
				return parameter.HumanAnimData.GetWeaponAnim().SgTiltGunBody;
			case EShotGunReloadState.TiltGunBody_And_Reload:
				return parameter.HumanAnimData.GetWeaponAnim().SgTiltGunBodyAndReload;
			case EShotGunReloadState.Reload_Magazine_Loop:
				return parameter.HumanAnimData.GetWeaponAnim().SgReloadMagazineLoop;
			case EShotGunReloadState.Return_Normal:
				return parameter.HumanAnimData.GetWeaponAnim().SgReturnNormal;
			}
		}
		if (parameter.bIsSniperGunReload)
		{
			switch (parameter.SniperReloadState)
			{
			case ESniperReloadState.Reload_ThrowingShellWindow:
				return parameter.HumanAnimData.GetWeaponAnim().SgReloadThrowingShellWindow;
			case ESniperReloadState.TiltGunBody:
				return parameter.HumanAnimData.GetWeaponAnim().SgTiltGunBody;
			case ESniperReloadState.TiltGunBody_And_Reload:
				return parameter.HumanAnimData.GetWeaponAnim().SgTiltGunBodyAndReload;
			case ESniperReloadState.Reload_Magazine_Loop:
				return parameter.HumanAnimData.GetWeaponAnim().SgReloadMagazineLoop;
			case ESniperReloadState.Return_Normal:
				return parameter.HumanAnimData.GetWeaponAnim().SgReturnNormal;
			}
		}
		if (parameter.bIsEmptyReloadState || parameter.HumanAnimData.GetWeaponAnim().Reload_Fast == null)
		{
			return parameter.HumanAnimData.GetWeaponAnim().Reload;
		}
		return parameter.HumanAnimData.GetWeaponAnim().Reload_Fast;
	}

	public static MotionTransition GetCurrentFireAnim(HumanoidFsmParameter parameter, out bool fireAnimShouldPlayFullBody)
	{
		ECurrentFrameShotType eCurrentFrameShotType = parameter.CurrentFrameShotType;
		if (eCurrentFrameShotType == ECurrentFrameShotType.None)
		{
			eCurrentFrameShotType = parameter.LastShotType;
		}
		fireAnimShouldPlayFullBody = false;
		if (parameter.bShouldMove)
		{
			switch (eCurrentFrameShotType)
			{
			case ECurrentFrameShotType.MainWeaponFired:
				if (parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire != null && parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire.IsValid)
				{
					return parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire;
				}
				break;
			case ECurrentFrameShotType.SecondaryWeaponFired:
				if (parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_L != null && parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_L.IsValid)
				{
					return parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_L;
				}
				break;
			}
		}
		fireAnimShouldPlayFullBody = true;
		if (eCurrentFrameShotType != ECurrentFrameShotType.MainWeaponFired && eCurrentFrameShotType == ECurrentFrameShotType.SecondaryWeaponFired)
		{
			return parameter.HumanAnimData.Anims.WeaponAnim.Fire_L;
		}
		return parameter.HumanAnimData.Anims.WeaponAnim.Fire;
	}

	public static MotionTransition GetCurrentFireLoopAnim(HumanoidFsmParameter parameter, FWeaponAnim fWeaponAnim, out float startTime, out bool fireAnimShouldPlayFullBody)
	{
		startTime = 0f;
		fireAnimShouldPlayFullBody = false;
		if (parameter.bShouldMove && parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_Loop != null && parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_Loop.IsValid)
		{
			if (parameter.CurrentFrameShotType == ECurrentFrameShotType.SecondaryWeaponFired)
			{
				startTime = fWeaponAnim.WalkFireLoopLeftWeaponStartTime;
			}
			return parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_Loop;
		}
		fireAnimShouldPlayFullBody = true;
		if (parameter.CurrentFrameShotType == ECurrentFrameShotType.SecondaryWeaponFired)
		{
			startTime = fWeaponAnim.FireLoopLeftWeaponStartTime;
		}
		return parameter.HumanAnimData.Anims.WeaponAnim.Fire_Loop;
	}

	public static MotionTransition GetCurrentFireEndAnim(HumanoidFsmParameter parameter)
	{
		ECurrentFrameShotType lastShotType;
		if (parameter.bShouldMove)
		{
			lastShotType = parameter.LastShotType;
			if (lastShotType != ECurrentFrameShotType.MainWeaponFired && lastShotType == ECurrentFrameShotType.SecondaryWeaponFired)
			{
				if (parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_End_L != null && parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_End_L.IsValid)
				{
					return parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_End_L;
				}
			}
			else if (parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_End != null && parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_End.IsValid)
			{
				return parameter.HumanAnimData.Anims.WeaponAnim.Walk_Fire_End;
			}
		}
		lastShotType = parameter.LastShotType;
		if (lastShotType != ECurrentFrameShotType.MainWeaponFired && lastShotType == ECurrentFrameShotType.SecondaryWeaponFired)
		{
			return parameter.HumanAnimData.Anims.WeaponAnim.Fire_End_L;
		}
		return parameter.HumanAnimData.Anims.WeaponAnim.Fire_End;
	}

	public static AnimancerState PlayIdleRotateOnBaseLayer(HumanoidFsmParameter parameter)
	{
		MotionTransition transition = null;
		AnimancerState animancerState;
		if (parameter.rotateInfoStruct.CharacterRotateType == ECharacterRotateType.None || parameter.bUseLowLevelAnim)
		{
			transition = parameter.HumanAnimData.GetChaAnim().Idle;
			animancerState = parameter.BaseLayer.Play(transition);
		}
		else
		{
			if (parameter.rotateInfoStruct.CharacterRotateType == ECharacterRotateType.AC)
			{
				transition = parameter.HumanAnimData.GetChaAnim().Rotate_Idle_AC;
			}
			else if (parameter.rotateInfoStruct.CharacterRotateType == ECharacterRotateType.C)
			{
				transition = parameter.HumanAnimData.GetChaAnim().Rotate_Idle_C;
			}
			parameter.BaseLayerCanBeOverride = false;
			animancerState = parameter.BaseLayer.Play(transition, parameter.rotateInfoStruct.RotateFadeDuration);
			animancerState.Speed = parameter.rotateInfoStruct.RotateSpeed;
		}
		return animancerState;
	}

	public static AnimancerState PlayCurrentAimAnim(HumanoidFsmParameter parameter)
	{
		MotionTransition transition = null;
		AnimancerState animancerState;
		if (parameter.rotateInfoStruct.CharacterRotateType == ECharacterRotateType.None || parameter.bUseLowLevelAnim)
		{
			transition = GetCurrentAimAnim(parameter);
			animancerState = parameter.UpperBodyLayer.Play(transition);
		}
		else
		{
			if (parameter.rotateInfoStruct.CharacterRotateType == ECharacterRotateType.AC)
			{
				transition = parameter.HumanAnimData.GetChaAnim().Rotate_Idle_AC;
			}
			else if (parameter.rotateInfoStruct.CharacterRotateType == ECharacterRotateType.C)
			{
				transition = parameter.HumanAnimData.GetChaAnim().Rotate_Idle_C;
			}
			animancerState = parameter.UpperBodyLayer.Play(transition, parameter.rotateInfoStruct.RotateFadeDuration);
			animancerState.Speed = parameter.rotateInfoStruct.RotateSpeed;
		}
		return animancerState;
	}

	public static MotionTransition GetFingerFireAnim(HumanoidFsmParameter parameter)
	{
		ECurrentFrameShotType eCurrentFrameShotType = parameter.CurrentFrameShotType;
		if (eCurrentFrameShotType == ECurrentFrameShotType.None)
		{
			eCurrentFrameShotType = parameter.LastShotType;
		}
		switch (eCurrentFrameShotType)
		{
		case ECurrentFrameShotType.MainWeaponFired:
			if (parameter.HumanAnimData.GetRoleCommonAnim().FingerFire != null)
			{
				_ = parameter.HumanAnimData.GetRoleCommonAnim().FingerFire.IsValid;
				return parameter.HumanAnimData.GetRoleCommonAnim().FingerFire;
			}
			break;
		case ECurrentFrameShotType.SecondaryWeaponFired:
			if (parameter.HumanAnimData.GetRoleCommonAnim().FingerFire_L != null && parameter.HumanAnimData.GetRoleCommonAnim().FingerFire_L.IsValid)
			{
				return parameter.HumanAnimData.GetRoleCommonAnim().FingerFire_L;
			}
			break;
		}
		return parameter.HumanAnimData.GetRoleCommonAnim().FingerFire;
	}

	public static MotionTransition GetCurrentAimAnim(HumanoidFsmParameter parameter)
	{
		return parameter.HumanAnimData.Anims.WeaponAnim.Aim;
	}

	public static MixerTransition2D GetCurrentWalkAnim(HumanoidFsmParameter parameter)
	{
		MixerTransition2D mixerTransition2D = (parameter.bIsHipFire ? parameter.HumanAnimData.GetWeaponAndChaAnim().Walk_HipFire : parameter.HumanAnimData.GetWeaponAndChaAnim().Walk);
		if (mixerTransition2D == null || !AnimancerUtilities.IsValid(mixerTransition2D))
		{
			Log.Error($"[Anim]{parameter.mAvatarId} walk anim is not valid,isHipFire:{parameter.bIsHipFire}");
		}
		return mixerTransition2D;
	}

	public static MixerTransition2D GetCurrentLandWalkStartAnim(HumanoidFsmParameter parameter)
	{
		if (parameter.bUseLowLevelAnim)
		{
			if (parameter.bIsHipFire)
			{
				return parameter.HumanAnimData.GetWeaponAndChaAnim().Walk_HipFire;
			}
			return parameter.HumanAnimData.GetWeaponAndChaAnim().Walk;
		}
		if (parameter.bIsHipFire)
		{
			return parameter.HumanAnimData.GetWeaponAndChaAnim().Land_Walk_HipFire_Start;
		}
		return parameter.HumanAnimData.GetWeaponAndChaAnim().Land_Walk_Start;
	}

	public static MixerTransition2D GetCurrentSprintStartAnim(HumanoidFsmParameter parameter)
	{
		if (parameter.bUseLowLevelAnim)
		{
			return parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint;
		}
		return parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint_Start;
	}

	public static MixerTransition2D GetCurrentSprintStopAnim(HumanoidFsmParameter parameter)
	{
		if (parameter.bUseLowLevelAnim)
		{
			return parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint;
		}
		return parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint_Stop;
	}

	public static MixerTransition2D GetCurrentGallopStopAnim(HumanoidFsmParameter parameter)
	{
		if (parameter.bUseLowLevelAnim)
		{
			return parameter.HumanAnimData.GetWeaponAndChaAnim().Gallop;
		}
		return parameter.HumanAnimData.GetWeaponAndChaAnim().Gallop_Stop;
	}

	public static MixerTransition2D GetCurrentLandSprintStartAnim(HumanoidFsmParameter parameter)
	{
		if (parameter.bUseLowLevelAnim)
		{
			return parameter.HumanAnimData.GetWeaponAndChaAnim().Sprint;
		}
		return parameter.HumanAnimData.GetWeaponAndChaAnim().Land_Sprint_Start;
	}
}
