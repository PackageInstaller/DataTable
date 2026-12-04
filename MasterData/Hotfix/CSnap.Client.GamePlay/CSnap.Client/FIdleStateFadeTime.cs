using System;

namespace CSnap.Client;

[Serializable]
public struct FIdleStateFadeTime
{
	public float Idle_Locomotion_InTime;

	public float Idle_Falling_InTime;

	public float Idle_CoverLocomotion_InTime;

	public float Idle_Aim_InTime;
}
