using System;
using BoBo.CharacterControllerFramework.Internal;
using RVO;
using UnityEngine;

namespace BoBo.CharacterControllerFramework;

[RequireComponent(typeof(Character))]
[RequireComponent(typeof(CharacterCapsule))]
[RequireComponent(typeof(GroundDetector))]
public class CharacterMovementComponent : PawnMovementComponent
{
	public enum EMovementMode : byte
	{
		MOVE_None,
		MOVE_Walking,
		MOVE_NavWalking,
		MOVE_Falling,
		MOVE_Swimming,
		MOVE_Flying,
		MOVE_Custom
	}

	public delegate void OnPostUpdateDelegate();

	private struct MoveLoopOptions
	{
		public bool canClimbSteepSlope;

		public bool canClampToFloor;

		public bool canClimbStep;

		public bool breakOnSweepOverlap;
	}

	private enum LoopBreakInfo : byte
	{
		None,
		ClimbedStep,
		SweepOverlap
	}

	private struct ContactInfo
	{
		public Vector3 position;

		public Vector3 normal;

		public MovementSurface surface;

		public Collider collider;

		public bool hasNear;

		public Vector3 nearNormal;

		public MovementSurface nearSurface;
	}

	[Tooltip("Walk: it climbs steps, clamps to floor and prevents climbing steep slope. Suitable for walking/running or any movement on feet.\nFalling: it moves doing simple collide and slide. Suitable for air/water movement.")]
	public EMovementMode m_MovementMode = EMovementMode.MOVE_Walking;

	[Min(0f)]
	[Tooltip("The maximum ground speed when walking. Also determines maximum lateral speed when falling.")]
	public float maxWalkSpeed = 6f;

	[Min(0f)]
	[Tooltip("最大加速度 (速度改变率).")]
	public float maxAcceleration = 20.48f;

	[Min(0f)]
	[Tooltip("行走制动减速度.")]
	public float brakingDecelerationWalking = 20.48f;

	[Min(0f)]
	[Tooltip("下落制动减速度.")]
	public float brakingDecelerationFalling;

	[Min(0f)]
	[Tooltip("游泳制动减速度.")]
	public float brakingDecelerationSwimming;

	[Min(0f)]
	[Tooltip("飞行制动减速度.")]
	public float brakingDecelerationFlying;

	[Min(0f)]
	[Tooltip("When falling, amount of lateral movement control available to the character.0 = no control, 1 = full control at max speed of MaxWalkSpeed.")]
	public float AirControl = 1f;

	[Min(0f)]
	[Tooltip("When falling, multiplier applied to AirControl when lateral velocity is less than AirControlBoostVelocityThreshold.Setting this to zero will disable air control boosting. Final result is clamped at 1.")]
	public float AirControlBoostMultiplier = 2f;

	[Min(0f)]
	[Tooltip("When falling, if lateral velocity magnitude is less than this value, AirControl is multiplied by AirControlBoostMultiplier.Setting this to zero will disable air control boosting.")]
	public float AirControlBoostVelocityThreshold = 0.25f;

	[Min(0f)]
	[Tooltip("坠落时应用于横向空气运动的摩擦力.")]
	private float fallingLateralFriction;

	[Min(0f)]
	[Tooltip("地面摩擦力 (速度改变率).")]
	public float groundFriction = 8f;

	[Min(0f)]
	[Tooltip("跳跃的竖直轴初速度.")]
	public float jumpZVelocity = 4.2f;

	[Tooltip("Yaw方向的旋转速率（角度/s）")]
	public float rotationRate = 720f;

	[Tooltip("如果为true，BrakingFriction会被用于角色停下来的减速。如果为false，braking使用传递给CalcVelocity()的friction（比如walking时是GroundFriction），乘上BrakingFrictionFactor")]
	public bool bUseSeparateBrakingFriction;

	[Min(0f)]
	[Tooltip("用于乘以制动（braking）时使用的实际摩擦（friction）值的系数。")]
	public float brakingFrictionFactor = 1f;

	[Min(0f)]
	[Tooltip("制动（braking）时施加的摩擦（阻力）系数")]
	public float brakingFriction;

	[Range(0.0166f, 0.05f)]
	public float brakingSubStepTime = 1f / 33f;

	[Tooltip("是否开启旋转朝向运动")]
	public bool bOrientRotationToMovement = true;

	[Tooltip("是否开启使用控制器旋转")]
	public bool bUseControllerDesiredRotation;

	[Tooltip("重力加速度")]
	public float gravity = -9.8f;

	[Range(30f, 75f)]
	[Tooltip("Maximum angle a slope can have in order to be considered floor.")]
	public float maxFloorAngle = 60f;

	[Header("MOVE_Walking Mode Only")]
	[Min(0f)]
	[Tooltip("Maximum height of climbable step.")]
	public float maxStepHeight = 0.2f;

	[Header("Simple Slide Mode Only")]
	[Tooltip("Allows the character to climb slopes which exceed the maximum floor angle.")]
	public bool canClimbSteepSlope = true;

	[Min(0f)]
	[Tooltip("The ground speed that we should accelerate up to when walking at minimum analog stick tilt.")]
	public float minAnalogWalkSpeed;

	[Tooltip("（在斜面上行走时）保持水平速度分量")]
	private bool bMaintainHorizontalGroundVelocity = true;

	[SerializeField]
	protected Vector3 acceleration;

	protected Vector3 lastLocation;

	protected float analogInputModifier;

	private const int maxMoveLoopIterationsSimpleSlide = 5;

	private const int maxMoveLoopIterationsWalk = 3;

	private const int maxMoveLoopIterationsStepClimb = 2;

	private const int maxStepDownLoopIterations = 2;

	private const int maxStepClimbAttempts = 1;

	private const float maxNearContactDistanceOverHeight = 0.03f;

	private const float maxStepDownForwardDistanceOverMovement = 0.5f;

	private const float maxStepDownLateralDistanceOverMovement = 1.5f;

	private const float minMovementScalingOnOverlap = 0.05f;

	private const float MIN_TICK_TIME = 1E-06f;

	private const float BrakeToStopVelocity = 0.1f;

	private CharacterCapsule capsule;

	private CapsuleCollider capsuleCollider;

	public Character characterOwner;

	public bool bNotifyApex;

	public bool bWantsToCrouch;

	public bool bCrouchMaintainsBaseLocation = true;

	[Tooltip("碰撞体的蹲伏时半高(scale另外考虑)")]
	[Min(0f)]
	public float m_CrouchedHalfHeight = 0.4f;

	private Collider[] overlaps = new Collider[5];

	private int overlapCount;

	public GroundDetector groundDetector;

	public MeshRenderer groundedIndicator;

	public const float minVerticalSpeed = -40f;

	private const float timeBeforeUngrounded = 0.02f;

	private float nextUngroundedTime = -1f;

	public bool bGroundDetected;

	public GroundInfo groundInfo;

	private MoveContact[] moveContacts = NewMoveContactArray;

	private int contactCount;

	private float minFloorUp;

	private float tanMaxFloorAngle;

	private LayerMask collisionMask;

	private float capsuleHeight;

	private float capsuleRadius;

	private float capsuleContactOffset;

	private float capsuleVerticalOffset;

	private Vector3 upDirection;

	private Vector3 toCapsuleLowerCenter;

	private Vector3 toCapsuleUpperCenter;

	private Quaternion capsuleRotation;

	private bool bIsPressingJump;

	public Vector3 RequestedVelocity;

	protected bool bHasRequestedVelocity;

	protected bool bRequestedMoveWithMaxSpeed;

	protected bool bRequestedMoveUseAcceleration = true;

	protected int InvalidRVOSid = -1;

	public bool EnableRVO;

	public OnPostUpdateDelegate OnPostUpdate;

	[Range(0.0166f, 0.5f)]
	public float maxSimulationTimeStep = 0.05f;

	[Range(1f, 25f)]
	public int maxSimulationIterations = 8;

	private System.Random _random = new System.Random();

	public float RVOMagnitude = 1f;

	public static MoveContact[] NewMoveContactArray => new MoveContact[MaxContactsCount];

	private static int MaxContactsCount => Mathf.Max(5, 7);

	public int RVOSid { get; protected set; } = -1;

	public Vector3 GetCurrentAcceleration()
	{
		return acceleration;
	}

	protected new void Start()
	{
		base.Start();
		capsule = GetComponent<CharacterCapsule>();
		characterOwner = GetComponent<Character>();
		groundDetector = GetComponent<GroundDetector>();
		Vector3 position = transform.position;
		RVOSid = Simulator.Instance.addAgent(RVOTransform(position));
	}

	private void OnDestroy()
	{
		if (RVOSid != InvalidRVOSid)
		{
			Simulator.Instance.delAgent(RVOSid);
		}
	}

	public override void Update()
	{
		float deltaTime = Time.deltaTime;
		Vector3 inInputVector = ConsumeInputVector();
		base.Update();
		HandleOverlaps();
		bGroundDetected = DetectGroundAndCheckIfGrounded(out var isGrounded, out var outGroundInfo);
		groundInfo = outGroundInfo;
		SetGroundedIndicatorColor(isGrounded);
		if (m_MovementMode != EMovementMode.MOVE_NavWalking)
		{
			if (isGrounded)
			{
				SetMovementMode(EMovementMode.MOVE_Walking);
			}
			else
			{
				SetMovementMode(EMovementMode.MOVE_Falling);
			}
		}
		ControlledCharacterMove(ref inInputVector, deltaTime);
		OnPostUpdate?.Invoke();
	}

	protected virtual void ControlledCharacterMove(ref Vector3 inInputVector, float deltaSeconds)
	{
		characterOwner.CheckJumpInput(deltaSeconds);
		Vector3 inputAcceleration = ConstrainInputAcceleration(ref inInputVector);
		acceleration = ScaleInputAcceleration(ref inputAcceleration);
		analogInputModifier = ComputeAnalogInputModifier();
		PerformMovement(deltaSeconds);
	}

	public bool DoJump()
	{
		if ((bool)characterOwner && characterOwner.CanJump())
		{
			Velocity = new Vector3(Velocity.x, Mathf.Max(Velocity.y, jumpZVelocity), Velocity.z);
			SetMovementMode(EMovementMode.MOVE_Falling);
			return true;
		}
		return false;
	}

	protected virtual Vector3 ConstrainInputAcceleration(ref Vector3 inputAcceleration)
	{
		if (inputAcceleration.y != 0f && (IsMovingOnGround() || IsFalling()))
		{
			return new Vector3(inputAcceleration.x, 0f, inputAcceleration.z);
		}
		return inputAcceleration;
	}

	protected virtual Vector3 ScaleInputAcceleration(ref Vector3 inputAcceleration)
	{
		return maxAcceleration * Vector3.ClampMagnitude(inputAcceleration, 1f);
	}

	private void HandleOverlaps()
	{
		if (capsule.TryResolveOverlap())
		{
			overlapCount = 0;
		}
		else
		{
			overlapCount = capsule.CollectOverlaps(overlaps);
		}
	}

	private bool DetectGroundAndCheckIfGrounded(out bool isGrounded, out GroundInfo outGroundInfo)
	{
		bool flag = groundDetector.DetectGround(out outGroundInfo);
		if (flag)
		{
			if (outGroundInfo.isOnFloor && Velocity.y < 0.1f)
			{
				nextUngroundedTime = Time.time + 0.02f;
			}
		}
		else
		{
			nextUngroundedTime = -1f;
		}
		isGrounded = Time.time < nextUngroundedTime;
		return flag;
	}

	private void SetGroundedIndicatorColor(bool isGrounded)
	{
		if (groundedIndicator != null)
		{
			groundedIndicator.material.color = (isGrounded ? Color.green : Color.blue);
		}
	}

	public virtual void PhysicsRotation(float deltaTime)
	{
		if ((!bOrientRotationToMovement && !bUseControllerDesiredRotation) || !characterOwner.m_Controller)
		{
			return;
		}
		Quaternion rotation = transform.rotation;
		Quaternion quaternion = rotation;
		if (bOrientRotationToMovement)
		{
			quaternion = ComputeOrientToMovementRotation(rotation);
		}
		else
		{
			if (!characterOwner.m_Controller || !bUseControllerDesiredRotation)
			{
				return;
			}
			quaternion = characterOwner.m_Controller.GetDesiredRotation();
		}
		if (ShouldRemainVertical())
		{
			quaternion.eulerAngles = new Vector3(0f, quaternion.eulerAngles.y, 0f);
		}
		else
		{
			quaternion.Normalize();
		}
		quaternion = Quaternion.RotateTowards(transform.rotation, quaternion, rotationRate * deltaTime);
		transform.rotation = quaternion;
	}

	protected virtual Quaternion ComputeOrientToMovementRotation(Quaternion CurrentRotation)
	{
		if (acceleration.sqrMagnitude < 1E-08f)
		{
			if (bHasRequestedVelocity && RequestedVelocity.sqrMagnitude > 1E-08f)
			{
				return Quaternion.LookRotation(RequestedVelocity.normalized);
			}
			return CurrentRotation;
		}
		return Quaternion.LookRotation(acceleration.normalized);
	}

	public virtual bool ShouldRemainVertical()
	{
		if (!IsMovingOnGround())
		{
			return IsFalling();
		}
		return true;
	}

	public virtual void UpdateCharacterStateBeforeMovement(float deltaSeconds)
	{
		bool flag = IsCrouching();
		if (flag && (!bWantsToCrouch || !CanCrouchInCurrentState()))
		{
			UnCrouch(bClientSimulation: false);
		}
		else if (!flag && bWantsToCrouch && CanCrouchInCurrentState())
		{
			Crouch(bClientSimulation: false);
		}
	}

	public virtual void UpdateCharacterStateAfterMovement(float deltaSeconds)
	{
		if (IsCrouching() && !CanCrouchInCurrentState())
		{
			UnCrouch(bClientSimulation: false);
		}
	}

	public virtual bool CanCrouchInCurrentState()
	{
		if (!CanEverCrouch())
		{
			return false;
		}
		if (!IsFalling())
		{
			return IsMovingOnGround();
		}
		return true;
	}

	private void BounceDownIfTouchedCeiling()
	{
		for (int i = 0; i < contactCount; i++)
		{
			if (Vector3.Dot(moveContacts[i].normal, transform.up) < -0.7f)
			{
				Velocity = new Vector3(Velocity.x, -0.25f * Velocity.y, Velocity.z);
				break;
			}
		}
	}

	public void Move_Scivolo(Vector3 desiredMovement, bool hasGroundInfo, in GroundInfo inGroundInfo, int overlapCount, Collider[] overlaps, MoveContact[] moveContacts)
	{
		UpdateCachedValues();
		Vector3 position = capsule.Position;
		if (m_MovementMode == EMovementMode.MOVE_Walking)
		{
			Vector3? initialFloorNormal = ((hasGroundInfo && MovementSurfaceUtils.GetMovementSurface(inGroundInfo.tangentNormal, upDirection, minFloorUp) == MovementSurface.Floor) ? new Vector3?(inGroundInfo.tangentNormal) : ((Vector3?)null));
			MoveForWalkMode(ref position, desiredMovement, initialFloorNormal, overlapCount, overlaps, moveContacts, out contactCount);
		}
		else if (m_MovementMode == EMovementMode.MOVE_Falling)
		{
			MoveForSimpleSlide(ref position, desiredMovement, overlapCount, overlaps, moveContacts, out contactCount);
		}
		else
		{
			Debug.Log("move function undefined ");
		}
		capsule.Position = position;
	}

	protected void PerformMovement(float deltaTime)
	{
		UpdateCachedValues();
		UpdateCharacterStateBeforeMovement(deltaTime);
		characterOwner.ClearJumpInput(deltaTime);
		StartNewPhysics(deltaTime, 0);
		UpdateCharacterStateAfterMovement(deltaTime);
		PhysicsRotation(deltaTime);
		bHasRequestedVelocity = false;
	}

	public virtual void StartNewPhysics(float deltaTime, int iterations)
	{
		switch (m_MovementMode)
		{
		case EMovementMode.MOVE_Walking:
			PhysWalking(deltaTime, iterations);
			break;
		case EMovementMode.MOVE_NavWalking:
			PhysNavWalking(deltaTime, iterations);
			break;
		case EMovementMode.MOVE_Falling:
			PhysFalling(deltaTime, iterations);
			break;
		default:
			Debug.Log("Unsupported movement mode" + m_MovementMode);
			SetMovementMode(EMovementMode.MOVE_None);
			break;
		case EMovementMode.MOVE_None:
			break;
		}
		lastLocation = capsule.Center;
	}

	protected virtual void PhysWalking(float deltaTime, int iterations)
	{
		if (deltaTime < 1E-06f)
		{
			return;
		}
		float num = deltaTime;
		while (num >= 1E-06f && iterations < maxSimulationIterations && (bool)characterOwner)
		{
			iterations++;
			float simulationTimeStep = GetSimulationTimeStep(num, iterations);
			num -= simulationTimeStep;
			Vector3 position = capsule.Position;
			MaintainHorizontalGroundVelocity();
			_ = Velocity;
			acceleration.y = 0f;
			CalcVelocity(simulationTimeStep, groundFriction, bFluid: false, GetMaxBrakingDeceleration());
			Vector3 inVelocity = Velocity;
			if ((simulationTimeStep * inVelocity).Equals(Vector3.zero))
			{
				num = 0f;
			}
			else
			{
				MoveAlongFloor(ref inVelocity, simulationTimeStep);
				if (!IsFalling())
				{
					IsSwimming();
				}
			}
			if (IsMovingOnGround() && simulationTimeStep >= 1E-06f)
			{
				Velocity = (capsule.Position - position) / simulationTimeStep;
				MaintainHorizontalGroundVelocity();
			}
			if (capsule.Position.Equals(position))
			{
				num = 0f;
				break;
			}
		}
		if (IsMovingOnGround())
		{
			MaintainHorizontalGroundVelocity();
		}
	}

	protected virtual void PhysNavWalking(float deltaTime, int iterations)
	{
		Velocity = (capsule.Center - lastLocation) / deltaTime;
	}

	protected virtual void MoveAlongFloor(ref Vector3 inVelocity, float deltaSeconds)
	{
		Move_Scivolo(inVelocity * deltaSeconds, bGroundDetected, in groundInfo, overlapCount, overlaps, moveContacts);
	}

	protected virtual void PhysFalling(float deltaTime, int iterations)
	{
		if (deltaTime < 1E-06f)
		{
			return;
		}
		Vector3 fallingLateralAcceleration = GetFallingLateralAcceleration(deltaTime);
		fallingLateralAcceleration.y = 0f;
		ShouldLimitAirControl(deltaTime, fallingLateralAcceleration);
		float num = deltaTime;
		while (num >= 1E-06f && iterations < maxSimulationIterations)
		{
			iterations++;
			float simulationTimeStep = GetSimulationTimeStep(num, iterations);
			num -= simulationTimeStep;
			Vector3 velocity = Velocity;
			float maxBrakingDeceleration = GetMaxBrakingDeceleration();
			Vector3 vector = acceleration;
			acceleration = fallingLateralAcceleration;
			Velocity = new Vector3(Velocity.x, 0f, Velocity.z);
			CalcVelocity(simulationTimeStep, fallingLateralFriction, bFluid: false, maxBrakingDeceleration);
			Velocity = new Vector3(Velocity.x, velocity.y, Velocity.z);
			acceleration = vector;
			Vector3 inGravity = new Vector3(0f, GetGravityZ(), 0f);
			float deltaTime2 = simulationTimeStep;
			Velocity = NewFallVelocity(Velocity, inGravity, deltaTime2);
			if (bNotifyApex && Velocity.y < 0f)
			{
				bNotifyApex = false;
				NotifyJumpApex();
			}
			Vector3 desiredMovement = 0.5f * (velocity + Velocity) * simulationTimeStep;
			Move_Scivolo(desiredMovement, bGroundDetected, in groundInfo, overlapCount, overlaps, moveContacts);
			bGroundDetected = DetectGroundAndCheckIfGrounded(out var _, out var _);
			if (bGroundDetected)
			{
				ProcessLanded();
			}
			if (Velocity.sqrMagnitude <= 1E-05f)
			{
				Velocity = new Vector3(0f, Velocity.y, 0f);
			}
		}
	}

	protected virtual void ProcessLanded()
	{
		if ((bool)characterOwner && characterOwner.ShouldNotifyLanded())
		{
			characterOwner.Landed();
		}
	}

	public virtual Vector3 GetFallingLateralAcceleration(float DeltaTime)
	{
		Vector3 vector = new Vector3(acceleration.x, 0f, acceleration.z);
		if (vector.SizeSquared2D() > 0f)
		{
			vector = GetAirControl(DeltaTime, AirControl, vector);
			return vector.GetClampedToMaxSize(GetMaxAcceleration());
		}
		return vector;
	}

	public virtual bool ShouldLimitAirControl(float DeltaTime, Vector3 FallAcceleration)
	{
		return FallAcceleration.SizeSquared2D() > 0f;
	}

	public virtual float GetMaxAcceleration()
	{
		return maxAcceleration;
	}

	public virtual Vector3 GetAirControl(float DeltaTime, float TickAirControl, Vector3 FallAcceleration)
	{
		if (TickAirControl != 0f)
		{
			TickAirControl = BoostAirControl(DeltaTime, TickAirControl, FallAcceleration);
		}
		return TickAirControl * FallAcceleration;
	}

	protected virtual float BoostAirControl(float DeltaTime, float TickAirControl, Vector3 FallAcceleration)
	{
		if (AirControlBoostMultiplier > 0f && Velocity.SizeSquared2D() < AirControlBoostVelocityThreshold * AirControlBoostVelocityThreshold)
		{
			TickAirControl = Mathf.Min(1f, AirControlBoostMultiplier * TickAirControl);
		}
		return TickAirControl;
	}

	private float GetSimulationTimeStep(float remainingTime, int iterations)
	{
		if (remainingTime > maxSimulationTimeStep && iterations < maxSimulationIterations)
		{
			remainingTime = Mathf.Min(maxSimulationTimeStep, remainingTime * 0.5f);
		}
		return Mathf.Max(1E-06f, remainingTime);
	}

	public float GetMaxBrakingDeceleration()
	{
		switch (m_MovementMode)
		{
		case EMovementMode.MOVE_Walking:
		case EMovementMode.MOVE_NavWalking:
			return brakingDecelerationWalking;
		case EMovementMode.MOVE_Falling:
			return brakingDecelerationFalling;
		case EMovementMode.MOVE_Swimming:
			return brakingDecelerationSwimming;
		case EMovementMode.MOVE_Flying:
			return brakingDecelerationFlying;
		case EMovementMode.MOVE_Custom:
			return 0f;
		default:
			return 0f;
		}
	}

	protected virtual void MaintainHorizontalGroundVelocity()
	{
		if (Velocity.y != 0f)
		{
			if (bMaintainHorizontalGroundVelocity)
			{
				Velocity = new Vector3(Velocity.x, 0f, Velocity.z);
				return;
			}
			Vector3 normalized = new Vector3(Velocity.x, 0f, Velocity.z).normalized;
			Velocity = normalized * Velocity.magnitude;
		}
	}

	public virtual void CalcVelocity(float deltaTime, float friction, bool bFluid, float brakingDeceleration, bool bUseRVOAvoidance = true)
	{
		if (deltaTime < 1E-06f)
		{
			return;
		}
		friction = Mathf.Max(0f, friction);
		float maxAccel = maxAcceleration;
		float maxSpeed = GetMaxSpeed();
		bool flag = true;
		Vector3 OutAcceleration = Vector3.zero;
		float OutRequestedSpeed = 0f;
		if (ApplyRequestedMove(deltaTime, maxAccel, maxSpeed, friction, brakingDeceleration, ref OutAcceleration, ref OutRequestedSpeed))
		{
			flag = false;
		}
		float num = Mathf.Max(maxSpeed * analogInputModifier, GetMinAnalogSpeed());
		maxSpeed = Mathf.Max(OutRequestedSpeed, num);
		bool flag2 = acceleration.Equals(Vector3.zero);
		bool flag3 = IsExceedingMaxSpeed(maxSpeed);
		if ((flag2 & flag) | flag3)
		{
			Vector3 velocity = Velocity;
			float inFriction = (bUseSeparateBrakingFriction ? brakingFriction : friction);
			ApplyVelocityBraking(deltaTime, inFriction, brakingDeceleration);
			if (flag3 && Velocity.sqrMagnitude < maxSpeed * maxSpeed && Vector3.Dot(acceleration, velocity) > 0f)
			{
				Velocity = velocity.normalized * maxSpeed;
			}
		}
		else if (!flag2)
		{
			Vector3 normalized = acceleration.normalized;
			float magnitude = Velocity.magnitude;
			Velocity -= (Velocity - normalized * magnitude) * Mathf.Min(deltaTime * friction, 1f);
		}
		if (!flag2)
		{
			float maxLength = (IsExceedingMaxSpeed(num) ? Velocity.magnitude : num);
			Velocity += acceleration * deltaTime;
			Velocity = Vector3.ClampMagnitude(Velocity, maxLength);
		}
		if (!flag)
		{
			float maxLength2 = (IsExceedingMaxSpeed(OutRequestedSpeed) ? Velocity.magnitude : OutRequestedSpeed);
			Velocity += OutAcceleration * deltaTime;
			Velocity = Vector3.ClampMagnitude(Velocity, maxLength2);
		}
		if (bUseRVOAvoidance)
		{
			_ = EnableRVO;
		}
	}

	private void CalcAvoidanceVelocity(float newMaxRequestedSpeed, bool enableNoise = false)
	{
		if (RVOSid != InvalidRVOSid)
		{
			Vector3 velocity = Velocity;
			RVO.Vector2 agentPosition = Simulator.Instance.getAgentPosition(RVOSid);
			Vector3 vector = RVOInverseTransform(agentPosition);
			Vector3 vector2 = vector - transform.position;
			vector2 *= RVOMagnitude;
			Velocity += vector2;
			Velocity = Vector3.ClampMagnitude(Velocity, newMaxRequestedSpeed);
			Vector3 vector3 = new Vector3(0f, 1f, 0f);
			Debug.DrawLine(vector, vector + velocity, Color.green);
			Debug.DrawLine(vector + vector3, vector + vector3 + vector2, Color.red);
			Simulator.Instance.setAgentMaxSpeed(RVOSid, newMaxRequestedSpeed);
			Simulator.Instance.setAgentRadius(RVOSid, capsuleRadius);
			Simulator.Instance.setAgentTimeHorizon(RVOSid, capsuleRadius * 2f);
			Simulator.Instance.setAgentPosition(RVOSid, RVOTransform(transform.position));
			Simulator.Instance.setAgentPrefVelocity(RVOSid, RVOVelocity(Velocity));
			if (enableNoise)
			{
				float f = (float)_random.NextDouble() * 2f * MathF.PI;
				float num = (float)_random.NextDouble() * 0.0001f;
				Simulator.Instance.setAgentPrefVelocity(RVOSid, Simulator.Instance.getAgentPrefVelocity(RVOSid) + num * new RVO.Vector2(Mathf.Cos(f), Mathf.Sin(f)));
			}
			Simulator.Instance.doStep();
			Vector3 vector4 = RVOInverseVelocity(Simulator.Instance.getAgentVelocity(RVOSid));
			vector3 = new Vector3(0f, 0.5f, 0f);
			Velocity = vector4;
			Debug.DrawLine(vector + vector3, vector + vector3 + vector4, Color.blue);
		}
	}

	protected virtual RVO.Vector2 RVOTransform(Vector3 inVector3)
	{
		return new RVO.Vector2(inVector3.x, inVector3.z);
	}

	protected virtual RVO.Vector2 RVOVelocity(Vector3 inVector3)
	{
		return new RVO.Vector2(inVector3.x, inVector3.z);
	}

	protected virtual Vector3 RVOInverseTransform(RVO.Vector2 inRVOVector2)
	{
		return new Vector3(inRVOVector2.x(), transform.position.y, inRVOVector2.y());
	}

	protected virtual Vector3 RVOInverseVelocity(RVO.Vector2 inRVOVector2)
	{
		return new Vector3(inRVOVector2.x(), 0f, inRVOVector2.y());
	}

	public virtual void ApplyVelocityBraking(float deltaTime, float inFriction, float inBrakingDeceleration)
	{
		if (Velocity.Equals(Vector3.zero) || deltaTime < 1E-06f)
		{
			return;
		}
		float num = Mathf.Max(0f, brakingFrictionFactor);
		inFriction = Mathf.Max(0f, inFriction * num);
		inBrakingDeceleration = Mathf.Max(0f, inBrakingDeceleration);
		bool flag = inFriction == 0f;
		bool flag2 = inBrakingDeceleration == 0f;
		if (flag & flag2)
		{
			return;
		}
		Vector3 velocity = Velocity;
		float num2 = deltaTime;
		float num3 = Mathf.Clamp(brakingSubStepTime, 1f / 75f, 0.05f);
		Vector3 vector = (flag2 ? Vector3.zero : ((0f - inBrakingDeceleration) * Velocity.normalized));
		while (num2 >= 1E-06f)
		{
			float num4 = ((num2 > num3 && !flag) ? Mathf.Min(num3, num2 * 0.5f) : num2);
			num2 -= num4;
			Velocity += ((0f - inFriction) * Velocity + vector) * num4;
			if (Vector3.Dot(Velocity, velocity) <= 0f)
			{
				Velocity = Vector3.zero;
				return;
			}
		}
		float sqrMagnitude = Velocity.sqrMagnitude;
		if (sqrMagnitude <= 0.0001f || (!flag2 && sqrMagnitude <= 0.010000001f))
		{
			Velocity = Vector3.zero;
		}
	}

	public virtual Vector3 NewFallVelocity(Vector3 initialVelocity, Vector3 inGravity, float deltaTime)
	{
		Vector3 vector = initialVelocity;
		if (deltaTime > 0f)
		{
			vector += inGravity * deltaTime;
			float num = Mathf.Abs(-40f);
			if (vector.sqrMagnitude > num * num)
			{
				Vector3 normalized = inGravity.normalized;
				if (BoBo.CharacterControllerFramework.Internal.Math.Dot(vector, normalized) > num)
				{
					vector = Vector3.ProjectOnPlane(vector, normalized) + normalized * num;
				}
			}
		}
		return vector;
	}

	public override float GetMaxSpeed()
	{
		return m_MovementMode switch
		{
			EMovementMode.MOVE_Walking => maxWalkSpeed, 
			EMovementMode.MOVE_Falling => maxWalkSpeed, 
			_ => 0f, 
		};
	}

	public override float GetGravityZ()
	{
		return gravity;
	}

	public override void StopActiveMovement()
	{
		base.StopActiveMovement();
		acceleration = Vector3.zero;
		bHasRequestedVelocity = false;
		RequestedVelocity = Vector3.zero;
	}

	public override bool IsMovingOnGround()
	{
		if (m_MovementMode != EMovementMode.MOVE_Walking)
		{
			return m_MovementMode == EMovementMode.MOVE_NavWalking;
		}
		return true;
	}

	public override bool IsCrouching()
	{
		if ((bool)characterOwner)
		{
			return characterOwner.bIsCrouched;
		}
		return false;
	}

	public override bool IsFalling()
	{
		return m_MovementMode == EMovementMode.MOVE_Falling;
	}

	protected virtual float ComputeAnalogInputModifier()
	{
		float num = maxAcceleration;
		if (acceleration.sqrMagnitude > 0f && num > 1E-08f)
		{
			return Mathf.Clamp(acceleration.magnitude / num, 0f, 1f);
		}
		return 0f;
	}

	public float GetMinAnalogSpeed()
	{
		EMovementMode movementMode = m_MovementMode;
		if (movementMode == EMovementMode.MOVE_Walking || movementMode == EMovementMode.MOVE_Falling)
		{
			return minAnalogWalkSpeed;
		}
		return 0f;
	}

	private void UpdateCachedValues()
	{
		maxFloorAngle = Mathf.Clamp(maxFloorAngle, 25f, 75f);
		minFloorUp = Mathf.Cos(MathF.PI / 180f * maxFloorAngle);
		tanMaxFloorAngle = Mathf.Tan(MathF.PI / 180f * maxFloorAngle);
		capsuleCollider = capsule.CapsuleCollider;
		collisionMask = capsule.CollisionMask;
		capsuleHeight = capsule.Height;
		capsuleRadius = capsule.Radius;
		capsuleContactOffset = capsule.contactOffset;
		capsuleVerticalOffset = capsule.VerticalOffset;
		upDirection = capsule.UpDirection;
		capsuleRotation = capsule.Rotation;
		toCapsuleLowerCenter = capsuleRotation * capsule.LocalLowerHemisphereCenter;
		toCapsuleUpperCenter = capsuleRotation * capsule.LocalUpperHemisphereCenter;
	}

	private void MoveForWalkMode(ref Vector3 position, Vector3 desiredMovement, Vector3? initialFloorNormal, int overlapCount, Collider[] overlaps, MoveContact[] moveContacts, out int contactCount)
	{
		Vector3 vector = position;
		Vector3 vector2 = BoBo.CharacterControllerFramework.Internal.Math.ProjectOnPlane(desiredMovement, upDirection);
		Vector3 progressDirection = BoBo.CharacterControllerFramework.Internal.Math.Normalized(vector2);
		float num = tanMaxFloorAngle * BoBo.CharacterControllerFramework.Internal.Math.Magnitude(vector2);
		bool flag = overlapCount > 0;
		desiredMovement = ((!initialFloorNormal.HasValue) ? (vector2 - num * upDirection) : new MovementResolver(upDirection, minFloorUp).GetMovementOneSurface(desiredMovement, initialFloorNormal.Value, canClimbSteepSlope: false, forceFloorProjection: true));
		if (flag && overlaps != null)
		{
			AdjustMovementToOverlaps(ref desiredMovement, position, overlapCount, overlaps, canClimbSteepSlope: false);
		}
		contactCount = 0;
		MoveLoopOptions options = new MoveLoopOptions
		{
			canClimbSteepSlope = false,
			canClampToFloor = true,
			canClimbStep = !flag,
			breakOnSweepOverlap = !flag
		};
		DoMoveLoop(ref position, desiredMovement, progressDirection, initialFloorNormal, moveContacts, ref contactCount, options, 3, out var breakInfo);
		if (!flag && breakInfo == LoopBreakInfo.None)
		{
			Vector3 vector3 = position - vector;
			float num2 = Mathf.Max(BoBo.CharacterControllerFramework.Internal.Math.Dot(vector3, upDirection) + num, 0f);
			float maxDistance = num2 + maxStepHeight;
			BoundingRectangle stepDownBounds = GetStepDownBounds(position, desiredMovement, vector3, progressDirection);
			DoStepDownLoop(ref position, maxDistance, num2, stepDownBounds, moveContacts, ref contactCount, !flag, 2, out var _);
		}
	}

	private BoundingRectangle GetStepDownBounds(Vector3 position, Vector3 desiredMovement, Vector3 movementMade, Vector3 progressDirection)
	{
		float num = BoBo.CharacterControllerFramework.Internal.Math.Magnitude(BoBo.CharacterControllerFramework.Internal.Math.ProjectOnPlane(desiredMovement, upDirection));
		float num2 = 0.5f * num;
		float num3 = Mathf.Max(BoBo.CharacterControllerFramework.Internal.Math.Dot(movementMade, progressDirection), 0f);
		return new BoundingRectangle
		{
			center = position + 0.5f * (num2 - num3) * progressDirection,
			forwardDirection = progressDirection,
			forwardExtent = 0.5f * (num2 + num3),
			rightDirection = BoBo.CharacterControllerFramework.Internal.Math.Cross(upDirection, progressDirection),
			rightExtent = 1.5f * num
		};
	}

	private void MoveForSimpleSlide(ref Vector3 position, Vector3 desiredMovement, int overlapCount, Collider[] overlaps, MoveContact[] moveContacts, out int outContactCount)
	{
		Vector3 progressDirection = BoBo.CharacterControllerFramework.Internal.Math.Normalized(desiredMovement);
		if (overlapCount > 0 && overlaps != null)
		{
			AdjustMovementToOverlaps(ref desiredMovement, position, overlapCount, overlaps, canClimbSteepSlope);
		}
		outContactCount = 0;
		MoveLoopOptions options = new MoveLoopOptions
		{
			canClimbSteepSlope = canClimbSteepSlope,
			canClampToFloor = false,
			canClimbStep = false,
			breakOnSweepOverlap = (overlapCount == 0)
		};
		DoMoveLoop(ref position, desiredMovement, progressDirection, null, moveContacts, ref outContactCount, options, 5, out var _);
	}

	private void AdjustMovementToOverlaps(ref Vector3 movement, Vector3 position, int overlapCount, Collider[] overlaps, bool canClimbSteepSlope)
	{
		BoBo.CharacterControllerFramework.Internal.Math.GetVectorMagnitudeAndDirection(OverlapUtils.GetSeparationDirectionAverage(position, capsuleRotation, capsuleCollider, 0.001f, overlapCount, overlaps), out var magnitude, out var direction);
		movement *= Mathf.Max(0.05f, magnitude);
		if (!BoBo.CharacterControllerFramework.Internal.Math.IsNearlyZero(magnitude))
		{
			movement = new MovementResolver(upDirection, minFloorUp).GetMovementOneSurface(movement, direction, canClimbSteepSlope, forceFloorProjection: false);
		}
	}

	private void DoMoveLoop(ref Vector3 position, Vector3 desiredMovement, Vector3 progressDirection, Vector3? initialFloorNormal, MoveContact[] moveContacts, ref int contactCount, MoveLoopOptions options, int maxIterations, out LoopBreakInfo breakInfo)
	{
		breakInfo = LoopBreakInfo.None;
		if (BoBo.CharacterControllerFramework.Internal.Math.Dot(desiredMovement, progressDirection) < 0f)
		{
			return;
		}
		Vector3 vector = desiredMovement;
		bool hasContact = false;
		ContactInfo contact = default;
		Vector3? floorNormal = initialFloorNormal;
		int num = 0;
		for (int i = 0; i < maxIterations; i++)
		{
			if (BoBo.CharacterControllerFramework.Internal.Math.IsExactlyZero(vector))
			{
				break;
			}
			SweepCapsuleAndUpdateContact(position, vector, ref hasContact, ref contact, out var sweepMovement, out var sweepResult);
			if (sweepResult.startedWithOverlap && options.breakOnSweepOverlap)
			{
				break;
			}
			position += sweepMovement;
			if (!hasContact)
			{
				break;
			}
			AddMoveContact(new MoveContact(contact.position, contact.normal, contact.collider), moveContacts, ref contactCount);
			if (contact.surface == MovementSurface.Floor)
			{
				floorNormal = contact.normal;
			}
			vector -= sweepMovement;
			if (options.canClimbStep && num < 1 && CanTryClimbStep(position, vector, in contact))
			{
				num++;
				if (TryClimbStep(ref position, vector, progressDirection, contact.normal, moveContacts, ref contactCount))
				{
					breakInfo = LoopBreakInfo.ClimbedStep;
					break;
				}
			}
			vector = GetMovementOnContact(vector, in contact, progressDirection, floorNormal, options.canClimbSteepSlope, options.canClampToFloor);
		}
	}

	private bool CanTryClimbStep(Vector3 position, Vector3 movement, in ContactInfo contact)
	{
		if (BoBo.CharacterControllerFramework.Internal.Math.IsExactlyZero(movement))
		{
			return false;
		}
		if (BoBo.CharacterControllerFramework.Internal.Math.Dot(BoBo.CharacterControllerFramework.Internal.Math.ProjectOnPlane(movement, upDirection), contact.normal) >= 0f)
		{
			return false;
		}
		return IsClimbableStepCandidate(position, contact.position, in contact.surface);
	}

	private bool IsClimbableStepCandidate(Vector3 position, Vector3 contactPosition, in MovementSurface contactSurface)
	{
		if (contactSurface != MovementSurface.SteepSlope && contactSurface != MovementSurface.Wall)
		{
			return false;
		}
		if (GetPointHeightFromCapsuleBottom(contactPosition, position) >= maxStepHeight)
		{
			return false;
		}
		return true;
	}

	private bool TryClimbStep(ref Vector3 position, Vector3 desiredMovement, Vector3 progressDirection, Vector3 stepNormal, MoveContact[] moveContacts, ref int contactCount)
	{
		Vector3 position2 = position;
		float maxDistance = maxStepHeight + capsuleContactOffset;
		SweepTest(position2, upDirection, maxDistance, out var sweepResult);
		position2 += sweepResult.safeDistance * upDirection;
		if (sweepResult.startedWithOverlap)
		{
			return false;
		}
		if (sweepResult.safeDistance < 1E-10f)
		{
			return false;
		}
		int num = contactCount;
		Vector3 desiredMovement2 = BoBo.CharacterControllerFramework.Internal.Math.ProjectOnPlane(desiredMovement, upDirection);
		MoveLoopOptions options = new MoveLoopOptions
		{
			canClimbSteepSlope = false,
			canClampToFloor = false,
			canClimbStep = false,
			breakOnSweepOverlap = true
		};
		DoMoveLoop(ref position2, desiredMovement2, progressDirection, null, moveContacts, ref num, options, 2, out var breakInfo);
		if (breakInfo == LoopBreakInfo.SweepOverlap)
		{
			return false;
		}
		Vector3 vector = position2 - position;
		if (BoBo.CharacterControllerFramework.Internal.Math.IsExactlyZero(BoBo.CharacterControllerFramework.Internal.Math.ProjectOnPlane(vector, upDirection)))
		{
			return false;
		}
		float maxDistance2 = Mathf.Max(BoBo.CharacterControllerFramework.Internal.Math.Dot(vector, upDirection), 0f) + capsuleContactOffset;
		BoundingRectangle stepDownBounds = GetStepDownBounds(position2, desiredMovement, vector, progressDirection);
		DoStepDownLoop(ref position2, maxDistance2, 0f, stepDownBounds, moveContacts, ref num, breakOnSweepOverlap: true, 2, out var hasFoundFloor);
		if (!hasFoundFloor)
		{
			return false;
		}
		vector = position2 - position;
		if (BoBo.CharacterControllerFramework.Internal.Math.Dot(BoBo.CharacterControllerFramework.Internal.Math.ProjectOnPlane(vector, upDirection), stepNormal) > 0f)
		{
			return false;
		}
		position = position2;
		contactCount = num;
		return true;
	}

	private void DoStepDownLoop(ref Vector3 position, float maxDistance, float maxDistanceNoFloor, BoundingRectangle bounds, MoveContact[] moveContacts, ref int contactCount, bool breakOnSweepOverlap, int maxIterations, out bool hasFoundFloor)
	{
		Vector3 vector = position;
		Vector3 vector2 = (0f - maxDistance) * upDirection;
		Vector3 vector3 = vector2;
		Vector3 vector4 = vector3;
		bool flag = bounds.forwardDirection != new Vector3(0f, 0f, 0f);
		bool flag2 = false;
		bool hasContact = false;
		ContactInfo contact = default;
		hasFoundFloor = false;
		BoBo.CharacterControllerFramework.Internal.Plane plane = new BoBo.CharacterControllerFramework.Internal.Plane(upDirection, vector - maxDistanceNoFloor * upDirection, skipNormalization: true);
		bool flag3 = false;
		Vector3 intersectionPoint = default;
		int num = 0;
		for (int i = 0; i < maxIterations; i++)
		{
			if (!CheckMovementForStepDownLoop(vector4, vector3))
			{
				break;
			}
			if (i > 0 && ((!flag | flag2) || !bounds.IsPointInside(position)))
			{
				break;
			}
			Vector3 lineStart = position;
			SweepCapsuleAndUpdateContact(position, vector4, ref hasContact, ref contact, out var sweepMovement, out var sweepResult);
			if (sweepResult.startedWithOverlap & breakOnSweepOverlap)
			{
				break;
			}
			position += sweepMovement;
			if (i > 0 && bounds.CheckLineIntersectionFromInsideToOutside(lineStart, position, out var intersectionPoint2))
			{
				position = intersectionPoint2;
				hasContact = false;
				flag2 = true;
			}
			if (!flag3 && GeometricTests.CheckLineAndPlaneIntersection(lineStart, position, in plane, out intersectionPoint))
			{
				num = contactCount;
				flag3 = true;
			}
			vector4 = (vector3 = vector2 - (position - vector));
			if (hasContact)
			{
				AddMoveContact(new MoveContact(contact.position, contact.normal, contact.collider), moveContacts, ref contactCount);
				if ((i == 0 || MathUtils.IsPointWithinDistanceFromLine(contact.position, position, upDirection, capsuleRadius)) && CheckFloorOnContact(in contact))
				{
					hasFoundFloor = true;
					break;
				}
				vector4 = GetMovementOnContact(vector3, in contact, canClimbSteepSlope: false, canClampToFloor: false);
				if (MathUtils.TryResizeToTargetVerticalComponent(vector4, vector3, upDirection, out var resized))
				{
					vector4 = resized;
				}
			}
		}
		if (flag3 && !hasFoundFloor)
		{
			position = intersectionPoint;
			contactCount = num;
		}
	}

	private bool CheckMovementForStepDownLoop(Vector3 movementToMake, Vector3 remainingMovement)
	{
		if (BoBo.CharacterControllerFramework.Internal.Math.IsExactlyZero(movementToMake))
		{
			return false;
		}
		if (BoBo.CharacterControllerFramework.Internal.Math.Dot(movementToMake, upDirection) > 0f)
		{
			return false;
		}
		if (BoBo.CharacterControllerFramework.Internal.Math.Dot(remainingMovement, upDirection) > 0f)
		{
			return false;
		}
		return true;
	}

	private void SweepCapsuleAndUpdateContact(Vector3 position, Vector3 movement, ref bool hasContact, ref ContactInfo contact, out Vector3 sweepMovement, out SweepTestsWithPadding.SweepResult sweepResult)
	{
		BoBo.CharacterControllerFramework.Internal.Math.GetVectorMagnitudeAndDirection(movement, out var magnitude, out var direction);
		SweepTest(position, direction, magnitude, out sweepResult);
		if (sweepResult.hasHit)
		{
			bool flag = hasContact;
			Vector3 normal = contact.normal;
			MovementSurface surface = contact.surface;
			ref RaycastHit hit = ref sweepResult.hit;
			contact = new ContactInfo
			{
				position = hit.point,
				normal = hit.normal,
				surface = MovementSurfaceUtils.GetMovementSurface(hit.normal, upDirection, minFloorUp),
				collider = hit.collider,
				hasNear = (flag && sweepResult.safeDistance < 0.03f * capsuleHeight),
				nearNormal = normal,
				nearSurface = surface
			};
			hasContact = true;
		}
		else
		{
			hasContact = false;
		}
		sweepMovement = sweepResult.safeDistance * direction;
	}

	private void SweepTest(Vector3 position, Vector3 direction, float maxDistance, out SweepTestsWithPadding.SweepResult sweepResult)
	{
		SweepTestsWithPadding.SweepTestCapsule(position + toCapsuleLowerCenter, position + toCapsuleUpperCenter, capsuleRadius, direction, maxDistance, capsuleContactOffset, collisionMask, capsuleCollider, out sweepResult);
	}

	private bool CheckFloorOnContact(in ContactInfo contact)
	{
		if (contact.surface == MovementSurface.Floor)
		{
			return true;
		}
		if (BoBo.CharacterControllerFramework.Internal.Math.Dot(contact.normal, upDirection) < 0f)
		{
			return false;
		}
		RaycastHit floorHit;
		return StepDetectionUtils.CheckFloorAbovePoint(contact.position, capsuleRadius, minFloorUp, upDirection, collisionMask, capsuleCollider, out floorHit);
	}

	private Vector3 GetMovementOnContact(Vector3 movement, in ContactInfo contact, Vector3 progressDirection, Vector3? floorNormal, bool canClimbSteepSlope, bool canClampToFloor)
	{
		MovementResolver movementResolver = new MovementResolver(upDirection, minFloorUp);
		Vector3 vector;
		if (canClampToFloor && floorNormal.HasValue && !HasFloorSurface(in contact))
		{
			vector = movementResolver.GetMovementTwoSurfaces(movement, contact.normal, floorNormal.Value, canClimbSteepSlope, forceFloorProjection: true);
		}
		else
		{
			vector = ((!contact.hasNear) ? movementResolver.GetMovementOneSurface(movement, contact.normal, canClimbSteepSlope, canClampToFloor) : movementResolver.GetMovementTwoSurfaces(movement, contact.normal, contact.nearNormal, canClimbSteepSlope, canClampToFloor));
		}
		if (BoBo.CharacterControllerFramework.Internal.Math.IsExactlyZero(vector))
		{
			return new Vector3(0f, 0f, 0f);
		}
		if (BoBo.CharacterControllerFramework.Internal.Math.Dot(vector, progressDirection) >= 0f)
		{
			return vector;
		}
		return movementResolver.GetMovementTwoSurfaces(movement, contact.normal, progressDirection, canClimbSteepSlope, canClampToFloor);
	}

	private Vector3 GetMovementOnContact(Vector3 movement, in ContactInfo contact, bool canClimbSteepSlope, bool canClampToFloor)
	{
		MovementResolver movementResolver = new MovementResolver(upDirection, minFloorUp);
		if (contact.hasNear)
		{
			return movementResolver.GetMovementTwoSurfaces(movement, contact.normal, contact.nearNormal, canClimbSteepSlope, canClampToFloor);
		}
		return movementResolver.GetMovementOneSurface(movement, contact.normal, canClimbSteepSlope, canClampToFloor);
	}

	private bool HasFloorSurface(in ContactInfo contact)
	{
		if (contact.surface != MovementSurface.Floor)
		{
			if (contact.hasNear)
			{
				return contact.nearSurface == MovementSurface.Floor;
			}
			return false;
		}
		return true;
	}

	private float GetPointHeightFromCapsuleBottom(Vector3 point, Vector3 capsulePosition)
	{
		return BoBo.CharacterControllerFramework.Internal.Math.Dot(point - capsulePosition, upDirection) - capsuleVerticalOffset;
	}

	private void AddMoveContact(in MoveContact moveContact, MoveContact[] moveContacts, ref int contactCount)
	{
		if (moveContacts != null && contactCount < moveContacts.Length)
		{
			moveContacts[contactCount++] = moveContact;
		}
	}

	public virtual void SetMovementMode(EMovementMode newMovementMode)
	{
		if (m_MovementMode != newMovementMode)
		{
			EMovementMode movementMode = m_MovementMode;
			m_MovementMode = newMovementMode;
			OnMovementModeChange(movementMode);
		}
	}

	protected virtual void OnMovementModeChange(EMovementMode previousMovementMode)
	{
		if (m_MovementMode == EMovementMode.MOVE_Walking)
		{
			bCrouchMaintainsBaseLocation = true;
		}
		else
		{
			bCrouchMaintainsBaseLocation = false;
		}
	}

	public virtual void Crouch(bool bClientSimulation)
	{
		if (!bClientSimulation && !CanCrouchInCurrentState())
		{
			return;
		}
		if (characterOwner.m_capsule.Height * 0.5f == m_CrouchedHalfHeight)
		{
			if (!bClientSimulation)
			{
				characterOwner.bIsCrouched = true;
			}
			characterOwner.OnStartCrouch(0f, 0f);
			return;
		}
		float num = 1f;
		float num2 = characterOwner.m_capsule.Height * 0.5f;
		float radius = characterOwner.m_capsule.Radius;
		float num3 = Mathf.Max(0f, radius, m_CrouchedHalfHeight);
		characterOwner.m_capsule.SetCapsuleSize(radius, num3);
		float num4 = num2 - num3;
		float num5 = num4 * num;
		if (!bClientSimulation)
		{
			if (bCrouchMaintainsBaseLocation)
			{
				Vector3 position = capsule.Position;
				Vector3 movement = new Vector3(0f, 0f - num5, 0f);
				bool hasContact = false;
				ContactInfo contact = default;
				SweepCapsuleAndUpdateContact(position, movement, ref hasContact, ref contact, out var sweepMovement, out var _);
				position += sweepMovement;
				capsule.Position = position;
			}
			characterOwner.bIsCrouched = true;
		}
		characterOwner.OnStartCrouch(num4, num5);
	}

	public virtual void UnCrouch(bool bClientSimulation)
	{
		if (characterOwner.m_capsule.Height == characterOwner.m_capsule.CDOHeight)
		{
			if (!bClientSimulation)
			{
				characterOwner.bIsCrouched = false;
			}
			characterOwner.OnEndCrouch(0f, 0f);
			return;
		}
		float num = characterOwner.m_capsule.Height * 0.5f;
		float num2 = 1f;
		float num3 = num;
		float num4 = characterOwner.m_capsule.CDOHeight * 0.5f - num3;
		float scaledHalfHeightAdjust = num4 * num2;
		Vector3 center = capsule.Center;
		if (!bClientSimulation)
		{
			Vector3 vector = center + new Vector3(0f, 0f, 0f);
			Vector3 position = capsule.Position;
			Vector3 movement = vector - center;
			bool hasContact = false;
			ContactInfo contact = default;
			SweepCapsuleAndUpdateContact(position, movement, ref hasContact, ref contact, out var sweepMovement, out var _);
			position += sweepMovement;
			capsule.Position = position;
			characterOwner.bIsCrouched = false;
		}
		characterOwner.m_capsule.SetCapsuleSize(characterOwner.m_capsule.Radius, characterOwner.m_capsule.CDOHeight * 0.5f);
		characterOwner.OnEndCrouch(num4, scaledHalfHeightAdjust);
	}

	public override bool CanStopPathFollowing()
	{
		return !IsFalling();
	}

	public override void RequestDirectMove(Vector3 MoveVelocity, bool bForceMaxSpeed)
	{
		if (MoveVelocity.sqrMagnitude < 1E-08f)
		{
			return;
		}
		if (ShouldPerformAirControlForPathFollowing())
		{
			MoveVelocity.GetClampedToMaxSize(GetMaxSpeed());
			return;
		}
		RequestedVelocity = MoveVelocity;
		bHasRequestedVelocity = true;
		bRequestedMoveWithMaxSpeed = bForceMaxSpeed;
		if (IsMovingOnGround())
		{
			RequestedVelocity.y = 0f;
		}
	}

	public override void RequestPathMove(Vector3 MoveInput)
	{
		Vector3 moveInput = MoveInput;
		if (MoveInput.y != 0f && (IsMovingOnGround() || IsFalling()))
		{
			float magnitude = MoveInput.magnitude;
			moveInput = BoBo.CharacterControllerFramework.Internal.Math.GetSafeNormal2D(MoveInput) * magnitude;
		}
		base.RequestPathMove(moveInput);
	}

	protected virtual bool ShouldPerformAirControlForPathFollowing()
	{
		return IsFalling();
	}

	public virtual bool ApplyRequestedMove(float DeltaTime, float MaxAccel, float MaxSpeed, float Friction, float BrakingDeceleration, ref Vector3 OutAcceleration, ref float OutRequestedSpeed)
	{
		if (bHasRequestedVelocity)
		{
			float sqrMagnitude = RequestedVelocity.sqrMagnitude;
			if (sqrMagnitude < 1E-08f)
			{
				return false;
			}
			float num = Mathf.Sqrt(sqrMagnitude);
			Vector3 vector = RequestedVelocity / num;
			num = (bRequestedMoveWithMaxSpeed ? MaxSpeed : Mathf.Min(MaxSpeed, num));
			Vector3 vector2 = vector * num;
			Vector3 vector3 = Vector3.zero;
			float sqrMagnitude2 = Velocity.sqrMagnitude;
			if (ShouldComputeAccelerationToReachRequestedVelocity(num))
			{
				float num2 = Mathf.Sqrt(sqrMagnitude2);
				Velocity -= (Velocity - vector * num2) * Mathf.Min(DeltaTime * Friction, 1f);
				vector3 = (vector2 - Velocity) / DeltaTime;
				vector3 = vector3.GetClampedToMaxSize(MaxAccel);
			}
			else
			{
				Velocity = vector2;
			}
			OutRequestedSpeed = num;
			OutAcceleration = vector3;
			return true;
		}
		return false;
	}

	public virtual void NotifyJumpApex()
	{
		if ((bool)characterOwner)
		{
			characterOwner.NotifyJumpApex();
		}
	}

	protected virtual bool ShouldComputeAccelerationToReachRequestedVelocity(float RequestedSpeed)
	{
		if (bRequestedMoveUseAcceleration)
		{
			return Velocity.sqrMagnitude < Mathf.Sqrt(RequestedSpeed * 1.01f);
		}
		return false;
	}
}
