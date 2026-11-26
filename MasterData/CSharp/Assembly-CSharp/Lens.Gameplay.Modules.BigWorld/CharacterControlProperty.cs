using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Graph.BevTree;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CharacterControlProperty : BaseProperty
{
	public enum RestrictMoveType
	{
		None,
		Water,
		Cliff
	}

	public delegate void PhysicsVolumeChangedEventHandler(PhysicsVolume newPhysicsVolume);

	private StateBakeAnimationConfig m_bakeAnimationConfig;

	private CharacterControlSO m_CharacterControlSo;

	private bool m_useRotationRateOverride;

	private float m_rotationRateOverrideValue;

	private bool m_uselowSpeedRotationRateOverride;

	private float m_lowSpeedRotationRateOverrideValue;

	private bool m_useMassOverride;

	private float m_massOverrideValue;

	private bool m_useGravityOverride;

	private Vector3 m_gravityOverrideValue;

	private bool m_impartPlatformMovementOverride;

	private bool m_impartPlatformMovementOverrideValue;

	private bool m_impartPlatformRotationOverride;

	private bool m_impartPlatformRotationOverrideValue;

	private bool m_impartPlatformVelocityOverride;

	private bool m_impartPlatformVelocityOverrideValue;

	private float m_buoyancy = -1f;

	public Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement characterMovement;

	private bool m_haveC2LGetOffMount;

	private bool m_flyWaterCheck;

	private bool m_flyForbid;

	private float m_waterLevel = float.MinValue;

	private float m_groundLevel;

	private float m_waterDepth;

	private RestrictMoveType _restrictMoveType;

	private AnimationCurve _mountSprintVelocityCurve;

	private AnimationCurve _mountFlySprintVelocityCurve;

	private AnimationCurve _mountHookFlySprintVelocityCurve;

	private AnimationCurve _mountRotateVelocityCurve;

	private AnimationCurve _mountFlyRotateVelocityCurve;

	private float _maxWalkSpeed = 5.5f;

	private bool _useRootMotion;

	protected bool _applyGravity = true;

	private bool _enableMovement = true;

	private bool m_preRemoteEnableMovement;

	private Vector3 _rotationInput = Vector3.zero;

	private float _mountSprintTransientTime;

	private Vector3 _translateVelocity;

	private float _obstacleCrossingHeightScale;

	public bool obstacleCrossingHighGround;

	public bool openObstacleCrossing = true;

	public float walkSpeedScaler = 1f;

	private Vector3 _movementDirection = Vector3.zero;

	private NavMeshAgent _navmeshAgent;

	public INavigator navigator;

	private float _jumpLateralSpeed;

	private bool m_isInCollisionArea;

	protected Vector3 m_PreCheckPos;

	protected float _fallingTime;

	private float _maxFlySpeed = 100f;

	private float _flyingFriction;

	private float _swimmingFriction;

	private static readonly LayerMask landOnLayerMask = LayerMask.GetMask("Default", "Terrain");

	private readonly AnimationCurve DefaultHandIkWeightCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.15f, 1f), new Keyframe(0.45f, 0f));

	private readonly AnimationCurve DefaultAimIkWeightCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.1f, 0f), new Keyframe(0.45f, 0f));

	private const float DefaultShootDuration = 0.45f;

	public bool blinkEyePlaying;

	public Quaternion blinkLeftEyeOrigin = Quaternion.identity;

	public Quaternion blinkRightEyeOrigin = Quaternion.identity;

	public Quaternion blinkLeftEyeDelta = Quaternion.identity;

	public Quaternion blinkRightEyeDelta = Quaternion.identity;

	private float m_lookAtIKBodyWeight;

	private float m_lookAtIKHeadWeight;

	private float m_lookAtIKClampWeightHead;

	private float m_lookAtIKYAngle;

	private float m_lookAtIKWeightSmoothTime;

	public ulong lookAtEntityUUID;

	public string lookAtPoint;

	private EntityHandle m_entity;

	private ulong m_remoteUUID;

	private string m_remotePoint;

	private bool m_IsLookAtTarget = true;

	public StateBakeAnimationConfig bakeAnimationConfig
	{
		get
		{
			return m_bakeAnimationConfig;
		}
		set
		{
			m_bakeAnimationConfig = value;
		}
	}

	public CharacterControlSO characterControlSo
	{
		private get
		{
			return m_CharacterControlSo;
		}
		set
		{
			m_CharacterControlSo = value;
		}
	}

	public float rotationRate
	{
		get
		{
			if (!m_useRotationRateOverride)
			{
				return BattleConfigManager.GetCharacterCommonControlConfig().rotationRate;
			}
			return m_rotationRateOverrideValue;
		}
	}

	public float lowSpeedRotationRate
	{
		get
		{
			if (!m_uselowSpeedRotationRateOverride)
			{
				return BattleConfigManager.GetCharacterCommonControlConfig().lowSpeedRotationRate;
			}
			return m_lowSpeedRotationRateOverrideValue;
		}
	}

	public float mass
	{
		get
		{
			if (!m_useMassOverride)
			{
				return characterControlSo.mass;
			}
			return m_massOverrideValue;
		}
	}

	public Vector3 gravity
	{
		get
		{
			if (!m_useGravityOverride)
			{
				return BattleConfigManager.GetCharacterCommonControlConfig().gravity;
			}
			return m_gravityOverrideValue;
		}
	}

	public float rotationResetRate => BattleConfigManager.GetCharacterCommonControlConfig().rotationResetRate;

	public float fastRunTurnBackRotationRate => BattleConfigManager.GetCharacterCommonControlConfig().fastRunTurnBackRotationRate;

	public float fastRunTurnBackLockRotateTime => BattleConfigManager.GetCharacterCommonControlConfig().fastRunTurnBackLockRotateTime;

	public float evadeBackTurnFastRunRotateTime => BattleConfigManager.GetCharacterCommonControlConfig().evadeBackTurnFastRunRotateTime;

	public float animRotationAngleRate => BattleConfigManager.GetCharacterCommonControlConfig().animRotationAngleRate;

	public float fastRunSwitchTime => BattleConfigManager.GetCharacterCommonControlConfig().fastRunSwitchTime;

	public float evadeKeyPressTime => BattleConfigManager.GetCharacterCommonControlConfig().evadeKeyPressTime;

	public float slopeLimit => characterControlSo.slopeLimit;

	public float stepOffset => characterControlSo.stepOffset;

	public float perchOffset => characterControlSo.perchOffset;

	public float slideMaxDisplacementWithUnit => characterControlSo.slideMaxDisplacementWithUnit;

	public float slideMaxDisplacementWithWall => characterControlSo.slideMaxDisplacementWithWall;

	public bool remoteEvadeFastRun { get; set; }

	public AnimationCurve kiboBreakHitCurve => BattleConfigManager.GetCharacterCommonControlConfig().kiboBreakHitCurve;

	public List<int> breakHitCurveAffectUnits => BattleConfigManager.GetCharacterCommonControlConfig().breakHitCurveAffectUnits;

	public float kiboCatchCameraOffsetHeight => characterControlSo.kiboCatchCameraOffsetHeight;

	public Vector3 kiboCatchHandTargetOffset => characterControlSo.kiboCatchHandTargetOffset;

	public Vector3 kiboCatchIdleHandTargetOffset => characterControlSo.kiboCatchIdleHandTargetOffset;

	public Vector3 kiboCatchAimTargetOffset => characterControlSo.kiboCatchAimTargetOffset;

	public float kiboCatchCameraDistance => characterControlSo.kiboCatchCameraDistance;

	public Vector3 kiboCatchCardOffset => characterControlSo.kiboCatchCardOffset;

	public Vector3 kiboCatchMountLeftHandCardOffset => characterControlSo.kiboCatchMountLeftHandCardOffset;

	public Vector3 kiboCatchMountRightHandCardOffset => characterControlSo.kiboCatchMountRightHandCardOffset;

	public float kiboCatchCardFollowSpeed => BattleConfigManager.Data.kiboCatchCardFollowSpeed;

	public Vector3 kiboCatchCardBulletOffset => characterControlSo.kiboCatchCardBulletOffset;

	public bool kiboCatchUseBreastShake => characterControlSo.kiboCatchUseBreastShake;

	public Vector2 kiboCatchScreenOffset => characterControlSo.kiboCatchScreenOffset;

	public Vector3 kiboCatchBreastShakeAxis => characterControlSo.kiboCatchBreastShakeAxis;

	public AnimationCurve kiboCatchBreastShakeCurve => characterControlSo.kiboCatchBreastShakeCurve;

	public float kiboCatchBreastShakeForceScale => characterControlSo.kiboCatchBreastShakeForceScale;

	public float runningSpeedDelta => BattleConfigManager.GetCharacterCommonControlConfig().runningSpeedDelta;

	public float slopRotationAngle => BattleConfigManager.GetCharacterCommonControlConfig().slopRotationAngle;

	public float animRotationLimitAngle => BattleConfigManager.GetCharacterCommonControlConfig().animRotationLimitAngle;

	public float minAnalogWalkSpeed => BattleConfigManager.GetCharacterCommonControlConfig().minAnalogWalkSpeed;

	public float maxAcceleration => BattleConfigManager.GetCharacterCommonControlConfig().maxAcceleration;

	public float brakingDecelerationWalking => BattleConfigManager.GetCharacterCommonControlConfig().brakingDecelerationWalking;

	public float maxFallSpeed => BattleConfigManager.GetCharacterCommonControlConfig().maxFallSpeed;

	public float brakingDecelerationFalling => BattleConfigManager.GetCharacterCommonControlConfig().brakingDecelerationFalling;

	public float fallingLateralFriction => BattleConfigManager.GetCharacterCommonControlConfig().fallingLateralFriction;

	public float airControl => BattleConfigManager.GetCharacterCommonControlConfig().airControl;

	public float turnAngle => BattleConfigManager.GetCharacterCommonControlConfig().turnAngle;

	public float obstacleCrossMaxInputAngle => BattleConfigManager.GetCharacterCommonControlConfig().obstacleCrossMaxInputAngle;

	public float minObstacleHeight => BattleConfigManager.GetCharacterCommonControlConfig().minObstacleHeight;

	public float maxObstacleHeight => BattleConfigManager.GetCharacterCommonControlConfig().maxObstacleHeight;

	public float maxSurfaceHeightDifference => BattleConfigManager.GetCharacterCommonControlConfig().maxSurfaceHeightDifference;

	public float baseObstacleHeight => BattleConfigManager.GetCharacterCommonControlConfig().baseObstacleHeight;

	public float obstacleCrossingMinScale => BattleConfigManager.GetCharacterCommonControlConfig().obstacleCrossingMinScale;

	public float obstacleCrossingMaxScale => BattleConfigManager.GetCharacterCommonControlConfig().obstacleCrossingMaxScale;

	public float obstacleCheckForwardDistance => BattleConfigManager.GetCharacterCommonControlConfig().obstacleCheckForwardDistance;

	public float obstacleCheckInJumpDelayTime => BattleConfigManager.GetCharacterCommonControlConfig().obstacleCheckInJumpDelayTime;

	public float obstacleCheckInDoubleJumpDelayTime => BattleConfigManager.GetCharacterCommonControlConfig().obstacleCheckInDoubleJumpDelayTime;

	public float obstacleCanDoubleJumpDelayTime => BattleConfigManager.GetCharacterCommonControlConfig().obstacleCanDoubleJumpDelayTime;

	public AnimationCurve maxStepCurve => characterControlSo.maxStepCurve;

	public AnimationCurve footSpeedCurve => characterControlSo.footSpeedCurve;

	public AnimationCurve pelvisWeightCurve => characterControlSo.pelvisWeightCurve;

	public AnimationCurve pelvisSpeedCureve => characterControlSo.pelvisSpeedCurve;

	public AnimationCurve runVelocityCurve => characterControlSo.runVelocityCurve;

	public AnimationCurve rotateVelocityCurve => characterControlSo.rotateVelocityCurve;

	public bool impartPlatformMovement
	{
		get
		{
			if (!m_impartPlatformMovementOverride)
			{
				return BattleConfigManager.GetCharacterCommonControlConfig().impartPlatformMovement;
			}
			return m_impartPlatformMovementOverrideValue;
		}
	}

	public bool impartPlatformRotation
	{
		get
		{
			if (!m_impartPlatformRotationOverride)
			{
				return BattleConfigManager.GetCharacterCommonControlConfig().impartPlatformRotation;
			}
			return m_impartPlatformRotationOverrideValue;
		}
	}

	public bool impartPlatformVelocity
	{
		get
		{
			if (!m_impartPlatformVelocityOverride)
			{
				return BattleConfigManager.GetCharacterCommonControlConfig().impartPlatformVelocity;
			}
			return m_impartPlatformVelocityOverrideValue;
		}
	}

	public float brakingDecelerationFlying => BattleConfigManager.GetCharacterCommonControlConfig().brakingDecelerationFlying;

	public float flyRotationRate => BattleConfigManager.GetCharacterCommonControlConfig().flyRotationRate;

	public float flyVerticalBlendSpeed => BattleConfigManager.GetCharacterCommonControlConfig().flyVerticalBlendSpeed;

	public float leaveSwimmingDepthRatio
	{
		get
		{
			if (aliveData.entityType != EEntityType.Mount)
			{
				return characterControlSo.leaveSwimmingDepthRatio;
			}
			return characterControlSo.mountLeaveSwimmingDepthRatio;
		}
	}

	public float underWaterRatio
	{
		get
		{
			if (aliveData.entityType != EEntityType.Mount)
			{
				return characterControlSo.underWaterRatio;
			}
			return characterControlSo.mountUnderWaterRatio;
		}
	}

	public float swimmingDepthRatio
	{
		get
		{
			if (aliveData.entityType != EEntityType.Mount)
			{
				return characterControlSo.swimmingDepthRatio;
			}
			return characterControlSo.mountSwimmingDepthRatio;
		}
	}

	public float shallowWaterDepthRatio
	{
		get
		{
			if (aliveData.entityType != EEntityType.Mount)
			{
				return characterControlSo.shallowWaterDepthRatio;
			}
			return characterControlSo.mountShallowWaterDepthRatio;
		}
	}

	public float brakingDecelerationSwimming => BattleConfigManager.GetCharacterCommonControlConfig().brakingDecelerationSwimming;

	public float swimmingMaxAcceleration => BattleConfigManager.GetCharacterCommonControlConfig().swimmingMaxAcceleration;

	public float buoyancy
	{
		get
		{
			if (m_buoyancy < 0f)
			{
				return BattleConfigManager.GetCharacterCommonControlConfig().buoyancy;
			}
			return m_buoyancy;
		}
		set
		{
			m_buoyancy = value;
		}
	}

	public float swimTurnAngle => BattleConfigManager.GetCharacterCommonControlConfig().swimTurnAngle;

	public float[] uphillMaxStep => characterControlSo.uphillMaxStep;

	public float[] downhillMaxStep => characterControlSo.downhillMaxStep;

	public float[] uphillPelvisWeight => characterControlSo.uphillPelvisWeight;

	public float[] downhillPelvisWeight => characterControlSo.downhillPelvisWeight;

	public MyVector2 moveAxis { get; private set; }

	public bool flyWaterCheck => m_flyWaterCheck;

	public bool flyForbid
	{
		get
		{
			return m_flyForbid;
		}
		set
		{
			m_flyForbid = value;
		}
	}

	public float waterLevel
	{
		get
		{
			return m_waterLevel;
		}
		set
		{
			m_waterLevel = value;
		}
	}

	public Vector3 waterNormal { get; private set; }

	public float groundLevel
	{
		get
		{
			return m_groundLevel;
		}
		set
		{
			m_groundLevel = value;
		}
	}

	public float waterDepth
	{
		get
		{
			return m_waterDepth;
		}
		set
		{
			m_waterDepth = value;
		}
	}

	public RestrictMoveType restrictMoveType
	{
		get
		{
			return _restrictMoveType;
		}
		set
		{
			_restrictMoveType = value;
		}
	}

	public AnimationCurve mountSprintVelocityCurve
	{
		get
		{
			return _mountSprintVelocityCurve;
		}
		set
		{
			_mountSprintVelocityCurve = value;
		}
	}

	public AnimationCurve mountFlySprintVelocityCurve
	{
		get
		{
			return _mountFlySprintVelocityCurve;
		}
		set
		{
			_mountFlySprintVelocityCurve = value;
		}
	}

	public AnimationCurve mountHookFlySprintVelocityCurve
	{
		get
		{
			return _mountHookFlySprintVelocityCurve;
		}
		set
		{
			_mountHookFlySprintVelocityCurve = value;
		}
	}

	public AnimationCurve mountRotateVelocityCurve
	{
		get
		{
			return _mountRotateVelocityCurve;
		}
		set
		{
			_mountRotateVelocityCurve = value;
		}
	}

	public AnimationCurve mountFlyRotateVelocityCurve
	{
		get
		{
			return _mountFlyRotateVelocityCurve;
		}
		set
		{
			_mountFlyRotateVelocityCurve = value;
		}
	}

	public float maxWalkSpeed
	{
		get
		{
			return _maxWalkSpeed * walkSpeedScaler;
		}
		set
		{
			_maxWalkSpeed = Mathf.Max(0f, value);
		}
	}

	public bool useRootMotion
	{
		get
		{
			return _useRootMotion;
		}
		set
		{
			_useRootMotion = value;
		}
	}

	public bool applyGravity
	{
		get
		{
			return _applyGravity;
		}
		set
		{
			_applyGravity = value;
		}
	}

	public bool enableMovement => _enableMovement;

	public bool preRemoteEnableMovement => m_preRemoteEnableMovement;

	public bool swim { get; set; }

	public float speedRate { get; set; }

	public Vector3 rotationInput
	{
		get
		{
			return _rotationInput;
		}
		set
		{
			_rotationInput = value;
		}
	}

	public float mountSprintTransientTime
	{
		get
		{
			return _mountSprintTransientTime;
		}
		set
		{
			_mountSprintTransientTime = value;
		}
	}

	public Vector3 translateVelocity
	{
		get
		{
			return _translateVelocity;
		}
		set
		{
			_translateVelocity = value;
		}
	}

	public float obstacleCrossingHeightScale
	{
		get
		{
			return _obstacleCrossingHeightScale;
		}
		set
		{
			_obstacleCrossingHeightScale = value;
		}
	}

	public NavMeshAgent navmeshAgent
	{
		get
		{
			return _navmeshAgent;
		}
		set
		{
			_navmeshAgent = value;
		}
	}

	public bool isGroundedFromServer { private get; set; } = true;

	public bool isRealGroundedFromServer { private get; set; } = true;

	public float jumpLateralSpeed
	{
		get
		{
			return _jumpLateralSpeed;
		}
		set
		{
			_jumpLateralSpeed = Mathf.Max(0f, value);
		}
	}

	public bool isInCollisionArea
	{
		get
		{
			return m_isInCollisionArea;
		}
		set
		{
			m_isInCollisionArea = value;
		}
	}

	public float fallingTime => _fallingTime;

	public float maxFlySpeed => _maxFlySpeed;

	public float flyingFriction => _flyingFriction;

	public float swimmingFriction => _swimmingFriction;

	public bool IgnoreRootCollider { get; set; }

	public float kiboCatchBulletShootTime
	{
		get
		{
			if (!(characterControlSo != null))
			{
				return 0.1f;
			}
			return characterControlSo.kiboCatchBulletShootTime;
		}
	}

	public GrounderIK groundIk { get; private set; }

	public GrounderQuadruped groundQuadrupedIk { get; private set; }

	public LookAtController lookAtController { get; private set; }

	public Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK lookAtIK { get; private set; }

	public AimIK aimIK { get; private set; }

	public List<ArmIK> armIks { get; private set; }

	private Transform forwardIKPoint { get; set; }

	public Transform headTran { get; set; }

	public event PhysicsVolumeChangedEventHandler PhysicsVolumeChanged;

	public void SetRotationRate(bool enable, float value = 0f)
	{
		m_useRotationRateOverride = enable;
		m_rotationRateOverrideValue = value;
	}

	public void SetLowSpeedRotationRate(bool enable, float value = 0f)
	{
		m_uselowSpeedRotationRateOverride = enable;
		m_lowSpeedRotationRateOverrideValue = value;
	}

	public void SetMass(bool enable, float value = 0f)
	{
		m_useMassOverride = enable;
		if (enable)
		{
			m_massOverrideValue = Mathf.Max(1E-07f, value);
			if ((bool)characterMovement && (bool)characterMovement.rigidbody)
			{
				characterMovement.rigidbody.mass = mass;
			}
		}
	}

	public void SetGravity(bool enable, Vector3 value)
	{
		m_useGravityOverride = enable;
		m_gravityOverrideValue = value;
	}

	public void SetImpartPlatformMovement(bool enable, bool value = false)
	{
		m_impartPlatformMovementOverride = enable;
		m_impartPlatformMovementOverrideValue = value;
	}

	public void SetImpartPlatformRotation(bool enable, bool value = false)
	{
		m_impartPlatformRotationOverride = enable;
		m_impartPlatformRotationOverrideValue = value;
	}

	public void SetImpartPlatformVelocity(bool enable, bool value = false)
	{
		m_impartPlatformVelocityOverride = enable;
		m_impartPlatformVelocityOverrideValue = value;
	}

	public Vector3 GetMovementDirection()
	{
		return _movementDirection;
	}

	public void SetMovementDirection(Vector3 movementDirection)
	{
		_movementDirection = movementDirection;
	}

	public virtual bool IsGrounded()
	{
		if (aliveData.isMainControl || aliveData.characterControlProperty.preRemoteEnableMovement)
		{
			if (!characterMovement.isGrounded && !characterMovement.slideIteration)
			{
				if (aliveData.entityType == EEntityType.HomePet)
				{
					return aliveData.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground;
				}
				return false;
			}
			return true;
		}
		return isGroundedFromServer;
	}

	public bool IsRealGrounded()
	{
		if (aliveData.isMainControl)
		{
			if (!characterMovement.isGrounded)
			{
				return characterMovement.slideIteration;
			}
			return true;
		}
		return isRealGroundedFromServer;
	}

	public virtual bool IsOnGround()
	{
		return characterMovement.isOnGround;
	}

	public virtual void AddYawInput(float value)
	{
		_rotationInput.y += value;
	}

	public virtual void AddPitchInput(float value)
	{
		_rotationInput.x += value;
	}

	public virtual void AddRollInput(float value)
	{
		_rotationInput.z += value;
	}

	public virtual Vector3 GetGravityDirection()
	{
		return gravity.normalized;
	}

	public virtual void EnableGravity(bool enable)
	{
		_applyGravity = enable;
	}

	public virtual void EnableMovement(bool enable)
	{
		_enableMovement = enable;
	}

	public void PreRemoteEnableMovement(bool enable)
	{
		m_preRemoteEnableMovement = enable;
	}

	public virtual Vector3 GetGravityVector()
	{
		return gravity;
	}

	public virtual bool IsInWater()
	{
		return waterDepth > 0f;
	}

	public bool PreCheckSwimming()
	{
		return waterDepth >= MinSwimmingDepth();
	}

	public float MinSwimmingDepth()
	{
		return swimmingDepthRatio * characterMovement.height;
	}

	public virtual bool CanSwimming(Vector3 pos)
	{
		if (!IsInWater())
		{
			return false;
		}
		float num = ImmersionDepth(pos);
		float num2 = 0.01f;
		if (underWaterRatio <= num + num2)
		{
			return true;
		}
		return false;
	}

	public virtual float ImmersionDepth(Vector3 pos)
	{
		return Mathf.Min(waterLevel - pos.y, characterMovement.height) / characterMovement.height;
	}

	public void CheckPositionHeight(EntityHandle entity, Vector3 pos, bool force = false)
	{
		if (!entity.IsValid())
		{
			return;
		}
		PlayerEntity playerEntity = entity.GetEntity<AliveEntity>().GetPlayer()?.GetEntity<PlayerEntity>();
		EntityHandle entityHandle = playerEntity?.data?.mountEntity;
		if ((entityHandle == null || !entityHandle.IsValid() || entityHandle.GetEntity<AliveEntity>().state == null || playerEntity == null || playerEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air) && !(entity.GetEntity<AliveEntity>().characterMovement == null) && ((m_PreCheckPos != pos) | force))
		{
			waterDepth = 0f;
			m_waterLevel = float.MinValue;
			m_PreCheckPos = pos;
			Vector3 relativePosition = pos;
			relativePosition.y = entity.GetEntity<AliveEntity>().transform.position.y + entity.GetEntity<AliveEntity>().characterMovement.height;
			WorldSceneManager.GetPositionHeight(relativePosition, out var height, out var num, out var normal);
			m_groundLevel = height;
			if (num > float.MinValue && !((m_waterLevel = height + num) < pos.y))
			{
				waterDepth = num;
				waterNormal = normal;
			}
		}
	}

	private bool LandOn(AliveEntity entity, float checkHeight = 2f)
	{
		entity.characterMovement.ComputeGroundDistance(entity.characterMovement.position, entity.characterMovement.radius, checkHeight, checkHeight, out var outGroundResult);
		if (!outGroundResult.hitGround || !outGroundResult.isWalkable)
		{
			return false;
		}
		int layer = outGroundResult.collider.gameObject.layer;
		if (((1 << layer) & landOnLayerMask.value) > 0)
		{
			return entity.characterMovement.CheckLandOnGround(ref outGroundResult);
		}
		return false;
	}

	public void SetFlyWaterCheck(bool check)
	{
		m_flyWaterCheck = check;
	}

	public Vector3 RideFlyVelocity(EntityHandle handle, Vector3 submitVelocity, bool landOn)
	{
		if (m_flyForbid)
		{
			if (!IsOnGround() && !IsInWater())
			{
				submitVelocity.y = Mathf.Min(submitVelocity.y, -9.8f);
			}
			characterMovement.constrainToGround = !IsInWater();
		}
		else
		{
			characterMovement.constrainToGround = false;
		}
		if (landOn)
		{
			MountEntity entity = handle.GetEntity<MountEntity>();
			Vector3 pos = entity.transform.position + submitVelocity * entity.data.deltaTime;
			if (CanSwimming(pos) && entity.data.controlProperty.CanWaterSurface)
			{
				entity.state.SetTrigger(entity.state.globalData.CheckWater);
			}
			BaseMountProperty mountProperty = entity.data.mountProperty;
			if (LandOn(entity, mountProperty.landing_distance * 0.01f))
			{
				if (entity.data.controlProperty.CanGround)
				{
					entity.state.SetTrigger(entity.state.globalData.CheckGround);
				}
				else
				{
					entity.state.globalData.flyVerticalMin = 0;
				}
			}
		}
		return submitVelocity;
	}

	public void SetMoveAxis(Vector2 value)
	{
		moveAxis = new MyVector2(value.x, value.y);
	}

	public void C2LGetOffMount()
	{
		if (!m_haveC2LGetOffMount)
		{
			m_haveC2LGetOffMount = true;
			AzurWorld.playerMgr.DispatchEvent(EPlayerEvent.ERequestLeaveMount);
		}
	}

	public void C2LGetOffMountReset()
	{
		m_haveC2LGetOffMount = false;
		swim = false;
	}

	public float GetShootDuration()
	{
		AnimationCurve animationCurve = ((characterControlSo != null) ? characterControlSo.kiboCatchHandIkWeightCurve : null);
		if (animationCurve == null || animationCurve.length == 0)
		{
			return 0.45f;
		}
		return Mathf.Max(0f, animationCurve.keys[animationCurve.length - 1].time);
	}

	public float EvaluateHandIkWeight(float shootTime)
	{
		AnimationCurve animationCurve = ((characterControlSo != null) ? characterControlSo.kiboCatchHandIkWeightCurve : null);
		if (animationCurve == null || animationCurve.length == 0)
		{
			return Mathf.Clamp01(DefaultHandIkWeightCurve.Evaluate(shootTime));
		}
		return Mathf.Clamp01(animationCurve.Evaluate(shootTime));
	}

	public float EvaluateAimIkWeight(float shootTime)
	{
		AnimationCurve animationCurve = ((characterControlSo != null) ? characterControlSo.kiboCatchAimIkWeightCurve : null);
		if (animationCurve == null || animationCurve.length == 0)
		{
			return Mathf.Clamp01(DefaultAimIkWeightCurve.Evaluate(shootTime));
		}
		return Mathf.Clamp01(animationCurve.Evaluate(shootTime));
	}

	public override void OnReset()
	{
		base.OnReset();
		_restrictMoveType = RestrictMoveType.None;
		groundIk = null;
		lookAtController = null;
		m_bakeAnimationConfig = null;
		m_CharacterControlSo = null;
		lookAtIK = null;
		ClearBlinkEyePose();
		if ((bool)forwardIKPoint)
		{
			ExternalManager.Destroy(forwardIKPoint.gameObject);
			forwardIKPoint = null;
		}
		m_haveC2LGetOffMount = false;
		_enableMovement = true;
		_applyGravity = true;
		m_flyWaterCheck = false;
		m_flyForbid = false;
		_rotationInput = Vector3.zero;
		m_useMassOverride = false;
		m_useRotationRateOverride = false;
		m_uselowSpeedRotationRateOverride = false;
		m_useGravityOverride = false;
		m_impartPlatformMovementOverride = false;
		m_impartPlatformRotationOverride = false;
		m_impartPlatformVelocityOverride = false;
		m_buoyancy = -1f;
		m_entity = null;
		characterMovement = null;
		openObstacleCrossing = true;
		moveAxis = default;
		m_waterLevel = float.MinValue;
		waterNormal = Vector3.zero;
		m_groundLevel = 0f;
		m_waterDepth = 0f;
		_mountSprintVelocityCurve = null;
		_mountFlySprintVelocityCurve = null;
		_mountHookFlySprintVelocityCurve = null;
		_mountRotateVelocityCurve = null;
		_mountFlyRotateVelocityCurve = null;
		_maxWalkSpeed = 5.5f;
		_useRootMotion = false;
		_movementDirection = Vector3.zero;
		_navmeshAgent = null;
		navigator = null;
		_jumpLateralSpeed = 0f;
		m_isInCollisionArea = false;
		m_PreCheckPos = Vector3.zero;
		_fallingTime = 0f;
		swim = false;
		speedRate = 0f;
		_mountSprintTransientTime = 0f;
		_translateVelocity = Vector3.zero;
		_obstacleCrossingHeightScale = 0f;
		obstacleCrossingHighGround = false;
		walkSpeedScaler = 1f;
		isGroundedFromServer = true;
		isRealGroundedFromServer = true;
		m_preRemoteEnableMovement = false;
		IgnoreRootCollider = false;
		remoteEvadeFastRun = false;
		PhysicsVolumeChanged = null;
		groundQuadrupedIk = null;
		aimIK = null;
		armIks?.Clear();
		headTran = null;
		lookAtEntityUUID = 0uL;
		lookAtPoint = null;
		m_remoteUUID = 0uL;
		m_remotePoint = null;
		m_lookAtIKBodyWeight = 0f;
		m_lookAtIKHeadWeight = 0f;
		m_lookAtIKClampWeightHead = 0f;
		m_lookAtIKYAngle = 0f;
		m_lookAtIKWeightSmoothTime = 0f;
		m_IsLookAtTarget = false;
	}

	public void ClearBlinkEyePose()
	{
		blinkEyePlaying = false;
	}

	public void IKPropertyInit(EntityHandle aliveEntity)
	{
		lookAtEntityUUID = 0uL;
		lookAtPoint = null;
		m_entity = aliveEntity;
		if (aliveEntity.GetEntity<AliveEntity>().data.isMainControl)
		{
			IKPropertyInitLocalLocalControlled(aliveEntity);
		}
		else
		{
			IKPropertyInitLocalLocalRemoteControlled(aliveEntity);
		}
	}

	public void UpdateLookIK(EntityHandle aliveEntity)
	{
		InitLookAtIk(aliveEntity);
	}

	private void IKPropertyInitLocalLocalControlled(EntityHandle aliveEntity)
	{
		bool flag = aliveEntity.GetEntity<AliveEntity>().data.entityType == EEntityType.Hero;
		if (ModelManager.EnableIk | flag)
		{
			this.lookAtIK = aliveEntity.GetEntity<AliveEntity>().model.Get<Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK>();
			if (this.lookAtIK == null)
			{
				this.lookAtIK = aliveEntity.GetEntity<AliveEntity>().model.gameObject.AddComponent<Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK>();
				InitLookAtIk(aliveEntity);
			}
			else if (flag && !this.lookAtIK.solver.IsValid())
			{
				InitLookAtIk(aliveEntity);
			}
			this.lookAtController = aliveEntity.GetEntity<AliveEntity>().model.Get<LookAtController>();
			if (this.lookAtController == null)
			{
				this.lookAtController = aliveEntity.GetEntity<AliveEntity>().model.gameObject.AddComponent<LookAtController>();
			}
			this.lookAtController.ik = this.lookAtIK;
			aimIK = aliveEntity.GetEntity<AliveEntity>().model.Get<AimIK>();
		}
		else
		{
			Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK lookAtIK = aliveEntity.GetEntity<AliveEntity>().model.Get<Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK>();
			if ((bool)lookAtIK)
			{
				lookAtIK.enabled = false;
			}
			LookAtController lookAtController = aliveEntity.GetEntity<AliveEntity>().model.Get<LookAtController>();
			if ((bool)lookAtController)
			{
				lookAtController.enabled = false;
			}
		}
		if (groundIk == null)
		{
			groundIk = aliveEntity.GetEntity<AliveEntity>().model.Get<GrounderIK>();
		}
		if (groundQuadrupedIk == null)
		{
			groundQuadrupedIk = aliveEntity.GetEntity<AliveEntity>().model.Get<GrounderQuadruped>();
		}
		if (groundIk != null)
		{
			groundIk.enabled = ModelManager.EnableIk;
		}
		if (groundQuadrupedIk != null)
		{
			groundQuadrupedIk.enabled = ModelManager.EnableIk;
		}
		aliveEntity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkDistance(aliveEntity.GetEntity<AliveEntity>().data.unitConfig.lookAtIkDistance);
		aliveEntity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkAngle(aliveEntity.GetEntity<AliveEntity>().data.unitConfig.GetLookAtIkAngle());
	}

	private void IKPropertyInitLocalLocalRemoteControlled(EntityHandle aliveEntity)
	{
		if (aliveEntity.GetEntity<AliveEntity>().data.entityType == EEntityType.Monster || aliveEntity.GetEntity<AliveEntity>().data.entityType == EEntityType.Pet)
		{
			if (ModelManager.EnableIk)
			{
				this.lookAtIK = aliveEntity.GetEntity<AliveEntity>().model.Get<Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK>();
				if (this.lookAtIK == null)
				{
					this.lookAtIK = aliveEntity.GetEntity<AliveEntity>().model.gameObject.AddComponent<Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK>();
					InitLookAtIk(aliveEntity);
				}
				this.lookAtController = aliveEntity.GetEntity<AliveEntity>().model.Get<LookAtController>();
				if (this.lookAtController == null)
				{
					this.lookAtController = aliveEntity.GetEntity<AliveEntity>().model.gameObject.AddComponent<LookAtController>();
				}
				this.lookAtController.ik = this.lookAtIK;
				aliveEntity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkDistance(aliveEntity.GetEntity<AliveEntity>().data.unitConfig.lookAtIkDistance);
				aliveEntity.GetEntity<AliveEntity>().data.characterControlProperty.SetLookAtIkAngle(aliveEntity.GetEntity<AliveEntity>().data.unitConfig.GetLookAtIkAngle());
			}
			else
			{
				Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK lookAtIK = aliveEntity.GetEntity<AliveEntity>().model.Get<Lens.Gameplay.Utility.LookAt.FinalIK.LookAtIK>();
				if ((bool)lookAtIK)
				{
					lookAtIK.enabled = false;
				}
				LookAtController lookAtController = aliveEntity.GetEntity<AliveEntity>().model.Get<LookAtController>();
				if ((bool)lookAtController)
				{
					lookAtController.enabled = false;
				}
			}
		}
		if (groundIk == null)
		{
			groundIk = aliveEntity.GetEntity<AliveEntity>().model.Get<GrounderIK>();
		}
		if (groundQuadrupedIk == null)
		{
			groundQuadrupedIk = aliveEntity.GetEntity<AliveEntity>().model.Get<GrounderQuadruped>();
		}
		if (groundIk != null)
		{
			groundIk.enabled = false;
		}
		if (groundQuadrupedIk != null)
		{
			groundQuadrupedIk.enabled = false;
		}
	}

	private void InitLookAtIk(EntityHandle aliveEntity)
	{
		Transform transform = aliveEntity.GetEntity<AliveEntity>().model.GetTransform("Head");
		if (!(transform == null) && !(lookAtIK == null) && lookAtIK.solver != null && lookAtIK.solver.head != null)
		{
			lookAtIK.solver.head.transform = transform;
			aliveEntity.GetEntity<AliveEntity>().data.characterControlProperty.SetHeadTran(transform);
			lookAtIK.solver.bodyWeight = 0.4f;
			lookAtIK.solver.headWeight = 0.4f;
			lookAtIK.solver.eyesWeight = 0.2f;
			lookAtIK.solver.clampWeightEyes = 0.9f;
			lookAtIK.solver.clampWeightHead = 0.9f;
			lookAtIK.solver.clampWeight = 0.7f;
			Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone lookAtBone = new Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone();
			lookAtBone.transform = aliveEntity.GetEntity<AliveEntity>().model.GetTransform("Spine");
			Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone lookAtBone2 = new Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone();
			lookAtBone2.transform = aliveEntity.GetEntity<AliveEntity>().model.GetTransform("Spine1");
			Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone lookAtBone3 = new Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone();
			lookAtBone3.transform = aliveEntity.GetEntity<AliveEntity>().model.GetTransform("Neck");
			lookAtIK.solver.spine = new Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone[3] { lookAtBone, lookAtBone2, lookAtBone3 };
			List<Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone> list = AzurCollectionPool<List<Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone>, Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone>.Get();
			Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone lookAtBone4 = new Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone();
			Transform transform2 = aliveEntity.GetEntity<AliveEntity>().model.GetTransform("LeftHeadEyeA01");
			if (transform2 == null)
			{
				transform2 = aliveEntity.GetEntity<AliveEntity>().model.GetTransform("LeftBodyEyeA01");
			}
			if (transform2 != null)
			{
				lookAtBone4.transform = transform2;
				list.Add(lookAtBone4);
			}
			Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone lookAtBone5 = new Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone();
			Transform transform3 = aliveEntity.GetEntity<AliveEntity>().model.GetTransform("RightHeadEyeA01");
			if (transform3 == null)
			{
				transform3 = aliveEntity.GetEntity<AliveEntity>().model.GetTransform("RightBodyEyeA01");
			}
			if (transform3 != null)
			{
				lookAtBone5.transform = transform3;
				list.Add(lookAtBone5);
			}
			lookAtIK.solver.eyes = list.ToArray();
			AzurCollectionPool<List<Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone>, Lens.Gameplay.Utility.LookAt.FinalIK.IKSolverLookAt.LookAtBone>.Release(list);
		}
	}

	private void SetLookAtIkDistance(float distance)
	{
		if (!(lookAtIK == null))
		{
			lookAtIK.solver.lookatIkDistance = ((distance > 0f) ? distance : 5f);
		}
	}

	public void SetLookAtIkAngle(List<float> LookAtIkAngle)
	{
		if (LookAtIkAngle != null)
		{
			if (lookAtIK != null)
			{
				lookAtIK.solver.YAngle = ((LookAtIkAngle.Count > 1) ? LookAtIkAngle.get_Item(1) : 50f);
			}
			if (lookAtController != null)
			{
				lookAtController.lookAtAngleLimit = ((LookAtIkAngle.Count > 0) ? LookAtIkAngle.get_Item(0) : 240f);
				lookAtController.rotateAngleLimit = ((LookAtIkAngle.Count > 2) ? LookAtIkAngle.get_Item(2) : 240f);
			}
		}
	}

	public void SetLookAtIkPoint(EntityHandle lookAtEntity, string lookAtPoint, bool remoteSync = false)
	{
		if ((bool)lookAtController && m_entity.GetEntity<AliveEntity>() != null && (m_entity.GetEntity<AliveEntity>().data.isMainControl || remoteSync))
		{
			if (lookAtEntity == null)
			{
				ResetLookAtIkPoint(remoteSync);
				return;
			}
			this.lookAtPoint = lookAtPoint;
			lookAtEntityUUID = (lookAtEntity.GetEntity<AliveEntity>()?.data?.UUID).GetValueOrDefault();
			lookAtController.SetTarget(string.IsNullOrEmpty(lookAtPoint) ? lookAtEntity.GetEntity<AliveEntity>().model.GetTransform("HitPoint") : lookAtEntity.GetEntity<AliveEntity>().model.GetTransform(lookAtPoint));
		}
	}

	private void SetLookAtIkPoint()
	{
		EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(m_remoteUUID);
		if (aliveEntityByUUID == null)
		{
			ResetLookAtIkPoint(remoteSync: true);
		}
		else
		{
			SetLookAtIkPoint(aliveEntityByUUID, m_remotePoint, remoteSync: true);
		}
	}

	public void SetRemoteLookAtUuid(long remoteUuid)
	{
		m_remoteUUID = (ulong)remoteUuid;
		SetLookAtIkPoint();
	}

	public void SetRemoteLookAtPoint(string remotePoint)
	{
		m_remotePoint = remotePoint;
		SetLookAtIkPoint();
	}

	public void ResetLookAtIkPoint(bool remoteSync = false)
	{
		if ((bool)lookAtController && m_entity.GetEntity<AliveEntity>() != null && (m_entity.GetEntity<AliveEntity>().data.isMainControl || remoteSync))
		{
			lookAtPoint = null;
			lookAtEntityUUID = 0uL;
			lookAtController.SetTarget(null);
		}
	}

	public void SetIsLookAtMainCamera(bool isLookAtMainCamera)
	{
		if (!lookAtController || m_entity.GetEntity<AliveEntity>() == null)
		{
			return;
		}
		if (isLookAtMainCamera)
		{
			Camera mainCamera = CameraManager.mainCamera;
			if (mainCamera != null)
			{
				m_IsLookAtTarget = true;
				lookAtPoint = null;
				lookAtEntityUUID = 0uL;
				lookAtController.SetTarget(mainCamera.transform);
			}
		}
		else
		{
			ResetLookAtIkPoint();
		}
	}

	public void SetForwardIKPoint(Transform ikPoint)
	{
		forwardIKPoint = ikPoint;
	}

	private void SetHeadTran(Transform headRoot)
	{
		headTran = headRoot;
	}

	public void SetLookAtControllerEnable(bool isEnable)
	{
		if (!isEnable)
		{
			ResetLookAtIkPoint();
		}
		m_IsLookAtTarget = isEnable;
	}

	public bool GetLookAtControllerEnable()
	{
		return m_IsLookAtTarget;
	}

	public void RideStateLookAtIK(bool isEnable)
	{
		if (!(lookAtIK == null) && !(lookAtController == null))
		{
			if (isEnable)
			{
				m_lookAtIKBodyWeight = lookAtIK.solver.bodyWeight;
				m_lookAtIKHeadWeight = lookAtIK.solver.headWeight;
				m_lookAtIKClampWeightHead = lookAtIK.solver.clampWeightHead;
				m_lookAtIKYAngle = lookAtIK.solver.YAngle;
				m_lookAtIKWeightSmoothTime = lookAtController.weightSmoothTime;
				lookAtIK.solver.bodyWeight = 0f;
				lookAtIK.solver.headWeight = 0.55f;
				lookAtIK.solver.clampWeightHead = 0.9f;
				lookAtIK.solver.YAngle = 120f;
				lookAtController.weightSmoothTime = 0.3f;
			}
			else
			{
				lookAtIK.solver.bodyWeight = m_lookAtIKBodyWeight;
				lookAtIK.solver.headWeight = m_lookAtIKHeadWeight;
				lookAtController.weightSmoothTime = m_lookAtIKWeightSmoothTime;
				lookAtIK.solver.clampWeightHead = m_lookAtIKClampWeightHead;
				lookAtIK.solver.YAngle = m_lookAtIKYAngle;
			}
		}
	}

	public void SetBodyWeight(float weight)
	{
		if (!(lookAtIK == null) && !(lookAtController == null))
		{
			lookAtIK.solver.bodyWeight = weight;
		}
	}

	public void SetHeadWeight(float weight)
	{
		if (!(lookAtIK == null) && !(lookAtController == null))
		{
			lookAtIK.solver.headWeight = weight;
		}
	}

	public Transform GetForwardIKPoint(EntityHandle entity)
	{
		if (forwardIKPoint == null && entity != null)
		{
			Transform transform = entity.GetEntity<AliveEntity>().model.Get("ikPoint");
			if (transform == null)
			{
				transform = new GameObject("ikPoint").transform;
				transform.transform.SetParent(entity.GetEntity<AliveEntity>().data.transform.GetRawTransform());
			}
			SetForwardIKPoint(transform);
			ResetForwardIKPoint(entity);
		}
		return forwardIKPoint;
	}

	public void ResetForwardIKPoint(EntityHandle entity)
	{
		if (headTran == null)
		{
			Transform transform = entity?.GetEntity<AliveEntity>()?.model?.GetTransform("Head");
			if (transform != null)
			{
				SetHeadTran(transform);
			}
		}
		forwardIKPoint.position = new Vector3(0f, headTran.position.y, 0f);
		forwardIKPoint.localEulerAngles = Vector3.zero;
	}

	public void DestroyForwardIKPoint(EntityHandle entity)
	{
		if (forwardIKPoint != null)
		{
			ExternalManager.Destroy(forwardIKPoint.gameObject);
			SetForwardIKPoint(null);
		}
	}

	public void AddPostUpdate(EntityHandle entity, Lens.Gameplay.Utility.LookAt.FinalIK.IKSolver.UpdateDelegate action)
	{
		if (lookAtIK != null)
		{
			lookAtIK.solver.OnPostUpdate = action;
		}
	}

	public void RemovePostUpdate(EntityHandle entity)
	{
		if (lookAtIK != null)
		{
			lookAtIK.solver.OnPostUpdate = null;
		}
	}

	public void EnableIK(EntityHandle entity, Transform lookTran)
	{
		using LookAtTargetData lookAtTargetData = ClassManager.Get<LookAtTargetData>();
		lookAtTargetData.tarTrans = lookTran;
		lookAtTargetData.lookAtType = LookAtTargetData.LookAtType.HeroIdleLookAt;
		entity?.GetEntity<AliveEntity>().Transmit(ETransmitType.EnableLookAtIK, lookAtTargetData);
	}

	public void DisableIK(EntityHandle entity)
	{
		entity?.GetEntity<AliveEntity>().Transmit(ETransmitType.DisableLookAtIK, null);
	}

	public void TryEnableIK(EntityHandle entity, Transform lookTran)
	{
		if (lookAtController.target != null)
		{
			EnableIK(entity, lookTran);
		}
	}
}
