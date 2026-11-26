using System;
using System.Collections.Generic;
using ASkyStreamLoad;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Pathfinding;
using Runtime;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

[RequireComponent(typeof(Rigidbody))]
public sealed class CharacterMovement : MonoBehaviour
{
	private enum DepenetrationBehavior
	{
		IgnoreNone = 0,
		IgnoreStatic = 1,
		IgnoreDynamic = 2,
		IgnoreKinematic = 4
	}

	[Serializable]
	public struct Advanced
	{
		[Tooltip("角色控制器的最小移动距离. 如果角色试图移动的距离小于这个值，它将不会移动。这可以用来减少抖动。在大多数情况下，这个值应该保留为0.")]
		public float minMoveDistance;

		[Tooltip("移动过程中使用的最大迭代次数.")]
		public int maxMovementIterations;

		[Tooltip("移动过程中滑动的最大迭代次数.")]
		public int maxSlideIterations;

		[Tooltip("奇波对战中使用的最大迭代次数.")]
		public int maxKiboIterations;

		[Tooltip("用于解决穿透问题的最大迭代次数")]
		public int maxDepenetrationIterations;

		[Space(15f)]
		[Tooltip("如果启用，角色在走进动态刚体时将与之交互.")]
		public bool enablePhysicsInteraction;

		[Tooltip("如果启用，角色在走进其他角色时会与它们交互”.")]
		public bool allowPushCharacters;

		[Tooltip("如果启用，角色将随着它所站的移动平台移动.")]
		public bool impartPlatformMovement;

		[Tooltip("如果启用，角色将与它所站的移动平台一起旋转（仅yaw）.")]
		public bool impartPlatformRotation;

		[Tooltip("如果启用，在跳跃或从平台上掉下时，将平台的速度传递给角色.")]
		public bool impartPlatformVelocity;

		[Tooltip("如果启用，在滑动时会保持速度大小不变")]
		public bool kiboMoveOpen;

		public float minMoveDistanceSqr => minMoveDistance * minMoveDistance;

		public void Reset()
		{
			minMoveDistance = 0f;
			maxMovementIterations = 5;
			maxSlideIterations = 2;
			maxKiboIterations = 5;
			maxDepenetrationIterations = 1;
			enablePhysicsInteraction = false;
			allowPushCharacters = false;
			impartPlatformMovement = false;
			impartPlatformRotation = false;
			impartPlatformVelocity = false;
			kiboMoveOpen = false;
		}

		public void OnValidate()
		{
			minMoveDistance = Mathf.Max(minMoveDistance, 0f);
			maxMovementIterations = Mathf.Max(maxMovementIterations, 1);
			maxSlideIterations = Mathf.Max(maxSlideIterations, 1);
			maxKiboIterations = Mathf.Max(maxKiboIterations, 1);
			maxDepenetrationIterations = Mathf.Max(maxDepenetrationIterations, 1);
		}
	}

	public enum EMovingPlatformType
	{
		Default,
		Elevator,
		AirShip
	}

	public struct MovingPlatform
	{
		public Rigidbody lastPlatform;

		public Rigidbody platform;

		public Vector3 position;

		public Vector3 localPosition;

		public Quaternion rotation;

		public Quaternion localRotation;

		public Vector3 platformVelocity;

		public EMovingPlatformType platformType;
	}

	public readonly struct State(Vector3 position, Quaternion rotation, Vector3 velocity, bool isConstrainedToGround, float unconstrainedTimer, bool hitGround, bool isWalkable, Vector3 groundNormal)
	{
		public Vector3 position { get; } = position;

		public Quaternion rotation { get; } = rotation;

		public Vector3 velocity { get; } = velocity;

		public bool isConstrainedToGround { get; } = isConstrainedToGround;

		public float unconstrainedTimer { get; } = unconstrainedTimer;

		public bool hitGround { get; } = hitGround;

		public bool isWalkable { get; } = isWalkable;

		public Vector3 groundNormal { get; } = groundNormal;
	}

	public delegate bool ColliderFilterCallback(Collider collider);

	public delegate CollisionBehavior CollisionBehaviorCallback(Collider collider);

	public delegate bool CollisionResponseCallback(Collider collider);

	public delegate RestrictMoveConstraint RestrictMoveBehaviorCallback(float deltaTime, Vector3 res, ref Vector3 tar);

	public delegate void CollidedEventHandler(ref CollisionResult collisionResult);

	public delegate void FoundGroundEventHandler(ref FindGroundResult foundGround);

	public enum ENavmeshCastMode
	{
		Auto,
		Disable,
		Force
	}

	private const float kKindaSmallNumber = 0.0001f;

	private const float kHemisphereLimit = 0.01f;

	private const int kMaxCollisionCount = 32;

	private const int kMaxOverlapCount = 32;

	private const float kSweepEdgeRejectDistance = 0.0015f;

	private const float kMinGroundDistance = 0.019f;

	private const float kMaxGroundDistance = 0.024f;

	private const float kAvgGroundDistance = 0.021499999f;

	private const float kMinWalkableSlopeLimit = 1f;

	private const float kMaxWalkableSlopeLimit = 0.017452f;

	private const float kPenetrationOffset = 0.00125f;

	private const float kContactOffset = 0.01f;

	private const float kSmallContactOffset = 0.001f;

	[Space(15f)]
	[Tooltip("Lod模式.")]
	[SerializeField]
	private EcMovementLod _cMovementLod;

	[Space(15f)]
	[Tooltip("允许约束角色，不允许沿锁定的轴运动.")]
	[SerializeField]
	private PlaneConstraint _planeConstraint;

	[Space(15f)]
	[SerializeField]
	[Tooltip("The root transform in the avatar.")]
	private Transform _rootTransform;

	[SerializeField]
	[Tooltip("root节点将被定位在相对foot节点的偏移.")]
	private Vector3 _rootTransformOffset = new Vector3(0f, 0f, 0f);

	[Space(15f)]
	[Tooltip("角色的胶囊碰撞体半径.")]
	[SerializeField]
	private float _radius;

	[Tooltip("角色的胶囊碰撞体高度")]
	[SerializeField]
	private float _height;

	[Space(15f)]
	[Tooltip("可步行表面的最大角度（以度为单位）")]
	[SerializeField]
	private float _slopeLimit;

	[Tooltip("有效台阶的最大高度（以米为单位） (up to Character's height).")]
	[SerializeField]
	private float _stepOffset;

	[Tooltip("如果角色的位置到边缘的水平距离比这个更近，允许角色停在表面的边缘.\n注意，如果角色在下面的可行走表面的stepOffset范围内，就不会掉下来.")]
	[SerializeField]
	private float _perchOffset;

	[Tooltip("When perching on a ledge, add this additional distance to stepOffset when determining how high above a walkable ground we can perch.\nNote that we still enforce stepOffset to start the step up, this just allows the Character to hang off the edge or step slightly higher off the ground.")]
	[SerializeField]
	private float _perchAdditionalHeight;

	[Space(15f)]
	[Tooltip("如果启用，具有 SlopeLimitBehavior 组件的碰撞器将能够覆盖这个坡度限制.")]
	[SerializeField]
	private bool _slopeLimitOverride;

	[Tooltip("启用后，将把头部碰撞当作角色使用平顶的形状来处理.")]
	[SerializeField]
	private bool _useFlatTop;

	[Tooltip("执行地面检查，就像角色使用的是一个有平底的形状一样.这避免了角色慢慢从悬崖边上滑下来的情况（因为它们的胶囊在边缘“平衡”）.")]
	[SerializeField]
	private bool _useFlatBaseForGroundChecks;

	[Space(15f)]
	[Tooltip("Character collision layers mask.")]
	[SerializeField]
	private LayerMask _collisionLayers = 1;

	[Tooltip("默认覆盖全局的 Physics.queriesHitTriggers，来指定查询（射线投射、球形投射、重叠测试等）是否命中触发器. 对于查询忽略触发器碰撞器，请使用 Ignore.")]
	[SerializeField]
	private QueryTriggerInteraction _triggerInteraction = QueryTriggerInteraction.Ignore;

	[Space(15f)]
	[Tooltip("用于检测角色和物理体积层得碰撞.")]
	[SerializeField]
	private LayerMask _physicsVolumeCollisionLayers = 1;

	[Tooltip("默认覆盖全局的 Physics.queriesHitTriggers，来指定查询（射线投射、球形投射、重叠测试等）是否命中触发器. 对于查询忽略触发器碰撞器，请使用 Ignore.")]
	[SerializeField]
	private QueryTriggerInteraction _physicsVolumeTriggerInteraction = QueryTriggerInteraction.Collide;

	[Tooltip("用来限制与单位产生滑动位移时的最大值")]
	[SerializeField]
	private float _slideMaxDisplacementWithUnit;

	[Tooltip("用来限制与非单位产生滑动位移时的最大值")]
	[SerializeField]
	private float _slideMaxDisplacementWithWall;

	[Space(15f)]
	[SerializeField]
	private Advanced _advanced;

	private Transform _transform;

	private Rigidbody _rigidbody;

	private CapsuleCollider _capsuleCollider;

	private bool _openPhysicsVolumeCollisionCheck;

	private bool _useCharacterCollision;

	private Vector3 _capsuleCenter;

	private Vector3 _capsuleTopCenter;

	private Vector3 _capsuleBottomCenter;

	private readonly HashSet<Rigidbody> _ignoredRigidbodies = new HashSet<Rigidbody>();

	private readonly HashSet<Collider> _ignoredColliders = new HashSet<Collider>();

	private readonly RaycastHit[] _hits = new RaycastHit[32];

	private readonly Collider[] _overlaps = new Collider[32];

	private readonly Collider[] _physicsVolumeOverlaps = new Collider[32];

	private int _preventPenetrationMask;

	private int _collisionCount;

	private readonly CollisionResult[] _collisionResults = new CollisionResult[32];

	[SerializeField]
	[HideInInspector]
	private float _minSlopeLimit;

	private int _currentMoveType;

	private bool _detectCollisions = true;

	private bool _isConstrainedToGround = true;

	private float _unconstrainedTimer;

	private Vector3 _constraintPlaneNormal;

	private Vector3 _characterUp;

	private Vector3 _transformedCapsuleCenter;

	private Vector3 _transformedCapsuleTopCenter;

	private Vector3 _transformedCapsuleBottomCenter;

	private Vector3 _velocity = Vector3.zero;

	private Vector3 _pendingForces;

	private Vector3 _pendingImpulses;

	private Vector3 _pendingLaunchVelocity;

	private bool _usePendingLaunchVelocity;

	private float _pushForceScale = 1f;

	private bool _hasLanded;

	private FindGroundResult _foundGround;

	private FindGroundResult _currentGround;

	private Rigidbody _parentPlatform;

	private MovingPlatform _movingPlatform;

	private bool _ignoredRigidbodyCollider;

	private bool _isNoEntityAndMoveItemAroundMe;

	private bool _needsOverlapResolution;

	private FindGroundResult _cachedGroundResult;

	private float _lastGroundCheckTime;

	private Vector3 _lastGroundCheckPosition;

	private bool _groundCacheValid;

	private float _cacheTime = 0.3f;

	private float _checkGroundDistance = 0.2f;

	private bool _noDistanceCheck;

	private Vector3 _transformWithCollierBottomOffset;

	private int m_entityid;

	public Quaternion targetRotation;

	private Vector3 m_updatedPosition = Vector3.zero;

	private Quaternion m_updatedRotation = Quaternion.identity;

	public Action<EntityHandle> BeforeFilterCollided;

	private bool _slideIteration;

	private bool _prevSlideIteration;

	private bool _startPenetratingCorrect;

	private bool findGroundThisFrame;

	[Header("Navmesh Cast")]
	public ENavmeshCastMode m_NavmeshCast;

	private TriangleMeshNode m_NavmeshCastNode;

	[SerializeField]
	[Readonly]
	private float3 m_NavmeshCastAnchor;

	private static float kStatusCheckDistance = 7f;

	private static float kNavmeshCharacterRadius = 0.3f;

	private const float kInitialPointQuerySkin = 0.02f;

	private const float kInitialPointMaxStepUp = 1.5f;

	private const float kInitialPointDownwardDepth = 2f;

	private const float kInitialPointWaterSurfaceTolerance = 0.05f;

	private const int kNearbyGeometrySampleCount = 32;

	private const int kInitialPointOverlapCapacity = 128;

	private const float kUnstuckSearchRadius = 10f;

	private Collider[] _initialPointOverlaps;

	private float maxGroundDistance = 5f;

	private bool ignoreNavMeshLimit;

	private Vector3 _navMeshPosition = Vector3.zero;

	private Vector3 _lastValidGroundPosition;

	private Vector3 _cachedGroundNormal = Vector3.up;

	private Vector3[] _positionHistory;

	private float[] _timeHistory;

	private int _historyIndex;

	private const int MAX_HISTORY_SIZE = 10;

	private Transform _npcPlatform;

	private Vector3 _npcLocalPos = Vector3.zero;

	private Vector3 _npcLocalRot = Vector3.forward;

	private bool _isInitialized;

	public bool isNoEntityAndMoveItemAroundMe
	{
		get
		{
			return _isNoEntityAndMoveItemAroundMe;
		}
		set
		{
			_isNoEntityAndMoveItemAroundMe = value;
		}
	}

	public bool useCharacterCollision
	{
		get
		{
			return _useCharacterCollision;
		}
		set
		{
			_useCharacterCollision = value;
		}
	}

	public int entityId
	{
		get
		{
			return m_entityid;
		}
		set
		{
			m_entityid = value;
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

	public EcMovementLod cMovementLod => _cMovementLod;

	public Rigidbody rigidbody
	{
		get
		{
			if (_rigidbody == null)
			{
				TryGetComponent<Rigidbody>(out _rigidbody);
			}
			return _rigidbody;
		}
	}

	public RigidbodyInterpolation interpolation
	{
		get
		{
			return rigidbody.interpolation;
		}
		set
		{
			rigidbody.interpolation = value;
		}
	}

	public Collider collider
	{
		get
		{
			if (_capsuleCollider == null)
			{
				_capsuleCollider = GetComponentInChildren<CapsuleCollider>();
			}
			return _capsuleCollider;
		}
	}

	public Transform rootTransform
	{
		get
		{
			return _rootTransform;
		}
		set
		{
			_rootTransform = value;
		}
	}

	public Vector3 rootTransformOffset
	{
		get
		{
			return _rootTransformOffset;
		}
		set
		{
			_rootTransformOffset = value;
		}
	}

	public Vector3 position
	{
		get
		{
			return GetPosition();
		}
		set
		{
			SetPosition(value);
		}
	}

	public Quaternion rotation
	{
		get
		{
			return GetRotation();
		}
		set
		{
			SetRotation(value);
		}
	}

	public Vector3 worldCenter => position + rotation * _capsuleCenter;

	public Vector3 updatedPosition
	{
		get
		{
			return m_updatedPosition;
		}
		private set
		{
			if (!IsFinite(value))
			{
				MJLog.LogError("CharacterMovement.updatedPosition set:{0} is not finite", value);
				return;
			}
			CharacterMovementRecord.DebugPosition("setupdatedPosition", transform, value);
			m_updatedPosition = value;
		}
	}

	public Quaternion updatedRotation
	{
		get
		{
			return m_updatedRotation;
		}
		private set
		{
			m_updatedRotation = value;
		}
	}

	public Vector3 velocity
	{
		get
		{
			return _velocity;
		}
		set
		{
			_velocity = (value.IsFastNaN() ? Vector3.zero : value);
		}
	}

	public Vector3 pendingLaunchVelocity
	{
		get
		{
			return _pendingLaunchVelocity;
		}
		set
		{
			_pendingLaunchVelocity = value;
		}
	}

	public bool usePendingLaunchVelocity
	{
		get
		{
			return _usePendingLaunchVelocity;
		}
		set
		{
			_usePendingLaunchVelocity = value;
		}
	}

	public float minMoveDistance
	{
		get
		{
			return _advanced.minMoveDistance;
		}
		set
		{
			_advanced.minMoveDistance = value;
		}
	}

	public int maxDepenetrationIterations
	{
		get
		{
			return _advanced.maxDepenetrationIterations;
		}
		set
		{
			_advanced.maxDepenetrationIterations = value;
		}
	}

	public float speed => velocity.magnitude;

	public float forwardSpeed => velocity.dot(transform.forward);

	public float sidewaysSpeed => velocity.dot(transform.right);

	public float radius
	{
		get
		{
			return _radius;
		}
		set
		{
			SetDimensions(value, _height);
		}
	}

	public float height
	{
		get
		{
			return _height;
		}
		set
		{
			SetDimensions(_radius, value);
		}
	}

	public float slopeLimit
	{
		get
		{
			return _slopeLimit;
		}
		set
		{
			_slopeLimit = Mathf.Clamp(value, 0f, 89f);
			_minSlopeLimit = Mathf.Cos((_slopeLimit + 0.01f) * (MathF.PI / 180f));
		}
	}

	public float stepOffset
	{
		get
		{
			return _stepOffset;
		}
		set
		{
			_stepOffset = Mathf.Max(0f, value);
		}
	}

	public float perchOffset
	{
		get
		{
			return _perchOffset;
		}
		set
		{
			_perchOffset = value;
		}
	}

	public float slideMaxDisplacementWithUnit
	{
		get
		{
			return _slideMaxDisplacementWithUnit;
		}
		set
		{
			_slideMaxDisplacementWithUnit = value;
		}
	}

	public float slideMaxDisplacementWithWall
	{
		get
		{
			return _slideMaxDisplacementWithWall;
		}
		set
		{
			_slideMaxDisplacementWithWall = value;
		}
	}

	public float perchAdditionalHeight
	{
		get
		{
			return _perchAdditionalHeight;
		}
		set
		{
			_perchAdditionalHeight = Mathf.Max(0f, value);
		}
	}

	public bool slopeLimitOverride
	{
		get
		{
			return _slopeLimitOverride;
		}
		set
		{
			_slopeLimitOverride = value;
		}
	}

	public bool useFlatTop
	{
		get
		{
			return _useFlatTop;
		}
		set
		{
			_useFlatTop = value;
		}
	}

	public bool useFlatBaseForGroundChecks
	{
		get
		{
			return _useFlatBaseForGroundChecks;
		}
		set
		{
			_useFlatBaseForGroundChecks = value;
		}
	}

	public LayerMask collisionLayers
	{
		get
		{
			return _collisionLayers;
		}
		set
		{
			CharacterMovementRecord.DebugPosition("LayerMaskSet", transform, value);
			_collisionLayers = value;
		}
	}

	public LayerMask physicsVolumeCollisionLayers
	{
		get
		{
			return _physicsVolumeCollisionLayers;
		}
		set
		{
			_physicsVolumeCollisionLayers = value;
		}
	}

	public bool openPhysicsVolumeCollisionCheck
	{
		get
		{
			return _openPhysicsVolumeCollisionCheck;
		}
		set
		{
			_openPhysicsVolumeCollisionCheck = value;
		}
	}

	public QueryTriggerInteraction triggerInteraction
	{
		get
		{
			return _triggerInteraction;
		}
		set
		{
			_triggerInteraction = value;
		}
	}

	public bool detectCollisions
	{
		get
		{
			return _detectCollisions;
		}
		set
		{
			_detectCollisions = value;
			if ((bool)_capsuleCollider)
			{
				_capsuleCollider.enabled = _detectCollisions;
			}
		}
	}

	public int currentMoveType
	{
		get
		{
			return _currentMoveType;
		}
		set
		{
			_currentMoveType = value;
		}
	}

	public CollisionFlags collisionFlags { get; private set; }

	public bool isConstrainedToPlane => _planeConstraint != PlaneConstraint.None;

	public bool constrainToGround
	{
		get
		{
			return isConstrainedToGround;
		}
		set
		{
			_isConstrainedToGround = value;
		}
	}

	public bool isConstrainedToGround
	{
		get
		{
			if (_isConstrainedToGround)
			{
				return _unconstrainedTimer == 0f;
			}
			return false;
		}
	}

	public bool OPEN_3C_SMART { get; set; }

	public bool wasOnGround { get; private set; }

	public bool isOnGround => _currentGround.hitGround;

	public bool wasOnWalkableGround { get; private set; }

	public bool isOnWalkableGround => _currentGround.isWalkableGround;

	public bool wasGrounded { get; private set; }

	public bool isGrounded
	{
		get
		{
			if (isOnWalkableGround)
			{
				return isConstrainedToGround;
			}
			return false;
		}
	}

	public float groundDistance => _currentGround.groundDistance;

	public Vector3 groundPoint => _currentGround.point;

	public Vector3 groundNormal => _currentGround.normal;

	public Vector3 groundSurfaceNormal => _currentGround.surfaceNormal;

	public Collider groundCollider => _currentGround.collider;

	public Transform groundTransform => _currentGround.transform;

	public Rigidbody groundRigidbody => _currentGround.rigidbody;

	public FindGroundResult currentGround => _currentGround;

	public MovingPlatform movingPlatform => _movingPlatform;

	public Vector3 landedVelocity { get; private set; }

	public bool fastPlatformMove { get; set; }

	public bool impartPlatformMovement
	{
		get
		{
			return _advanced.impartPlatformMovement;
		}
		set
		{
			_advanced.impartPlatformMovement = value;
		}
	}

	public bool impartPlatformRotation
	{
		get
		{
			return _advanced.impartPlatformRotation;
		}
		set
		{
			_advanced.impartPlatformRotation = value;
		}
	}

	public bool impartPlatformVelocity
	{
		get
		{
			return _advanced.impartPlatformVelocity;
		}
		set
		{
			_advanced.impartPlatformVelocity = value;
		}
	}

	public bool enablePhysicsInteraction
	{
		get
		{
			return _advanced.enablePhysicsInteraction;
		}
		set
		{
			_advanced.enablePhysicsInteraction = value;
		}
	}

	public bool physicsInteractionAffectsCharacters
	{
		get
		{
			return _advanced.allowPushCharacters;
		}
		set
		{
			_advanced.allowPushCharacters = value;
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
		}
	}

	public bool kiboMoveOpen
	{
		get
		{
			return _advanced.kiboMoveOpen;
		}
		set
		{
			_advanced.kiboMoveOpen = value;
		}
	}

	public ColliderFilterCallback colliderFilterCallback { get; set; }

	public CollisionBehaviorCallback collisionBehaviorCallback { get; set; }

	public CollisionResponseCallback collisionResponseCallback { get; set; }

	public RestrictMoveBehaviorCallback restrictMoveStartBehaviorCallback { get; set; }

	public RestrictMoveBehaviorCallback restrictMoveEndBehaviorCallback { get; set; }

	public RestrictMoveBehaviorCallback restrictNPCMoveEndBehaviorCallback { get; set; }

	public bool slideIteration => _slideIteration;

	public bool startPenetratingCorrect
	{
		get
		{
			return _startPenetratingCorrect;
		}
		set
		{
			_startPenetratingCorrect = value;
		}
	}

	private bool m_NavmeshCastValid => m_NavmeshCastNode != null;

	public bool enableGroundCheck { get; set; } = true;

	private bool enableAsyncGroundCheck => Macro.OPEN_NPC_OPTIMIZATION;

	private float capsuleRadius => _radius;

	private float capsuleHeight => _height;

	public bool IsIgnoringNavMeshLimit => ignoreNavMeshLimit;

	public event CollidedEventHandler Collided;

	public event FoundGroundEventHandler FoundGround;

	private void OnCollided()
	{
		if (Collided != null)
		{
			for (int i = 0; i < _collisionCount; i++)
			{
				Collided(ref _collisionResults[i]);
			}
		}
	}

	private void OnFoundGround()
	{
		FoundGround?.Invoke(ref _currentGround);
	}

	private Vector3 FindOpposingNormal(Vector3 sweepDirDenorm, ref RaycastHit inHit)
	{
		Vector3 normal = inHit.normal;
		Vector3 origin = inHit.point - sweepDirDenorm;
		float distance = sweepDirDenorm.magnitude * 2f;
		Vector3 direction = sweepDirDenorm / sweepDirDenorm.magnitude;
		if (Raycast(origin, direction, distance, _collisionLayers, out var hitResult, 0.0042499998f))
		{
			normal = hitResult.normal;
		}
		return normal;
	}

	private static Vector3 FindBoxOpposingNormal(Vector3 sweepDirDenorm, ref RaycastHit inHit)
	{
		Transform transform = inHit.transform;
		Vector3 vector = transform.InverseTransformDirection(inHit.normal);
		Vector3 vector2 = transform.InverseTransformDirection(sweepDirDenorm);
		Vector3 direction = vector;
		float num = float.MaxValue;
		for (int i = 0; i < 3; i++)
		{
			if (vector.get_Item(i) > 0.0001f)
			{
				float num2 = vector2.get_Item(i);
				if (num2 < num)
				{
					num = num2;
					direction = Vector3.zero;
					direction.set_Item(i, 1f);
				}
			}
			else if (vector.get_Item(i) < -0.0001f)
			{
				float num3 = 0f - vector2.get_Item(i);
				if (num3 < num)
				{
					num = num3;
					direction = Vector3.zero;
					direction.set_Item(i, -1f);
				}
			}
		}
		return transform.TransformDirection(direction);
	}

	private static Vector3 FindBoxOpposingNormal(Vector3 displacement, Vector3 hitNormal, Transform hitTransform)
	{
		Vector3 vector = hitTransform.InverseTransformDirection(hitNormal);
		Vector3 vector2 = hitTransform.InverseTransformDirection(displacement);
		Vector3 direction = vector;
		float num = float.MaxValue;
		for (int i = 0; i < 3; i++)
		{
			if (vector.get_Item(i) > 0.0001f)
			{
				float num2 = vector2.get_Item(i);
				if (num2 < num)
				{
					num = num2;
					direction = Vector3.zero;
					direction.set_Item(i, 1f);
				}
			}
			else if (vector.get_Item(i) < -0.0001f)
			{
				float num3 = 0f - vector2.get_Item(i);
				if (num3 < num)
				{
					num = num3;
					direction = Vector3.zero;
					direction.set_Item(i, -1f);
				}
			}
		}
		return hitTransform.TransformDirection(direction);
	}

	private static Vector3 FindTerrainOpposingNormal(ref RaycastHit inHit)
	{
		TerrainCollider terrainCollider = inHit.collider as TerrainCollider;
		if ((bool)terrainCollider)
		{
			Vector3 vector = terrainCollider.transform.InverseTransformPoint(inHit.point);
			TerrainData terrainData = terrainCollider.terrainData;
			return terrainData.GetInterpolatedNormal(vector.x / terrainData.size.x, vector.z / terrainData.size.z);
		}
		return inHit.normal;
	}

	private Vector3 FindGeomOpposingNormal(Vector3 sweepDirDenorm, ref RaycastHit inHit)
	{
		try
		{
			if (inHit.collider is SphereCollider || inHit.collider is CapsuleCollider)
			{
				return inHit.normal;
			}
			if (inHit.collider is BoxCollider)
			{
				return FindBoxOpposingNormal(sweepDirDenorm, ref inHit);
			}
			if (inHit.collider is MeshCollider { convex: false })
			{
				return FindOpposingNormal(sweepDirDenorm, ref inHit);
			}
			if (inHit.collider is MeshCollider { convex: not false })
			{
				return FindOpposingNormal(sweepDirDenorm, ref inHit);
			}
			if (inHit.collider is TerrainCollider)
			{
				return FindTerrainOpposingNormal(ref inHit);
			}
			return inHit.normal;
		}
		finally
		{
		}
	}

	public static bool IsFinite(float value)
	{
		if (!float.IsNaN(value))
		{
			return !float.IsInfinity(value);
		}
		return false;
	}

	public static bool IsFinite(Vector3 value)
	{
		if (IsFinite(value.x) && IsFinite(value.y))
		{
			return IsFinite(value.z);
		}
		return false;
	}

	private static Vector3 ApplyVelocityBraking(Vector3 currentVelocity, float friction, float deceleration, float deltaTime)
	{
		bool flag = friction == 0f;
		bool flag2 = deceleration == 0f;
		if (flag & flag2)
		{
			return currentVelocity;
		}
		Vector3 rhs = currentVelocity;
		Vector3 vector = (flag2 ? Vector3.zero : ((0f - deceleration) * currentVelocity.normalized));
		currentVelocity += ((0f - friction) * currentVelocity + vector) * deltaTime;
		if (Vector3.Dot(currentVelocity, rhs) <= 0f)
		{
			return Vector3.zero;
		}
		float sqrMagnitude = currentVelocity.sqrMagnitude;
		if (sqrMagnitude <= 1E-05f || (!flag2 && sqrMagnitude <= 0.01f))
		{
			return Vector3.zero;
		}
		return currentVelocity;
	}

	private static float ComputeAnalogInputModifier(Vector3 desiredVelocity, float maxSpeed)
	{
		if (maxSpeed > 0f && desiredVelocity.sqrMagnitude > 0f)
		{
			return Mathf.Clamp01(desiredVelocity.magnitude / maxSpeed);
		}
		return 0f;
	}

	private static Vector3 CalcVelocity(Vector3 currentVelocity, Vector3 desiredVelocity, float maxSpeed, float acceleration, float deceleration, float friction, float brakingFriction, float deltaTime)
	{
		float magnitude = desiredVelocity.magnitude;
		Vector3 vector = ((magnitude > 0f) ? (desiredVelocity / magnitude) : Vector3.zero);
		float num = ComputeAnalogInputModifier(desiredVelocity, maxSpeed);
		Vector3 vector2 = acceleration * num * vector;
		float num2 = Mathf.Max(0f, maxSpeed * num);
		bool flag = vector2.isZero();
		bool flag2 = currentVelocity.isExceeding(num2);
		if (flag | flag2)
		{
			Vector3 rhs = currentVelocity;
			currentVelocity = ApplyVelocityBraking(currentVelocity, brakingFriction, deceleration, deltaTime);
			if (flag2 && currentVelocity.sqrMagnitude < num2.square() && Vector3.Dot(vector2, rhs) > 0f)
			{
				currentVelocity = rhs.normalized * num2;
			}
		}
		else
		{
			currentVelocity -= (currentVelocity - vector * currentVelocity.magnitude) * Mathf.Min(friction * deltaTime, 1f);
		}
		if (!flag)
		{
			float maxLength = (currentVelocity.isExceeding(num2) ? currentVelocity.magnitude : num2);
			currentVelocity += vector2 * deltaTime;
			currentVelocity = currentVelocity.clampedTo(maxLength);
		}
		return currentVelocity;
	}

	private static Vector3 GetRigidbodyVelocity(Rigidbody rigidbody, Vector3 worldPoint)
	{
		if (rigidbody == null)
		{
			return Vector3.zero;
		}
		if (!rigidbody.TryGetComponent<CharacterMovement>(out var component))
		{
			return rigidbody.GetPointVelocity(worldPoint);
		}
		return component.velocity;
	}

	private static bool IsNotSlide(CollisionBehavior behaviorFlags)
	{
		return (behaviorFlags & CollisionBehavior.CanNotSlide) != 0;
	}

	private static bool IsWalkable(CollisionBehavior behaviorFlags)
	{
		return (behaviorFlags & CollisionBehavior.Walkable) != 0;
	}

	private static bool IsNotWalkable(CollisionBehavior behaviorFlags)
	{
		return (behaviorFlags & CollisionBehavior.NotWalkable) != 0;
	}

	private static bool CanPerchOn(CollisionBehavior behaviorFlags)
	{
		return (behaviorFlags & CollisionBehavior.CanPerchOn) != 0;
	}

	private static bool CanNotPerchOn(CollisionBehavior behaviorFlags)
	{
		return (behaviorFlags & CollisionBehavior.CanNotPerchOn) != 0;
	}

	private static bool CanStepOn(CollisionBehavior behaviorFlags)
	{
		return (behaviorFlags & CollisionBehavior.CanStepOn) != 0;
	}

	private static bool CanNotStepOn(CollisionBehavior behaviorFlags)
	{
		return (behaviorFlags & CollisionBehavior.CanNotStepOn) != 0;
	}

	private static bool CanRideOn(CollisionBehavior behaviorFlags)
	{
		return (behaviorFlags & CollisionBehavior.CanRideOn) != 0;
	}

	private static bool CanNotRideOn(CollisionBehavior behaviorFlags)
	{
		return (behaviorFlags & CollisionBehavior.CanNotRideOn) != 0;
	}

	private static void MakeCapsule(float radius, float height, Vector3 offset, out Vector3 center, out Vector3 bottomCenter, out Vector3 topCenter)
	{
		radius = Mathf.Max(radius, 0f);
		height = Mathf.Max(height, radius * 2f);
		center = height * 0.5f * Vector3.up + offset;
		float num = height - radius * 2f;
		bottomCenter = center - num * 0.5f * Vector3.up;
		topCenter = center + num * 0.5f * Vector3.up;
	}

	public void SetDimensions(float characterRadius, float characterHeight)
	{
		_radius = Mathf.Max(characterRadius, 0f);
		_height = Mathf.Max(characterHeight, characterRadius * 2f);
		if (_capsuleCollider == null)
		{
			_capsuleCollider = GetComponentInChildren<CapsuleCollider>();
		}
		if (!(_capsuleCollider == null))
		{
			Vector3 lossyScale = _capsuleCollider.transform.lossyScale;
			if (!useCharacterCollision)
			{
				_radius = _capsuleCollider.radius * lossyScale.x;
				_height = _capsuleCollider.height * lossyScale.y;
			}
			_rootTransformOffset.x = _capsuleCollider.center.x * lossyScale.x;
			_rootTransformOffset.z = _capsuleCollider.center.z * lossyScale.z;
			MakeCapsule(_radius, _height, _rootTransformOffset, out _capsuleCenter, out _capsuleBottomCenter, out _capsuleTopCenter);
			if (useCharacterCollision)
			{
				_capsuleCollider.radius = _radius;
				_capsuleCollider.height = _height;
				_capsuleCollider.center = _capsuleCenter;
			}
			RefreshTransformWithCollierBottomOffset();
		}
	}

	public int OverlapCapsuleNonAlloc(Vector3 offset, Collider[] overlaps, LayerMask layerMask)
	{
		Vector3 point = updatedPosition + _transformedCapsuleTopCenter + offset;
		return Physics.OverlapCapsuleNonAlloc(updatedPosition + _transformedCapsuleBottomCenter + offset, point, _radius, overlaps, layerMask, QueryTriggerInteraction.Ignore);
	}

	public int RaycastCapsuleNonAlloc(Vector3 offset, RaycastHit[] overlaps, LayerMask layerMask, float maxDistance, float radius)
	{
		Vector3 point = updatedPosition + _transformedCapsuleTopCenter;
		Vector3 point2 = updatedPosition + _transformedCapsuleBottomCenter;
		float num = _radius - radius;
		return Physics.CapsuleCastNonAlloc(point2, point, num, offset.normalized, overlaps, maxDistance, layerMask, QueryTriggerInteraction.Ignore);
	}

	public void ResetDimensions()
	{
		SetDimensions(_radius, _height);
	}

	public void SetHeight(float characterHeight)
	{
		_height = Mathf.Max(characterHeight, _radius * 2f);
		MakeCapsule(_radius, _height, _rootTransformOffset, out _capsuleCenter, out _capsuleBottomCenter, out _capsuleTopCenter);
		if (_capsuleCollider == null)
		{
			_capsuleCollider = GetComponentInChildren<CapsuleCollider>();
		}
		if ((bool)_capsuleCollider)
		{
			_capsuleCollider.height = _height;
			_capsuleCollider.center = _capsuleCenter;
		}
	}

	private void CacheComponents()
	{
		TryGetComponent<Transform>(out _transform);
		if (TryGetComponent<Rigidbody>(out _rigidbody))
		{
			_rigidbody.drag = 0f;
			_rigidbody.angularDrag = 0f;
			_rigidbody.useGravity = false;
			_rigidbody.isKinematic = true;
		}
		_capsuleCollider = GetComponentInChildren<CapsuleCollider>();
	}

	public void SetPlaneConstraint(PlaneConstraint constrainAxis, Vector3 planeNormal)
	{
		_planeConstraint = constrainAxis;
		switch (_planeConstraint)
		{
		case PlaneConstraint.None:
			_constraintPlaneNormal = Vector3.zero;
			if ((bool)_rigidbody)
			{
				_rigidbody.constraints = RigidbodyConstraints.None;
			}
			break;
		case PlaneConstraint.ConstrainXAxis:
			_constraintPlaneNormal = Vector3.right;
			if ((bool)_rigidbody)
			{
				_rigidbody.constraints = RigidbodyConstraints.FreezePositionX;
			}
			break;
		case PlaneConstraint.ConstrainYAxis:
			_constraintPlaneNormal = Vector3.up;
			if ((bool)_rigidbody)
			{
				_rigidbody.constraints = RigidbodyConstraints.FreezePositionY;
			}
			break;
		case PlaneConstraint.ConstrainZAxis:
			_constraintPlaneNormal = Vector3.forward;
			if ((bool)_rigidbody)
			{
				_rigidbody.constraints = RigidbodyConstraints.FreezePositionZ;
			}
			break;
		case PlaneConstraint.Custom:
			_constraintPlaneNormal = planeNormal;
			if ((bool)_rigidbody)
			{
				_rigidbody.constraints = RigidbodyConstraints.None;
			}
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public Vector3 ConstrainDirectionToPlane(Vector3 direction)
	{
		return ConstrainVectorToPlane(direction).normalized;
	}

	public Vector3 ConstrainVectorToPlane(Vector3 vector)
	{
		if (!isConstrainedToPlane)
		{
			return vector;
		}
		return vector.projectedOnPlane(_constraintPlaneNormal);
	}

	private void ResetCollisionFlags()
	{
		collisionFlags = CollisionFlags.None;
	}

	private void UpdateCollisionFlags(HitLocation hitLocation)
	{
		collisionFlags |= (CollisionFlags)hitLocation;
	}

	private HitLocation ComputeHitLocation(Vector3 inNormal)
	{
		float num = inNormal.dot(_characterUp);
		if (num > 0.01f)
		{
			return HitLocation.Below;
		}
		if (!(num < -0.01f))
		{
			return HitLocation.Sides;
		}
		return HitLocation.Above;
	}

	private bool IsWalkable(Collider inCollider, Vector3 inNormal)
	{
		if (ComputeHitLocation(inNormal) != HitLocation.Below)
		{
			return false;
		}
		if (collisionBehaviorCallback != null)
		{
			CollisionBehavior behaviorFlags = collisionBehaviorCallback(inCollider);
			if (IsWalkable(behaviorFlags))
			{
				return Vector3.Dot(inNormal, _characterUp) > 0.017452f;
			}
			if (IsNotWalkable(behaviorFlags))
			{
				return Vector3.Dot(inNormal, _characterUp) > 1f;
			}
		}
		float num = _minSlopeLimit;
		if (_slopeLimitOverride && inCollider.TryGetComponent<SlopeLimitBehavior>(out var component))
		{
			switch (component.walkableSlopeBehaviour)
			{
			case SlopeBehaviour.Walkable:
				num = 0.017452f;
				break;
			case SlopeBehaviour.NotWalkable:
				num = 1f;
				break;
			case SlopeBehaviour.Override:
				num = component.slopeLimitCos;
				break;
			}
		}
		return Vector3.Dot(inNormal, _characterUp) > num;
	}

	public bool CheckSlopeLimit(float slopeLimit)
	{
		float num = Mathf.Cos((slopeLimit + 0.01f) * (MathF.PI / 180f));
		return Vector3.Dot(groundNormal, _characterUp) <= num;
	}

	public float CalculateSlopAngle()
	{
		return Vector3.Angle(groundNormal, _characterUp);
	}

	private Vector3 ComputeBlockingNormal(Vector3 inNormal, bool isWalkable)
	{
		if ((isGrounded || _hasLanded) && !isWalkable)
		{
			if (ComputeHitLocation(inNormal) == HitLocation.Above)
			{
				return inNormal;
			}
			Vector3 vector = (_hasLanded ? _foundGround.normal : _currentGround.normal).perpendicularTo(inNormal).perpendicularTo(_characterUp);
			if (Vector3.Dot(vector, inNormal) < 0f)
			{
				vector = -vector;
			}
			if (!vector.isZero())
			{
				inNormal = vector;
			}
			return inNormal;
		}
		return inNormal;
	}

	public bool ShouldFilter(Collider otherCollider)
	{
		if (otherCollider == _capsuleCollider)
		{
			return true;
		}
		Rigidbody attachedRigidbody = otherCollider.attachedRigidbody;
		if (attachedRigidbody == _rigidbody)
		{
			return true;
		}
		if (_ignoredColliders.Contains(otherCollider))
		{
			return true;
		}
		if ((bool)attachedRigidbody)
		{
			if (_ignoredRigidbodyCollider && otherCollider.gameObject.layer != 7)
			{
				return true;
			}
			if (_ignoredRigidbodies.Contains(attachedRigidbody))
			{
				return true;
			}
		}
		if (colliderFilterCallback != null)
		{
			return colliderFilterCallback(otherCollider);
		}
		return false;
	}

	public void CapsuleIgnoreCollision(Collider otherCollider, bool ignore = true)
	{
		if (!(otherCollider == null))
		{
			Physics.IgnoreCollision(_capsuleCollider, otherCollider, ignore);
		}
	}

	public void IgnoreCollision(Collider otherCollider, bool ignore = true)
	{
		if (!(otherCollider == null))
		{
			if (ignore)
			{
				_ignoredColliders.Add(otherCollider);
			}
			else
			{
				_ignoredColliders.Remove(otherCollider);
			}
		}
	}

	public void IgnoreCollision(Rigidbody otherRigidbody, bool ignore = true)
	{
		if (!(otherRigidbody == null))
		{
			if (ignore)
			{
				_ignoredRigidbodies.Add(otherRigidbody);
			}
			else
			{
				_ignoredRigidbodies.Remove(otherRigidbody);
			}
		}
	}

	private void ClearCollisionResults()
	{
		_collisionCount = 0;
	}

	private void AddCollisionResult(ref CollisionResult collisionResult)
	{
		UpdateCollisionFlags(collisionResult.hitLocation);
		if ((bool)collisionResult.rigidbody)
		{
			if (collisionResult.rigidbody == _movingPlatform.platform)
			{
				return;
			}
			for (int i = 0; i < _collisionCount; i++)
			{
				if (collisionResult.rigidbody == _collisionResults[i].rigidbody)
				{
					return;
				}
			}
		}
		if (_collisionCount < 32)
		{
			_collisionResults[_collisionCount++] = collisionResult;
		}
	}

	public int GetCollisionCount()
	{
		return _collisionCount;
	}

	public CollisionResult GetCollisionResult(int index)
	{
		return _collisionResults[index];
	}

	private bool ComputeInflatedMTD(Vector3 characterPosition, Quaternion characterRotation, float mtdInflation, Collider hitCollider, Transform hitTransform, out Vector3 mtdDirection, out float mtdDistance)
	{
		mtdDirection = Vector3.zero;
		mtdDistance = 0f;
		float num = _capsuleCollider.radius;
		float num2 = _capsuleCollider.height;
		_capsuleCollider.radius = num + mtdInflation * 1f;
		_capsuleCollider.height = num2 + mtdInflation * 2f;
		bool flag = Physics.ComputePenetration(_capsuleCollider, characterPosition, characterRotation, hitCollider, hitTransform.position, hitTransform.rotation, out var direction, out var distance);
		if (flag && IsFinite(direction))
		{
			mtdDirection = direction;
			mtdDistance = Mathf.Max(Mathf.Abs(distance) - mtdInflation, 0f) + 0.0001f;
		}
		_capsuleCollider.radius = num;
		_capsuleCollider.height = num2;
		return flag;
	}

	private bool ComputeMTD(Vector3 characterPosition, Quaternion characterRotation, Collider hitCollider, Transform hitTransform, out Vector3 mtdDirection, out float mtdDistance)
	{
		try
		{
			if (_cMovementLod == EcMovementLod.HighLevel)
			{
				if (ComputeInflatedMTD(characterPosition, characterRotation, 0.0025f, hitCollider, hitTransform, out mtdDirection, out mtdDistance) || ComputeInflatedMTD(characterPosition, characterRotation, 0.0175f, hitCollider, hitTransform, out mtdDirection, out mtdDistance))
				{
					return true;
				}
			}
			else if (ComputeInflatedMTD(characterPosition, characterRotation, 0.0025f, hitCollider, hitTransform, out mtdDirection, out mtdDistance))
			{
				return true;
			}
			return false;
		}
		finally
		{
		}
	}

	private void ResolveOverlaps(DepenetrationBehavior depenetrationBehavior = DepenetrationBehavior.IgnoreNone)
	{
		if (!detectCollisions)
		{
			return;
		}
		bool flag = (depenetrationBehavior & DepenetrationBehavior.IgnoreStatic) != 0;
		bool flag2 = (depenetrationBehavior & DepenetrationBehavior.IgnoreDynamic) != 0;
		bool flag3 = (depenetrationBehavior & DepenetrationBehavior.IgnoreKinematic) != 0;
		for (int i = 0; i < _advanced.maxDepenetrationIterations; i++)
		{
			Vector3 point = updatedPosition + _transformedCapsuleTopCenter;
			int num = Physics.OverlapCapsuleNonAlloc(updatedPosition + _transformedCapsuleBottomCenter + 0.01f * Vector3.up, point, _radius, _overlaps, _collisionLayers, triggerInteraction);
			if (num == 0)
			{
				break;
			}
			for (int j = 0; j < num; j++)
			{
				Collider collider = _overlaps[j];
				if (!ShouldFilter(collider) && collider.attachedRigidbody == null)
				{
					flag3 = true;
					flag2 = true;
					break;
				}
			}
			for (int k = 0; k < num; k++)
			{
				Collider collider2 = _overlaps[k];
				if (ShouldFilter(collider2))
				{
					continue;
				}
				Rigidbody attachedRigidbody = collider2.attachedRigidbody;
				if (flag && attachedRigidbody == null)
				{
					continue;
				}
				if ((bool)attachedRigidbody)
				{
					bool isKinematic = attachedRigidbody.isKinematic;
					if ((flag3 & isKinematic) || (flag2 && !isKinematic))
					{
						continue;
					}
				}
				if (!ComputeMTD(updatedPosition, updatedRotation, collider2, collider2.transform, out var mtdDirection, out var mtdDistance))
				{
					continue;
				}
				mtdDirection = ConstrainDirectionToPlane(mtdDirection);
				HitLocation hitLocation = ComputeHitLocation(mtdDirection);
				bool isWalkable = IsWalkable(collider2, mtdDirection);
				Vector3 vector = ComputeBlockingNormal(mtdDirection, isWalkable);
				Vector3 vector2 = vector * (mtdDistance + 0.00125f);
				if (!kiboMoveOpen || !(attachedRigidbody != null) || hitLocation == HitLocation.Below)
				{
					if ((bool)attachedRigidbody)
					{
						vector2.y = Mathf.Max(vector2.y, 0f);
					}
					updatedPosition += vector2;
					CharacterMovementRecord.DebugPosition("ResolveOverlaps", transform, updatedPosition, collider2);
				}
				if (_collisionCount < 32)
				{
					Vector3 vector3 = hitLocation switch
					{
						HitLocation.Above => updatedPosition + _transformedCapsuleTopCenter - mtdDirection * _radius, 
						HitLocation.Below => updatedPosition + _transformedCapsuleBottomCenter - mtdDirection * _radius, 
						_ => updatedPosition + _transformedCapsuleCenter - mtdDirection * _radius, 
					};
					CollisionResult collisionResult = new CollisionResult
					{
						startPenetrating = true,
						hitLocation = hitLocation,
						isWalkable = isWalkable,
						position = updatedPosition,
						velocity = velocity,
						otherVelocity = GetRigidbodyVelocity(attachedRigidbody, vector3),
						point = vector3,
						normal = vector,
						surfaceNormal = vector,
						collider = collider2
					};
					AddCollisionResult(ref collisionResult);
				}
			}
		}
	}

	public int OverlapTest(Vector3 characterPosition, Quaternion characterRotation, float testRadius, float testHeight, int layerMask, Collider[] results, QueryTriggerInteraction queryTriggerInteraction)
	{
		try
		{
			MakeCapsule(testRadius, testHeight, _rootTransformOffset, out var _, out var bottomCenter, out var topCenter);
			Vector3 point = characterPosition + characterRotation * topCenter;
			int num = Physics.OverlapCapsuleNonAlloc(characterPosition + characterRotation * bottomCenter, point, testRadius, results, layerMask, queryTriggerInteraction);
			if (num == 0)
			{
				return 0;
			}
			int num2 = num;
			for (int i = 0; i < num2; i++)
			{
				Collider otherCollider = results[i];
				if (ShouldFilter(otherCollider))
				{
					if (i < --num2)
					{
						results[i] = results[num2];
					}
					i--;
				}
			}
			return num2;
		}
		finally
		{
		}
	}

	public Collider[] OverlapTest(Vector3 characterPosition, Quaternion characterRotation, float testRadius, float testHeight, int layerMask, QueryTriggerInteraction queryTriggerInteraction, out int overlapCount)
	{
		overlapCount = OverlapTest(characterPosition, characterRotation, testRadius, testHeight, layerMask, _overlaps, queryTriggerInteraction);
		return _overlaps;
	}

	public bool CheckHeight(float testHeight)
	{
		IgnoreCollision(_movingPlatform.platform);
		int num = OverlapTest(position, rotation, radius, testHeight, collisionLayers, _overlaps, triggerInteraction);
		IgnoreCollision(_movingPlatform.platform, ignore: false);
		return num > 0;
	}

	public bool IsWithinEdgeTolerance(Vector3 characterPosition, Vector3 inPoint, float testRadius)
	{
		characterPosition += updatedRotation * _rootTransformOffset;
		float sqrMagnitude = (inPoint - characterPosition).projectedOnPlane(_characterUp).sqrMagnitude;
		float num = Mathf.Max(0.0016f, testRadius - 0.0015f);
		return sqrMagnitude < num * num;
	}

	private bool ShouldCheckForValidLandingSpot(ref CollisionResult inCollision)
	{
		if (inCollision.hitLocation == HitLocation.Below && inCollision.normal != inCollision.surfaceNormal && IsWithinEdgeTolerance(updatedPosition, inCollision.point, _radius))
		{
			return true;
		}
		return false;
	}

	private bool IsValidLandingSpot(Vector3 characterPosition, ref CollisionResult inCollision)
	{
		try
		{
			if (!inCollision.isWalkable)
			{
				return false;
			}
			if (inCollision.hitLocation != HitLocation.Below)
			{
				return false;
			}
			if (!IsWithinEdgeTolerance(characterPosition, inCollision.point, _radius))
			{
				inCollision.isWalkable = false;
				return false;
			}
			FindGround(characterPosition, out var outGroundResult);
			inCollision.isWalkable = outGroundResult.isWalkableGround;
			if (inCollision.isWalkable)
			{
				_foundGround = outGroundResult;
				return true;
			}
		}
		finally
		{
		}
		return false;
	}

	public bool Raycast(Vector3 origin, Vector3 direction, float distance, int layerMask, out RaycastHit hitResult, float thickness = 0f)
	{
		hitResult = default;
		int num = ((thickness == 0f) ? Physics.RaycastNonAlloc(origin, direction, _hits, distance, layerMask, triggerInteraction) : Physics.SphereCastNonAlloc(origin - direction * thickness, thickness, direction, _hits, distance, layerMask, triggerInteraction));
		if (num == 0)
		{
			return false;
		}
		float num2 = float.PositiveInfinity;
		int num3 = -1;
		for (int i = 0; i < num; i++)
		{
			ref RaycastHit reference = ref _hits[i];
			if (!(reference.distance <= 0f) && !ShouldFilter(reference.collider) && reference.distance < num2)
			{
				num2 = reference.distance;
				num3 = i;
			}
		}
		if (num3 != -1)
		{
			hitResult = _hits[num3];
			return true;
		}
		return false;
	}

	private bool CapsuleCast(Vector3 characterPosition, float castRadius, Vector3 castDirection, float castDistance, int layerMask, out RaycastHit hitResult, out bool startPenetrating)
	{
		try
		{
			hitResult = default;
			startPenetrating = false;
			Vector3 point = characterPosition + _transformedCapsuleTopCenter;
			int num = Physics.CapsuleCastNonAlloc(characterPosition + _transformedCapsuleBottomCenter, point, castRadius, castDirection, _hits, castDistance, layerMask, triggerInteraction);
			if (num == 0)
			{
				return false;
			}
			float num2 = float.PositiveInfinity;
			int num3 = -1;
			for (int i = 0; i < num; i++)
			{
				ref RaycastHit reference = ref _hits[i];
				if (!ShouldFilter(reference.collider))
				{
					if (reference.distance <= 0f)
					{
						startPenetrating = true;
					}
					else if (reference.distance < num2)
					{
						num2 = reference.distance;
						num3 = i;
					}
				}
			}
			if (num3 != -1)
			{
				hitResult = _hits[num3];
				return true;
			}
			return false;
		}
		finally
		{
		}
	}

	private bool CapsuleCastEx(Vector3 characterPosition, float castRadius, Vector3 castDirection, float castDistance, int layerMask, out RaycastHit hitResult, out bool startPenetrating, out Vector3 recoverDirection, out float recoverDistance, bool ignoreNonBlockingOverlaps = false)
	{
		try
		{
			hitResult = default;
			startPenetrating = false;
			recoverDirection = default;
			recoverDistance = 0f;
			Vector3 point = characterPosition + _transformedCapsuleTopCenter;
			int num = Physics.CapsuleCastNonAlloc(characterPosition + _transformedCapsuleBottomCenter, point, castRadius, castDirection, _hits, castDistance, layerMask, triggerInteraction);
			if (num == 0)
			{
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				ref RaycastHit reference = ref _hits[i];
				if (!ShouldFilter(reference.collider) && reference.distance <= 0f && ComputeMTD(characterPosition, updatedRotation, reference.collider, reference.collider.transform, out var mtdDirection, out var mtdDistance))
				{
					mtdDirection = ConstrainDirectionToPlane(mtdDirection);
					Vector3 point2 = ComputeHitLocation(mtdDirection) switch
					{
						HitLocation.Above => characterPosition + _transformedCapsuleTopCenter - mtdDirection * _radius, 
						HitLocation.Below => characterPosition + _transformedCapsuleBottomCenter - mtdDirection * _radius, 
						_ => characterPosition + _transformedCapsuleCenter - mtdDirection * _radius, 
					};
					Vector3 normal = ComputeBlockingNormal(mtdDirection, IsWalkable(reference.collider, mtdDirection));
					reference.point = point2;
					reference.normal = normal;
					reference.distance = 0f - mtdDistance;
				}
			}
			SortHitsNoGC(_hits, num);
			float num2 = float.PositiveInfinity;
			int num3 = -1;
			for (int j = 0; j < num; j++)
			{
				ref RaycastHit reference2 = ref _hits[j];
				if (ShouldFilter(reference2.collider))
				{
					continue;
				}
				if (reference2.distance <= 0f && !reference2.point.isZero())
				{
					float num4 = Vector3.Dot(castDirection, reference2.normal);
					if ((!ignoreNonBlockingOverlaps || !(num4 > 0f)) && num4 < num2)
					{
						num2 = num4;
						num3 = j;
					}
				}
				else if (num3 == -1)
				{
					num3 = j;
					break;
				}
			}
			if (num3 >= 0)
			{
				hitResult = _hits[num3];
				if (hitResult.distance <= 0f)
				{
					startPenetrating = true;
					recoverDirection = hitResult.normal;
					recoverDistance = Mathf.Abs(hitResult.distance);
				}
				return true;
			}
			return false;
		}
		finally
		{
		}
	}

	private static void SortHitsNoGC(RaycastHit[] hits, int count)
	{
		if (count <= 1)
		{
			return;
		}
		if (count == 2)
		{
			if (!(hits[0].distance <= hits[1].distance))
			{
				ref RaycastHit reference = ref hits[0];
				ref RaycastHit reference2 = ref hits[1];
				RaycastHit raycastHit = hits[1];
				RaycastHit raycastHit2 = hits[0];
				reference = raycastHit;
				reference2 = raycastHit2;
			}
			return;
		}
		for (int i = 1; i < count; i++)
		{
			RaycastHit raycastHit3 = hits[i];
			int num = i - 1;
			while (num >= 0 && hits[num].distance > raycastHit3.distance)
			{
				hits[num + 1] = hits[num];
				num--;
			}
			hits[num + 1] = raycastHit3;
		}
	}

	private bool SweepTest(Vector3 sweepOrigin, float sweepRadius, Vector3 sweepDirection, float sweepDistance, int sweepLayerMask, out RaycastHit hitResult, out bool startPenetrating)
	{
		try
		{
			hitResult = default;
			bool flag = CapsuleCast(sweepOrigin, sweepRadius, sweepDirection, sweepDistance + sweepRadius, sweepLayerMask, out var hitResult2, out startPenetrating) && hitResult2.distance <= sweepDistance;
			float num = sweepRadius + 0.01f;
			bool flag2 = CapsuleCast(sweepOrigin, num, sweepDirection, sweepDistance + num, sweepLayerMask, out var hitResult3, out var _) && hitResult3.distance <= sweepDistance;
			if (!(flag | flag2))
			{
				return false;
			}
			if (!flag2)
			{
				hitResult = hitResult2;
				hitResult.distance = Mathf.Max(0f, hitResult.distance - 0.01f);
			}
			else if (flag && hitResult2.distance < hitResult3.distance)
			{
				hitResult = hitResult2;
				hitResult.distance = Mathf.Max(0f, hitResult.distance - 0.01f);
			}
			else
			{
				hitResult = hitResult3;
				hitResult.distance = Mathf.Max(0f, hitResult.distance - 0.001f);
			}
			return true;
		}
		finally
		{
		}
	}

	private bool SweepTestEx(Vector3 sweepOrigin, float sweepRadius, Vector3 sweepDirection, float sweepDistance, int sweepLayerMask, out RaycastHit hitResult, out bool startPenetrating, out Vector3 recoverDirection, out float recoverDistance, bool ignoreBlockingOverlaps = false)
	{
		if (OPEN_3C_SMART)
		{
			try
			{
				hitResult = default;
				float num = sweepRadius + 0.005f;
				if (!CapsuleCastEx(sweepOrigin, num, sweepDirection, sweepDistance + num, sweepLayerMask, out var hitResult2, out startPenetrating, out recoverDirection, out recoverDistance, ignoreBlockingOverlaps) || !(hitResult2.distance <= sweepDistance))
				{
					return false;
				}
				hitResult = hitResult2;
				if (startPenetrating)
				{
					hitResult.distance = Mathf.Max(0f, hitResult.distance - 0.001f);
				}
				else
				{
					hitResult.distance = Mathf.Max(0f, hitResult.distance - 0.005f);
				}
				return true;
			}
			finally
			{
			}
		}
		try
		{
			hitResult = default;
			bool flag = CapsuleCastEx(sweepOrigin, sweepRadius, sweepDirection, sweepDistance + sweepRadius, sweepLayerMask, out var hitResult3, out startPenetrating, out recoverDirection, out recoverDistance, ignoreBlockingOverlaps) && hitResult3.distance <= sweepDistance;
			if (flag & startPenetrating)
			{
				hitResult = hitResult3;
				hitResult.distance = Mathf.Max(0f, hitResult.distance - 0.001f);
				return true;
			}
			float num2 = sweepRadius + 0.01f;
			bool flag2 = CapsuleCast(sweepOrigin, num2, sweepDirection, sweepDistance + num2, sweepLayerMask, out var hitResult4, out var _) && hitResult4.distance <= sweepDistance;
			if (!(flag | flag2))
			{
				return false;
			}
			if (!flag2)
			{
				hitResult = hitResult3;
				hitResult.distance = Mathf.Max(0f, hitResult.distance - 0.01f);
			}
			else if (flag && hitResult3.distance < hitResult4.distance)
			{
				hitResult = hitResult3;
				hitResult.distance = Mathf.Max(0f, hitResult.distance - 0.01f);
			}
			else
			{
				hitResult = hitResult4;
				hitResult.distance = Mathf.Max(0f, hitResult.distance - 0.001f);
			}
		}
		finally
		{
		}
		return true;
	}

	private bool ResolvePenetration(Vector3 displacement, Vector3 proposedAdjustment)
	{
		Vector3 vector = ConstrainVectorToPlane(proposedAdjustment);
		if (vector.isZero())
		{
			return false;
		}
		if (OverlapTest(updatedPosition + vector, updatedRotation, _radius + 0.001f, _height, _collisionLayers, _overlaps, triggerInteraction) <= 0)
		{
			updatedPosition += vector;
			return true;
		}
		Vector3 vector2 = updatedPosition;
		if (!CapsuleCastEx(updatedPosition, _radius, vector.normalized, vector.magnitude, _collisionLayers, out var hitResult, out var startPenetrating, out var recoverDirection, out var recoverDistance, ignoreNonBlockingOverlaps: true))
		{
			updatedPosition += vector;
		}
		else
		{
			updatedPosition += vector.normalized * Mathf.Max(hitResult.distance - 0.001f, 0f);
		}
		bool flag = updatedPosition != vector2;
		bool startPenetrating2;
		Vector3 recoverDirection2;
		float recoverDistance2;
		if (!flag & startPenetrating)
		{
			Vector3 vector3 = recoverDirection * (recoverDistance + 0.01f + 0.00125f);
			Vector3 vector4 = vector + vector3;
			if (vector3 != vector && !vector4.isZero())
			{
				vector2 = updatedPosition;
				if (!CapsuleCastEx(updatedPosition, _radius, vector4.normalized, vector4.magnitude, _collisionLayers, out hitResult, out startPenetrating2, out recoverDirection2, out recoverDistance2, ignoreNonBlockingOverlaps: true))
				{
					updatedPosition += vector4;
				}
				else
				{
					updatedPosition += vector4.normalized * Mathf.Max(hitResult.distance - 0.001f, 0f);
				}
				flag = updatedPosition != vector2;
			}
		}
		if (!flag)
		{
			Vector3 vector5 = ConstrainVectorToPlane(displacement);
			if (!vector5.isZero())
			{
				vector2 = updatedPosition;
				Vector3 vector6 = vector + vector5;
				if (!CapsuleCastEx(updatedPosition, _radius, vector6.normalized, vector6.magnitude, _collisionLayers, out hitResult, out startPenetrating2, out recoverDirection2, out recoverDistance2, ignoreNonBlockingOverlaps: true))
				{
					updatedPosition += vector6;
				}
				else
				{
					updatedPosition += vector6.normalized * Mathf.Max(hitResult.distance - 0.001f, 0f);
				}
				flag = updatedPosition != vector2;
				if (!flag && Vector3.Dot(vector5, vector) > 0f)
				{
					vector2 = updatedPosition;
					if (!CapsuleCastEx(updatedPosition, _radius, vector5.normalized, vector5.magnitude, _collisionLayers, out hitResult, out startPenetrating2, out recoverDirection2, out recoverDistance2, ignoreNonBlockingOverlaps: true))
					{
						updatedPosition += vector5;
					}
					else
					{
						updatedPosition += vector5.normalized * Mathf.Max(hitResult.distance - 0.001f, 0f);
					}
					flag = updatedPosition != vector2;
				}
				if (!flag && vector5.normalized == -Vector3.up && hitResult.collider != null && hitResult.collider.attachedRigidbody == null && _capsuleCollider != null && ComputeMTD(updatedPosition, updatedRotation, hitResult.collider, hitResult.collider.transform, out var mtdDirection, out var mtdDistance))
				{
					Vector3 normalized = mtdDirection.normalized;
					updatedPosition += normalized * mtdDistance;
					flag = updatedPosition != vector2;
				}
			}
		}
		return flag;
	}

	private bool MovementSweepTest(Vector3 characterPosition, Vector3 inVelocity, Vector3 displacement, out CollisionResult collisionResult)
	{
		try
		{
			collisionResult = default;
			Vector3 vector = characterPosition;
			Vector3 normalized = displacement.normalized;
			float sweepRadius = _radius;
			float magnitude = displacement.magnitude;
			int sweepLayerMask = _collisionLayers;
			bool flag = SweepTestEx(vector, sweepRadius, normalized, magnitude, sweepLayerMask, out var hitResult, out var startPenetrating, out var recoverDirection, out var recoverDistance);
			if (startPenetrating)
			{
				Vector3 proposedAdjustment = recoverDirection * (recoverDistance + 0.01f + 0.00125f);
				if (ResolvePenetration(displacement, proposedAdjustment))
				{
					vector = updatedPosition;
					flag = SweepTestEx(vector, sweepRadius, normalized, magnitude, sweepLayerMask, out hitResult, out startPenetrating, out var _, out var _);
				}
				else if (startPenetratingCorrect)
				{
					collisionResult = new CollisionResult
					{
						startPenetrating = true,
						hitLocation = HitLocation.Sides,
						isWalkable = false,
						position = vector,
						velocity = inVelocity,
						point = vector,
						normal = recoverDirection,
						surfaceNormal = recoverDirection,
						displacementToHit = Vector3.zero,
						remainingDisplacement = displacement,
						hitResult = default
					};
					return true;
				}
			}
			if (!flag)
			{
				return false;
			}
			HitLocation hitLocation = ComputeHitLocation(hitResult.normal);
			Vector3 vector2 = normalized * hitResult.distance;
			Vector3 remainingDisplacement = displacement - vector2;
			Vector3 vector3 = vector + vector2;
			Vector3 vector4 = hitResult.normal;
			bool isWalkable = false;
			if (hitLocation == HitLocation.Below)
			{
				vector4 = FindGeomOpposingNormal(displacement, ref hitResult);
				isWalkable = IsWalkable(hitResult.collider, vector4);
			}
			collisionResult = new CollisionResult
			{
				startPenetrating = startPenetrating,
				hitLocation = hitLocation,
				isWalkable = isWalkable,
				position = vector3,
				velocity = inVelocity,
				otherVelocity = GetRigidbodyVelocity(hitResult.rigidbody, hitResult.point),
				point = hitResult.point,
				normal = hitResult.normal,
				surfaceNormal = vector4,
				displacementToHit = vector2,
				remainingDisplacement = remainingDisplacement,
				collider = hitResult.collider,
				hitResult = hitResult
			};
		}
		finally
		{
		}
		return true;
	}

	public bool MovementSweepTest(Vector3 characterPosition, Vector3 sweepDirection, float sweepDistance, out CollisionResult collisionResult)
	{
		return MovementSweepTest(characterPosition, velocity, sweepDirection * sweepDistance, out collisionResult);
	}

	private Vector3 HandleSlopeBoosting(Vector3 slideResult, Vector3 displacement, Vector3 inNormal)
	{
		Vector3 vector = slideResult;
		float num = Vector3.Dot(vector, _characterUp);
		if (num > 0f)
		{
			float num2 = Vector3.Dot(displacement, _characterUp);
			if (num - num2 > 0.0001f)
			{
				if (num2 > 0f)
				{
					float num3 = num2 / num;
					vector *= num3;
				}
				else
				{
					vector = Vector3.zero;
				}
				Vector3 thisVector = (slideResult - vector).projectedOnPlane(_characterUp);
				Vector3 normalized = inNormal.projectedOnPlane(_characterUp).normalized;
				Vector3 vector2 = thisVector.projectedOnPlane(normalized);
				vector += vector2;
			}
		}
		return vector;
	}

	private Vector3 ComputeSlideVector(Vector3 displacement, CollisionResult inHit, bool isWalkable, bool optVector = false)
	{
		Vector3 normal = inHit.normal;
		if (kiboMoveOpen && inHit.rigidbody != null && Vector3.Dot(normal, _characterUp) < 0.3f)
		{
			if (Vector3.Dot(displacement, normal) < -0.9f)
			{
				displacement = Vector3.zero;
			}
		}
		else if (isGrounded)
		{
			if (isWalkable)
			{
				displacement = displacement.tangentTo(normal, _characterUp);
			}
			else
			{
				Vector3 normal2 = normal.perpendicularTo(groundNormal).perpendicularTo(normal);
				if (optVector)
				{
					displacement = displacement.projectedOnPlane(normal);
				}
				else if (inHit.rigidbody != null)
				{
					displacement = displacement.projectedOnPlane(normal) * MathF.PI;
					displacement = displacement.normalized * Mathf.Min(_slideMaxDisplacementWithUnit, displacement.magnitude);
				}
				else
				{
					displacement = displacement.projectedOnPlane(normal);
					displacement = displacement.normalized * Mathf.Min(_slideMaxDisplacementWithWall, displacement.magnitude);
				}
				if (collisionBehaviorCallback != null && IsNotSlide(collisionBehaviorCallback(inHit.collider)))
				{
					displacement = displacement.projectedOn(_characterUp);
				}
				displacement = displacement.tangentTo(normal2, _characterUp);
			}
		}
		else if (isWalkable)
		{
			if (_isConstrainedToGround)
			{
				displacement = displacement.projectedOnPlane(_characterUp);
			}
			displacement = displacement.projectedOnPlane(normal);
		}
		else
		{
			Vector3 vector = displacement.projectedOnPlane(normal);
			if (_isConstrainedToGround)
			{
				vector = HandleSlopeBoosting(vector, displacement, normal);
			}
			displacement = vector;
		}
		return ConstrainVectorToPlane(displacement);
	}

	private int SlideAlongSurfaceV(int iteration, Vector3 inputDisplacement, ref Vector3 displacement, ref CollisionResult inHit, ref Vector3 prevNormal)
	{
		try
		{
			if (useFlatTop && inHit.hitLocation == HitLocation.Above)
			{
				Vector3 vector = FindBoxOpposingNormal(displacement, inHit.normal, inHit.transform);
				if (inHit.normal != vector)
				{
					inHit.normal = vector;
					inHit.surfaceNormal = vector;
				}
			}
			inHit.normal = ComputeBlockingNormal(inHit.normal, inHit.isWalkable);
			if (inHit.isWalkable && isConstrainedToGround)
			{
				velocity = ComputeSlideVector(velocity, inHit, isWalkable: true, optVector: true);
				displacement = ComputeSlideVector(displacement, inHit, isWalkable: true);
			}
			else
			{
				switch (iteration)
				{
				case 0:
					velocity = ComputeSlideVector(velocity, inHit, inHit.isWalkable, optVector: true);
					displacement = ComputeSlideVector(displacement, inHit, inHit.isWalkable);
					iteration++;
					break;
				case 1:
				{
					Vector3 vector2 = prevNormal.perpendicularTo(inHit.normal);
					Vector3 vector3 = inputDisplacement.projectedOnPlane(vector2);
					Vector3 thisVector = ComputeSlideVector(displacement, inHit, inHit.isWalkable);
					thisVector = thisVector.projectedOnPlane(vector2);
					if (vector3.dot(thisVector) <= 0f || prevNormal.dot(inHit.normal) < 0f)
					{
						velocity = ConstrainVectorToPlane(velocity.projectedOn(vector2));
						displacement = ConstrainVectorToPlane(displacement.projectedOn(vector2));
						iteration++;
					}
					else
					{
						velocity = ComputeSlideVector(velocity, inHit, inHit.isWalkable, optVector: true);
						displacement = ComputeSlideVector(displacement, inHit, inHit.isWalkable);
					}
					break;
				}
				default:
				{
					velocity = Vector3.zero;
					displacement = Vector3.zero;
					for (int i = 0; i < _collisionCount; i++)
					{
						if ((bool)_collisionResults[i].collider.attachedRigidbody)
						{
							_ignoredRigidbodyCollider = _isConstrainedToGround;
						}
					}
					break;
				}
				}
				prevNormal = inHit.normal;
			}
		}
		finally
		{
		}
		return iteration;
	}

	private void PerformMovement(float deltaTime)
	{
		if (isGrounded)
		{
			_ignoredRigidbodyCollider = false;
		}
		Vector3 thisVector = velocity * deltaTime;
		if (OPEN_3C_SMART && isGrounded && velocity.sqrMagnitude <= _advanced.minMoveDistanceSqr)
		{
			velocity = velocity.projectedOnPlane(_characterUp);
			thisVector = thisVector.tangentTo(groundNormal, _characterUp);
			thisVector = ConstrainVectorToPlane(thisVector);
			if (!thisVector.isZero())
			{
				updatedPosition += thisVector;
			}
			velocity = velocity.projectedOnPlane(_characterUp).normalized * velocity.magnitude;
			velocity = ConstrainVectorToPlane(velocity);
			_noDistanceCheck = true;
			return;
		}
		DepenetrationBehavior depenetrationBehavior = ((!enablePhysicsInteraction) ? DepenetrationBehavior.IgnoreKinematic : DepenetrationBehavior.IgnoreNone);
		ResolveOverlaps(depenetrationBehavior);
		if (isGrounded)
		{
			velocity = velocity.projectedOnPlane(_characterUp);
		}
		if (restrictMoveStartBehaviorCallback != null)
		{
			Vector3 tar = velocity;
			RestrictMoveConstraint restrictMoveConstraint = restrictMoveStartBehaviorCallback(deltaTime, updatedPosition, ref tar);
			CharacterMovementRecord.DebugRestrictMove("RestrictMove", transform, restrictMoveConstraint);
			velocity = tar;
		}
		thisVector = velocity * deltaTime;
		if (isGrounded)
		{
			if (CanStepUp(currentGround.collider))
			{
				thisVector = thisVector.tangentTo(groundNormal, _characterUp);
			}
			thisVector = ConstrainVectorToPlane(thisVector);
		}
		if (_prevSlideIteration)
		{
			float y = Mathf.Max((0f - _advanced.minMoveDistance) * 1.1f, thisVector.y);
			float magnitude = thisVector.magnitude;
			Vector3 vector = thisVector.normalized * deltaTime;
			if (magnitude > vector.magnitude)
			{
				thisVector = vector;
			}
			thisVector.y = y;
		}
		Vector3 inputDisplacement = thisVector;
		int num = 0;
		Vector3 prevNormal = default;
		for (int i = 0; i < _collisionCount; i++)
		{
			ref CollisionResult reference = ref _collisionResults[i];
			if (!(thisVector.dot(reference.normal) <= 0f))
			{
				continue;
			}
			if (isConstrainedToGround && !isOnWalkableGround)
			{
				if (IsValidLandingSpot(updatedPosition, ref reference))
				{
					_hasLanded = true;
					landedVelocity = reference.velocity;
				}
				else if (reference.hitLocation == HitLocation.Below)
				{
					FindGround(updatedPosition, out var outGroundResult);
					reference.isWalkable = outGroundResult.isWalkableGround;
					if (reference.isWalkable)
					{
						_foundGround = outGroundResult;
						_hasLanded = true;
						landedVelocity = reference.velocity;
					}
				}
				if (!_hasLanded && reference.hitLocation == HitLocation.Below)
				{
					_foundGround.SetFromSweepResult(hitGround: true, isWalkable: false, updatedPosition, reference.point, reference.normal, reference.surfaceNormal, reference.collider, reference.hitResult.distance);
				}
			}
			num = SlideAlongSurfaceV(num, inputDisplacement, ref thisVector, ref reference, ref prevNormal);
			CharacterMovementRecord.DebugPosition("SlideAlongSurfaceV", transform, thisVector + updatedPosition);
		}
		int num2 = 1;
		if (cMovementLod == EcMovementLod.HighLevel)
		{
			num2 = (kiboMoveOpen ? _advanced.maxKiboIterations : _advanced.maxMovementIterations);
		}
		try
		{
			while (detectCollisions && num2-- > 0 && (thisVector.sqrMagnitude > _advanced.minMoveDistanceSqr || _slideIteration))
			{
				_slideIteration = false;
				if (!MovementSweepTest(updatedPosition, velocity, thisVector, out var collisionResult))
				{
					break;
				}
				if (collisionResult.startPenetrating && !collisionResult.collider)
				{
					thisVector = Vector3.zero;
					CharacterMovementRecord.DebugPosition("startPenetrating false", transform, thisVector + updatedPosition);
					break;
				}
				updatedPosition += collisionResult.displacementToHit;
				thisVector = collisionResult.remainingDisplacement;
				if (isGrounded && !collisionResult.isWalkable && CanStepUp(collisionResult.collider) && StepUp(ref collisionResult, out var stepResult))
				{
					updatedPosition = stepResult.position;
					thisVector = Vector3.zero;
					break;
				}
				if (isConstrainedToGround && !isOnWalkableGround)
				{
					if (IsValidLandingSpot(updatedPosition, ref collisionResult))
					{
						_hasLanded = true;
						landedVelocity = collisionResult.velocity;
					}
					else if (ShouldCheckForValidLandingSpot(ref collisionResult))
					{
						FindGround(updatedPosition, out var outGroundResult2);
						collisionResult.isWalkable = outGroundResult2.isWalkableGround;
						if (collisionResult.isWalkable)
						{
							_foundGround = outGroundResult2;
							_hasLanded = true;
							landedVelocity = collisionResult.velocity;
						}
					}
					if (!_hasLanded && collisionResult.hitLocation == HitLocation.Below)
					{
						float distance = collisionResult.hitResult.distance;
						Vector3 surfaceNormal = collisionResult.surfaceNormal;
						_foundGround.SetFromSweepResult(hitGround: true, isWalkable: false, updatedPosition, distance, ref collisionResult.hitResult, surfaceNormal);
					}
				}
				num = SlideAlongSurface(num, inputDisplacement, ref thisVector, ref collisionResult, ref prevNormal);
				CharacterMovementRecord.DebugPosition("SlideAlongSurface", transform, thisVector + updatedPosition, collisionResult.collider);
				AddCollisionResult(ref collisionResult);
			}
		}
		finally
		{
		}
		if (_velocity.IsFastNaN())
		{
			_velocity = Vector3.zero;
		}
		if (thisVector.sqrMagnitude > _advanced.minMoveDistanceSqr)
		{
			updatedPosition += thisVector;
		}
		if (num >= 2 && thisVector.Equals(Vector3.zero) && _foundGround.hitGround)
		{
			Collider collider = _foundGround.collider;
			if (((object)collider == null || collider.gameObject.layer != 10) && !_ignoredRigidbodyCollider)
			{
				_slideIteration = true;
			}
		}
		if (isGrounded)
		{
			velocity = velocity.projectedOnPlane(_characterUp);
			velocity = ConstrainVectorToPlane(velocity);
		}
	}

	private void PreventPenetration(float deltaTime)
	{
		if (restrictMoveEndBehaviorCallback != null)
		{
			Vector3 tar = updatedPosition;
			RestrictMoveConstraint restrictMoveConstraint = restrictMoveEndBehaviorCallback(deltaTime, transform.position, ref tar);
			updatedPosition = tar;
			if ((restrictMoveConstraint & RestrictMoveConstraint.NavmeshConstrain) > RestrictMoveConstraint.None)
			{
				return;
			}
		}
		if (IsIgnoreComputeGroundDistance())
		{
			return;
		}
		Vector3 vector = transform.position;
		if ((updatedPosition - vector).sqrMagnitude > 0f && _collisionCount == 0)
		{
			Vector3 point = updatedPosition + _transformedCapsuleTopCenter;
			int num = Physics.OverlapCapsuleNonAlloc(updatedPosition + _transformedCapsuleBottomCenter + 0.01f * Vector3.up, point, _radius, _overlaps, _preventPenetrationMask, QueryTriggerInteraction.Ignore);
			for (int i = 0; i < num; i++)
			{
				Collider collider = _overlaps[i];
				if (!ShouldFilter(collider) && !(collider.attachedRigidbody != null))
				{
					updatedPosition = vector;
					CharacterMovementRecord.DebugPosition("PreventPenetration", transform, updatedPosition);
					return;
				}
			}
		}
		bool flag = false;
		for (int j = 0; j < _collisionCount; j++)
		{
			ref CollisionResult reference = ref _collisionResults[j];
			if ((bool)reference.collider.attachedRigidbody || reference.collider.gameObject.layer == 10 || reference.collider.gameObject.layer == 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			ResolvePenetration();
		}
	}

	private void ResolvePenetration()
	{
		Vector3 vector = updatedPosition - transform.position;
		float magnitude = vector.magnitude;
		if (magnitude <= 0f)
		{
			return;
		}
		Vector3 point = transform.position + _transformedCapsuleBottomCenter;
		Vector3 point2 = transform.position + _transformedCapsuleTopCenter;
		int num = Physics.CapsuleCastNonAlloc(point, point2, radius, vector.normalized, _hits, magnitude, _preventPenetrationMask, triggerInteraction);
		if (num == 0)
		{
			return;
		}
		float num2 = float.MaxValue;
		int num3 = -1;
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit = _hits[i];
			if (raycastHit.collider.attachedRigidbody == null && !ShouldFilter(raycastHit.collider) && raycastHit.distance > 0f && raycastHit.distance < num2)
			{
				num2 = raycastHit.distance;
				num3 = i;
			}
		}
		if (num3 >= 0)
		{
			RaycastHit raycastHit2 = _hits[num3];
			updatedPosition = transform.position + vector.normalized * Mathf.Max(raycastHit2.distance - 0.01f, 0f);
		}
	}

	private bool CanPerchOn(Collider otherCollider)
	{
		if (otherCollider == null)
		{
			return false;
		}
		if (collisionBehaviorCallback != null)
		{
			CollisionBehavior behaviorFlags = collisionBehaviorCallback(otherCollider);
			if (CanPerchOn(behaviorFlags))
			{
				return true;
			}
			if (CanNotPerchOn(behaviorFlags))
			{
				return false;
			}
		}
		return true;
	}

	private float GetPerchRadiusThreshold()
	{
		return Mathf.Max(0f, _radius - perchOffset);
	}

	private float GetValidPerchRadius(Collider otherCollider)
	{
		if (!CanPerchOn(otherCollider))
		{
			return 0.0011f;
		}
		return Mathf.Clamp(_perchOffset, 0.0011f, _radius);
	}

	private bool ShouldComputePerchResult(Vector3 characterPosition, ref RaycastHit inHit)
	{
		if (GetPerchRadiusThreshold() <= 0.0015f)
		{
			return false;
		}
		characterPosition += updatedRotation * _rootTransformOffset;
		float sqrMagnitude = (inHit.point - characterPosition).projectedOnPlane(_characterUp).sqrMagnitude;
		float validPerchRadius = GetValidPerchRadius(inHit.collider);
		if (sqrMagnitude <= validPerchRadius.square())
		{
			return false;
		}
		return true;
	}

	private bool CapsuleCast(Vector3 point1, Vector3 point2, float castRadius, Vector3 castDirection, float castDistance, int castLayerMask, out RaycastHit hitResult, out bool startPenetrating)
	{
		hitResult = default;
		startPenetrating = false;
		int num = Physics.CapsuleCastNonAlloc(point1, point2, castRadius, castDirection, _hits, castDistance, castLayerMask, triggerInteraction);
		if (num == 0)
		{
			return false;
		}
		float num2 = float.PositiveInfinity;
		int num3 = -1;
		for (int i = 0; i < num; i++)
		{
			ref RaycastHit reference = ref _hits[i];
			if (!ShouldFilter(reference.collider))
			{
				if (reference.distance <= 0f)
				{
					startPenetrating = true;
				}
				else if (reference.distance < num2)
				{
					num2 = reference.distance;
					num3 = i;
				}
			}
		}
		if (num3 != -1)
		{
			hitResult = _hits[num3];
			return true;
		}
		return false;
	}

	private bool BoxCast(Vector3 center, Vector3 halfExtents, Quaternion orientation, Vector3 castDirection, float castDistance, int castLayerMask, out RaycastHit hitResult, out bool startPenetrating)
	{
		hitResult = default;
		startPenetrating = false;
		int num = Physics.BoxCastNonAlloc(center, halfExtents, castDirection, _hits, orientation, castDistance, castLayerMask, triggerInteraction);
		if (num == 0)
		{
			return false;
		}
		float num2 = float.PositiveInfinity;
		int num3 = -1;
		for (int i = 0; i < num; i++)
		{
			ref RaycastHit reference = ref _hits[i];
			if (!ShouldFilter(reference.collider))
			{
				if (reference.distance <= 0f)
				{
					startPenetrating = true;
				}
				else if (reference.distance < num2)
				{
					num2 = reference.distance;
					num3 = i;
				}
			}
		}
		if (num3 != -1)
		{
			hitResult = _hits[num3];
			return true;
		}
		return false;
	}

	private bool GroundSweepTest(Vector3 characterPosition, float capsuleRadius, float capsuleHalfHeight, float sweepDistance, out RaycastHit hitResult, out bool startPenetrating)
	{
		bool flag;
		if (!useFlatBaseForGroundChecks)
		{
			Vector3 vector = characterPosition + _transformedCapsuleCenter;
			Vector3 point = vector - _characterUp * (capsuleHalfHeight - capsuleRadius);
			Vector3 point2 = vector + _characterUp * (capsuleHalfHeight - capsuleRadius);
			Vector3 castDirection = -1f * _characterUp;
			flag = CapsuleCast(point, point2, capsuleRadius, castDirection, sweepDistance, _collisionLayers, out hitResult, out startPenetrating);
		}
		else
		{
			Vector3 center = characterPosition + _transformedCapsuleCenter;
			Vector3 halfExtents = new Vector3(capsuleRadius * 0.707f, capsuleHalfHeight, capsuleRadius * 0.707f);
			Quaternion quaternion2 = rotation * Quaternion.Euler(0f, 0f - rotation.eulerAngles.y, 0f);
			Vector3 castDirection2 = -1f * _characterUp;
			LayerMask layerMask = _collisionLayers;
			flag = BoxCast(center, halfExtents, quaternion2 * Quaternion.Euler(0f, 45f, 0f), castDirection2, sweepDistance, layerMask, out hitResult, out startPenetrating);
			if (!flag && !startPenetrating)
			{
				flag = BoxCast(center, halfExtents, quaternion2, castDirection2, sweepDistance, layerMask, out hitResult, out startPenetrating);
			}
		}
		return flag;
	}

	public void ComputeGroundDistance(Vector3 characterPosition, float sweepRadius, float sweepDistance, float castDistance, out FindGroundResult outGroundResult)
	{
		outGroundResult = default;
		if (sweepDistance < castDistance)
		{
			return;
		}
		float num = _radius;
		float num2 = _height * 0.5f;
		bool flag = false;
		bool startPenetrating = false;
		if (sweepDistance > 0f && sweepRadius > 0f)
		{
			float num3 = (num2 - num) * 0.100000024f;
			float num4 = sweepRadius;
			float capsuleHalfHeight = num2 - num3;
			float sweepDistance2 = sweepDistance + num3;
			flag = GroundSweepTest(characterPosition, num4, capsuleHalfHeight, sweepDistance2, out var hitResult, out startPenetrating);
			if (flag | startPenetrating)
			{
				if (startPenetrating || !IsWithinEdgeTolerance(characterPosition, hitResult.point, num4))
				{
					num3 = (num2 - num) * 0.9f;
					num4 = Mathf.Max(0.0011f, num4 - 0.0015f - 0.0001f);
					capsuleHalfHeight = Mathf.Max(num4, num2 - num3);
					sweepDistance2 = sweepDistance + num3;
					flag = GroundSweepTest(characterPosition, num4, capsuleHalfHeight, sweepDistance2, out hitResult, out startPenetrating);
				}
				if (flag && !startPenetrating)
				{
					float num5 = Mathf.Max(0f - Mathf.Max(0.024f, num), hitResult.distance - num3);
					Vector3 vector = -1f * _characterUp;
					Vector3 vector2 = characterPosition + vector * num5;
					Vector3 vector3 = hitResult.normal;
					bool isWalkable = false;
					bool flag2 = num5 <= sweepDistance && ComputeHitLocation(hitResult.normal) == HitLocation.Below;
					if (flag2)
					{
						if (useFlatBaseForGroundChecks)
						{
							isWalkable = IsWalkable(hitResult.collider, vector3);
						}
						else
						{
							vector3 = FindGeomOpposingNormal(vector * sweepDistance, ref hitResult);
							isWalkable = IsWalkable(hitResult.collider, vector3);
						}
					}
					outGroundResult.SetFromSweepResult(flag2, isWalkable, vector2, num5, ref hitResult, vector3);
					if (outGroundResult.isWalkableGround)
					{
						return;
					}
				}
			}
		}
		if (!flag && !startPenetrating)
		{
			return;
		}
		if (castDistance > 0f)
		{
			Vector3 origin = characterPosition + _transformedCapsuleCenter;
			Vector3 direction = -1f * _characterUp;
			float num6 = num2;
			float distance = castDistance + num6;
			if (Raycast(origin, direction, distance, _collisionLayers, out var hitResult2) && hitResult2.distance > 0f)
			{
				float num7 = Mathf.Max(0f - Mathf.Max(0.024f, num), hitResult2.distance - num6);
				if (num7 <= castDistance && IsWalkable(hitResult2.collider, hitResult2.normal))
				{
					outGroundResult.SetFromRaycastResult(hitGround: true, isWalkable: true, outGroundResult.position, outGroundResult.groundDistance, num7, ref hitResult2);
					return;
				}
			}
		}
		outGroundResult.isWalkable = false;
	}

	private bool ComputePerchResult(Vector3 characterPosition, float testRadius, float inMaxGroundDistance, ref RaycastHit inHit, out FindGroundResult perchGroundResult)
	{
		perchGroundResult = default;
		if (inMaxGroundDistance <= 0f)
		{
			return false;
		}
		float num = Mathf.Max(0f, Vector3.Dot(inHit.point - characterPosition, _characterUp));
		float castDistance = Mathf.Max(0f, inMaxGroundDistance - num);
		float sweepDistance = Mathf.Max(0f, inMaxGroundDistance) + _radius;
		ComputeGroundDistance(characterPosition, testRadius, sweepDistance, castDistance, out perchGroundResult);
		if (!perchGroundResult.isWalkable)
		{
			return false;
		}
		if (num + perchGroundResult.groundDistance > inMaxGroundDistance)
		{
			perchGroundResult.isWalkable = false;
			return false;
		}
		return true;
	}

	public void FindGround(Vector3 characterPosition, out FindGroundResult outGroundResult)
	{
		findGroundThisFrame = false;
		if (!_detectCollisions)
		{
			outGroundResult = default;
			return;
		}
		float time = Time.time;
		if (OPEN_3C_SMART)
		{
			float num = Vector3.Distance(characterPosition, _lastGroundCheckPosition);
			if (_groundCacheValid && time - _lastGroundCheckTime < _cacheTime && num < _checkGroundDistance)
			{
				outGroundResult = _cachedGroundResult;
				outGroundResult.groundDistance = 0.021499999f;
				return;
			}
		}
		float num2 = (isGrounded ? 0.0241f : (-0.024f));
		float num3 = Mathf.Max(0.024f, stepOffset + num2);
		if (IsIgnoreComputeGroundDistance())
		{
			outGroundResult = _cachedGroundResult;
			Vector3 vector = characterPosition;
			if (KiboDuelAPI.GetSimpleTerrainHeight(vector, out var num4))
			{
				vector.y = num4;
				outGroundResult.validResult = true;
				outGroundResult.groundDistance = characterPosition.y - num4;
				outGroundResult.raycastDistance = characterPosition.y - num4;
				outGroundResult.position = characterPosition;
				outGroundResult.hitResult.point = vector;
				outGroundResult.hitResult.normal = Vector3.up;
				outGroundResult.hitResult.distance = characterPosition.y - num4;
				outGroundResult.hitGround = characterPosition.y - num4 < 0.1f;
				outGroundResult.isWalkable = true;
				outGroundResult.surfaceNormal = Vector3.up;
			}
		}
		else
		{
			ComputeGroundDistance(characterPosition, _radius, num3, num3, out outGroundResult);
		}
		if (cMovementLod == EcMovementLod.HighLevel && outGroundResult.hitGround && !outGroundResult.isRaycastResult)
		{
			Vector3 characterPosition2 = outGroundResult.position;
			if (ShouldComputePerchResult(characterPosition2, ref outGroundResult.hitResult))
			{
				float num5 = num3;
				if (isGrounded)
				{
					num5 += perchAdditionalHeight;
				}
				float validPerchRadius = GetValidPerchRadius(outGroundResult.collider);
				if (ComputePerchResult(characterPosition2, validPerchRadius, num5, ref outGroundResult.hitResult, out var perchGroundResult))
				{
					if (0.021499999f - outGroundResult.groundDistance + perchGroundResult.groundDistance >= num5)
					{
						outGroundResult.groundDistance = 0.021499999f;
					}
					if (!outGroundResult.isWalkableGround)
					{
						float num6 = outGroundResult.groundDistance;
						float castDistance = Mathf.Max(0.019f, num6);
						outGroundResult.SetFromRaycastResult(hitGround: true, isWalkable: true, outGroundResult.position, num6, castDistance, ref perchGroundResult.hitResult);
					}
				}
				else
				{
					outGroundResult.isWalkable = false;
				}
			}
		}
		_cachedGroundResult = outGroundResult;
		_lastGroundCheckTime = time;
		_groundCacheValid = true;
		findGroundThisFrame = true;
	}

	private bool IsIgnoreComputeGroundDistance()
	{
		bool flag = kiboMoveOpen && _groundCacheValid && _cachedGroundResult.hitGround && isGrounded;
		return (KiboDuelAPI.HasSimpleTerrain() && Macro.OPEN_KIBO_SIMPLE_TERRAIN) & flag;
	}

	public bool CheckLandOnGround(ref FindGroundResult outGroundResult)
	{
		if (!_detectCollisions)
		{
			outGroundResult = default;
			return false;
		}
		float num = (isGrounded ? 0.0241f : (-0.024f));
		float num2 = Mathf.Max(0.024f, stepOffset + num);
		if (outGroundResult.hitGround && !outGroundResult.isRaycastResult)
		{
			Vector3 characterPosition = outGroundResult.position;
			if (ShouldComputePerchResult(characterPosition, ref outGroundResult.hitResult))
			{
				float num3 = num2;
				if (isGrounded)
				{
					num3 += perchAdditionalHeight;
				}
				float validPerchRadius = GetValidPerchRadius(outGroundResult.collider);
				if (ComputePerchResult(characterPosition, validPerchRadius, num3, ref outGroundResult.hitResult, out var perchGroundResult))
				{
					if (0.021499999f - outGroundResult.groundDistance + perchGroundResult.groundDistance >= num3)
					{
						outGroundResult.groundDistance = 0.021499999f;
					}
					if (!outGroundResult.isWalkableGround)
					{
						float num4 = outGroundResult.groundDistance;
						float castDistance = Mathf.Max(0.019f, num4);
						outGroundResult.SetFromRaycastResult(hitGround: true, isWalkable: true, outGroundResult.position, num4, castDistance, ref perchGroundResult.hitResult);
					}
				}
				else
				{
					outGroundResult.isWalkable = false;
				}
			}
		}
		if (outGroundResult.hitGround)
		{
			return outGroundResult.isWalkable;
		}
		return false;
	}

	private void AdjustGroundHeight()
	{
		if (!_currentGround.isWalkableGround || !isConstrainedToGround || !CanStepUp(_currentGround.collider))
		{
			return;
		}
		float raycastDistance = _currentGround.groundDistance;
		if (_currentGround.isRaycastResult)
		{
			if (raycastDistance < 0.019f && _currentGround.raycastDistance >= 0.019f)
			{
				return;
			}
			raycastDistance = _currentGround.raycastDistance;
		}
		if (raycastDistance < 0.019f || raycastDistance > 0.024f)
		{
			float num = Vector3.Dot(updatedPosition, _characterUp);
			float num2 = 0.021499999f - raycastDistance;
			Vector3 vector = _characterUp * num2;
			Vector3 sweepOrigin = updatedPosition;
			Vector3 normalized = vector.normalized;
			float sweepRadius = _radius;
			float magnitude = vector.magnitude;
			int sweepLayerMask = _collisionLayers;
			if (!SweepTestEx(sweepOrigin, sweepRadius, normalized, magnitude, sweepLayerMask, out var hitResult, out var startPenetrating, out var _, out var _, ignoreBlockingOverlaps: true) && !startPenetrating)
			{
				updatedPosition += vector;
				_currentGround.groundDistance += num2;
			}
			else if (num2 > 0f)
			{
				updatedPosition += normalized * hitResult.distance;
				float num3 = Vector3.Dot(updatedPosition, _characterUp);
				_currentGround.groundDistance += num3 - num;
			}
			else
			{
				updatedPosition += normalized * hitResult.distance;
				float num4 = Vector3.Dot(updatedPosition, _characterUp);
				_currentGround.groundDistance = num4 - num;
			}
		}
		if ((bool)_rootTransform)
		{
			_rootTransform.localPosition = new Vector3(0f, -0.021499999f, 0f);
		}
	}

	private bool CanStepUp(Collider otherCollider)
	{
		if (otherCollider == null)
		{
			return false;
		}
		if (collisionBehaviorCallback != null)
		{
			CollisionBehavior behaviorFlags = collisionBehaviorCallback(otherCollider);
			if (CanStepOn(behaviorFlags))
			{
				return true;
			}
			if (CanNotStepOn(behaviorFlags))
			{
				return false;
			}
		}
		return true;
	}

	private bool StepUp(ref CollisionResult inCollision, out CollisionResult stepResult)
	{
		try
		{
			stepResult = default;
			if (inCollision.hitLocation == HitLocation.Above)
			{
				return false;
			}
			float num = Vector3.Dot(inCollision.position, _characterUp);
			float num2 = num;
			float num3 = Mathf.Max(0f, _currentGround.GetDistanceToGround());
			num -= num3;
			float num4 = Mathf.Max(0f, stepOffset - num3);
			float num5 = stepOffset + 0.048f;
			bool flag = !IsWithinEdgeTolerance(inCollision.position, inCollision.point, _radius + 0.01f);
			num2 = ((_currentGround.isRaycastResult || flag) ? (num2 - _currentGround.groundDistance) : Vector3.Dot(groundPoint, _characterUp));
			if (Vector3.Dot(inCollision.point, _characterUp) <= num)
			{
				return false;
			}
			Vector3 vector = inCollision.position;
			Vector3 characterUp = _characterUp;
			float sweepRadius = _radius;
			float num6 = num4;
			int sweepLayerMask = _collisionLayers;
			bool flag2 = SweepTest(vector, sweepRadius, characterUp, num6, sweepLayerMask, out var hitResult, out var startPenetrating);
			if (startPenetrating)
			{
				return false;
			}
			if (!flag2)
			{
				vector += characterUp * num6;
			}
			else
			{
				vector += characterUp * hitResult.distance;
			}
			Vector3 remainingDisplacement = inCollision.remainingDisplacement;
			Vector3 vector2 = ConstrainVectorToPlane(Vector3.ProjectOnPlane(remainingDisplacement, _characterUp));
			num6 = remainingDisplacement.magnitude;
			characterUp = vector2.normalized;
			flag2 = SweepTest(vector, sweepRadius, characterUp, num6, sweepLayerMask, out hitResult, out startPenetrating);
			if (startPenetrating)
			{
				return false;
			}
			if (flag2)
			{
				return false;
			}
			vector += characterUp * num6;
			characterUp = -_characterUp;
			num6 = num5;
			flag2 = SweepTest(vector, sweepRadius, characterUp, num6, sweepLayerMask, out hitResult, out startPenetrating);
			if (!flag2 | startPenetrating)
			{
				return false;
			}
			float num7 = Vector3.Dot(hitResult.point, _characterUp) - num2;
			if (num7 > stepOffset)
			{
				return false;
			}
			Vector3 vector3 = vector + characterUp * hitResult.distance;
			if (OverlapTest(vector3, updatedRotation, _radius, _height, _collisionLayers, _overlaps, triggerInteraction) > 0)
			{
				return false;
			}
			Vector3 vector4 = FindGeomOpposingNormal(characterUp * num6, ref hitResult);
			if (!IsWalkable(hitResult.collider, vector4))
			{
				if (Vector3.Dot(remainingDisplacement, vector4) < 0f)
				{
					return false;
				}
				if (Vector3.Dot(vector3 + updatedRotation * rootTransformOffset, _characterUp) > Vector3.Dot(inCollision.position, _characterUp))
				{
					return false;
				}
			}
			if (!IsWithinEdgeTolerance(vector3, hitResult.point, _radius + 0.01f))
			{
				return false;
			}
			if (num7 > 0f && !CanStepUp(hitResult.collider))
			{
				return false;
			}
			stepResult = new CollisionResult
			{
				position = vector3
			};
		}
		finally
		{
		}
		return true;
	}

	public void PauseGroundConstraint(float unconstrainedTime = 0.1f)
	{
		_unconstrainedTimer = unconstrainedTime;
	}

	private void UpdateCurrentGround(ref FindGroundResult inGroundResult)
	{
		wasOnGround = isOnGround;
		wasOnWalkableGround = isOnWalkableGround;
		wasGrounded = isGrounded;
		_currentGround = inGroundResult;
	}

	private int SlideAlongSurface(int iteration, Vector3 inputDisplacement, ref Vector3 displacement, ref CollisionResult inHit, ref Vector3 prevNormal)
	{
		inHit.normal = ComputeBlockingNormal(inHit.normal, inHit.isWalkable);
		if (inHit.isWalkable && isConstrainedToGround)
		{
			displacement = ComputeSlideVector(displacement, inHit, isWalkable: true);
		}
		else
		{
			switch (iteration)
			{
			case 0:
				displacement = ComputeSlideVector(displacement, inHit, inHit.isWalkable);
				iteration++;
				break;
			case 1:
			{
				Vector3 vector = prevNormal.perpendicularTo(inHit.normal);
				Vector3 vector2 = inputDisplacement.projectedOnPlane(vector);
				Vector3 thisVector = ComputeSlideVector(displacement, inHit, inHit.isWalkable);
				thisVector = thisVector.projectedOnPlane(vector);
				if (vector2.dot(thisVector) <= 0f || prevNormal.dot(inHit.normal) < 0f)
				{
					displacement = ConstrainVectorToPlane(displacement.projectedOn(vector));
					iteration++;
				}
				else
				{
					displacement = ComputeSlideVector(displacement, inHit, inHit.isWalkable);
				}
				break;
			}
			default:
				displacement = Vector3.zero;
				break;
			}
			prevNormal = inHit.normal;
		}
		return iteration;
	}

	private void MoveAndSlide(Vector3 displacement)
	{
		Vector3 inputDisplacement = displacement;
		int iteration = 0;
		Vector3 prevNormal = default;
		int maxSlideIterations = _advanced.maxSlideIterations;
		CollisionResult collisionResult;
		while (maxSlideIterations-- > 0 && displacement.sqrMagnitude > _advanced.minMoveDistanceSqr && MovementSweepTest(updatedPosition, default, displacement, out collisionResult))
		{
			updatedPosition += collisionResult.displacementToHit;
			displacement = collisionResult.remainingDisplacement;
			iteration = SlideAlongSurface(iteration, inputDisplacement, ref displacement, ref collisionResult, ref prevNormal);
			AddCollisionResult(ref collisionResult);
		}
		if (displacement.sqrMagnitude > _advanced.minMoveDistanceSqr)
		{
			updatedPosition += displacement;
		}
	}

	private bool CanRideOn(Collider otherCollider)
	{
		if (otherCollider == null)
		{
			return false;
		}
		if (collisionBehaviorCallback != null)
		{
			CollisionBehavior behaviorFlags = collisionBehaviorCallback(otherCollider);
			if (CanRideOn(behaviorFlags) && (bool)otherCollider.attachedRigidbody)
			{
				return true;
			}
			if (CanNotRideOn(behaviorFlags) && (bool)otherCollider.attachedRigidbody)
			{
				return false;
			}
		}
		return otherCollider.attachedRigidbody;
	}

	private void IgnoreCurrentPlatform(bool ignore)
	{
		IgnoreCollision(_movingPlatform.platform, ignore);
	}

	public void SetPlatform(Rigidbody newPlatform, EMovingPlatformType platformType = EMovingPlatformType.Default)
	{
		_parentPlatform = newPlatform;
		_movingPlatform.platformType = platformType;
		UpdateCurrentPlatform();
	}

	private void UpdateCurrentPlatform()
	{
		_movingPlatform.lastPlatform = _movingPlatform.platform;
		if ((bool)_parentPlatform)
		{
			_movingPlatform.platform = _parentPlatform;
		}
		else if (isGrounded && CanRideOn(groundCollider))
		{
			_movingPlatform.platform = groundCollider.attachedRigidbody;
		}
		else
		{
			_movingPlatform.platform = null;
		}
		if ((bool)_movingPlatform.platform)
		{
			Transform transform = _movingPlatform.platform.transform;
			_movingPlatform.position = updatedPosition;
			_movingPlatform.localPosition = transform.InverseTransformPoint(updatedPosition);
			_movingPlatform.rotation = updatedRotation;
			_movingPlatform.localRotation = Quaternion.Inverse(transform.rotation) * updatedRotation;
		}
	}

	private void UpdatePlatformMovement(float deltaTime)
	{
		Vector3 platformVelocity = _movingPlatform.platformVelocity;
		if (!_movingPlatform.platform)
		{
			_movingPlatform.platformVelocity = Vector3.zero;
		}
		else
		{
			Transform transform = _movingPlatform.platform.transform;
			Vector3 vector = transform.TransformPoint(_movingPlatform.localPosition) - _movingPlatform.position;
			_movingPlatform.platformVelocity = ((deltaTime > 0f) ? (vector / deltaTime) : Vector3.zero);
			if (impartPlatformRotation)
			{
				Quaternion quaternion2 = transform.rotation * _movingPlatform.localRotation * Quaternion.Inverse(_movingPlatform.rotation);
				if (!quaternion2.eulerAngles.isZero())
				{
					Quaternion quaternion3 = Quaternion.Euler(Vector3.Project((deltaTime > 0f) ? (quaternion2.eulerAngles * (MathF.PI / 180f) / deltaTime) : Vector3.zero, _characterUp) * (57.29578f * deltaTime));
					updatedRotation *= quaternion3;
				}
			}
		}
		if (impartPlatformMovement && _movingPlatform.platformVelocity.sqrMagnitude > 0f)
		{
			if (fastPlatformMove)
			{
				updatedPosition += _movingPlatform.platformVelocity * deltaTime;
			}
			else
			{
				IgnoreCurrentPlatform(ignore: true);
				MoveAndSlide(_movingPlatform.platformVelocity * deltaTime);
				IgnoreCurrentPlatform(ignore: false);
			}
		}
		if (impartPlatformVelocity)
		{
			Vector3 zero = Vector3.zero;
			if ((bool)_movingPlatform.lastPlatform && _movingPlatform.platform != _movingPlatform.lastPlatform)
			{
				zero -= _movingPlatform.platformVelocity;
				zero += platformVelocity;
			}
			if (_movingPlatform.lastPlatform == null && (bool)_movingPlatform.platform)
			{
				zero -= _movingPlatform.platformVelocity;
			}
			velocity += zero;
		}
	}

	private void ComputeDynamicCollisionResponse(ref CollisionResult inCollisionResult, out Vector3 characterImpulse, out Vector3 otherImpulse)
	{
		characterImpulse = default;
		otherImpulse = default;
		float num = 0f;
		Rigidbody rigidbody = inCollisionResult.rigidbody;
		if (!rigidbody.isKinematic || rigidbody.TryGetComponent<CharacterMovement>(out var _))
		{
			float mass = this.rigidbody.mass;
			num = mass / (mass + inCollisionResult.rigidbody.mass);
		}
		Vector3 normal = inCollisionResult.normal;
		float num2 = Vector3.Dot(inCollisionResult.velocity, normal);
		float num3 = Vector3.Dot(inCollisionResult.otherVelocity, normal);
		if (num2 < 0f)
		{
			characterImpulse += num2 * normal;
		}
		if (num3 > num2)
		{
			Vector3 vector = (num3 - num2) * normal;
			characterImpulse += vector * (1f - num);
			otherImpulse -= vector * num;
		}
	}

	private void SetDynamicCollisions()
	{
		enablePhysicsInteraction = true;
		physicsInteractionAffectsCharacters = true;
		if (pushForceScale <= 0f)
		{
			pushForceScale = 1f;
		}
	}

	private void ResolveDynamicCollisions()
	{
		if (!enablePhysicsInteraction)
		{
			return;
		}
		for (int i = 0; i < _collisionCount; i++)
		{
			ref CollisionResult reference = ref _collisionResults[i];
			if (reference.isWalkable)
			{
				continue;
			}
			Rigidbody rigidbody = reference.rigidbody;
			if (rigidbody == null)
			{
				continue;
			}
			ComputeDynamicCollisionResponse(ref reference, out var _, out var otherImpulse);
			if (rigidbody.TryGetComponent<CharacterMovement>(out var component))
			{
				if (collisionResponseCallback != null && collisionResponseCallback(reference.collider) && physicsInteractionAffectsCharacters)
				{
					component.AddForce(ImpulseLimit(otherImpulse) * pushForceScale, ForceMode.Impulse);
				}
			}
			else if (!rigidbody.isKinematic)
			{
				rigidbody.AddForceAtPosition(otherImpulse * pushForceScale, reference.point, ForceMode.VelocityChange);
			}
		}
		if (isGrounded)
		{
			velocity = velocity.projectedOnPlane(_characterUp);
		}
		velocity = ConstrainVectorToPlane(velocity);
	}

	private Vector3 ImpulseLimit(Vector3 impulse)
	{
		if (impulse.sqrMagnitude >= 9f)
		{
			Vector3 normalized = impulse.normalized;
			return new Vector3(normalized.x, (normalized.y > 0f) ? normalized.y : 0f, normalized.z);
		}
		return impulse;
	}

	public void SetPosition(Vector3 newPosition, bool updateGround = false)
	{
		_needsOverlapResolution = true;
		NavmeshCastReset();
		if (_cMovementLod == EcMovementLod.NPC)
		{
			SetNpcPosition(newPosition);
			return;
		}
		CharacterMovementRecord.DebugPosition("SetPosition", transform, newPosition);
		if (updateGround)
		{
			UpdateCachedFields();
			updatedPosition = newPosition;
			FindGround(updatedPosition, out var outGroundResult);
			UpdateCurrentGround(ref outGroundResult);
			AdjustGroundHeight();
			UpdateCurrentPlatform();
		}
		else
		{
			updatedPosition = newPosition;
		}
		CharacterMovementRecord.DebugPosition("SetPosition", transform, updatedPosition);
		rigidbody.position = updatedPosition;
		transform.position = updatedPosition;
		if (!collider.enabled)
		{
			Entity entity = EntityManager.GetEntity(entityId)?.entity;
			if (entity is HeroEntity && entity.IsValid())
			{
				_ = entity.data.active;
			}
		}
	}

	public void ForceMovement()
	{
		ClearMovementSlideIteration();
		Move(TimeManager.fixedDeltaTime);
	}

	public void ClearMovementSlideIteration()
	{
		_slideIteration = false;
		_prevSlideIteration = false;
	}

	public Vector3 GetPosition()
	{
		return transform.position;
	}

	public Vector3 GetFootPosition()
	{
		return transform.position - transform.up * 0.021499999f + updatedRotation * _rootTransformOffset;
	}

	public Vector3 GetFootOffset()
	{
		return _transformWithCollierBottomOffset;
	}

	private void RefreshTransformWithCollierBottomOffset()
	{
		Bounds bounds = collider.bounds;
		Vector3 vector = bounds.center;
		float num = Mathf.Min(bounds.extents.x, bounds.extents.z);
		float num2 = Mathf.Max(height, num * 2f);
		if (collider is CapsuleCollider capsuleCollider)
		{
			vector = transform.TransformPoint(capsuleCollider.center);
			num = Mathf.Min(transform.lossyScale.x, transform.lossyScale.z) * capsuleCollider.radius;
			num2 = Mathf.Max(transform.lossyScale.y * capsuleCollider.height, height, num * 2f);
		}
		float num3 = num2 - num * 2f;
		Vector3 vector2 = vector - Vector3.up * (num3 * 0.5f) - Vector3.up * num;
		_transformWithCollierBottomOffset = transform.position - vector2 + 0.5f * transform.up * 0.019f + updatedRotation * _rootTransformOffset;
	}

	public void SetRotation(Quaternion newRotation)
	{
		updatedRotation = newRotation;
		if (newRotation != Quaternion.identity)
		{
			Quaternion normalized = updatedRotation.normalized;
			if (!float.IsNaN(normalized.x) && !float.IsNaN(normalized.y) && !float.IsNaN(normalized.z))
			{
				rigidbody.rotation = updatedRotation.normalized;
			}
			else
			{
				rigidbody.rotation = Quaternion.identity;
			}
		}
		else
		{
			rigidbody.rotation = Quaternion.identity;
		}
		transform.rotation = updatedRotation;
	}

	public Vector3 GetRootPosition()
	{
		if (_rootTransform != null)
		{
			return _rootTransform.localPosition;
		}
		return Vector3.zero;
	}

	public Quaternion GetRotation()
	{
		return transform.rotation;
	}

	public void SetPositionAndRotation(Vector3 newPosition, Quaternion newRotation, bool updateGround = false, bool isWriteBack = false)
	{
		if (updateGround)
		{
			UpdateCachedFields();
			updatedPosition = newPosition;
			updatedRotation = newRotation;
			FindGround(updatedPosition, out var outGroundResult);
			UpdateCurrentGround(ref outGroundResult);
			AdjustGroundHeight();
			UpdateCurrentPlatform();
		}
		else
		{
			updatedPosition = newPosition;
			updatedRotation = newRotation;
		}
		CharacterMovementRecord.DebugPosition("SetPositionAndRotation", transform, updatedPosition);
		rigidbody.position = updatedPosition;
		if (updatedRotation != Quaternion.identity)
		{
			rigidbody.rotation = updatedRotation;
		}
		if (updatedRotation != Quaternion.identity)
		{
			transform.SetPositionAndRotation(updatedPosition, updatedRotation);
		}
		else
		{
			transform.position = updatedPosition;
		}
		if (findGroundThisFrame)
		{
			_lastGroundCheckPosition = updatedPosition;
		}
		if (!collider.enabled)
		{
			Entity entity = EntityManager.GetEntity(entityId)?.entity;
			if (entity is HeroEntity && entity.IsValid() && !entity.data.active)
			{
				_ = velocity.sqrMagnitude;
				_ = 0f;
			}
		}
	}

	public void RotateTowardsOrientToMovement(Vector3 worldDirection, float maxDegreesDelta, bool updateYawOnly = true)
	{
		Vector3 up = transform.up;
		if (updateYawOnly)
		{
			worldDirection = worldDirection.projectedOnPlane(up);
		}
		if (worldDirection == Vector3.zero)
		{
			if (!targetRotation.Equals(rotation))
			{
				rotation = Quaternion.RotateTowards(rotation, targetRotation, maxDegreesDelta);
			}
		}
		else
		{
			Quaternion quaternion2 = Quaternion.LookRotation(Vector3.Slerp(transform.forward, worldDirection, 1f - Mathf.Exp(0f - maxDegreesDelta)).normalized, up);
			targetRotation = quaternion2;
			rotation = targetRotation;
		}
	}

	public void RotateTowards(Vector3 worldDirection, float maxDegreesDelta, bool updateYawOnly = true)
	{
		Vector3 up = transform.up;
		if (updateYawOnly)
		{
			worldDirection = worldDirection.projectedOnPlane(up);
		}
		if (worldDirection == Vector3.zero)
		{
			if (!targetRotation.Equals(rotation))
			{
				rotation = Quaternion.RotateTowards(rotation, targetRotation, maxDegreesDelta);
			}
		}
		else
		{
			Quaternion quaternion2 = Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, worldDirection, maxDegreesDelta, 0f), up);
			targetRotation = quaternion2;
			rotation = targetRotation;
		}
	}

	private void UpdateCachedFields()
	{
		_hasLanded = false;
		_foundGround = default;
		updatedPosition = transform.position;
		updatedRotation = transform.rotation;
		_characterUp = updatedRotation * Vector3.up;
		_transformedCapsuleCenter = updatedRotation * _capsuleCenter;
		_transformedCapsuleTopCenter = updatedRotation * _capsuleTopCenter;
		_transformedCapsuleBottomCenter = updatedRotation * _capsuleBottomCenter;
		ResetCollisionFlags();
	}

	public void ClearAccumulatedForces()
	{
		_pendingForces = Vector3.zero;
		_pendingImpulses = Vector3.zero;
		_pendingLaunchVelocity = Vector3.zero;
		_usePendingLaunchVelocity = false;
	}

	public void AddForce(Vector3 force, ForceMode forceMode = ForceMode.Force)
	{
		switch (forceMode)
		{
		case ForceMode.Force:
			_pendingForces += force / rigidbody.mass;
			break;
		case ForceMode.Acceleration:
			_pendingForces += force;
			break;
		case ForceMode.Impulse:
			_pendingImpulses += force / rigidbody.mass;
			break;
		case ForceMode.VelocityChange:
			_pendingImpulses += force;
			break;
		case (ForceMode)3:
		case (ForceMode)4:
			break;
		}
	}

	public void AddExplosionForce(float forceMagnitude, Vector3 origin, float explosionRadius, ForceMode forceMode = ForceMode.Force)
	{
		Vector3 vector = worldCenter - origin;
		float t = Mathf.InverseLerp(0f, explosionRadius, vector.magnitude);
		float num = Mathf.Lerp(forceMagnitude, 0f, t);
		if (num > 0f)
		{
			AddForce(vector.normalized * num, forceMode);
		}
	}

	public void LaunchCharacter(Vector3 launchVelocity, bool overrideVerticalVelocity = false, bool overrideLateralVelocity = false)
	{
		Vector3 vector = launchVelocity;
		Vector3 up = transform.up;
		if (!overrideLateralVelocity)
		{
			vector += velocity.projectedOnPlane(up);
		}
		if (!overrideVerticalVelocity)
		{
			vector += velocity.projectedOn(up);
		}
		_pendingLaunchVelocity = vector;
	}

	private void UpdateVelocity(Vector3 newVelocity, float deltaTime)
	{
		velocity = newVelocity;
		velocity += _pendingForces * deltaTime;
		velocity += _pendingImpulses;
		if (_usePendingLaunchVelocity)
		{
			velocity = _pendingLaunchVelocity;
		}
		ClearAccumulatedForces();
		velocity = ConstrainVectorToPlane(velocity);
	}

	public CollisionFlags Move(Vector3 newVelocity, float deltaTime = 0f)
	{
		_noDistanceCheck = false;
		_prevSlideIteration = _slideIteration;
		UpdateCachedFields();
		CharacterMovementRecord.DebugPositionV("Move", transform, newVelocity);
		ClearCollisionResults();
		UpdateVelocity(newVelocity, deltaTime);
		UpdatePlatformMovement(deltaTime);
		PerformMovement(deltaTime);
		if (isGrounded || _hasLanded)
		{
			FindGround(updatedPosition, out _foundGround);
		}
		UpdateCurrentGround(ref _foundGround);
		if (_unconstrainedTimer > 0f)
		{
			_unconstrainedTimer -= deltaTime;
			if (_unconstrainedTimer <= 0f)
			{
				_unconstrainedTimer = 0f;
			}
		}
		if (!_noDistanceCheck)
		{
			AdjustGroundHeight();
		}
		UpdateCurrentPlatform();
		ResolveDynamicCollisions();
		if (!_noDistanceCheck)
		{
			PreventPenetration(deltaTime);
		}
		SetPositionAndRotation(updatedPosition, updatedRotation);
		OnCollided();
		if (!wasOnWalkableGround && isOnGround)
		{
			OnFoundGround();
		}
		return collisionFlags;
	}

	public void SetCMovementLod(EcMovementLod lod)
	{
		if (_cMovementLod != lod)
		{
			NavmeshCastReset();
			_cMovementLod = lod;
		}
	}

	public CollisionFlags Move(float deltaTime = 0f)
	{
		if (deltaTime <= 0f)
		{
			return CollisionFlags.None;
		}
		AliveEntity aliveEntity = EntityManager.GetAliveEntity(entityId)?.GetEntity<AliveEntity>();
		if (_cMovementLod == EcMovementLod.NPC && ((aliveEntity != null && aliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground) || (aliveEntity != null && aliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.WaterSurface)))
		{
			return NpcMove(deltaTime);
		}
		if (Macro.FAST_GROUND_FOR_NPC && aliveEntity != null && aliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
		{
			GroundCheckImmdiately(updatedPosition, out var newPos);
			if (newPos.y > updatedPosition.y)
			{
				updatedPosition = newPos;
			}
		}
		return Move(velocity, deltaTime);
	}

	public CollisionFlags SimpleMove(Vector3 desiredVelocity, float maxSpeed, float acceleration, float deceleration, float friction, float brakingFriction, Vector3 gravity = default(Vector3), bool onlyHorizontal = true, float deltaTime = 0f)
	{
		if (deltaTime == 0f)
		{
			deltaTime = Time.deltaTime;
		}
		if (isGrounded)
		{
			velocity = CalcVelocity(velocity, desiredVelocity, maxSpeed, acceleration, deceleration, friction, brakingFriction, deltaTime);
		}
		else
		{
			Vector3 planeNormal = -1f * gravity.normalized;
			Vector3 currentVelocity = (onlyHorizontal ? velocity.projectedOnPlane(planeNormal) : velocity);
			if (onlyHorizontal)
			{
				desiredVelocity = desiredVelocity.projectedOnPlane(planeNormal);
			}
			if (isOnGround)
			{
				Vector3 vector = groundNormal;
				if (desiredVelocity.dot(vector) < 0f)
				{
					vector = vector.projectedOnPlane(planeNormal).normalized;
					desiredVelocity = desiredVelocity.projectedOnPlane(vector);
				}
			}
			currentVelocity = CalcVelocity(currentVelocity, desiredVelocity, maxSpeed, acceleration, deceleration, friction, brakingFriction, deltaTime);
			if (onlyHorizontal)
			{
				velocity += Vector3.ProjectOnPlane(currentVelocity - velocity, planeNormal);
			}
			else
			{
				velocity += currentVelocity - velocity;
			}
			velocity += gravity * deltaTime;
		}
		return Move(deltaTime);
	}

	public State GetState()
	{
		return new State(updatedPosition, updatedRotation, velocity, _isConstrainedToGround, _unconstrainedTimer, _currentGround.hitGround, _currentGround.isWalkable, _currentGround.normal);
	}

	public void SetState(in State inState)
	{
		SetPositionAndRotation(inState.position, inState.rotation);
		velocity = inState.velocity;
		_isConstrainedToGround = inState.isConstrainedToGround;
		_unconstrainedTimer = inState.unconstrainedTimer;
		_currentGround.validResult = true;
		_currentGround.hitGround = inState.hitGround;
		_currentGround.isWalkable = inState.isWalkable;
		_currentGround.hitResult.normal = inState.groundNormal;
	}

	public Collider[] GetPhysicsVolumeOverlaps()
	{
		Vector3 point = updatedPosition + _transformedCapsuleTopCenter;
		Physics.OverlapCapsuleNonAlloc(updatedPosition + _transformedCapsuleBottomCenter, point, _radius, _physicsVolumeOverlaps, _physicsVolumeCollisionLayers, triggerInteraction);
		return _physicsVolumeOverlaps;
	}

	[ContextMenu("Init Collision Layers from Collision Matrix")]
	private void InitCollisionMask()
	{
		int layer = gameObject.layer;
		_collisionLayers = 0;
		for (int i = 0; i < 32; i++)
		{
			if (!Physics.GetIgnoreLayerCollision(layer, i))
			{
				_collisionLayers = (int)_collisionLayers | (1 << i);
			}
		}
	}

	public void Reset()
	{
		SetDimensions(0.6f, 2f);
		SetPlaneConstraint(PlaneConstraint.None, Vector3.zero);
		_perchAdditionalHeight = 0.4f;
		_triggerInteraction = QueryTriggerInteraction.Ignore;
		_advanced.Reset();
		_isConstrainedToGround = true;
		_pushForceScale = 1f;
		_prevSlideIteration = false;
		_slideIteration = false;
		_startPenetratingCorrect = false;
		NavmeshCastReset();
	}

	public void OnValidate()
	{
		SetDimensions(_radius, _height);
		SetPlaneConstraint(_planeConstraint, _constraintPlaneNormal);
		slopeLimit = _slopeLimit;
		stepOffset = _stepOffset;
		perchOffset = _perchOffset;
		perchAdditionalHeight = _perchAdditionalHeight;
		_advanced.OnValidate();
	}

	private void Awake()
	{
		_preventPenetrationMask = 1025;
		CacheComponents();
		SetDimensions(_radius, _height);
		SetPlaneConstraint(_planeConstraint, _constraintPlaneNormal);
	}

	public void SetPreventPenetrationMask(int preventPenetrationMask)
	{
		_preventPenetrationMask = preventPenetrationMask;
	}

	private void Start()
	{
		SetDynamicCollisions();
	}

	private void OnEnable()
	{
		updatedPosition = transform.position;
		updatedRotation = transform.rotation;
		NavmeshCastReset();
	}

	private void OnDisable()
	{
		NavmeshCastReset();
	}

	private void NavmeshCastReset()
	{
		m_NavmeshCastNode = null;
		m_NavmeshCastAnchor = float3.zero;
	}

	public float3 NavmeshCast(bool _validate, float3 _src, float3 _dst, out bool _sucesssful)
	{
		if (DebugCmdManager.blockCliffProtect)
		{
			_sucesssful = true;
			return _dst;
		}
		return InternalNavMeshCast(_validate, _src, _dst, out _sucesssful);
	}

	private float3 InternalNavMeshCast(bool _validate, float3 _src, float3 _dst, out bool _sucesssful)
	{
		_sucesssful = false;
		if ((_dst - _src).sqrmagnitude() < 1.0000001E-06f)
		{
			return _dst;
		}
		_validate = m_NavmeshCast switch
		{
			ENavmeshCastMode.Disable => false, 
			ENavmeshCastMode.Force => true, 
			_ => _validate, 
		};
		TriangleMeshNode navmeshCastNode = m_NavmeshCastNode;
		if (navmeshCastNode != null && navmeshCastNode.Destroyed)
		{
			NavmeshCastReset();
		}
		if (m_NavmeshCastValid != _validate)
		{
			if (!_validate)
			{
				NavmeshCastReset();
			}
			else
			{
				float3 float5 = (float3)GetFootOffset() + (radius + height) * kfloat3.up;
				float3 float6 = _src + float5;
				GBox box = GBox.Minmax(float6 + kfloat3.down * kStatusCheckDistance, float6);
				if (PathFinder.QueryValidTriangleNode(box.Resize(box.size + new float3(1f, 0f, 1f) * kNavmeshCharacterRadius), out var _validTriangle))
				{
					m_NavmeshCastNode = _validTriangle;
					m_NavmeshCastAnchor = _src.setY(UGeometry.PlaneRayDistance(_validTriangle.GetPlane(), new GRay(_src.setY(0f), kfloat3.up)));
				}
			}
		}
		_sucesssful = m_NavmeshCastValid;
		if (!m_NavmeshCastValid)
		{
			return _dst;
		}
		float3 value = _dst - m_NavmeshCastAnchor;
		if (PathFinder.MoveAloneNavmeshXZProjection(m_NavmeshCastAnchor, value.setY(0f), ref m_NavmeshCastNode, ref m_NavmeshCastAnchor, kNavmeshCharacterRadius))
		{
			m_NavmeshCastAnchor = m_NavmeshCastAnchor.setY(UGeometry.PlaneRayDistance(m_NavmeshCastNode.GetPlane(), new GRay(m_NavmeshCastAnchor.setY(0f), kfloat3.up)));
		}
		return m_NavmeshCastAnchor.setY(_dst.y);
	}

	private void DrawNavmeshCastGizmos()
	{
		if (m_NavmeshCastValid)
		{
			Gizmos.matrix = Matrix4x4.identity;
			Gizmos.color = KColor.kMediumAquamarine;
			Gizmos.DrawWireSphere(m_NavmeshCastAnchor, 0.1f);
			Gizmos.DrawLine(m_NavmeshCastAnchor, transform.position);
			Gizmos.color = KColor.kMediumAquamarine.SetA(0.1f);
			GTriangle triangleWS = m_NavmeshCastNode.GetTriangleWS();
			triangleWS.DrawGizmos();
			UGizmos.DrawArrow(triangleWS.baryCentre, triangleWS.normal, 0.5f, 0.02f);
		}
	}

	public bool ValidateInitialPoint(Vector3 worldPosition, out InitialPointValidationResult result, EUnstuckMode mode = EUnstuckMode.All, float radius = 10f)
	{
		UpdateCachedFields();
		return TryResolveInitialPoint(worldPosition, mode, radius, out result);
	}

	public bool Unstuck(Vector3 worldPosition, EUnstuckMode mode, out InitialPointValidationResult result, float radius = 10f)
	{
		if (!ValidateInitialPoint(worldPosition, out result, mode, radius))
		{
			return false;
		}
		if (updatedPosition == result.validPosition)
		{
			return true;
		}
		result.validPosition = SetValidatedPosition(result.validPosition);
		return true;
	}

	[InspectorButtonRuntime(false)]
	private void Unstuck(EUnstuckMode mode = EUnstuckMode.All, float radius = 10f)
	{
		if (!Unstuck(updatedPosition, mode, out var result, radius))
		{
			Debug.LogError($"[CharacterMovement] Unstuck failed at {result.originalPosition}: {result.reason}", this);
			return;
		}
		if (!result.positionChanged)
		{
			Debug.Log($"[CharacterMovement] Position is valid: {result.originalPosition}. {result.reason}", this);
			return;
		}
		if (result.resolvedBy == EUnstuckMode.None)
		{
			Debug.Log($"[CharacterMovement] Position cannot be used directly; Y corrected within tolerance: {result.originalPosition} -> {result.validPosition}. {result.reason}", this);
			return;
		}
		Debug.Log($"[CharacterMovement] Unstuck resolved by {result.resolvedBy}: {result.originalPosition} -> {result.validPosition}. {result.reason}", this);
	}

	private bool TryResolveInitialPoint(Vector3 originalPosition, EUnstuckMode mode, float radius, out InitialPointValidationResult result)
	{
		result = new InitialPointValidationResult
		{
			originalPosition = originalPosition,
			validPosition = originalPosition,
			reason = string.Empty,
			resolvedBy = EUnstuckMode.None
		};
		if (!ValidateInitialPointSearchRadius(mode, radius, out result.reason))
		{
			return false;
		}
		if (!IsFinite(originalPosition))
		{
			result.reason = TDWordsTable.Get("bigworld_coordinate_nan_infinity_1");
			return false;
		}
		if (!_detectCollisions)
		{
			result.reason = TDWordsTable.Get("bigworld_collision_not_enabled_1");
			return false;
		}
		if (!WorldSceneManager.IsInCollisionArea(originalPosition))
		{
			result.reason = TDWordsTable.Get("bigworld_physics_not_streamed");
			return false;
		}
		string reason = string.Empty;
		if (TryValidateGeometryPoint(originalPosition, out var validPosition, out reason, 1.5f, 2f))
		{
			SetInitialPointValidationSuccess(ref result, validPosition, EUnstuckMode.None);
			result.reason = reason;
			return true;
		}
		result.reason = reason;
		if (TryResolveFallback(originalPosition, mode, radius, out var validPosition2, out var resolvedBy))
		{
			SetInitialPointValidationSuccess(ref result, validPosition2, resolvedBy);
			return false;
		}
		result.reason = GetInitialPointValidationFailureReason(mode, reason);
		return false;
	}

	private bool TryResolveFallback(Vector3 origin, EUnstuckMode mode, float radius, out Vector3 validPosition, out EUnstuckMode resolvedBy)
	{
		validPosition = origin;
		resolvedBy = EUnstuckMode.None;
		if ((mode & EUnstuckMode.Depenetration) != 0 && TryResolveDepenetration(origin, out validPosition))
		{
			resolvedBy = EUnstuckMode.Depenetration;
			return true;
		}
		if ((mode & EUnstuckMode.NearbyGeometrySearch) != 0 && TryResolveNearbyGeometry(origin, radius, 32, out validPosition))
		{
			resolvedBy = EUnstuckMode.NearbyGeometrySearch;
			return true;
		}
		if ((mode & EUnstuckMode.NearbyNavMeshSearch) != 0 && TryResolveNearbyNavMesh(origin, radius, out validPosition))
		{
			resolvedBy = EUnstuckMode.NearbyNavMeshSearch;
			return true;
		}
		return false;
	}

	private bool TryResolveDepenetration(Vector3 origin, out Vector3 validPosition)
	{
		validPosition = origin;
		float num = Mathf.Max(0.01f, _radius - 0.02f);
		float num2 = Mathf.Max(num * 2f, _height - 0.04f);
		int num3 = InitialPointOverlapTest(origin + _characterUp * 0.02f, updatedRotation, num, num2, out var saturated);
		if (!saturated && num3 > 0)
		{
			return TryFindDepenetratedPosition(origin, _initialPointOverlaps, num3, out validPosition);
		}
		return false;
	}

	private bool TryResolveNearbyGeometry(Vector3 origin, float radius, int sampleCount, out Vector3 validPosition)
	{
		return PhysicalUtility.TryFindNearbyValidPosition(origin, Vector3.one * radius, sampleCount, TryValidateDefaultGeometryPoint, out validPosition);
	}

	private bool TryResolveNearbyNavMesh(Vector3 origin, float searchRadius, out Vector3 validPosition)
	{
		validPosition = origin;
		if (!IsFinite(origin))
		{
			return false;
		}
		if (!PhysicalUtility.TryGetClosestWalkableGround(origin, out var target, searchRadius) || !HasInitialPointClearance(target, out var _))
		{
			return false;
		}
		validPosition = target;
		return true;
	}

	private static bool ValidateInitialPointSearchRadius(EUnstuckMode mode, float radius, out string reason)
	{
		reason = string.Empty;
		if ((mode & (EUnstuckMode.NearbyGeometrySearch | EUnstuckMode.NearbyNavMeshSearch)) != 0 && (!float.IsFinite(radius) || radius <= 0f))
		{
			reason = TDWordsTable.Get("bigworld_search_radius_invalid");
			return false;
		}
		return true;
	}

	private static void SetInitialPointValidationSuccess(ref InitialPointValidationResult result, Vector3 validPosition, EUnstuckMode resolvedBy)
	{
		result.validPosition = validPosition;
		result.resolvedBy = resolvedBy;
	}

	private static string GetInitialPointValidationFailureReason(EUnstuckMode mode, string geometryReason)
	{
		if (mode == EUnstuckMode.None)
		{
			return TDWordsTable.Get("bigworld_geometry_invalid", geometryReason);
		}
		string text = TDWordsTable.Get("bigworld_no_valid_position_found", mode);
		if (!string.IsNullOrEmpty(geometryReason))
		{
			return TDWordsTable.Get("bigworld_geometry_invalid_with_reason", text, geometryReason);
		}
		return text;
	}

	private bool TryFindDepenetratedPosition(Vector3 initialPosition, Collider[] blockers, int blockerCount, out Vector3 validPosition)
	{
		validPosition = initialPosition;
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < blockerCount && i < blockers.Length; i++)
		{
			Collider collider = blockers[i];
			if ((bool)collider && ComputeMTD(initialPosition, updatedRotation, collider, collider.transform, out var mtdDirection, out var mtdDistance))
			{
				Vector3 vector = mtdDirection * (mtdDistance + 0.00125f);
				zero += vector;
				if (TryValidateDefaultGeometryPoint(initialPosition + vector, out validPosition))
				{
					return true;
				}
			}
		}
		if (!zero.isZero())
		{
			return TryValidateDefaultGeometryPoint(initialPosition + zero, out validPosition);
		}
		return false;
	}

	private Vector3 SetValidatedPosition(Vector3 validPosition)
	{
		velocity = Vector3.zero;
		ClearAccumulatedForces();
		SetPosition(validPosition);
		return updatedPosition;
	}

	private bool TryValidateDefaultGeometryPoint(Vector3 position, out Vector3 validPosition)
	{
		string reason;
		return TryValidateGeometryPoint(position, out validPosition, out reason, 1.5f, 2f);
	}

	private bool TryValidateGeometryPoint(Vector3 position, out Vector3 validPosition, out string reason, float maxStepUp, float downwardDepth)
	{
		validPosition = position;
		reason = string.Empty;
		if (!IsFinite(position))
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_coordinate_nan_infinity_2"), out reason);
		}
		if (!_detectCollisions)
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_collision_not_enabled_2"), out reason);
		}
		if (!float.IsFinite(maxStepUp) || !float.IsFinite(downwardDepth) || maxStepUp < 0f || downwardDepth < 0f)
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_geometry_params_invalid"), out reason);
		}
		if (!WorldSceneManager.IsInCollisionArea(position))
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_physics_not_streamed_2"), out reason);
		}
		if (TryValidateInitialPointInWater(position, out var isWaterPosition, out reason))
		{
			return true;
		}
		if (isWaterPosition)
		{
			return false;
		}
		float num = maxStepUp + downwardDepth;
		ComputeGroundDistance(position + _characterUp * maxStepUp, _radius * 0.95f, num, num, out var outGroundResult);
		if (!outGroundResult.validResult)
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_no_ground_found_downward"), out reason);
		}
		if (!outGroundResult.isWalkableGround)
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_ground_slope_not_walkable"), out reason);
		}
		if (!PhysicalUtility.ValidateWalkableSurface(outGroundResult.collider, out reason))
		{
			return false;
		}
		float num2 = outGroundResult.GetDistanceToGround() - maxStepUp;
		validPosition = ((num2 >= 0.019f && num2 <= 0.024f) ? position : (position + _characterUp * (0.021499999f - num2)));
		float num3 = Vector3.Dot(validPosition - position, _characterUp);
		if (num3 > maxStepUp + 0.02f)
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_ground_up_correction_exceeded", maxStepUp), out reason);
		}
		if (num3 < 0f - downwardDepth - 0.02f)
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_ground_down_correction_exceeded", downwardDepth), out reason);
		}
		if (!IsWithinEdgeTolerance(validPosition, outGroundResult.point, _radius))
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_point_too_close_to_edge"), out reason);
		}
		if (!HasInitialPointClearance(validPosition, out reason))
		{
			return false;
		}
		if (Mathf.Approximately(num3, 0f))
		{
			return true;
		}
		string arg = (outGroundResult.collider ? outGroundResult.collider.name : "Unknown");
		reason = TDWordsTable.Get("bigworld_ground_height_calibrated", arg, num2, num3);
		return true;
	}

	private bool TryValidateInitialPointInWater(Vector3 worldPosition, out bool isWaterPosition, out string reason)
	{
		isWaterPosition = false;
		reason = string.Empty;
		WorldSceneManager.GetPositionHeight(worldPosition + _characterUp * _height, out var num, out var waterDepth);
		if (Mathf.Approximately(num, float.MinValue) || Mathf.Approximately(waterDepth, float.MinValue) || waterDepth < 0f)
		{
			return false;
		}
		float num2 = num + waterDepth;
		if (worldPosition.y < num - 0.05f || worldPosition.y > num2 + 0.05f)
		{
			return false;
		}
		isWaterPosition = true;
		if (!HasInitialPointClearance(worldPosition, out reason))
		{
			return false;
		}
		reason = TDWordsTable.Get("bigworld_water_point_valid", worldPosition.y, num, num2);
		return true;
	}

	private bool HasInitialPointClearance(Vector3 position, out string reason)
	{
		float num = Mathf.Max(0.01f, _radius - 0.02f);
		float num2 = Mathf.Max(num * 2f, _height - 0.04f);
		int num3 = InitialPointOverlapTest(position + _characterUp * 0.02f, updatedRotation, num, num2, out var saturated);
		if (saturated)
		{
			return FailGeometryValidation(TDWordsTable.Get("bigworld_overlap_query_capacity_reached", 128), out reason);
		}
		if (num3 == 0)
		{
			reason = string.Empty;
			return true;
		}
		Collider collider = _initialPointOverlaps[0];
		return FailGeometryValidation(collider ? TDWordsTable.Get("bigworld_capsule_overlap_with_blocker", collider.name, LayerMask.LayerToName(collider.gameObject.layer)) : TDWordsTable.Get("bigworld_capsule_overlap_blocker"), out reason);
	}

	private int InitialPointOverlapTest(Vector3 position, Quaternion rotation, float radius, float height, out bool saturated)
	{
		if (_initialPointOverlaps == null)
		{
			_initialPointOverlaps = new Collider[128];
		}
		MakeCapsule(radius, height, _rootTransformOffset, out var _, out var bottomCenter, out var topCenter);
		int num = Physics.OverlapCapsuleNonAlloc(position + rotation * bottomCenter, position + rotation * topCenter, radius, _initialPointOverlaps, _collisionLayers, triggerInteraction);
		saturated = num >= _initialPointOverlaps.Length;
		int num2 = Mathf.Min(num, _initialPointOverlaps.Length);
		for (int i = 0; i < num2; i++)
		{
			if (ShouldFilter(_initialPointOverlaps[i]))
			{
				if (i < --num2)
				{
					_initialPointOverlaps[i] = _initialPointOverlaps[num2];
				}
				i--;
			}
		}
		return num2;
	}

	private static bool FailGeometryValidation(string message, out string reason)
	{
		reason = message;
		return false;
	}

	private void InitializeNPCMovement()
	{
		_isInitialized = true;
		_lastValidGroundPosition = transform.position;
		_cachedGroundNormal = Vector3.up;
		_positionHistory = new Vector3[10];
		_timeHistory = new float[10];
		for (int i = 0; i < 10; i++)
		{
			_positionHistory[i] = transform.position;
			_timeHistory[i] = Time.time;
		}
		SyncPlatformLocalSpace();
	}

	public void SetNPCLocalSpaceTransform(Transform moveplatform)
	{
		_npcPlatform = moveplatform;
		SyncPlatformLocalSpace();
	}

	private void SyncPlatformLocalSpace()
	{
		if ((bool)_npcPlatform)
		{
			_npcLocalPos = _npcPlatform.InverseTransformPoint(updatedPosition);
			_npcLocalRot = _npcPlatform.transform.forward.toXZ();
		}
	}

	private void UpdateNPCPlatformMovement()
	{
		if ((bool)_npcPlatform)
		{
			float num = _npcPlatform.transform.eulerAngles.y - Quaternion.LookRotation(_npcLocalRot).eulerAngles.y;
			updatedPosition = _npcPlatform.TransformPoint(_npcLocalPos);
			updatedRotation = Quaternion.Euler(updatedRotation.eulerAngles + num * Vector3.up);
		}
	}

	public void SetIgnoreNavMeshLimit(bool enable)
	{
		ignoreNavMeshLimit = enable;
	}

	private CollisionFlags NpcMove(float deltaTime = 0f)
	{
		if (isGrounded)
		{
			return GroundNpcMove(deltaTime);
		}
		if (Macro.FAST_GROUND_FOR_NPC)
		{
			GroundCheckImmdiately(updatedPosition, out var newPos);
			updatedPosition = newPos;
		}
		velocity = new Vector3(velocity.x, 0f, velocity.z);
		CollisionFlags result = GroundNpcMove(deltaTime);
		AliveEntity entity = EntityManager.GetAliveEntity(entityId).GetEntity<AliveEntity>();
		if (WorldSceneManager.IsInCollisionArea(updatedPosition) && velocity.magnitude <= _advanced.minMoveDistance && entity.data.characterControlProperty.applyGravity)
		{
			AsyncGroundCheck();
		}
		return result;
	}

	private CollisionFlags GroundNpcMove(float deltaTime = 0f)
	{
		if (_unconstrainedTimer > 0f)
		{
			_unconstrainedTimer -= deltaTime;
			if (_unconstrainedTimer <= 0f)
			{
				_unconstrainedTimer = 0f;
			}
		}
		UpdateNPCPlatformMovement();
		if (velocity.magnitude <= _advanced.minMoveDistance + 0.001f || velocity.IsFastNaN())
		{
			if ((bool)_npcPlatform)
			{
				transform.position = updatedPosition;
				transform.rotation = updatedRotation;
				SyncPlatformLocalSpace();
			}
			EntityHandle entity = EntityManager.GetEntity(entityId);
			if (entity != null && entity.IsValid() && entity.GetData<AliveData>().controlProperty.CanWaterSurface)
			{
				Vector3 tar = updatedPosition - Vector3.up * radius;
				restrictNPCMoveEndBehaviorCallback?.Invoke(0f, updatedPosition, ref tar);
				if (entity.GetData<AliveData>().characterControlProperty.IsInWater())
				{
					updatedPosition = tar;
				}
			}
			return CollisionFlags.None;
		}
		if (enableAsyncGroundCheck && Singleton<AsyncCapsulecastManager>.isInstanced && !ignoreNavMeshLimit)
		{
			if (Macro.USE_NAV_MOVE_FOR_NPC)
			{
				return NpcMoveNav(deltaTime);
			}
			return NpcMoveWithAsyncGroundCheck(deltaTime);
		}
		return NpcMoveBasic(deltaTime);
	}

	private CollisionFlags NpcMoveWithAsyncGroundCheck(float deltaTime)
	{
		if (!_isInitialized)
		{
			InitializeNPCMovement();
		}
		if (float.IsNaN(velocity.x))
		{
			return CollisionFlags.None;
		}
		NpcUpdateCachedFields();
		Vector3 vector = velocity * deltaTime;
		if (_cachedGroundNormal.y > 0.01f)
		{
			vector.y = (0f - (vector.x * _cachedGroundNormal.x + vector.z * _cachedGroundNormal.z)) / _cachedGroundNormal.y;
		}
		Vector3 vector2 = updatedPosition + vector;
		RecordPositionHistory(vector2);
		float num = capsuleHeight * 0.5f;
		Vector3 vector3 = vector2 - GetFootOffset() + Vector3.up * num;
		Vector3 point = vector3 - Vector3.up * (num - capsuleRadius);
		Vector3 vector4 = vector3 + Vector3.up * (num - capsuleRadius);
		if (vector.y < 0f)
		{
			point += Vector3.up * capsuleHeight;
			vector4 -= Vector3.up * vector.y;
			if (point.y > vector4.y)
			{
				point.y = vector4.y;
			}
		}
		else
		{
			point = vector4;
		}
		Vector3 sweepDirection = -1f * _characterUp;
		if (ShouldRequestGroundCheck())
		{
			RequestAsyncGroundCheck(vector2, point, vector4, sweepDirection, 2f * capsuleHeight);
		}
		updatedPosition = vector2;
		SyncPlatformLocalSpace();
		transform.position = updatedPosition;
		return CollisionFlags.None;
	}

	private void NpcUpdateCachedFields()
	{
		updatedPosition = transform.position;
		updatedRotation = transform.rotation;
		_characterUp = updatedRotation * Vector3.up;
		_transformedCapsuleCenter = updatedRotation * _capsuleCenter;
		_transformedCapsuleTopCenter = updatedRotation * _capsuleTopCenter;
		_transformedCapsuleBottomCenter = updatedRotation * _capsuleBottomCenter;
		ResetCollisionFlags();
	}

	public void AsyncGroundCheck()
	{
		if (!_isInitialized)
		{
			InitializeNPCMovement();
		}
		if (CheckNeedGroundedByWorldNpcSettings() && !AzurWorld.HomeDormMgr.IsInDorm)
		{
			NpcUpdateCachedFields();
			Vector3 vector = updatedPosition;
			RecordPositionHistory(vector);
			Vector3 vector2 = vector - GetFootOffset() + (capsuleHeight + capsuleRadius) * Vector3.up;
			Vector3 sweepDirection = -1f * Vector3.up;
			if (ShouldRequestGroundCheck())
			{
				RequestAsyncGroundCheck(vector, vector2, vector2, sweepDirection, 2f * capsuleHeight);
			}
			updatedPosition = vector;
			transform.position = updatedPosition;
		}
	}

	public bool GroundCheckImmdiately(Vector3 oldPos, out Vector3 newPos)
	{
		newPos = oldPos;
		if (!CheckNeedGroundedByWorldNpcSettings())
		{
			return true;
		}
		if (AzurWorld.HomeDormMgr.IsInDorm)
		{
			return true;
		}
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null && entity.GetEntity<AliveEntity>()?.data.unitConfig.disableMove == 1)
		{
			return true;
		}
		if (!WorldSceneManager.IsInCollisionArea(oldPos))
		{
			return false;
		}
		LayerMask groundLayerMask = AsyncCapsulecastManager.groundLayerMask;
		float num = capsuleHeight * 0.5f;
		Vector3 vector = oldPos - GetFootOffset() + num * Vector3.up + Vector3.up * (num + capsuleRadius);
		Vector3 direction = -1f * Vector3.up;
		RaycastHit[] array = new RaycastHit[8];
		int num2 = Physics.SphereCastNonAlloc(vector, capsuleRadius, direction, array, 2f * capsuleHeight + maxGroundDistance, groundLayerMask, QueryTriggerInteraction.Ignore);
		if (num2 > 0)
		{
			float num3 = oldPos.y - 100f;
			for (int i = 0; i < num2; i++)
			{
				CollisionSoundTag collisionSoundTag = WorldSceneManager.GetSoundTagComponent(array[i].collider);
				if (collisionSoundTag == null)
				{
					collisionSoundTag = array[i].collider.GetComponentInParent<CollisionSoundTag>();
				}
				if ((!collisionSoundTag || (collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.NotWalkable) <= ECollisionForceBehavior.NoForceBehavior || (collisionSoundTag.collisionForceBehavior & ECollisionForceBehavior.CanNotStepOn) <= ECollisionForceBehavior.NoForceBehavior) && array[i].point.y > num3)
				{
					num3 = array[i].point.y;
				}
			}
			newPos.y = num3;
			newPos += GetFootOffset();
			_foundGround.isWalkable = true;
			_foundGround.groundDistance = oldPos.y - newPos.y;
			_foundGround.raycastDistance = oldPos.y - newPos.y;
			_foundGround.hitGround = oldPos.y - newPos.y < 0.1f;
			_foundGround.position = newPos;
			_foundGround.hitResult.point = newPos;
			_foundGround.surfaceNormal = Vector3.up;
			_currentGround = _foundGround;
			return true;
		}
		for (int j = 1; j < (Macro.FindSuggestGround ? 5 : 2); j++)
		{
			if (Physics.SphereCast(vector + (float)j * maxGroundDistance * Vector3.up, capsuleRadius, direction, out var hitInfo, (float)(j + 1) * (maxGroundDistance + capsuleHeight), groundLayerMask))
			{
				newPos.y = hitInfo.point.y;
				newPos += GetFootOffset();
				_foundGround.isWalkable = true;
				_foundGround.groundDistance = oldPos.y - newPos.y;
				_foundGround.raycastDistance = oldPos.y - newPos.y;
				_foundGround.hitGround = oldPos.y - newPos.y < 0.1f;
				_foundGround.position = newPos;
				_foundGround.hitResult.point = newPos;
				_foundGround.surfaceNormal = Vector3.up;
				_currentGround = _foundGround;
				return true;
			}
		}
		return false;
	}

	private CollisionFlags NpcMoveNav(float deltaTime)
	{
		if (!_isInitialized)
		{
			InitializeNPCMovement();
		}
		Vector3 vector = velocity * deltaTime;
		float magnitude = vector.magnitude;
		float num = Math.Max(radius - 0.6f, 0.001f);
		Vector3 vector2 = num * velocity.normalized;
		Vector3 vector3 = updatedPosition;
		Vector3 vector4 = vector3 + vector;
		if ((updatedPosition - _navMeshPosition).toXZ().sqrMagnitude < 0.0001f && Mathf.Abs(updatedPosition.y - _navMeshPosition.y) < 1f)
		{
			vector3.y = _navMeshPosition.y;
		}
		GraphLoader graphLoader = PathFinder.Loader.GetGraphLoader(0);
		if (graphLoader == null || graphLoader.Graph == null)
		{
			return CollisionFlags.None;
		}
		if (graphLoader.Graph.Linecast(vector3, vector4 + vector2, null, out var hit))
		{
			Vector3 normalized = (hit.point - hit.origin).normalized;
			Vector3 tangent = hit.tangent;
			if (Vector3.Dot(velocity, tangent) < 0f)
			{
				tangent *= -1f;
			}
			Vector3 vector5 = -normalized.projectedOnPlane(hit.tangent);
			Vector3 vector6 = vector3;
			if (vector5.sqrMagnitude > 0.0001f)
			{
				vector6 = hit.point + vector5.normalized * num;
				magnitude -= Mathf.Abs(hit.distance - num);
			}
			else if (hit.node != null)
			{
				vector5 = ((Vector3)hit.node.position - hit.point).projectedOnPlane(hit.tangent).normalized;
				vector6 = hit.point + vector5 * num;
				magnitude -= Vector3.Distance(vector3, vector6);
			}
			else if (hit.origin == vector3)
			{
				vector6 = vector4;
				magnitude = 0f;
			}
			else
			{
				vector6 = hit.origin + 0.001f * vector.normalized;
				magnitude -= Vector3.Distance(vector3, vector6);
			}
			vector4 = vector6 + tangent * Math.Max(magnitude, 0f);
			if (magnitude > 0f)
			{
				vector2 = tangent * num;
				if (graphLoader.Graph.Linecast(vector6, vector4 + vector2, hit.node, out var hit2))
				{
					normalized = (hit2.point - hit2.origin).normalized;
					vector4 = ((!(num < hit2.distance)) ? hit2.origin : (hit2.point - tangent * num));
				}
				else
				{
					normalized = (hit2.point - hit2.origin).normalized;
					vector4 = hit2.point - normalized * num;
				}
			}
		}
		float num2 = vector.magnitude / (vector4 - updatedPosition).toXZ().magnitude;
		if (num2 < 1f)
		{
			vector4 = Vector3.Lerp(updatedPosition, vector4, num2);
		}
		_navMeshPosition = vector4;
		if ((vector4 - _lastValidGroundPosition).toXZ().sqrMagnitude < capsuleRadius * capsuleRadius)
		{
			vector4.y = _lastValidGroundPosition.y;
		}
		if ((vector4 - _lastValidGroundPosition).toXZ().sqrMagnitude > 0.0001f)
		{
			vector4.y = Math.Clamp(vector4.y, updatedPosition.y - capsuleHeight, updatedPosition.y + capsuleHeight);
			RecordPositionHistory(vector4);
			float num3 = capsuleHeight * 0.5f;
			Vector3 vector7 = vector4 - GetFootOffset() + num3 * Vector3.up;
			Vector3 point = vector7 - Vector3.up * (num3 - capsuleRadius);
			Vector3 vector8 = vector7 + Vector3.up * (num3 - capsuleRadius);
			if (vector.y < 0f)
			{
				point += Vector3.up * capsuleHeight;
				vector8 += (capsuleRadius * 2f - vector.y) * Vector3.up;
				if (point.y > vector8.y)
				{
					point.y = vector8.y;
				}
			}
			else
			{
				vector8 += capsuleRadius * 2f * Vector3.up;
				point = vector8;
			}
			Vector3 sweepDirection = -1f * Vector3.up;
			if (ShouldRequestGroundCheck())
			{
				RequestAsyncGroundCheck(vector4, point, vector8, sweepDirection, 2f * capsuleHeight);
			}
		}
		velocity = (vector4 - updatedPosition) / deltaTime;
		updatedPosition = vector4;
		SyncPlatformLocalSpace();
		transform.position = updatedPosition;
		return CollisionFlags.None;
	}

	private CollisionFlags NpcMoveBasic(float deltaTime)
	{
		Vector3 vector = velocity * deltaTime;
		updatedPosition += vector;
		SyncPlatformLocalSpace();
		transform.position = updatedPosition;
		return CollisionFlags.None;
	}

	private bool ShouldRequestGroundCheck()
	{
		return true;
	}

	private void RequestAsyncGroundCheck(Vector3 currentPosition, Vector3 point1, Vector3 point2, Vector3 sweepDirection, float checkDistance)
	{
		if (Singleton<AsyncCapsulecastManager>.isInstanced && CheckNeedGroundedByWorldNpcSettings())
		{
			AsyncCapsulecastManager.RequestGroundCheckStatic(entityId, currentPosition, point1, point2, sweepDirection, capsuleRadius, capsuleHeight, velocity, checkDistance);
		}
	}

	private void RecordPositionHistory(Vector3 position)
	{
		_historyIndex = (_historyIndex + 1) % 10;
		_positionHistory[_historyIndex] = position;
		_timeHistory[_historyIndex] = Time.time;
	}

	public void SetNPCLocalPosition(Vector3 localPos)
	{
		if ((bool)_npcPlatform)
		{
			SetNpcPosition(_npcPlatform.TransformPoint(localPos));
		}
		else
		{
			SetNpcPosition(localPos);
		}
	}

	public void SetNpcPosition(Vector3 newPosition)
	{
		bool flag = enableGroundCheck;
		if (flag && !ignoreNavMeshLimit && NavMeshManager.SamplePosition(newPosition, out var nearest, 0.1f))
		{
			newPosition.x = nearest.x;
			newPosition.z = nearest.z;
		}
		if (flag && (newPosition - _lastValidGroundPosition).sqrMagnitude < 0.04f)
		{
			newPosition.y = _lastValidGroundPosition.y;
		}
		else if (flag)
		{
			Vector3 vector = newPosition + _transformedCapsuleCenter;
			float num = capsuleHeight * 0.5f;
			Vector3 vector2 = vector + _characterUp * (num + capsuleRadius);
			Vector3 sweepDirection = -1f * _characterUp;
			if (sweepDirection.sqrMagnitude > 0f && WorldSceneManager.IsInCollisionArea(newPosition) && ShouldRequestGroundCheck())
			{
				RequestAsyncGroundCheck(newPosition, vector2, vector2, sweepDirection, 3f * capsuleHeight);
			}
		}
		updatedPosition = newPosition;
		SyncPlatformLocalSpace();
		transform.position = updatedPosition;
		rigidbody.position = transform.position;
	}

	public void SetNpcGroundPosition(Vector3 newPosition, Vector3 groundNormal = default(Vector3))
	{
		if (!CheckNeedGroundedByWorldNpcSettings() || !WorldSceneManager.IsInCollisionArea(newPosition))
		{
			return;
		}
		_cachedGroundNormal = ((groundNormal.y > 0.01f) ? groundNormal : Vector3.up);
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null && entity.IsValid() && entity.GetData<AliveData>().controlProperty.CanWaterSurface)
		{
			Vector3 tar = newPosition;
			restrictNPCMoveEndBehaviorCallback?.Invoke(0f, updatedPosition, ref tar);
			if (entity.GetData<AliveData>().characterControlProperty.IsInWater())
			{
				newPosition = tar;
			}
		}
		_foundGround.hitGround = true;
		_foundGround.isWalkable = true;
		_foundGround.groundDistance = updatedPosition.y - newPosition.y;
		_foundGround.raycastDistance = updatedPosition.y - newPosition.y;
		_foundGround.position = newPosition;
		_foundGround.hitResult.point = newPosition;
		_foundGround.surfaceNormal = _cachedGroundNormal;
		_currentGround = _foundGround;
		updatedPosition = newPosition;
		SyncPlatformLocalSpace();
		transform.position = updatedPosition;
		rigidbody.position = transform.position;
		_lastValidGroundPosition = newPosition;
	}

	private bool CheckNeedGroundedByWorldNpcSettings()
	{
		if (!enableGroundCheck)
		{
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null)
		{
			return true;
		}
		NpcEntity entity2 = entity.GetEntity<NpcEntity>();
		if (entity2 == null)
		{
			return true;
		}
		if (AzurWorld.worldNpcMgr != null && entity2 != null && entity2.worldData != null)
		{
			WorldNpcData worldNpcData = AzurWorld.worldNpcMgr.GetWorldNpcData(entity2.worldData.worldUnitId);
			if (worldNpcData != null && worldNpcData.CancelForceOnGround)
			{
				return false;
			}
		}
		if (entity2.data.IsSTPSitting)
		{
			return false;
		}
		STPStateComponent sTPStateComponent = AzurWorld.worldUnitMgr?.GetWorldUnit(entity2.data.worldUnitId)?.GetComponent<STPStateComponent>();
		if (sTPStateComponent == null)
		{
			return true;
		}
		return !sTPStateComponent.IsSitting;
	}
}
