using System;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public struct CustomVelocityConfig
{
	[Header("是否只在进入时应用一次Y轴的速度而不是锁定Y轴速度")]
	public bool onlyApplyYVelocityOnEnter;

	[Header("落地时停止")]
	public bool stopOnGroundHit;

	[Header("持续时间")]
	public float duration;

	[Header("自定义速度")]
	public float3 customVelocity;

	[Header("使用覆盖的重力")]
	public bool useOverrideGravity;

	[Header("覆盖的重力速度")]
	public float3 overrideGravity;

	public void Reset()
	{
		onlyApplyYVelocityOnEnter = false;
		stopOnGroundHit = false;
		duration = 0f;
		customVelocity = float3.zero;
		useOverrideGravity = false;
		overrideGravity = float3.zero;
	}
}
