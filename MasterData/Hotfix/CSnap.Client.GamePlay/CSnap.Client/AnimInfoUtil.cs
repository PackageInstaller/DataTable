using System.Collections.Generic;
using Animancer;
using UnityEngine;

namespace CSnap.Client;

public static class AnimInfoUtil
{
	private static bool TryCopyClip(List<FAIDirectionAnimation> overrideDirectionAnimation, ref List<FAIDirectionAnimation> targetDirectionAnimation, bool onlyFillNullClip)
	{
		if (onlyFillNullClip && targetDirectionAnimation != null && targetDirectionAnimation.Count > 0)
		{
			return false;
		}
		if (overrideDirectionAnimation == null || overrideDirectionAnimation.Count == 0)
		{
			return false;
		}
		targetDirectionAnimation = new List<FAIDirectionAnimation>();
		for (int i = 0; i < overrideDirectionAnimation.Count; i++)
		{
			targetDirectionAnimation.Add(default);
			targetDirectionAnimation.set_Item(i, overrideDirectionAnimation.get_Item(i));
		}
		return true;
	}

	private static bool TryCopyClip(MixerTransition2D overrideMixerTransition2D, ref MixerTransition2D targetMixerTransition2D, bool onlyFillNullClip)
	{
		if (onlyFillNullClip && targetMixerTransition2D != null && targetMixerTransition2D.IsValid)
		{
			return false;
		}
		if (overrideMixerTransition2D == null || !overrideMixerTransition2D.IsValid)
		{
			return false;
		}
		targetMixerTransition2D = new MixerTransition2D();
		targetMixerTransition2D.CopyFrom(overrideMixerTransition2D);
		return true;
	}

	private static bool TryCopyClip(LinearMixerTransition overrideAnimClip, ref LinearMixerTransition targetAnimationClip, bool onlyFillNullClip)
	{
		if (onlyFillNullClip && targetAnimationClip != null && targetAnimationClip.IsValid)
		{
			return false;
		}
		if (overrideAnimClip == null || !overrideAnimClip.IsValid)
		{
			return false;
		}
		targetAnimationClip = new LinearMixerTransition();
		targetAnimationClip.CopyFrom(overrideAnimClip);
		return true;
	}

	private static bool TryCopyClip(AnimationClip overrideAnimClip, ref AnimationClip targetAnimationClip, bool onlyFillNullClip)
	{
		if (onlyFillNullClip && targetAnimationClip != null)
		{
			return false;
		}
		if (overrideAnimClip == null)
		{
			return false;
		}
		targetAnimationClip = overrideAnimClip;
		return true;
	}

	private static bool TryCopyClip(MotionTransition overrideAnimClip, ref MotionTransition targetAnimationClip, bool onlyFillNullClip)
	{
		if (onlyFillNullClip && targetAnimationClip != null && targetAnimationClip.IsValid)
		{
			return false;
		}
		if (overrideAnimClip == null || !overrideAnimClip.IsValid)
		{
			return false;
		}
		targetAnimationClip = new MotionTransition();
		targetAnimationClip.CopyFrom(overrideAnimClip);
		return true;
	}

	public static void CopyWeaponAnim(FWeaponAnim source, ref FWeaponAnim target, bool onlyFillNullClip = true)
	{
		TryCopyClip(source.Aim, ref target.Aim, onlyFillNullClip);
		TryCopyClip(source.Idle, ref target.Idle, onlyFillNullClip);
		TryCopyClip(source.Fire, ref target.Fire, onlyFillNullClip);
		TryCopyClip(source.Walk_Fire, ref target.Walk_Fire, onlyFillNullClip);
		TryCopyClip(source.Fire_L, ref target.Fire_L, onlyFillNullClip);
		TryCopyClip(source.Walk_Fire_L, ref target.Walk_Fire_L, onlyFillNullClip);
		TryCopyClip(source.Fire_Loop, ref target.Fire_Loop, onlyFillNullClip);
		TryCopyClip(source.Walk_Fire_Loop, ref target.Walk_Fire_Loop, onlyFillNullClip);
		target.FireLoopLeftWeaponStartTime = source.FireLoopLeftWeaponStartTime;
		target.WalkFireLoopLeftWeaponStartTime = source.WalkFireLoopLeftWeaponStartTime;
		target.Fire_Loop_Interval = source.Fire_Loop_Interval;
		TryCopyClip(source.Fire_End, ref target.Fire_End, onlyFillNullClip);
		TryCopyClip(source.Walk_Fire_End, ref target.Walk_Fire_End, onlyFillNullClip);
		TryCopyClip(source.Fire_End_L, ref target.Fire_End_L, onlyFillNullClip);
		TryCopyClip(source.Walk_Fire_End_L, ref target.Walk_Fire_End_L, onlyFillNullClip);
		TryCopyClip(source.Reload, ref target.Reload, onlyFillNullClip);
		TryCopyClip(source.Reload_Fast, ref target.Reload_Fast, onlyFillNullClip);
		TryCopyClip(source.Switch, ref target.Switch, onlyFillNullClip);
		target.SingleReloadMode = source.SingleReloadMode;
		TryCopyClip(source.SgReloadThrowingShellWindow, ref target.SgReloadThrowingShellWindow, onlyFillNullClip);
		TryCopyClip(source.SgTiltGunBody, ref target.SgTiltGunBody, onlyFillNullClip);
		TryCopyClip(source.SgTiltGunBodyAndReload, ref target.SgTiltGunBodyAndReload, onlyFillNullClip);
		TryCopyClip(source.SgReloadMagazineLoop, ref target.SgReloadMagazineLoop, onlyFillNullClip);
		TryCopyClip(source.SgReturnNormal, ref target.SgReturnNormal, onlyFillNullClip);
	}

	public static void CopyChaAnim(FChaAnim source, ref FChaAnim target, bool onlyFillNullClip = true)
	{
		TryCopyClip(source.Idle, ref target.Idle, onlyFillNullClip);
		TryCopyClip(source.Resurrected, ref target.Resurrected, onlyFillNullClip);
		TryCopyClip(source.ResurrectOthers, ref target.ResurrectOthers, onlyFillNullClip);
		TryCopyClip(source.Rotate_Idle_AC, ref target.Rotate_Idle_AC, onlyFillNullClip);
		TryCopyClip(source.Rotate_Idle_C, ref target.Rotate_Idle_C, onlyFillNullClip);
		TryCopyClip(source.Repel, ref target.Repel, onlyFillNullClip);
		target.UpperBodyMask = source.UpperBodyMask;
		target.CharacterSpecificMask = source.CharacterSpecificMask;
		TryCopyClip(source.CharacterSpecificAnim, ref target.CharacterSpecificAnim, onlyFillNullClip);
	}

	public static void CopyWeaponAndChaAnim(FWeaponAndChaAnim source, ref FWeaponAndChaAnim target, bool onlyFillNullClip = true)
	{
		TryCopyClip(source.Vault, ref target.Vault, onlyFillNullClip);
		TryCopyClip(source.Climb, ref target.Climb, onlyFillNullClip);
		TryCopyClip(source.Jump_Start, ref target.Jump_Start, onlyFillNullClip);
		TryCopyClip(source.Jump_Sprint, ref target.Jump_Sprint, onlyFillNullClip);
		TryCopyClip(source.Air, ref target.Air, onlyFillNullClip);
		TryCopyClip(source.Land_Low, ref target.Land_Low, onlyFillNullClip);
		TryCopyClip(source.Land, ref target.Land, onlyFillNullClip);
		TryCopyClip(source.Stun, ref target.Stun, onlyFillNullClip);
		TryCopyClip(source.Idle, ref target.Idle, onlyFillNullClip);
		TryCopyClip(source.Sprint_R2L, ref target.Sprint_R2L, onlyFillNullClip);
		TryCopyClip(source.Sprint_L2R, ref target.Sprint_L2R, onlyFillNullClip);
		TryCopyClip(source.Sprint_F2B, ref target.Sprint_F2B, onlyFillNullClip);
		TryCopyClip(source.Sprint_B2F, ref target.Sprint_B2F, onlyFillNullClip);
		TryCopyClip(source.Sprint, ref target.Sprint, onlyFillNullClip);
		TryCopyClip(source.Sprint_Start, ref target.Sprint_Start, onlyFillNullClip);
		TryCopyClip(source.Sprint_Stop, ref target.Sprint_Stop, onlyFillNullClip);
		TryCopyClip(source.Land_Sprint_Start, ref target.Land_Sprint_Start, onlyFillNullClip);
		TryCopyClip(source.Land_Walk_Start, ref target.Land_Walk_Start, onlyFillNullClip);
		TryCopyClip(source.Land_Walk_HipFire_Start, ref target.Land_Walk_HipFire_Start, onlyFillNullClip);
		TryCopyClip(source.Walk, ref target.Walk, onlyFillNullClip);
		TryCopyClip(source.Walk_HipFire, ref target.Walk_HipFire, onlyFillNullClip);
		TryCopyClip(source.Gallop, ref target.Gallop, onlyFillNullClip);
		TryCopyClip(source.Gallop_Stop, ref target.Gallop_Stop, onlyFillNullClip);
	}

	public static void CopyRoleCommonAnim(FRoleCommonAnim source, ref FRoleCommonAnim target, bool onlyFillNullClip = true)
	{
		TryCopyClip(source.FingerFire, ref target.FingerFire, onlyFillNullClip);
		TryCopyClip(source.FingerFire_L, ref target.FingerFire_L, onlyFillNullClip);
		TryCopyClip(source.NormalDeath, ref target.NormalDeath, onlyFillNullClip);
		TryCopyClip(source.WeaknessDeath, ref target.WeaknessDeath, onlyFillNullClip);
	}

	public static void CopySORoleCommonAnim(SO_Anim_RoleCommon source, SO_Anim_RoleCommon target, bool onlyFillNullClip = true)
	{
		CopyRoleCommonAnim(source.Anims, ref target.Anims);
		target.ControllerConfig = source.ControllerConfig;
	}
}
