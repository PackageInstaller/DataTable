using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class PlayerAnimationControllerConfig
{
	[Header("实际移速重映射范围")]
	public Vector2 VelocityRemapRange = new Vector2(0.6f, 1f);

	[Header("动画移速比例限制范围")]
	public Vector2 AnimRateClampRange = new Vector2(0.7f, 1.5f);

	[Header("移动param跟随rawVelocity过渡速度")]
	public float DefaultVelocityInterpSpeed = 100f;

	[Header("向前奔跑时param过渡速度")]
	public float forwardVelocityInterpSpeed = 100f;

	[Header("向后奔跑时param过渡速度")]
	public float backwardVelocityInterpSpeed = 4f;

	[Header("rawVelocity跟随角色velocity过渡速度")]
	public float updateVelocityInterpSpeed = 4f;

	[Header("动画基准walk速度(兜底用,运行时修改无效)")]
	public float PlayerBaseWalkSpeed = 5.5f;

	[Header("动画基准sprint速度(兜底用,运行时修改无效)")]
	public float PlayerBaseSprintSpeed = 5.5f;

	[Header("触发变向的速度阈值")]
	public float turnThreshold = 0.8f;

	[Header("角色转身动画速度系数，为YawDelta/Factor")]
	public float RotateAnimSpeedFactor = 4f;

	[Header("角色转身动画淡入系数，为Factor/YawDelta")]
	public float RotateAnimDurationFactor = 4f;

	[Header("角色最大转身动画速度")]
	public float MaxRotateSpeed = 5f;

	[Header("角色兜底起步动画时长")]
	public float locomotionStartEndTime = 0.666667f;

	[Header("角色瞄准动画每秒角速度")]
	public float AimYawRotateSpeed = 360f;
}
