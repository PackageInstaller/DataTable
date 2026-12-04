using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public struct FInterpSpeed
{
	[Header("瞄准偏移插值速度")]
	public float AimOffsetInterpSpeed;

	[Header("UnLockLocomotion插值速度")]
	public float UnLockLocomotionInterpSpeed;

	[Header("LockLocomotion插值速度")]
	public float LockLocomotionInterpSpeed;

	[Header("CoverLocomotionLR插值速度")]
	public float CoverLocomotionLRInterpSpeed;
}
