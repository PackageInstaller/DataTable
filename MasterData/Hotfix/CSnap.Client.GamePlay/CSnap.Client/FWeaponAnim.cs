using System;
using Animancer;

namespace CSnap.Client;

[Serializable]
public struct FWeaponAnim
{
	public MotionTransition Aim;

	public MotionTransition Idle;

	public MotionTransition Fire;

	public MotionTransition Walk_Fire;

	public MotionTransition Fire_L;

	public MotionTransition Walk_Fire_L;

	public MotionTransition Fire_Loop;

	public MotionTransition Walk_Fire_Loop;

	public float FireLoopLeftWeaponStartTime;

	public float WalkFireLoopLeftWeaponStartTime;

	public float Fire_Loop_Interval;

	public MotionTransition Fire_End;

	public MotionTransition Walk_Fire_End;

	public MotionTransition Fire_End_L;

	public MotionTransition Walk_Fire_End_L;

	public MotionTransition Reload;

	public MotionTransition Reload_Fast;

	public MotionTransition Switch;

	public bool SingleReloadMode;

	public MotionTransition SgReloadThrowingShellWindow;

	public MotionTransition SgTiltGunBody;

	public MotionTransition SgTiltGunBodyAndReload;

	public MotionTransition SgReloadMagazineLoop;

	public MotionTransition SgReturnNormal;
}
