using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "FallingMoveConfig.asset", menuName = "移动配置/基础移动配置/FallingMoveConfig")]
public class FallingMoveConfig : CommonMovementConfigBase
{
	[Header("空中控制系数")]
	[Range(0f, 1f)]
	public float AirControlFactor;

	public bool useGravity;

	public float gravity = 9.8f;

	[Min(0f)]
	[Header("最大加速度 (速度改变率).")]
	public float maxAcceleration = 20.48f;

	[Header("最大下落速度")]
	public float maxFallingSpeed = -40f;

	[Min(0f)]
	[Tooltip("When falling, multiplier applied to AirControl when lateral velocity is less than AirControlBoostVelocityThreshold.Setting this to zero will disable air control boosting. Final result is clamped at 1.")]
	public float AirControlBoostMultiplier = 2f;

	[Min(0f)]
	[Tooltip("When falling, if lateral velocity magnitude is less than this value, AirControl is multiplied by AirControlBoostMultiplier.Setting this to zero will disable air control boosting.")]
	public float AirControlBoostVelocityThreshold = 0.25f;

	[Min(0f)]
	[Header("坠落时应用于横向空气运动的摩擦力.")]
	public float fallingLateralFriction;

	public BrakingConfig brakingConfig = new BrakingConfig();

	public override byte eMoveState => 3;
}
