#define LOG_PUBLISH
using System;
using CSnap.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace CustomGamePlay;

[Serializable]
[CreateAssetMenu(fileName = "WalkMoveConfig.asset", menuName = "移动配置/基础移动配置/WalkMoveConfig")]
public class WalkMoveConfig : CommonMovementConfigBase
{
	public struct WalkVelocityParam
	{
		public bool IsAimState;

		public bool IsFireState;

		public bool IsGallop;

		public bool IsRaiseGun;
	}

	public float sprintNormalizedThreshHold = 0.5f;

	[FormerlySerializedAs("useSeparateAimStateSpeed")]
	[Header("瞄准状态是否使用不同的速度")]
	public bool useSeparateSpeed;

	public MaxSpeedConfig aimingMaxSpeedConfig;

	public MaxSpeedConfig normalMaxSpeedConfig;

	public MaxSpeedConfig HipFireMaxSpeedConfig;

	public MaxSpeedConfig AimFireMaxSpeedConfig;

	public MaxSpeedConfig GallopMaxSpeedConfig;

	[Header("移动加速度(m/s^2)")]
	[Min(0f)]
	public float maxAcceleration = 20.48f;

	[Header("地面摩擦力")]
	[Min(0f)]
	public float groundFriction;

	[Tooltip("（在斜面上行走时）保持水平速度分量")]
	public bool bMaintainHorizontalGroundVelocity = true;

	[SerializeField]
	public BrakingConfig brakingConfig = new BrakingConfig();

	public override byte eMoveState => 1;

	public WalkMoveConfig(bool isDefault)
	{
		if (isDefault)
		{
			aimingMaxSpeedConfig = new MaxSpeedConfig();
			normalMaxSpeedConfig = new MaxSpeedConfig();
			HipFireMaxSpeedConfig = new MaxSpeedConfig();
			AimFireMaxSpeedConfig = new MaxSpeedConfig();
			GallopMaxSpeedConfig = new MaxSpeedConfig();
			Log.Error("SetMoveConfig WalkMoveConfig null ,use default--------请检查配置");
		}
	}
}
