using System;
using Animancer;

namespace CSnap.Client;

[Serializable]
public struct FWeaponAndChaAnim
{
	public MotionTransition Vault;

	public MotionTransition Climb;

	public MotionTransition Jump_Start;

	public MotionTransition Jump_Sprint;

	public MotionTransition Air;

	public MotionTransition Land_Low;

	public MotionTransition Land;

	public MotionTransition Stun;

	public MotionTransition Idle;

	public MotionTransition Sprint_R2L;

	public MotionTransition Sprint_L2R;

	public MotionTransition Sprint_F2B;

	public MotionTransition Sprint_B2F;

	public MixerTransition2D Sprint;

	public MixerTransition2D Sprint_Start;

	public MixerTransition2D Sprint_Stop;

	public MixerTransition2D Land_Sprint_Start;

	public MixerTransition2D Land_Walk_Start;

	public MixerTransition2D Land_Walk_HipFire_Start;

	public MixerTransition2D Walk;

	public MixerTransition2D Walk_HipFire;

	public MixerTransition2D Gallop;

	public MixerTransition2D Gallop_Stop;
}
