using System;
using System.Collections;
using System.Collections.Generic;
using Lens.Gameplay.World.Tools;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

[RequireComponent(typeof(CharacterMovement))]
public class Character : MonoBehaviour
{
	public delegate void PhysicsVolumeChangedEventHandler(PhysicsVolume newPhysicsVolume);

	public delegate void MovementModeChangedEventHandler(MovementMode prevMovementMode, int prevCustomMode);

	public delegate void SprintedEventHandler();

	public delegate void StoppedSprintingEventHandler();

	public delegate void CrouchedEventHandler();

	public delegate void UnCrouchedEventHandler();

	public delegate void JumpedEventHandler();

	public delegate void ReachedJumpApexEventHandler();

	public delegate void WillLandEventHandler();

	public delegate void LandedEventHandler();

	[Space(15f)]
	[Tooltip("Input actions associated with this Character. If not assigned, this Character wont process any input so you can externally take control of this Character (e.g. a Controller).")]
	[SerializeField]
	private InputActionAsset _inputActions;

	[Space(15f)]
	[Tooltip("角色当前旋转模式.")]
	[SerializeField]
	private RotationMode _rotationMode;

	[Tooltip("每秒旋转变化量（度/秒）")]
	[SerializeField]
	private float _rotationRate;

	[Space(15f)]
	[Tooltip("角色的默认移动模式. Used at player startup.")]
	[SerializeField]
	private MovementMode _defaultMovementMode;

	[Space(15f)]
	[Tooltip("行走时的最大地面速度.\n也决定了下落时的最大横向速度.")]
	[SerializeField]
	private float _maxWalkSpeed;

	[Tooltip("当模拟摇杆倾斜最小时，我们应该加速到的行走地面速度.")]
	[SerializeField]
	private float _minAnalogWalkSpeed;

	[Tooltip("最大加速度（速度变化率）.")]
	[SerializeField]
	private float _maxAcceleration;

	[Tooltip("当行走时没有加速的时候减速.\n这是一个直接降低速度的恒定反作用力.")]
	[SerializeField]
	private float _brakingDecelerationWalking;

	[Tooltip("影响移动控制的设置.\n较高的值允许更快地改变方向.\n如果useSeparateBrakingFriction为false,也会影响刹车时更快停止的能力（当加速度为零时.")]
	[SerializeField]
	private float _groundFriction;

	[Space(15f)]
	[Tooltip("角色下落时能达到的最大垂直速度. Eg: Terminal velocity.")]
	[SerializeField]
	private float _maxFallSpeed;

	[Tooltip("下落且没有加速度时的横向减速.")]
	[SerializeField]
	private float _brakingDecelerationFalling;

	[Tooltip("下落时适用于横向运动的摩擦力. \n如果useSeparateBrakingFriction是false的，也会影响到刹车时更快地停止的能力（只要加速度为零）.")]
	[SerializeField]
	private float _fallingLateralFriction;

	[Range(0f, 1f)]
	[Tooltip("下落时，角色可用的横向移动控制量.\n0 = no control, 1 = 最大加速度下的完全控制.")]
	[SerializeField]
	private float _airControl;

	[Space(15f)]
	[Tooltip("最大飞行速度.")]
	[SerializeField]
	private float _maxFlySpeed;

	[Tooltip("飞行时减速且未应用加速.")]
	[SerializeField]
	private float _brakingDecelerationFlying;

	[Tooltip("飞行时应用于运动的摩擦力.")]
	[SerializeField]
	private float _flyingFriction;

	[Space(15f)]
	[Tooltip("如果为 True，则此角色能够在流体体积中游泳或移动.")]
	[SerializeField]
	private bool _canEverSwim;

	[Tooltip("最大游泳速度.")]
	[SerializeField]
	private float _maxSwimSpeed;

	[Tooltip("游泳时减速且不应用加速.")]
	[SerializeField]
	private float _brakingDecelerationSwimming;

	[Tooltip("游泳时应用于运动的摩擦力.")]
	[SerializeField]
	private float _swimmingFriction;

	[Tooltip("水的浮力比率。1=中性浮力，0=无浮力.")]
	[SerializeField]
	private float _buoyancy;

	[Space(15f)]
	[SerializeField]
	private bool _useSeparateBrakingFriction;

	[SerializeField]
	private float _brakingFriction;

	[Space(15f)]
	[SerializeField]
	private bool _canEverSprint;

	[Tooltip("冲刺时的行走速度倍数.")]
	[SerializeField]
	private float _sprintSpeedModifier;

	[Tooltip("冲刺时的行走加速倍数.")]
	[SerializeField]
	private float _sprintAccelerationModifier;

	[Space(15f)]
	[SerializeField]
	private bool _canEverCrouch;

	[SerializeField]
	private float _unCrouchedHeight;

	[SerializeField]
	private float _crouchedHeight;

	[SerializeField]
	[Range(0f, 1f)]
	private float _crouchingSpeedModifier;

	[Space(15f)]
	[Tooltip("角色是否能够跳跃?")]
	[SerializeField]
	private bool _canEverJump;

	[Tooltip("蹲下时可以跳跃?")]
	[SerializeField]
	private bool _jumpWhileCrouching;

	[Tooltip("角色可以执行的最大跳跃次数.")]
	[SerializeField]
	private int _jumpMaxCount;

	[Tooltip("跳跃时的初始速度（瞬时垂直速度）.")]
	[SerializeField]
	private float _jumpImpulse;

	[Tooltip("保持跳跃的最长时间（以秒为单位）。例如：可变高度跳跃.")]
	[SerializeField]
	private float _jumpMaxHoldTime;

	[Tooltip("在落地前多久可以触发跳跃（以秒为单位）.")]
	[SerializeField]
	private float _jumpPreGroundedTime;

	[Tooltip("离开地面后多久可以触发跳跃（以秒为单位）.")]
	[SerializeField]
	private float _jumpPostGroundedTime;

	[Space(15f)]
	[SerializeField]
	private Vector3 _gravity;

	[SerializeField]
	private float _gravityScale;

	[Space(15f)]
	[Tooltip("动画应该决定角色的运动吗 ?")]
	[SerializeField]
	private bool _useRootMotion;

	[Space(15f)]
	[Tooltip("角色是否随其所站的移动平台移动.")]
	[SerializeField]
	private bool _impartPlatformMovement;

	[Tooltip("角色是否接收到它所站立的平台的旋转变化.")]
	[SerializeField]
	private bool _impartPlatformRotation;

	[Tooltip("如果为true，则在跳跃或从平台上掉下来时施加平台的速度.")]
	[SerializeField]
	private bool _impartPlatformVelocity;

	[Space(15f)]
	[Tooltip("如果启用，玩家在走进动态刚体时将与之互动.")]
	[SerializeField]
	private bool _enablePhysicsInteraction;

	[Tooltip("走向角色时应该对他们施加推力 ?")]
	[SerializeField]
	private bool _applyPushForceToCharacters;

	[Tooltip("应该对我们所站的刚体施加一个向下的力 ?")]
	[SerializeField]
	private bool _applyStandingDownwardForce;

	[Tooltip("这个角色的质量（以千克为单位）.决定了角色与其他角色或动态刚体之间的互动，如果enablePhysicsInteraction == true.")]
	[SerializeField]
	private float _mass;

	[Tooltip("当走进刚体时，施加在刚体上的力（由于质量和相对速度的原因）按这个量进行缩放.")]
	[SerializeField]
	private float _pushForceScale;

	[Tooltip("我们站在上面的刚体（由于质量和重力）所受到的力会按照这个数量进行缩放.")]
	[SerializeField]
	private float _standingDownwardForceScale;

	[Space(15f)]
	[Tooltip("对玩家相机的引用.\n如果分配了，角色的移动将相对于这个相机，否则移动将相对于世界轴.")]
	[SerializeField]
	private Camera _camera;

	private bool _enableLateFixedUpdateCoroutine;

	private Coroutine _lateFixedUpdateCoroutine;

	protected List<PhysicsVolume> _volumes = new List<PhysicsVolume>();

	private Transform _transform;

	private CharacterMovement _characterMovement;

	private Animator _animator;

	private RootMotionController _rootMotionController;

	private Transform _cameraTransform;

	protected MovementMode _movementMode;

	protected int _customMovementMode;

	protected bool _applyGravity = true;

	protected float _fallingTime;

	protected bool _sprintButtonPressed;

	protected bool _isCrouching;

	protected bool _crouchButtonPressed;

	protected bool _jumpButtonPressed;

	protected float _jumpButtonHeldDownTime;

	protected float _jumpHoldTime;

	protected int _jumpCount;

	protected bool _isJumping;

	private Vector3 _rotationInput = Vector3.zero;

	private Vector3 _movementDirection = Vector3.zero;

	private float _deltaTime;

	private float _jumpLateralSpeed;

	public float walkSpeedScaler = 1f;

	private EntityHandle _entity;

	public GrounderIK groundIk { get; private set; }

	public float deltaTime
	{
		get
		{
			if (_deltaTime != 0f)
			{
				return _deltaTime;
			}
			return Time.deltaTime;
		}
		set
		{
			_deltaTime = value;
		}
	}

	public Camera camera
	{
		get
		{
			return _camera;
		}
		set
		{
			_camera = value;
		}
	}

	public Transform cameraTransform
	{
		get
		{
			if (_camera != null)
			{
				_cameraTransform = _camera.transform;
			}
			return _cameraTransform;
		}
	}

	public new Transform transform
	{
		get
		{
			if (_transform == null)
			{
				TryGetComponent<Transform>(out _transform);
			}
			return _transform;
		}
	}

	protected CharacterMovement characterMovement
	{
		get
		{
			if (_characterMovement == null)
			{
				TryGetComponent<CharacterMovement>(out _characterMovement);
			}
			return _characterMovement;
		}
	}

	protected Animator animator
	{
		get
		{
			if (_animator == null)
			{
				_animator = GetComponentInChildren<Animator>();
			}
			return _animator;
		}
	}

	protected RootMotionController rootMotionController
	{
		get
		{
			if (_rootMotionController == null)
			{
				_rootMotionController = GetComponentInChildren<RootMotionController>();
			}
			return _rootMotionController;
		}
	}

	public float rotationRate
	{
		get
		{
			return _rotationRate;
		}
		set
		{
			_rotationRate = Mathf.Max(0f, value);
		}
	}

	public MovementMode defaultMovementMode
	{
		get
		{
			return _defaultMovementMode;
		}
		set
		{
			_defaultMovementMode = value;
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

	public float minAnalogWalkSpeed
	{
		get
		{
			return _minAnalogWalkSpeed;
		}
		set
		{
			_minAnalogWalkSpeed = Mathf.Max(0f, value);
		}
	}

	public float maxAcceleration
	{
		get
		{
			return _maxAcceleration;
		}
		set
		{
			_maxAcceleration = Mathf.Max(0f, value);
		}
	}

	public float brakingDecelerationWalking
	{
		get
		{
			return _brakingDecelerationWalking;
		}
		set
		{
			_brakingDecelerationWalking = Mathf.Max(0f, value);
		}
	}

	public float groundFriction
	{
		get
		{
			return _groundFriction;
		}
		set
		{
			_groundFriction = Mathf.Max(0f, value);
		}
	}

	public float maxFallSpeed
	{
		get
		{
			return _maxFallSpeed;
		}
		set
		{
			_maxFallSpeed = Mathf.Max(0f, value);
		}
	}

	public float brakingDecelerationFalling
	{
		get
		{
			return _brakingDecelerationFalling;
		}
		set
		{
			_brakingDecelerationFalling = Mathf.Max(0f, value);
		}
	}

	public float fallingLateralFriction
	{
		get
		{
			return _fallingLateralFriction;
		}
		set
		{
			_fallingLateralFriction = Mathf.Max(0f, value);
		}
	}

	public float fallingTime => _fallingTime;

	public float airControl
	{
		get
		{
			return _airControl;
		}
		set
		{
			_airControl = Mathf.Clamp01(value);
		}
	}

	public float maxFlySpeed
	{
		get
		{
			return _maxFlySpeed;
		}
		set
		{
			_maxFlySpeed = Mathf.Max(0f, value);
		}
	}

	public float brakingDecelerationFlying
	{
		get
		{
			return _brakingDecelerationFlying;
		}
		set
		{
			_brakingDecelerationFlying = Mathf.Max(0f, value);
		}
	}

	public float flyingFriction
	{
		get
		{
			return _flyingFriction;
		}
		set
		{
			_flyingFriction = Mathf.Max(0f, value);
		}
	}

	public bool canEverSwim
	{
		get
		{
			return _canEverSwim;
		}
		set
		{
			_canEverSwim = value;
		}
	}

	public float maxSwimSpeed
	{
		get
		{
			return _maxSwimSpeed;
		}
		set
		{
			_maxSwimSpeed = Mathf.Max(0f, value);
		}
	}

	public float brakingDecelerationSwimming
	{
		get
		{
			return _brakingDecelerationSwimming;
		}
		set
		{
			_brakingDecelerationSwimming = Mathf.Max(0f, value);
		}
	}

	public float swimmingFriction
	{
		get
		{
			return _swimmingFriction;
		}
		set
		{
			_swimmingFriction = Mathf.Max(0f, value);
		}
	}

	public float buoyancy
	{
		get
		{
			return _buoyancy;
		}
		set
		{
			_buoyancy = Mathf.Max(0f, value);
		}
	}

	public bool useSeparateBrakingFriction
	{
		get
		{
			return _useSeparateBrakingFriction;
		}
		set
		{
			_useSeparateBrakingFriction = value;
		}
	}

	public float brakingFriction
	{
		get
		{
			return _brakingFriction;
		}
		set
		{
			_brakingFriction = Mathf.Max(0f, value);
		}
	}

	public bool canEverSprint
	{
		get
		{
			return _canEverSprint;
		}
		set
		{
			_canEverSprint = value;
		}
	}

	public float sprintSpeedModifier
	{
		get
		{
			return _sprintSpeedModifier;
		}
		set
		{
			_sprintSpeedModifier = Mathf.Max(0f, value);
		}
	}

	public float sprintAccelerationModifier
	{
		get
		{
			return _sprintAccelerationModifier;
		}
		set
		{
			_sprintAccelerationModifier = Mathf.Max(0f, value);
		}
	}

	public bool canEverCrouch
	{
		get
		{
			return _canEverCrouch;
		}
		set
		{
			_canEverCrouch = value;
		}
	}

	public float unCrouchedHeight
	{
		get
		{
			return _unCrouchedHeight;
		}
		set
		{
			_unCrouchedHeight = Mathf.Max(0f, value);
		}
	}

	public float crouchedHeight
	{
		get
		{
			return _crouchedHeight;
		}
		set
		{
			_crouchedHeight = Mathf.Max(0f, value);
		}
	}

	public float crouchingSpeedModifier
	{
		get
		{
			return _crouchingSpeedModifier;
		}
		set
		{
			_crouchingSpeedModifier = Mathf.Clamp01(value);
		}
	}

	public bool canEverJump
	{
		get
		{
			return _canEverJump;
		}
		set
		{
			_canEverJump = value;
		}
	}

	public bool jumpWhileCrouching
	{
		get
		{
			return _jumpWhileCrouching;
		}
		set
		{
			_jumpWhileCrouching = value;
		}
	}

	public int jumpMaxCount
	{
		get
		{
			return _jumpMaxCount;
		}
		set
		{
			_jumpMaxCount = Mathf.Max(0, value);
		}
	}

	public float jumpImpulse
	{
		get
		{
			return _jumpImpulse;
		}
		set
		{
			_jumpImpulse = Mathf.Max(0f, value);
		}
	}

	public float jumpMaxHoldTime
	{
		get
		{
			return _jumpMaxHoldTime;
		}
		set
		{
			_jumpMaxHoldTime = Mathf.Max(0f, value);
		}
	}

	public float jumpPreGroundedTime
	{
		get
		{
			return _jumpPreGroundedTime;
		}
		set
		{
			_jumpPreGroundedTime = Mathf.Max(0f, value);
		}
	}

	public float jumpPostGroundedTime
	{
		get
		{
			return _jumpPostGroundedTime;
		}
		set
		{
			_jumpPostGroundedTime = Mathf.Max(0f, value);
		}
	}

	public bool jumpButtonPressed => _jumpButtonPressed;

	public float jumpButtonHeldDownTime => _jumpButtonHeldDownTime;

	public int jumpCount => _jumpCount;

	public float jumpHoldTime => _jumpHoldTime;

	public bool notifyJumpApex { get; set; }

	public Vector3 gravity
	{
		get
		{
			return _gravity * _gravityScale;
		}
		set
		{
			_gravity = value;
		}
	}

	public float gravityScale
	{
		get
		{
			return _gravityScale;
		}
		set
		{
			_gravityScale = value;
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

	public bool enablePhysicsInteraction
	{
		get
		{
			return _enablePhysicsInteraction;
		}
		set
		{
			_enablePhysicsInteraction = value;
			if ((bool)_characterMovement)
			{
				_characterMovement.enablePhysicsInteraction = _enablePhysicsInteraction;
			}
		}
	}

	public bool applyPushForceToCharacters
	{
		get
		{
			return _applyPushForceToCharacters;
		}
		set
		{
			_applyPushForceToCharacters = value;
			if ((bool)_characterMovement)
			{
				_characterMovement.physicsInteractionAffectsCharacters = _applyPushForceToCharacters;
			}
		}
	}

	public bool applyStandingDownwardForce
	{
		get
		{
			return _applyStandingDownwardForce;
		}
		set
		{
			_applyStandingDownwardForce = value;
		}
	}

	public float mass
	{
		get
		{
			return _mass;
		}
		set
		{
			_mass = Mathf.Max(1E-07f, value);
			if ((bool)_characterMovement && (bool)_characterMovement.rigidbody)
			{
				_characterMovement.rigidbody.mass = _mass;
			}
		}
	}

	public float pushForceScale
	{
		get
		{
			return _pushForceScale;
		}
		set
		{
			_pushForceScale = Mathf.Max(0f, value);
			if ((bool)_characterMovement)
			{
				_characterMovement.pushForceScale = _pushForceScale;
			}
		}
	}

	public float standingDownwardForceScale
	{
		get
		{
			return _standingDownwardForceScale;
		}
		set
		{
			_standingDownwardForceScale = Mathf.Max(0f, value);
		}
	}

	public bool impartPlatformVelocity
	{
		get
		{
			return _impartPlatformVelocity;
		}
		set
		{
			_impartPlatformVelocity = value;
			if ((bool)_characterMovement)
			{
				_characterMovement.impartPlatformVelocity = _impartPlatformVelocity;
			}
		}
	}

	public bool impartPlatformMovement
	{
		get
		{
			return _impartPlatformMovement;
		}
		set
		{
			_impartPlatformMovement = value;
			if ((bool)_characterMovement)
			{
				_characterMovement.impartPlatformMovement = _impartPlatformMovement;
			}
		}
	}

	public bool impartPlatformRotation
	{
		get
		{
			return _impartPlatformRotation;
		}
		set
		{
			_impartPlatformRotation = value;
			if ((bool)_characterMovement)
			{
				_characterMovement.impartPlatformRotation = _impartPlatformRotation;
			}
		}
	}

	public PhysicsVolume physicsVolume { get; set; }

	public bool enableLateFixedUpdate
	{
		get
		{
			return _enableLateFixedUpdateCoroutine;
		}
		set
		{
			_enableLateFixedUpdateCoroutine = value;
			EnableLateFixedUpdate(_enableLateFixedUpdateCoroutine);
		}
	}

	public InputActionAsset inputActions
	{
		get
		{
			return _inputActions;
		}
		set
		{
			_inputActions = value;
		}
	}

	protected InputAction movementInputAction { get; set; }

	protected InputAction sprintInputAction { get; set; }

	protected InputAction crouchInputAction { get; set; }

	protected InputAction jumpInputAction { get; set; }

	public event PhysicsVolumeChangedEventHandler PhysicsVolumeChanged;

	public event MovementModeChangedEventHandler MovementModeChanged;

	public event SprintedEventHandler Sprinted;

	public event StoppedSprintingEventHandler StoppedSprinting;

	public event CrouchedEventHandler Crouched;

	public event UnCrouchedEventHandler UnCrouched;

	public event JumpedEventHandler Jumped;

	public event ReachedJumpApexEventHandler ReachedJumpApex;

	public event WillLandEventHandler WillLand;

	public event LandedEventHandler Landed;

	protected virtual Vector2 GetMovementInput()
	{
		return movementInputAction?.ReadValue<Vector2>() ?? Vector2.zero;
	}

	protected virtual void OnSprint(InputAction.CallbackContext context)
	{
		if (context.started || context.performed)
		{
			Sprint();
		}
		else if (context.canceled)
		{
			StopSprinting();
		}
	}

	protected virtual void OnCrouch(InputAction.CallbackContext context)
	{
		if (context.started || context.performed)
		{
			Crouch();
		}
		else if (context.canceled)
		{
			StopCrouching();
		}
	}

	protected virtual void OnJump(InputAction.CallbackContext context)
	{
		if (context.started || context.performed)
		{
			Jump();
		}
		else if (context.canceled)
		{
			StopJumping();
		}
	}

	protected virtual void OnCollided(ref CollisionResult collisionResult)
	{
		if (!characterMovement.wasGrounded && collisionResult.isWalkable)
		{
			OnWillLand();
		}
	}

	protected virtual void OnFoundGround(ref FindGroundResult foundGround)
	{
		if (foundGround.isWalkable)
		{
			OnLanded();
		}
	}

	protected virtual void OnWillLand()
	{
		WillLand?.Invoke();
	}

	protected virtual void OnLanded()
	{
		Landed?.Invoke();
	}

	protected virtual void OnSprinted()
	{
		Sprinted?.Invoke();
	}

	protected virtual void OnStoppedSprinting()
	{
		StoppedSprinting?.Invoke();
	}

	protected virtual void OnCrouched()
	{
		Crouched?.Invoke();
	}

	protected virtual void OnUnCrouched()
	{
		UnCrouched?.Invoke();
	}

	protected virtual void OnJumped()
	{
		Jumped?.Invoke();
	}

	protected virtual void OnReachedJumpApex()
	{
		ReachedJumpApex?.Invoke();
	}

	protected virtual void OnPhysicsVolumeChanged(PhysicsVolume newPhysicsVolume)
	{
		if ((bool)newPhysicsVolume && newPhysicsVolume.CheckHavePhysicsVolumeActionType(EWorldPhysicsVolumeActionType.Water))
		{
			Swim();
		}
		else if (IsInWater() && newPhysicsVolume == null)
		{
			StopSwimming();
		}
		PhysicsVolumeChanged?.Invoke(newPhysicsVolume);
	}

	private void EnableLateFixedUpdate(bool enable)
	{
		if (enable)
		{
			if (_lateFixedUpdateCoroutine != null)
			{
				StopCoroutine(_lateFixedUpdateCoroutine);
			}
			_lateFixedUpdateCoroutine = StartCoroutine(LateFixedUpdate());
		}
		else if (_lateFixedUpdateCoroutine != null)
		{
			StopCoroutine(_lateFixedUpdateCoroutine);
		}
	}

	protected virtual void SetPhysicsVolume(PhysicsVolume newPhysicsVolume)
	{
		if (!(newPhysicsVolume == physicsVolume))
		{
			OnPhysicsVolumeChanged(newPhysicsVolume);
			physicsVolume = newPhysicsVolume;
		}
	}

	protected virtual void UpdatePhysicsVolume(PhysicsVolume newPhysicsVolume)
	{
		Vector3 worldCenter = characterMovement.worldCenter;
		if ((bool)newPhysicsVolume && newPhysicsVolume.boxCollider.ClosestPoint(worldCenter) == worldCenter)
		{
			SetPhysicsVolume(newPhysicsVolume);
		}
		else
		{
			SetPhysicsVolume(null);
		}
	}

	protected virtual void AddPhysicsVolume(Collider other)
	{
		if (other.TryGetComponent<PhysicsVolume>(out var component) && !_volumes.Contains(component))
		{
			_volumes.Insert(0, component);
		}
	}

	protected virtual void RemovePhysicsVolume(Collider other)
	{
		if (other.TryGetComponent<PhysicsVolume>(out var component) && _volumes.Contains(component))
		{
			_volumes.Remove(component);
		}
	}

	protected virtual void UpdatePhysicsVolumes()
	{
		if (IsDisabled())
		{
			return;
		}
		PhysicsVolume newPhysicsVolume = null;
		int num = int.MinValue;
		int i = 0;
		for (int count = _volumes.Count; i < count; i++)
		{
			PhysicsVolume physicsVolume = _volumes.get_Item(i);
			if (physicsVolume.priority > num)
			{
				num = physicsVolume.priority;
				newPhysicsVolume = physicsVolume;
			}
		}
		UpdatePhysicsVolume(newPhysicsVolume);
	}

	public void AddForce(Vector3 force, ForceMode forceMode = ForceMode.Force)
	{
		characterMovement.AddForce(force, forceMode);
	}

	public void AddExplosionForce(float forceMagnitude, Vector3 origin, float explosionRadius, ForceMode forceMode = ForceMode.Force)
	{
		characterMovement.AddExplosionForce(forceMagnitude, origin, explosionRadius, forceMode);
	}

	public void LaunchCharacter(Vector3 launchVelocity, bool overrideVerticalVelocity = false, bool overrideLateralVelocity = false)
	{
		characterMovement.LaunchCharacter(launchVelocity, overrideVerticalVelocity, overrideLateralVelocity);
	}

	public virtual void DetectCollisions(bool detectCollisions)
	{
		characterMovement.detectCollisions = detectCollisions;
	}

	public virtual void IgnoreCollision(Collider otherCollider, bool ignore = true)
	{
		characterMovement.IgnoreCollision(otherCollider, ignore);
	}

	public virtual void IgnoreCollision(Rigidbody otherRigidbody, bool ignore = true)
	{
		characterMovement.IgnoreCollision(otherRigidbody, ignore);
	}

	public virtual void AddCollisionBehaviorCallback(CharacterMovement.CollisionBehaviorCallback callback)
	{
		CharacterMovement characterMovement = this.characterMovement;
		characterMovement.collisionBehaviorCallback = (CharacterMovement.CollisionBehaviorCallback)Delegate.Combine(characterMovement.collisionBehaviorCallback, callback);
	}

	public virtual void RemoveCollisionBehaviorCallback(CharacterMovement.CollisionBehaviorCallback callback)
	{
		CharacterMovement characterMovement = this.characterMovement;
		characterMovement.collisionBehaviorCallback = (CharacterMovement.CollisionBehaviorCallback)Delegate.Remove(characterMovement.collisionBehaviorCallback, callback);
	}

	public virtual void CapsuleIgnoreCollision(Collider otherCollider, bool ignore = true)
	{
		characterMovement.CapsuleIgnoreCollision(otherCollider, ignore);
	}

	public virtual void PauseGroundConstraint(float seconds = 0.1f)
	{
		characterMovement.PauseGroundConstraint(seconds);
	}

	public virtual bool WasOnGround()
	{
		return characterMovement.wasOnGround;
	}

	public virtual bool IsOnGround()
	{
		return characterMovement.isOnGround;
	}

	public virtual bool WasOnWalkableGround()
	{
		return characterMovement.wasOnWalkableGround;
	}

	public virtual bool IsOnWalkableGround()
	{
		return characterMovement.isOnWalkableGround;
	}

	public virtual bool WasGrounded()
	{
		return characterMovement.wasGrounded;
	}

	public virtual bool IsGrounded()
	{
		return characterMovement.isGrounded;
	}

	public virtual CharacterMovement GetCharacterMovement()
	{
		return characterMovement;
	}

	public virtual Animator GetAnimator()
	{
		return animator;
	}

	public virtual RootMotionController GetRootMotionController()
	{
		return rootMotionController;
	}

	public virtual PhysicsVolume GetPhysicsVolume()
	{
		return physicsVolume;
	}

	public virtual float GetHeight()
	{
		if (!IsCrouching())
		{
			return unCrouchedHeight;
		}
		return crouchedHeight;
	}

	public virtual float GetRadius()
	{
		return characterMovement.radius;
	}

	public virtual Vector3 GetPosition()
	{
		return characterMovement.position;
	}

	public virtual void SetPosition(Vector3 position, bool updateGround = false)
	{
		characterMovement.SetPosition(position, updateGround);
	}

	public virtual void TeleportPosition(Vector3 newPosition, bool interpolating = true, bool updateGround = false)
	{
		if (interpolating)
		{
			characterMovement.interpolation = RigidbodyInterpolation.None;
		}
		characterMovement.SetPosition(newPosition, updateGround);
		if (interpolating)
		{
			characterMovement.interpolation = RigidbodyInterpolation.Interpolate;
		}
	}

	public virtual void TeleportRotation(Quaternion newRotation, bool interpolating = true)
	{
		if (interpolating)
		{
			characterMovement.interpolation = RigidbodyInterpolation.None;
		}
		characterMovement.SetRotation(newRotation);
		if (interpolating)
		{
			characterMovement.interpolation = RigidbodyInterpolation.Interpolate;
		}
	}

	public Quaternion GetRotation()
	{
		return characterMovement.rotation;
	}

	public void SetRotation(Quaternion newRotation)
	{
		characterMovement.rotation = newRotation;
		characterMovement.targetRotation = newRotation;
	}

	public virtual void RotateTowards(Vector3 worldDirection, bool isPlanar = true)
	{
		characterMovement.RotateTowards(worldDirection, rotationRate * deltaTime, isPlanar);
	}

	public virtual void RotateTowardsWithSlerp(Vector3 worldDirection, bool isPlanar = true)
	{
		Vector3 upVector = GetUpVector();
		if (isPlanar)
		{
			worldDirection = worldDirection.projectedOnPlane(upVector);
		}
		if (!worldDirection.isZero())
		{
			Quaternion b = Quaternion.LookRotation(worldDirection, upVector);
			characterMovement.rotation = Quaternion.Slerp(characterMovement.rotation, b, rotationRate * (MathF.PI / 180f) * deltaTime);
		}
	}

	protected virtual void RotateWithRootMotion()
	{
		if (useRootMotion && (bool)rootMotionController)
		{
			characterMovement.rotation = rootMotionController.ConsumeRootMotionRotation() * characterMovement.rotation;
		}
	}

	public virtual void SetYaw(float value)
	{
		characterMovement.rotation = Quaternion.Euler(0f, value, 0f);
	}

	public virtual Vector3 GetUpVector()
	{
		return transform.up;
	}

	public virtual Vector3 GetRightVector()
	{
		return transform.right;
	}

	public virtual Vector3 GetForwardVector()
	{
		return transform.forward;
	}

	public virtual Vector3 GetVelocity()
	{
		return characterMovement.velocity;
	}

	public virtual void SetVelocity(Vector3 newVelocity)
	{
		characterMovement.velocity = newVelocity;
	}

	public virtual float GetSpeed()
	{
		return characterMovement.velocity.magnitude;
	}

	public virtual Vector3 GetRootMotionVelocity()
	{
		if (useRootMotion && (bool)rootMotionController)
		{
			return rootMotionController.GetRootMotionVelocity();
		}
		return characterMovement.velocity;
	}

	public virtual RotationMode GetRotationMode()
	{
		return _rotationMode;
	}

	public virtual void SetRotationMode(RotationMode rotationMode)
	{
		_rotationMode = rotationMode;
	}

	public virtual MovementMode GetMovementMode()
	{
		return _movementMode;
	}

	public virtual void SetMovementMode(MovementMode newMovementMode, int newCustomMode = 0)
	{
		if (newMovementMode != _movementMode || (newMovementMode == MovementMode.Custom && newCustomMode != _customMovementMode))
		{
			MovementMode movementMode = _movementMode;
			int customMovementMode = _customMovementMode;
			_movementMode = newMovementMode;
			_customMovementMode = newCustomMode;
			OnMovementModeChanged(movementMode, customMovementMode);
		}
	}

	protected virtual void OnMovementModeChanged(MovementMode prevMovementMode, int prevCustomMode)
	{
		switch (_movementMode)
		{
		case MovementMode.None:
			characterMovement.velocity = Vector3.zero;
			characterMovement.ClearAccumulatedForces();
			break;
		case MovementMode.Walking:
			_jumpCount = 0;
			notifyJumpApex = false;
			if (prevMovementMode == MovementMode.Flying || prevMovementMode == MovementMode.Swimming)
			{
				characterMovement.constrainToGround = true;
			}
			break;
		case MovementMode.JumpFalling:
			if (prevMovementMode == MovementMode.Flying || prevMovementMode == MovementMode.Swimming)
			{
				characterMovement.constrainToGround = true;
			}
			break;
		case MovementMode.Falling:
			if (prevMovementMode == MovementMode.Flying || prevMovementMode == MovementMode.Swimming)
			{
				characterMovement.constrainToGround = true;
			}
			break;
		case MovementMode.Swimming:
			StopJumping();
			characterMovement.constrainToGround = false;
			break;
		case MovementMode.Flying:
			StopJumping();
			characterMovement.constrainToGround = false;
			break;
		}
		if (!IsFalling())
		{
			_fallingTime = 0f;
		}
		if (IsCrouching() && !IsWalking())
		{
			StopCrouching();
		}
		MovementModeChanged?.Invoke(prevMovementMode, prevCustomMode);
	}

	public virtual bool IsDisabled()
	{
		return _movementMode == MovementMode.None;
	}

	public virtual bool IsWalking()
	{
		return _movementMode == MovementMode.Walking;
	}

	public virtual bool IsFalling()
	{
		return _movementMode == MovementMode.Falling;
	}

	public virtual bool IsJumpFalling()
	{
		return _movementMode == MovementMode.JumpFalling;
	}

	public virtual bool IsFlying()
	{
		return _movementMode == MovementMode.Flying;
	}

	public virtual bool IsSwimming()
	{
		return _movementMode == MovementMode.Swimming;
	}

	public virtual float GetMaxSpeed()
	{
		switch (_movementMode)
		{
		case MovementMode.Walking:
			if (IsCrouching())
			{
				return maxWalkSpeed * crouchingSpeedModifier;
			}
			if (!IsSprinting())
			{
				return maxWalkSpeed;
			}
			return maxWalkSpeed * sprintSpeedModifier;
		case MovementMode.JumpFalling:
			return _jumpLateralSpeed;
		case MovementMode.Falling:
			return _jumpLateralSpeed;
		case MovementMode.Swimming:
			return maxSwimSpeed;
		case MovementMode.Flying:
			return maxFlySpeed;
		default:
			return 0f;
		}
	}

	public virtual float GetMinAnalogSpeed()
	{
		MovementMode movementMode = _movementMode;
		if ((uint)(movementMode - 1) <= 2u)
		{
			return minAnalogWalkSpeed;
		}
		return 0f;
	}

	public virtual float GetMaxAcceleration()
	{
		if (IsFalling())
		{
			return maxAcceleration * airControl;
		}
		if (!IsSprinting())
		{
			return maxAcceleration;
		}
		return maxAcceleration * sprintAccelerationModifier;
	}

	public virtual float GetMaxBrakingDeceleration()
	{
		switch (_movementMode)
		{
		case MovementMode.Walking:
			return brakingDecelerationWalking;
		case MovementMode.Falling:
			if (!characterMovement.isOnGround)
			{
				return brakingDecelerationFalling;
			}
			return 0f;
		case MovementMode.JumpFalling:
			if (!characterMovement.isOnGround)
			{
				return brakingDecelerationFalling;
			}
			return 0f;
		case MovementMode.Swimming:
			return brakingDecelerationSwimming;
		case MovementMode.Flying:
			return brakingDecelerationFlying;
		default:
			return 0f;
		}
	}

	protected virtual float ComputeAnalogInputModifier(Vector3 desiredVelocity)
	{
		float maxSpeed = GetMaxSpeed();
		if (maxSpeed > 0f && desiredVelocity.sqrMagnitude > 0f)
		{
			return Mathf.Clamp01(desiredVelocity.magnitude / maxSpeed);
		}
		return 0f;
	}

	protected virtual Vector3 ApplyVelocityBraking(Vector3 velocity, float friction, float deceleration)
	{
		bool flag = friction == 0f;
		bool flag2 = deceleration == 0f;
		if (flag & flag2)
		{
			return velocity;
		}
		Vector3 rhs = velocity;
		Vector3 vector = (flag2 ? Vector3.zero : ((0f - deceleration) * velocity.normalized));
		velocity += ((0f - friction) * velocity + vector) * deltaTime;
		if (Vector3.Dot(velocity, rhs) <= 0f)
		{
			return Vector3.zero;
		}
		float sqrMagnitude = velocity.sqrMagnitude;
		if (sqrMagnitude <= 1E-05f || (!flag2 && sqrMagnitude <= 0.01f))
		{
			return Vector3.zero;
		}
		return velocity;
	}

	protected virtual Vector3 CalcVelocity(Vector3 velocity, Vector3 desiredVelocity, float friction, bool isFluid = false)
	{
		float magnitude = desiredVelocity.magnitude;
		Vector3 vector = ((magnitude > 0f) ? (desiredVelocity / magnitude) : Vector3.zero);
		float num = ComputeAnalogInputModifier(desiredVelocity);
		Vector3 vector2 = GetMaxAcceleration() * num * vector;
		float num2 = Mathf.Max(GetMinAnalogSpeed(), GetMaxSpeed() * num);
		bool flag = vector2.isZero();
		bool flag2 = velocity.isExceeding(num2);
		if (flag | flag2)
		{
			Vector3 rhs = velocity;
			velocity = ApplyVelocityBraking(friction: useSeparateBrakingFriction ? brakingFriction : friction, velocity: velocity, deceleration: GetMaxBrakingDeceleration());
			if (flag2 && velocity.sqrMagnitude < num2.square() && Vector3.Dot(vector2, rhs) > 0f)
			{
				velocity = rhs.normalized * num2;
			}
		}
		else
		{
			velocity -= (velocity - vector * velocity.magnitude) * Mathf.Min(friction * deltaTime, 1f);
		}
		if (isFluid)
		{
			velocity *= 1f - Mathf.Min(friction * deltaTime, 1f);
		}
		if (!flag)
		{
			float maxLength = (velocity.isExceeding(num2) ? velocity.magnitude : num2);
			velocity += vector2 * deltaTime;
			velocity = velocity.clampedTo(maxLength);
		}
		return velocity;
	}

	protected virtual void ApplyDownwardsForce()
	{
		Rigidbody groundRigidbody = characterMovement.groundRigidbody;
		if ((bool)groundRigidbody && !groundRigidbody.isKinematic)
		{
			Vector3 vector = mass * GetGravityVector();
			groundRigidbody.AddForceAtPosition(vector * standingDownwardForceScale, GetPosition());
		}
	}

	protected virtual void Walking(Vector3 desiredVelocity)
	{
		if (useRootMotion && (bool)rootMotionController)
		{
			characterMovement.velocity = desiredVelocity;
		}
		else
		{
			float friction = (useSeparateBrakingFriction ? brakingFriction : groundFriction);
			characterMovement.velocity = CalcVelocity(characterMovement.velocity, desiredVelocity, friction);
		}
		if (applyStandingDownwardForce)
		{
			ApplyDownwardsForce();
		}
	}

	public virtual Vector3 GetGravityVector()
	{
		return gravity;
	}

	public virtual Vector3 GetGravityDirection()
	{
		return gravity.normalized;
	}

	public virtual void SetGravityVector(Vector3 newGravityVector)
	{
		_gravity = newGravityVector;
	}

	public virtual void EnableGravity(bool enable)
	{
		_applyGravity = enable;
	}

	protected virtual Vector3 LimitFallingVelocity(Vector3 currentVelocity)
	{
		Vector3 vector = currentVelocity;
		float num = maxFallSpeed;
		if ((bool)physicsVolume)
		{
			num = physicsVolume.maxFallSpeed;
		}
		if (vector.sqrMagnitude > num.square())
		{
			Vector3 normalized = GetGravityVector().normalized;
			if (Vector3.Dot(vector, normalized) > num)
			{
				vector = vector.projectedOnPlane(normalized) + normalized * num;
			}
		}
		return vector;
	}

	protected virtual void Falling(Vector3 desiredVelocity)
	{
		Vector3 vector = -1f * GetGravityDirection();
		_fallingTime += deltaTime;
		if (IsOnGround())
		{
			Vector3 groundNormal = characterMovement.groundNormal;
			if (desiredVelocity.dot(groundNormal) < 0f)
			{
				groundNormal = groundNormal.projectedOnPlane(vector).normalized;
				desiredVelocity = desiredVelocity.projectedOnPlane(groundNormal);
			}
		}
		Vector3 velocity = desiredVelocity;
		Vector3 vector2 = Vector3.Project(characterMovement.velocity, vector);
		Vector3 velocity2 = characterMovement.velocity - vector2;
		float friction = (useSeparateBrakingFriction ? brakingFriction : fallingLateralFriction);
		velocity2 = CalcVelocity(velocity2, desiredVelocity, friction);
		if (_entity.GetEntity<Entity>().data.animator.GetCurrentAnimatorStateInfo(0).name == "Jump_Loop")
		{
			characterMovement.velocity = velocity2 + vector2;
		}
		else
		{
			velocity.y = (velocity2 + vector2).y;
			characterMovement.velocity = velocity;
		}
		if (_applyGravity)
		{
			characterMovement.velocity += GetGravityVector() * deltaTime;
		}
		characterMovement.velocity = LimitFallingVelocity(characterMovement.velocity);
	}

	protected virtual void JumpFalling(Vector3 desiredVelocity)
	{
		Vector3 vector = -1f * GetGravityDirection();
		_fallingTime += deltaTime;
		if (IsOnGround())
		{
			Vector3 groundNormal = characterMovement.groundNormal;
			if (desiredVelocity.dot(groundNormal) < 0f)
			{
				groundNormal = groundNormal.projectedOnPlane(vector).normalized;
				desiredVelocity = desiredVelocity.projectedOnPlane(groundNormal);
			}
		}
		Vector3 vector2 = Vector3.Project(characterMovement.velocity, vector);
		Vector3 velocity = characterMovement.velocity - vector2;
		float friction = (useSeparateBrakingFriction ? brakingFriction : fallingLateralFriction);
		velocity = CalcVelocity(velocity, desiredVelocity, friction);
		characterMovement.velocity = velocity + vector2;
		if (_applyGravity)
		{
			characterMovement.velocity += GetGravityVector() * deltaTime;
		}
		characterMovement.velocity = LimitFallingVelocity(characterMovement.velocity);
	}

	protected virtual void Flying(Vector3 desiredVelocity)
	{
		if (useRootMotion && (bool)rootMotionController)
		{
			characterMovement.velocity = desiredVelocity;
			return;
		}
		float friction = (IsInWater() ? (0.5f * physicsVolume.friction) : (0.5f * flyingFriction));
		characterMovement.velocity = CalcVelocity(characterMovement.velocity, desiredVelocity, friction, isFluid: true);
	}

	public virtual bool IsInWater()
	{
		if ((bool)physicsVolume)
		{
			return physicsVolume.CheckHavePhysicsVolumeActionType(EWorldPhysicsVolumeActionType.Water);
		}
		return false;
	}

	public virtual void Swim()
	{
		if (canEverSwim && !IsSwimming())
		{
			SetMovementMode(MovementMode.Swimming);
		}
	}

	public virtual void StopSwimming()
	{
		if (IsSwimming())
		{
			SetMovementMode(MovementMode.Falling);
		}
	}

	public virtual float ImmersionDepth()
	{
		if (!IsInWater())
		{
			return 0f;
		}
		Vector3 upVector = GetUpVector();
		Vector3 origin = GetPosition() + upVector * characterMovement.height;
		Vector3 direction = -upVector;
		float height = characterMovement.height;
		if (physicsVolume.boxCollider.Raycast(new Ray(origin, direction), out var hitInfo, height))
		{
			return 1f - Mathf.InverseLerp(0f, height, hitInfo.distance);
		}
		return 1f;
	}

	protected virtual void Swimming(Vector3 desiredVelocity)
	{
		float num = ImmersionDepth();
		float num2 = buoyancy * num;
		Vector3 vector = characterMovement.velocity;
		Vector3 vector2 = -1f * GetGravityDirection();
		float num3 = Vector3.Dot(vector, vector2);
		if (num3 > maxSwimSpeed * 0.33f && num2 > 0f)
		{
			num3 = Mathf.Max(maxSwimSpeed * 0.33f, num3 * num * num);
			vector = vector.projectedOnPlane(vector2) + vector2 * num3;
		}
		else if (num < 0.65f)
		{
			desiredVelocity = desiredVelocity.projectedOnPlane(vector2);
		}
		if (useRootMotion && (bool)rootMotionController)
		{
			Vector3 vector3 = vector.projectedOn(vector2);
			vector = desiredVelocity.projectedOnPlane(vector2) + vector3;
		}
		else
		{
			float friction = (IsInWater() ? (0.5f * physicsVolume.friction * num) : (0.5f * swimmingFriction * num));
			vector = CalcVelocity(vector, desiredVelocity, friction, isFluid: true);
		}
		Vector3 vector4 = GetGravityVector() * (1f - num2);
		vector += vector4 * deltaTime;
		characterMovement.velocity = vector;
	}

	protected virtual void CustomMovementMode(Vector3 desiredVelocity)
	{
	}

	public virtual bool IsSprinting()
	{
		if (canEverSprint)
		{
			return _sprintButtonPressed;
		}
		return false;
	}

	public virtual void Sprint()
	{
		bool flag = IsSprinting();
		if (canEverSprint)
		{
			_sprintButtonPressed = true;
		}
		if (!flag && IsSprinting())
		{
			OnSprinted();
		}
	}

	public virtual void StopSprinting()
	{
		bool flag = IsSprinting();
		_sprintButtonPressed = false;
		if (flag && !IsSprinting())
		{
			OnStoppedSprinting();
		}
	}

	public virtual bool IsCrouching()
	{
		return _isCrouching;
	}

	public virtual void Crouch()
	{
		_crouchButtonPressed = true;
	}

	public virtual void StopCrouching()
	{
		_crouchButtonPressed = false;
	}

	protected virtual bool CanCrouch()
	{
		if (canEverCrouch)
		{
			return IsWalking();
		}
		return false;
	}

	public virtual bool CanUnCrouch()
	{
		return !characterMovement.CheckHeight(unCrouchedHeight);
	}

	protected virtual void Crouching()
	{
		if (_crouchButtonPressed && !IsCrouching())
		{
			if (CanCrouch())
			{
				characterMovement.SetHeight(crouchedHeight);
				_isCrouching = true;
				OnCrouched();
			}
		}
		else if (IsCrouching() && !_crouchButtonPressed && CanUnCrouch())
		{
			characterMovement.SetHeight(unCrouchedHeight);
			_isCrouching = false;
			OnUnCrouched();
		}
	}

	public virtual bool IsJumping()
	{
		return _isJumping;
	}

	public void Jump()
	{
		_jumpButtonPressed = true;
		if (_characterMovement.velocity.magnitude >= maxWalkSpeed)
		{
			walkSpeedScaler = 1.4f;
		}
		else
		{
			walkSpeedScaler = 1f;
		}
	}

	public void Jump(float jumpLateralSpeed)
	{
		_jumpLateralSpeed = jumpLateralSpeed;
		Jump();
	}

	public void StopJumping()
	{
		_jumpButtonPressed = false;
		_jumpButtonHeldDownTime = 0f;
		_isJumping = false;
		_jumpHoldTime = 0f;
	}

	public virtual int GetJumpCount()
	{
		return _jumpCount;
	}

	public virtual bool CanJump()
	{
		if (!canEverJump)
		{
			return false;
		}
		if (IsCrouching() && !jumpWhileCrouching)
		{
			return false;
		}
		if (jumpMaxCount == 0 || _jumpCount >= jumpMaxCount)
		{
			return false;
		}
		if (_jumpCount == 0)
		{
			bool flag = IsWalking() || (IsFalling() && jumpPostGroundedTime > 0f && fallingTime < jumpPostGroundedTime);
			if (IsFalling() && !flag)
			{
				flag = jumpMaxCount > 1;
				if (flag)
				{
					_jumpCount++;
				}
			}
			return flag;
		}
		return IsFalling();
	}

	protected virtual Vector3 CalcJumpImpulse()
	{
		Vector3 upVector = GetUpVector();
		float num = Mathf.Max(Mathf.Min(Vector3.Dot(GetVelocity(), upVector), 0f), jumpImpulse);
		return upVector * num;
	}

	protected virtual void DoJump()
	{
		if (_jumpButtonPressed)
		{
			_jumpButtonHeldDownTime += deltaTime;
		}
		if (_jumpButtonPressed && !IsJumping() && (!(jumpPreGroundedTime > 0f) || _jumpButtonHeldDownTime <= jumpPreGroundedTime) && CanJump())
		{
			SetMovementMode(MovementMode.JumpFalling);
			characterMovement.PauseGroundConstraint();
			if (_movementDirection != Vector3.zero)
			{
				Vector3 velocity = characterMovement.velocity.normalized * _jumpLateralSpeed;
				velocity.y = 0f;
				characterMovement.velocity = velocity;
				characterMovement.LaunchCharacter(CalcJumpImpulse(), overrideVerticalVelocity: true);
			}
			else
			{
				characterMovement.LaunchCharacter(CalcJumpImpulse(), overrideVerticalVelocity: true, overrideLateralVelocity: true);
			}
			_jumpCount++;
			_isJumping = true;
			OnJumped();
		}
	}

	protected virtual void Jumping()
	{
		if (!canEverJump)
		{
			if (IsJumping())
			{
				StopJumping();
			}
			return;
		}
		DoJump();
		if (IsJumping() && _jumpButtonPressed && jumpMaxHoldTime > 0f && _jumpHoldTime < jumpMaxHoldTime)
		{
			Vector3 gravityVector = GetGravityVector();
			float magnitude = gravityVector.magnitude;
			Vector3 vector = ((magnitude > 0f) ? (gravityVector / magnitude) : Vector3.zero);
			float t = Mathf.InverseLerp(0f, jumpMaxHoldTime, _jumpHoldTime);
			float num = Mathf.LerpUnclamped(magnitude, 0f, t);
			Vector3 force = -vector * num;
			characterMovement.AddForce(force);
			_jumpHoldTime += deltaTime;
		}
		if (notifyJumpApex)
		{
			Vector3 vector2 = -GetGravityVector();
			if (Vector3.Dot(GetVelocity(), vector2.normalized) < 0f)
			{
				OnReachedJumpApex();
				notifyJumpApex = false;
			}
		}
	}

	protected virtual Vector3 CalcDesiredVelocity()
	{
		Vector3 movementDirection = GetMovementDirection();
		Vector3 zero = Vector3.zero;
		zero = ((!useRootMotion || !rootMotionController || IsJumpFalling()) ? (movementDirection * GetMaxSpeed()) : rootMotionController.ConsumeRootMotionVelocity(deltaTime));
		return characterMovement.ConstrainVectorToPlane(zero);
	}

	protected virtual void Move()
	{
		if (!IsDisabled())
		{
			if (IsWalking() && !characterMovement.isGrounded)
			{
				SetMovementMode(MovementMode.Falling);
			}
			if ((IsFalling() || IsJumpFalling()) && characterMovement.isGrounded)
			{
				SetMovementMode(MovementMode.Walking);
			}
			Vector3 desiredVelocity = CalcDesiredVelocity();
			switch (_movementMode)
			{
			case MovementMode.None:
				characterMovement.velocity = Vector3.zero;
				break;
			case MovementMode.Walking:
				Walking(desiredVelocity);
				break;
			case MovementMode.Falling:
				Falling(desiredVelocity);
				break;
			case MovementMode.JumpFalling:
				JumpFalling(desiredVelocity);
				break;
			case MovementMode.Flying:
				Flying(desiredVelocity);
				break;
			case MovementMode.Swimming:
				Swimming(desiredVelocity);
				break;
			case MovementMode.Custom:
				CustomMovementMode(desiredVelocity);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			Crouching();
			Jumping();
			characterMovement.Move(deltaTime);
		}
	}

	protected virtual void CustomRotationMode()
	{
	}

	protected virtual void UpdateRotation()
	{
		if (IsDisabled())
		{
			return;
		}
		switch (GetRotationMode())
		{
		case RotationMode.None:
			break;
		case RotationMode.OrientToMovement:
			RotateTowards(_movementDirection);
			break;
		case RotationMode.OrientToCameraViewDirection:
			if ((bool)camera)
			{
				RotateTowards(cameraTransform.forward);
			}
			break;
		case RotationMode.OrientWithRootMotion:
			RotateWithRootMotion();
			break;
		case RotationMode.Custom:
			CustomRotationMode();
			break;
		}
	}

	public virtual void Simulate(float deltaTime)
	{
		this.deltaTime = deltaTime;
		UpdateRotation();
		ConsumeRotationInput();
		Move();
		UpdatePhysicsVolumes();
		if ((bool)rootMotionController && !useRootMotion)
		{
			rootMotionController.FlushAccumulatedDeltas();
		}
	}

	public Vector3 GetMovementDirection()
	{
		return _movementDirection;
	}

	public void SetMovementDirection(Vector3 movementDirection)
	{
		_movementDirection = movementDirection;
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

	protected virtual void ConsumeRotationInput()
	{
		if (!IsDisabled() && _rotationInput != Vector3.zero)
		{
			characterMovement.rotation *= Quaternion.Euler(_rotationInput);
			_rotationInput = Vector3.zero;
		}
	}

	protected virtual void InitPlayerInput()
	{
		if (!(inputActions == null))
		{
			movementInputAction = inputActions.FindAction("Movement");
			movementInputAction?.Enable();
			sprintInputAction = inputActions.FindAction("Sprint");
			if (sprintInputAction != null)
			{
				sprintInputAction.started += OnSprint;
				sprintInputAction.performed += OnSprint;
				sprintInputAction.canceled += OnSprint;
				sprintInputAction.Enable();
			}
			crouchInputAction = inputActions.FindAction("Crouch");
			if (crouchInputAction != null)
			{
				crouchInputAction.started += OnCrouch;
				crouchInputAction.performed += OnCrouch;
				crouchInputAction.canceled += OnCrouch;
				crouchInputAction.Enable();
			}
			jumpInputAction = inputActions.FindAction("Jump");
			if (jumpInputAction != null)
			{
				jumpInputAction.started += OnJump;
				jumpInputAction.performed += OnJump;
				jumpInputAction.canceled += OnJump;
				jumpInputAction.Enable();
			}
		}
	}

	protected virtual void DeinitPlayerInput()
	{
		if (movementInputAction != null)
		{
			movementInputAction.Disable();
			movementInputAction = null;
		}
		if (sprintInputAction != null)
		{
			sprintInputAction.started -= OnSprint;
			sprintInputAction.performed -= OnSprint;
			sprintInputAction.canceled -= OnSprint;
			sprintInputAction.Disable();
			sprintInputAction = null;
		}
		if (crouchInputAction != null)
		{
			crouchInputAction.started -= OnCrouch;
			crouchInputAction.performed -= OnCrouch;
			crouchInputAction.canceled -= OnCrouch;
			crouchInputAction.Disable();
			crouchInputAction = null;
		}
		if (jumpInputAction != null)
		{
			jumpInputAction.started -= OnJump;
			jumpInputAction.performed -= OnJump;
			jumpInputAction.canceled -= OnJump;
			jumpInputAction.Disable();
			jumpInputAction = null;
		}
	}

	protected virtual void HandleInput()
	{
		if (!(inputActions == null))
		{
			Vector2 movementInput = GetMovementInput();
			if ((bool)camera)
			{
				Vector3 zero = Vector3.zero;
				zero += Vector3.right * movementInput.x;
				zero += Vector3.forward * movementInput.y;
				zero = zero.relativeTo(cameraTransform);
				SetMovementDirection(zero);
			}
			else
			{
				Vector3 zero2 = Vector3.zero;
				zero2 += Vector3.right * movementInput.x;
				zero2 += Vector3.forward * movementInput.y;
				SetMovementDirection(zero2);
			}
		}
	}

	protected virtual void Animate()
	{
	}

	protected virtual void OnReset()
	{
		_inputActions = null;
		_defaultMovementMode = MovementMode.Walking;
		_rotationRate = 540f;
		_rotationMode = RotationMode.OrientToMovement;
		_maxWalkSpeed = 6f;
		_minAnalogWalkSpeed = 0f;
		_maxAcceleration = 20f;
		_brakingDecelerationWalking = 20f;
		_groundFriction = 8f;
		_maxFallSpeed = 40f;
		_brakingDecelerationFalling = 0f;
		_fallingLateralFriction = 0.3f;
		_airControl = 0.3f;
		_maxFlySpeed = 10f;
		_brakingDecelerationFlying = 0f;
		_flyingFriction = 0.5f;
		_canEverSwim = true;
		_maxSwimSpeed = 3f;
		_brakingDecelerationSwimming = 0f;
		_swimmingFriction = 0.5f;
		_buoyancy = 1f;
		_useSeparateBrakingFriction = false;
		_brakingFriction = 0f;
		_canEverSprint = true;
		_sprintSpeedModifier = 1.5f;
		_sprintAccelerationModifier = 1f;
		_canEverCrouch = true;
		_unCrouchedHeight = 2f;
		_crouchedHeight = 1.25f;
		_crouchingSpeedModifier = 0.5f;
		_canEverJump = true;
		_jumpWhileCrouching = false;
		_jumpMaxCount = 1;
		_jumpImpulse = 6f;
		_jumpMaxHoldTime = 0.35f;
		_jumpPreGroundedTime = 0.15f;
		_jumpPostGroundedTime = 0.15f;
		_gravity = Physics.gravity;
		_gravityScale = 1f;
		_useRootMotion = false;
		_mass = 1f;
		_impartPlatformVelocity = false;
		_impartPlatformMovement = false;
		_impartPlatformRotation = false;
		_enablePhysicsInteraction = false;
		_applyPushForceToCharacters = false;
		_applyStandingDownwardForce = false;
		_pushForceScale = 1f;
		_standingDownwardForceScale = 1f;
	}

	protected virtual void OnOnValidate()
	{
		rotationRate = _rotationRate;
		maxWalkSpeed = _maxWalkSpeed;
		minAnalogWalkSpeed = _minAnalogWalkSpeed;
		maxAcceleration = _maxAcceleration;
		brakingDecelerationWalking = _brakingDecelerationWalking;
		groundFriction = _groundFriction;
		maxFallSpeed = _maxFallSpeed;
		brakingDecelerationFalling = _brakingDecelerationFalling;
		fallingLateralFriction = _fallingLateralFriction;
		airControl = _airControl;
		maxFlySpeed = _maxFlySpeed;
		brakingDecelerationFlying = _brakingDecelerationFlying;
		flyingFriction = _flyingFriction;
		maxSwimSpeed = _maxSwimSpeed;
		brakingDecelerationSwimming = _brakingDecelerationSwimming;
		swimmingFriction = _swimmingFriction;
		buoyancy = _buoyancy;
		brakingFriction = _brakingFriction;
		sprintSpeedModifier = _sprintSpeedModifier;
		sprintAccelerationModifier = _sprintAccelerationModifier;
		unCrouchedHeight = _unCrouchedHeight;
		crouchedHeight = _crouchedHeight;
		crouchingSpeedModifier = _crouchingSpeedModifier;
		jumpMaxCount = _jumpMaxCount;
		jumpImpulse = _jumpImpulse;
		jumpMaxHoldTime = _jumpMaxHoldTime;
		jumpPreGroundedTime = _jumpPreGroundedTime;
		jumpPostGroundedTime = _jumpPostGroundedTime;
		gravityScale = _gravityScale;
		mass = _mass;
		impartPlatformVelocity = _impartPlatformVelocity;
		impartPlatformMovement = _impartPlatformMovement;
		impartPlatformRotation = _impartPlatformRotation;
		enablePhysicsInteraction = _enablePhysicsInteraction;
		applyPushForceToCharacters = _applyPushForceToCharacters;
		applyStandingDownwardForce = _applyStandingDownwardForce;
		pushForceScale = _pushForceScale;
		standingDownwardForceScale = _standingDownwardForceScale;
	}

	protected virtual void OnAwake()
	{
		TryGetComponent<Transform>(out _transform);
		TryGetComponent<CharacterMovement>(out _characterMovement);
		_animator = GetComponentInChildren<Animator>();
		_rootMotionController = GetComponentInChildren<RootMotionController>();
		enableLateFixedUpdate = true;
	}

	protected virtual void OnOnEnable()
	{
		if (groundIk == null)
		{
			groundIk = GetComponentInChildren<GrounderIK>();
		}
		InitPlayerInput();
		characterMovement.Collided += OnCollided;
		characterMovement.FoundGround += OnFoundGround;
		if (_enableLateFixedUpdateCoroutine)
		{
			EnableLateFixedUpdate(enable: true);
		}
		characterMovement.enablePhysicsInteraction = enablePhysicsInteraction;
		characterMovement.physicsInteractionAffectsCharacters = applyPushForceToCharacters;
		characterMovement.pushForceScale = pushForceScale;
		characterMovement.impartPlatformMovement = impartPlatformMovement;
		characterMovement.impartPlatformRotation = impartPlatformRotation;
		characterMovement.impartPlatformVelocity = impartPlatformVelocity;
	}

	protected virtual void OnOnDisable()
	{
		DeinitPlayerInput();
		characterMovement.Collided -= OnCollided;
		characterMovement.FoundGround -= OnFoundGround;
		if (_enableLateFixedUpdateCoroutine)
		{
			EnableLateFixedUpdate(enable: false);
		}
	}

	protected virtual void OnStart()
	{
		SetMovementMode(defaultMovementMode);
	}

	protected virtual void OnFixedUpdate()
	{
	}

	protected virtual void OnLateFixedUpdate()
	{
		Simulate(Time.deltaTime);
	}

	protected virtual void OnUpdate()
	{
		HandleInput();
		Animate();
	}

	protected virtual void OnLateUpdate()
	{
	}

	public virtual void Reset()
	{
		OnReset();
	}

	protected virtual void OnValidate()
	{
		OnOnValidate();
	}

	protected virtual void Awake()
	{
		OnAwake();
	}

	protected virtual void OnEnable()
	{
		OnOnEnable();
	}

	protected virtual void OnDisable()
	{
		OnOnDisable();
	}

	protected virtual void Start()
	{
		OnStart();
	}

	protected virtual void FixedUpdate()
	{
		OnFixedUpdate();
	}

	protected virtual void OnTriggerEnter(Collider other)
	{
		AddPhysicsVolume(other);
	}

	protected virtual void OnTriggerExit(Collider other)
	{
		RemovePhysicsVolume(other);
	}

	private IEnumerator LateFixedUpdate()
	{
		WaitForFixedUpdate waitTime = new WaitForFixedUpdate();
		while (true)
		{
			yield return waitTime;
			OnLateFixedUpdate();
		}
	}

	protected virtual void Update()
	{
		OnUpdate();
	}

	protected virtual void LateUpdate()
	{
		OnLateUpdate();
	}

	public void SetEntity(EntityHandle entity)
	{
		_entity = entity;
	}
}
