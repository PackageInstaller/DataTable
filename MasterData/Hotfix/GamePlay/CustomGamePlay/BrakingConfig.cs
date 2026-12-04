using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class BrakingConfig
{
	[Header("制动降速的加速度大小(m/s^2)")]
	[Min(0f)]
	public float brakingDeceleration;

	[Range(0.0166f, 0.05f)]
	public float brakingSubStepTime = 1f / 33f;

	[Tooltip("如果为true，BrakingFriction会被用于角色停下来的减速。如果为false，braking使用传递给CalcVelocity()的friction（比如walking时是GroundFriction），乘上BrakingFrictionFactor")]
	public bool bUseSeparateBrakingFriction;

	[Min(0f)]
	[Tooltip("制动（braking）时施加的摩擦（阻力）系数")]
	public float brakingFriction;

	[Min(0f)]
	[Tooltip("用于乘以制动（braking）时使用的实际摩擦（friction）值的系数。")]
	public float brakingFrictionFactor = 1f;
}
