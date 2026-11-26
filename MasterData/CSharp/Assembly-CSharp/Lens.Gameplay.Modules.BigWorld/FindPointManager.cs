using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.PlayerModule;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class FindPointManager : Singleton<FindPointManager>
{
	public class ColliderProbe
	{
		public Transform transform;

		public CapsuleCollider collider;
	}

	public enum FindPointStatus
	{
		None,
		Searching,
		FindPathing,
		FindPathCompleted,
		FindPathFailed,
		Succeed,
		Failed
	}

	public struct FindPointResult
	{
		public FindPoint findPoint;

		public int version;

		public FindPointStatus status => findPoint.status;

		public ControlProperty.EMoveType moveType => findPoint.checkMoveType;

		public bool isValid
		{
			get
			{
				if (findPoint != null)
				{
					return version == findPoint.version;
				}
				return false;
			}
		}

		public Vector3 point
		{
			get
			{
				if (!isValid)
				{
					return Vector3.zero;
				}
				return findPoint.placePoint;
			}
		}

		public string log
		{
			get
			{
				if (!isValid)
				{
					return "";
				}
				return findPoint.log;
			}
		}

		public event Action<FindPointResult> onCompleted
		{
			add
			{
				if (isValid)
				{
					FindPoint findPoint = this.findPoint;
					findPoint.onCompleted = (Action<FindPointResult>)System.Delegate.Combine(findPoint.onCompleted, value);
				}
			}
			remove
			{
				if (isValid)
				{
					FindPoint findPoint = this.findPoint;
					findPoint.onCompleted = (Action<FindPointResult>)System.Delegate.Remove(findPoint.onCompleted, value);
				}
			}
		}
	}

	public class FindPoint : IClass
	{
		public List<Vector3> checkPoints = new List<Vector3>();

		public List<ColliderProbe> checkColliderProbes = new List<ColliderProbe>();

		public FindPointCheckParam param;

		public ColliderProbe colliderProbe;

		public ControlProperty.EMoveType checkMoveType;

		public FindPointStatus status;

		public Action<FindPointResult> onCompleted;

		public Vector3 placePoint;

		public Vector3 offsetPos;

		public int iterationCount;

		public int moveTypeIndex;

		public string log;

		public Vector3 capsuleCenter;

		public Vector3 bottomCenter;

		public Vector3 topCenter;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void MakeCapsule()
		{
			capsuleCenter = Vector3.zero;
			bottomCenter = Vector3.zero;
			topCenter = Vector3.zero;
			float a = param.capsuleRadius * param.scale;
			float a2 = param.capsuleHeight * param.scale;
			Vector3 vector = new Vector3(param.colliderCenter.x, 0f, param.colliderCenter.z);
			vector.x *= param.scale;
			vector.z *= param.scale;
			a = Mathf.Max(a, 0f);
			a2 = Mathf.Max(a2, a * 2f);
			capsuleCenter = a2 * 0.5f * Vector3.up + param.rotation * vector;
			float num = a2 - a * 2f;
			bottomCenter = capsuleCenter - num * 0.5f * Vector3.up;
			topCenter = capsuleCenter + num * 0.5f * Vector3.up;
		}

		public void UpdateCheckPoints()
		{
			if (Macro.isDebugFindPoint)
			{
				CreateObject($"index:{param.version} startPoint", param.startPoint);
				CreateObject($"index:{param.version} targetPoint", param.targetPoint);
			}
			iterationCount = 0;
			for (int i = 0; i < param.iterationMaxCount; i++)
			{
				if (param.placePointIterationDelegate != null)
				{
					placePoint = param.placePointIterationDelegate(param, iterationCount);
				}
				else
				{
					if (iterationCount == 0)
					{
						offsetPos = param.placePoint - param.startPoint;
					}
					else
					{
						offsetPos = Singleton<FindPointManager>.p_instance.IterationOffsetPoint(offsetPos, param.iterationRatio);
					}
					placePoint = offsetPos + param.startPoint;
				}
				if (Macro.isDebugFindPoint)
				{
					CreateObject($"index:{param.version} UpdateCheckPoints-{i}", placePoint);
				}
				iterationCount++;
				checkPoints.Add(placePoint);
			}
			iterationCount = 0;
			offsetPos = Vector3.zero;
			placePoint = Vector3.zero;
		}

		public void NextMove()
		{
			moveTypeIndex++;
			if (moveTypeIndex >= param.moveTypePriority.Count)
			{
				moveTypeIndex = 0;
				iterationCount++;
			}
		}

		public void UpdateColliderProbe()
		{
			foreach (Vector3 checkPoint in checkPoints)
			{
				ColliderProbe colliderProbe = Singleton<FindPointManager>.p_instance.GetColliderProbe();
				colliderProbe.transform.position = checkPoint;
				colliderProbe.collider.center = param.colliderCenter;
				colliderProbe.collider.height = param.capsuleHeight;
				colliderProbe.collider.radius = param.capsuleRadius;
				checkColliderProbes.Add(colliderProbe);
				WorldSceneManager.AddPointColliderProbe(colliderProbe.transform, 5f);
			}
		}

		public void OnReset()
		{
			status = FindPointStatus.None;
			version++;
			onCompleted = null;
			iterationCount = 0;
			moveTypeIndex = 0;
			checkPoints.Clear();
			checkMoveType = ControlProperty.EMoveType.Ground;
			ClassManager.Free(param);
			foreach (ColliderProbe checkColliderProbe in checkColliderProbes)
			{
				Singleton<FindPointManager>.p_instance.FreeColliderProbe(checkColliderProbe);
			}
			checkColliderProbes.Clear();
		}
	}

	private List<FindPoint> m_findPoints;

	private List<FindPoint> m_freeFindPoints;

	private int m_airWallLayerIndex;

	private int m_fxLayerIndex;

	private int m_characrterHit;

	private int m_waterLayer;

	private CacheQueue<ColliderProbe> m_colliderProbePool;

	private RaycastHit[] m_hits;

	private Collider[] m_colliders;

	private Transform m_root;

	private const float kSmallMTDInflation = 0.0025f;

	private const float kLargeMTDInflation = 0.0175f;

	private const float kHemisphereLimit = 0.01f;

	private bool m_isUpdateColliderProbePos;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		if (m_root == null)
		{
			m_root = new GameObject("[Find Point Manager]").transform;
		}
		m_colliderProbePool = new CacheQueue<ColliderProbe>("ColliderProbe", (ColliderProbe go) =>
		{
			ExternalManager.Destroy(go.transform.gameObject);
		}, 10);
		m_findPoints = new List<FindPoint>(3);
		m_freeFindPoints = new List<FindPoint>(3);
		m_hits = new RaycastHit[30];
		m_colliders = new Collider[30];
		m_airWallLayerIndex = LayerMask.NameToLayer("AirWall");
		m_fxLayerIndex = LayerMask.NameToLayer("Fx");
		m_characrterHit = LayerMask.NameToLayer("CharacterHit");
		m_waterLayer = LayerMask.NameToLayer("Water");
		for (int num = 0; num < 3; num++)
		{
			ColliderProbe colliderProbe = GetColliderProbe();
			FreeColliderProbe(colliderProbe);
		}
	}

	private ColliderProbe GetColliderProbe()
	{
		if (m_colliderProbePool.Count > 0)
		{
			return m_colliderProbePool.Dequeue();
		}
		ColliderProbe colliderProbe = new ColliderProbe();
		colliderProbe.transform = new GameObject("ColliderProbe").transform;
		colliderProbe.transform.SetParent(m_root);
		CapsuleCollider capsuleCollider = colliderProbe.transform.gameObject.AddComponent<CapsuleCollider>();
		capsuleCollider.enabled = false;
		colliderProbe.collider = capsuleCollider;
		return colliderProbe;
	}

	private void FreeColliderProbe(ColliderProbe colliderProbe)
	{
		WorldSceneManager.RemoveColliderProbe(colliderProbe.transform);
		m_colliderProbePool.Enqueue(colliderProbe);
	}

	public static FindPointResult StartFindPoint(FindPointCheckParam param)
	{
		FindPoint findPoint = ClassManager.Get<FindPoint>();
		findPoint.version++;
		findPoint.param = param;
		findPoint.status = FindPointStatus.Searching;
		findPoint.MakeCapsule();
		findPoint.UpdateCheckPoints();
		findPoint.UpdateColliderProbe();
		Singleton<FindPointManager>.p_instance.m_findPoints.Add(findPoint);
		FindPointResult result = new FindPointResult
		{
			findPoint = findPoint,
			version = findPoint.version
		};
		if ((param.checkType & FindPointCheckType.CheckNavigatePath) != FindPointCheckType.CheckNavigatePath)
		{
			WorldSceneManager.ForceUpdateCollider();
			Singleton<FindPointManager>.p_instance.CheckFindPoint(findPoint);
		}
		return result;
	}

	public static bool FinalCheckSpatial(FindPoint findPoint, FindPointCheckParam param, Vector3 adjustPoint)
	{
		adjustPoint += new Vector3(0f, 0.1f, 0f);
		findPoint.colliderProbe.transform.position = adjustPoint;
		findPoint.colliderProbe.transform.rotation = param.rotation;
		findPoint.colliderProbe.transform.localScale = Vector3.one * param.scale;
		float num = param.capsuleRadius * param.scale;
		int num2 = ((!(param.capsuleHeight * 0.5f * param.scale <= num)) ? Physics.OverlapCapsuleNonAlloc(adjustPoint + findPoint.bottomCenter, adjustPoint + findPoint.topCenter, num, Singleton<FindPointManager>.p_instance.m_colliders) : Physics.OverlapSphereNonAlloc(adjustPoint + findPoint.capsuleCenter, num, Singleton<FindPointManager>.p_instance.m_colliders));
		findPoint.colliderProbe.collider.enabled = true;
		bool result = true;
		for (int i = 0; i < num2; i++)
		{
			Collider collider = Singleton<FindPointManager>.p_instance.m_colliders[i];
			if (!collider.isTrigger && !(param.collider == collider) && collider.gameObject.layer != Singleton<FindPointManager>.p_instance.m_fxLayerIndex && !(findPoint.colliderProbe.collider == collider) && collider.gameObject.layer != Singleton<FindPointManager>.p_instance.m_characrterHit && collider.gameObject.layer != Singleton<FindPointManager>.p_instance.m_waterLayer && !Singleton<FindPointManager>.p_instance.CheckColliderIgnoreType(param.colliderType, collider, includeDefault: false, includeSpatial: true))
			{
				result = false;
			}
		}
		findPoint.colliderProbe.collider.enabled = false;
		return result;
	}

	public static void StopFindPoint(FindPointResult result)
	{
		for (int num = Singleton<FindPointManager>.p_instance.m_findPoints.Count - 1; num >= 0; num--)
		{
			FindPoint findPoint = Singleton<FindPointManager>.p_instance.m_findPoints.get_Item(num);
			if (findPoint == result.findPoint && findPoint.version == result.version)
			{
				Singleton<FindPointManager>.p_instance.m_findPoints.RemoveAt(num);
				Singleton<FindPointManager>.p_instance.m_freeFindPoints.Add(findPoint);
			}
		}
	}

	public static void CreateObject(string objectName, Vector3 pos, ControlProperty.EMoveType checkMoveType = ControlProperty.EMoveType.Ground)
	{
		if (Macro.isDebugFindPoint)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			gameObject.name = TimeManager.frameCount + "|" + objectName;
			UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<Collider>());
			gameObject.transform.position = pos;
			gameObject.transform.localScale = Vector3.one * 0.1f;
			switch (checkMoveType)
			{
			case ControlProperty.EMoveType.Ground:
				gameObject.GetComponent<MeshRenderer>().MaterialGet("FindPointManager").color = Color.green;
				break;
			case ControlProperty.EMoveType.WaterSurface:
				gameObject.GetComponent<MeshRenderer>().MaterialGet("FindPointManager").color = Color.blue;
				break;
			default:
				gameObject.GetComponent<MeshRenderer>().MaterialGet("FindPointManager").color = Color.cyan;
				break;
			}
		}
	}

	public static void CreateObject(string objectName, Vector3 pos, Color color)
	{
		if (Macro.isDebugFindPoint)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			gameObject.name = TimeManager.frameCount + "|" + objectName;
			UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<Collider>());
			gameObject.transform.position = pos;
			gameObject.transform.localScale = Vector3.one * 0.1f;
			gameObject.GetComponent<MeshRenderer>().MaterialGet("FindPointManager").color = color;
		}
	}

	public override void Update()
	{
		for (int num = m_freeFindPoints.Count - 1; num >= 0; num--)
		{
			ClassManager.Free(m_freeFindPoints.get_Item(num));
			m_freeFindPoints.RemoveAt(num);
		}
		for (int num2 = m_findPoints.Count - 1; num2 >= 0; num2--)
		{
			CheckFindPoint(m_findPoints.get_Item(num2));
		}
	}

	private Vector3 IterationOffsetPoint(Vector3 offsetPos, float iterationRatio)
	{
		return Quaternion.Euler(0f, 90f, 0f) * offsetPos * (1f - iterationRatio);
	}

	private void FindPointCompleted(FindPoint findPoint)
	{
		FindPointResult obj = new FindPointResult
		{
			findPoint = findPoint,
			version = findPoint.version
		};
		Singleton<FindPointManager>.p_instance.m_findPoints.Remove(findPoint);
		Singleton<FindPointManager>.p_instance.m_freeFindPoints.Add(findPoint);
		findPoint.onCompleted?.Invoke(obj);
		if (Macro.isDebugFindPoint)
		{
			CreateObject($"FindPointCompleted status:{findPoint.status}", findPoint.placePoint, findPoint.checkMoveType);
		}
	}

	private void CheckFindPoint(FindPoint findPoint)
	{
		if (findPoint.iterationCount >= findPoint.param.iterationMaxCount)
		{
			findPoint.status = FindPointStatus.Failed;
			FindPointCompleted(findPoint);
		}
		else if (findPoint.status == FindPointStatus.FindPathFailed)
		{
			findPoint.NextMove();
			findPoint.status = FindPointStatus.Searching;
			CheckFindPoint(findPoint);
		}
		else
		{
			if (findPoint.status == FindPointStatus.FindPathing)
			{
				return;
			}
			if (findPoint.status != FindPointStatus.FindPathCompleted)
			{
				findPoint.placePoint = findPoint.checkPoints.get_Item(findPoint.iterationCount);
				findPoint.colliderProbe = findPoint.checkColliderProbes.get_Item(findPoint.iterationCount);
				if (findPoint.param.moveTypePriority.Count == 0)
				{
					findPoint.checkMoveType = ControlProperty.EMoveType.Ground;
				}
				else
				{
					findPoint.checkMoveType = findPoint.param.moveTypePriority.get_Item(findPoint.moveTypeIndex);
				}
				if (findPoint.checkMoveType == ControlProperty.EMoveType.Ground)
				{
					findPoint.placePoint += Vector3.up * findPoint.param.groundOffsetY;
				}
				else if (findPoint.checkMoveType == ControlProperty.EMoveType.WaterSurface)
				{
					findPoint.placePoint += Vector3.up * findPoint.param.waterSurfaceOffsetY;
				}
				else if (MountUtil.IsMoveTypeInAir(findPoint.checkMoveType))
				{
					findPoint.placePoint += Vector3.up * findPoint.param.airOffsetY;
				}
				CreateObject("PlacePoint", findPoint.placePoint);
			}
			if (findPoint.status != FindPointStatus.FindPathCompleted && (findPoint.param.checkType & FindPointCheckType.CheckNavigatePath) > FindPointCheckType.None)
			{
				findPoint.status = FindPointStatus.FindPathing;
				NavMeshManager.CalculatePath(findPoint.placePoint - UniversalRenderPipeline.rootNode.position, findPoint.param.targetPoint - UniversalRenderPipeline.rootNode.position, (List<Vector3> list) =>
				{
					if (findPoint.status == FindPointStatus.FindPathing)
					{
						findPoint.status = FindPointStatus.FindPathCompleted;
						findPoint.placePoint = list.get_Item(0) + UniversalRenderPipeline.rootNode.position;
					}
				}, () =>
				{
					if (findPoint.status == FindPointStatus.FindPathing)
					{
						findPoint.status = FindPointStatus.FindPathFailed;
					}
				}, 0f, 1f, PathFinder.GraphType.World, PathFinder.ETagFlag.Ground, BattleManager.IsInKiBoBattle());
				return;
			}
			if (findPoint.checkMoveType == ControlProperty.EMoveType.Air && (findPoint.param.checkType & FindPointCheckType.CheckAir) > FindPointCheckType.None)
			{
				ReviseAirHeight(findPoint, out var adjustPoint);
				findPoint.placePoint = adjustPoint;
				if (!CheckSpatial(findPoint, findPoint.param, out adjustPoint))
				{
					findPoint.NextMove();
					CheckFindPoint(findPoint);
					return;
				}
				findPoint.placePoint = adjustPoint;
			}
			if ((findPoint.param.checkType & FindPointCheckType.CheckSpatial) > FindPointCheckType.None)
			{
				if (!CheckSpatial(findPoint, findPoint.param, out var adjustPoint2))
				{
					findPoint.NextMove();
					CheckFindPoint(findPoint);
					return;
				}
				findPoint.placePoint = adjustPoint2;
			}
			if (findPoint.checkMoveType == ControlProperty.EMoveType.WaterSurface && (findPoint.param.checkType & FindPointCheckType.CheckWaterSurface) > FindPointCheckType.None)
			{
				if (!CheckWaterSurface(findPoint, findPoint.param, out var adjustPoint3))
				{
					findPoint.NextMove();
					CheckFindPoint(findPoint);
					return;
				}
				findPoint.placePoint = adjustPoint3;
				if (!CheckSpatial(findPoint, findPoint.param, out adjustPoint3))
				{
					findPoint.NextMove();
					CheckFindPoint(findPoint);
					return;
				}
				findPoint.placePoint = adjustPoint3;
			}
			if (findPoint.checkMoveType == ControlProperty.EMoveType.Ground && (findPoint.param.checkType & FindPointCheckType.CheckGround) > FindPointCheckType.None)
			{
				if (CheckWaterSurface(findPoint, findPoint.param, out var _) || !CheckGround(findPoint, findPoint.param, out var adjustPoint5))
				{
					findPoint.NextMove();
					CheckFindPoint(findPoint);
					return;
				}
				findPoint.placePoint = adjustPoint5;
				if (!CheckSpatial(findPoint, findPoint.param, out adjustPoint5))
				{
					findPoint.NextMove();
					CheckFindPoint(findPoint);
					return;
				}
				findPoint.placePoint = adjustPoint5;
			}
			if ((findPoint.param.checkType & FindPointCheckType.CheckConnectivity) > FindPointCheckType.None && (!CheckConnectivity(findPoint, findPoint.param) || !CheckConnectivityInverse(findPoint, findPoint.param)))
			{
				findPoint.NextMove();
				CheckFindPoint(findPoint);
			}
			else if ((findPoint.param.checkType & FindPointCheckType.CheckHeightDifference) > FindPointCheckType.None && !CheckHeightDifference(findPoint, findPoint.param))
			{
				findPoint.NextMove();
				CheckFindPoint(findPoint);
			}
			else if ((findPoint.param.checkType & FindPointCheckType.CheckAirWall) > FindPointCheckType.None && !CheckAirWall(findPoint, findPoint.param))
			{
				findPoint.NextMove();
				CheckFindPoint(findPoint);
			}
			else
			{
				findPoint.status = FindPointStatus.Succeed;
				FindPointCompleted(findPoint);
			}
		}
	}

	private bool CheckGround(FindPoint findPoint, FindPointCheckParam param, out Vector3 adjustPoint)
	{
		adjustPoint = default;
		if (param.checkWalkable && param.entity != null)
		{
			(param.entity.entity as AliveEntity).characterMovement.ComputeGroundDistance(findPoint.placePoint, param.capsuleRadius, param.checkGroundDistance, param.checkGroundDistance, out var outGroundResult);
			adjustPoint = outGroundResult.point;
			if (outGroundResult.hitGround)
			{
				return outGroundResult.isWalkable;
			}
			return false;
		}
		float num = float.PositiveInfinity;
		int num2 = -1;
		int num3 = Physics.CapsuleCastNonAlloc(findPoint.placePoint + findPoint.bottomCenter + Vector3.up * param.groundOffsetY, findPoint.placePoint + findPoint.topCenter + Vector3.up * param.groundOffsetY, param.capsuleRadius * param.scale, Vector3.down, m_hits, param.checkGroundDistance);
		for (int i = 0; i < num3; i++)
		{
			ref RaycastHit reference = ref m_hits[i];
			if (!reference.collider.isTrigger && reference.collider.gameObject.layer != m_fxLayerIndex && !(param.collider == reference.collider) && CheckColliderIgnoreType(param.checkGroundColliderType, reference.collider, includeDefault: true, includeSpatial: false) && reference.distance > 0f && reference.distance < num)
			{
				num = reference.distance;
				num2 = i;
			}
		}
		if (num2 != -1)
		{
			Vector3 point = m_hits[num2].point;
			point.y += findPoint.capsuleCenter.y;
			adjustPoint = point - findPoint.capsuleCenter;
			CreateObject("CheckGround adjustPoint", adjustPoint);
			return true;
		}
		CreateObject("CheckGround adjustPoint false", adjustPoint);
		return false;
	}

	private bool CheckWaterSurface(FindPoint findPoint, FindPointCheckParam param, out Vector3 adjustPoint)
	{
		adjustPoint = findPoint.placePoint;
		WorldSceneManager.GetPositionHeight(adjustPoint, out var height, out var waterDepth);
		if (Mathf.Approximately(waterDepth, float.MinValue))
		{
			adjustPoint += Vector3.up * 3f;
			WorldSceneManager.GetPositionHeight(adjustPoint, out var height2, out var waterDepth2);
			if (waterDepth2 > param.limitWaterDepth)
			{
				adjustPoint.y = height2 + waterDepth2;
				return true;
			}
		}
		if (waterDepth > param.limitWaterDepth)
		{
			adjustPoint.y = height + waterDepth;
			return true;
		}
		return false;
	}

	private void ReviseAirHeight(FindPoint findPoint, out Vector3 adjustPoint)
	{
		adjustPoint = findPoint.placePoint;
		WorldSceneManager.GetPositionHeight(adjustPoint, out var height, out var waterDepth);
		if (waterDepth > 0f && height + waterDepth + 0.5f > adjustPoint.y)
		{
			adjustPoint.y = height + waterDepth + 0.5f;
		}
	}

	private bool CheckSpatial(FindPoint findPoint, FindPointCheckParam param, out Vector3 adjustPoint)
	{
		adjustPoint = findPoint.placePoint;
		CreateObject("CheckSpatial start point", adjustPoint);
		findPoint.colliderProbe.transform.position = findPoint.placePoint;
		findPoint.colliderProbe.transform.rotation = param.rotation;
		findPoint.colliderProbe.transform.localScale = Vector3.one * param.scale;
		float num = param.capsuleRadius * param.scale;
		int num2 = ((!(param.capsuleHeight * 0.5f * param.scale < num)) ? Physics.OverlapCapsuleNonAlloc(findPoint.placePoint + findPoint.bottomCenter, findPoint.placePoint + findPoint.topCenter, num, m_colliders) : Physics.OverlapSphereNonAlloc(findPoint.placePoint + findPoint.capsuleCenter, num, m_colliders));
		findPoint.colliderProbe.collider.enabled = true;
		for (int i = 0; i < num2; i++)
		{
			Collider collider = m_colliders[i];
			if (!collider.isTrigger && !(param.collider == collider) && collider.gameObject.layer != m_fxLayerIndex && !(findPoint.colliderProbe.collider == collider) && collider.gameObject.layer != m_characrterHit && collider.gameObject.layer != m_waterLayer && !CheckColliderIgnoreType(param.colliderType, collider, includeDefault: false, includeSpatial: true))
			{
				if (!param.allowMTD)
				{
					findPoint.colliderProbe.collider.enabled = false;
					return false;
				}
				if (!ComputeInflatedMTD(findPoint.colliderProbe, 0.0025f, collider, collider.transform, out var mtdDirection, out var mtdDistance) && !ComputeInflatedMTD(findPoint.colliderProbe, 0.0175f, collider, collider.transform, out mtdDirection, out mtdDistance))
				{
					findPoint.colliderProbe.collider.enabled = false;
					CreateObject("CheckSpatial false point", adjustPoint);
					return false;
				}
				HitLocation hitLocation = ComputeHitLocation(mtdDirection);
				if (hitLocation == HitLocation.Above || hitLocation == HitLocation.None)
				{
					findPoint.colliderProbe.collider.enabled = false;
					return false;
				}
				adjustPoint += mtdDirection * mtdDistance;
				CreateObject("CheckSpatial adjustPoint point", adjustPoint);
			}
		}
		CreateObject("CheckSpatial adjustPoint point", adjustPoint);
		findPoint.colliderProbe.collider.enabled = false;
		return true;
	}

	private HitLocation ComputeHitLocation(Vector3 inNormal)
	{
		float num = inNormal.dot(Vector3.up);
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

	private bool CheckConnectivity(FindPoint findPoint, FindPointCheckParam param)
	{
		float y = findPoint.capsuleCenter.y;
		if (param.useCustomConnectivityCenter)
		{
			y = param.connectivityCenter.y;
		}
		int num = Physics.SphereCastNonAlloc(findPoint.placePoint + new Vector3(0f, y, 0f), 0.1f, (param.targetPoint - findPoint.placePoint).normalized, m_hits, Vector3.Distance(param.targetPoint, findPoint.placePoint));
		CreateObject("CheckConnectivity start point", findPoint.placePoint + new Vector3(0f, y, 0f));
		CreateObject("CheckConnectivity end point", param.targetPoint);
		if (num == 0)
		{
			return true;
		}
		for (int i = 0; i < num; i++)
		{
			ref RaycastHit reference = ref m_hits[i];
			if (!reference.collider.isTrigger && reference.collider.gameObject.layer != m_fxLayerIndex && !(param.collider == reference.collider) && !(findPoint.colliderProbe.collider == reference.collider) && CheckColliderIgnoreType(param.colliderObstructionType, reference.collider, includeDefault: true, includeSpatial: false))
			{
				CreateObject("CheckConnectivity False point", findPoint.placePoint);
				return false;
			}
		}
		return true;
	}

	private bool CheckConnectivityInverse(FindPoint findPoint, FindPointCheckParam param)
	{
		float y = findPoint.capsuleCenter.y;
		if (param.useCustomConnectivityCenter)
		{
			y = param.connectivityCenter.y;
		}
		int num = Physics.SphereCastNonAlloc(param.targetPoint + new Vector3(0f, y, 0f), 0.1f, (findPoint.placePoint - param.targetPoint).normalized, m_hits, Vector3.Distance(param.targetPoint, findPoint.placePoint));
		CreateObject("CheckConnectivityInverse start point", param.targetPoint + new Vector3(0f, y, 0f));
		CreateObject("CheckConnectivityInverse end point", findPoint.placePoint);
		if (num == 0)
		{
			return true;
		}
		for (int i = 0; i < num; i++)
		{
			ref RaycastHit reference = ref m_hits[i];
			if (!reference.collider.isTrigger && reference.collider.gameObject.layer != m_fxLayerIndex && !(param.collider == reference.collider) && !(findPoint.colliderProbe.collider == reference.collider) && CheckColliderIgnoreType(param.colliderObstructionType, reference.collider, includeDefault: true, includeSpatial: false))
			{
				CreateObject("CheckConnectivityInverse False point", findPoint.placePoint);
				return false;
			}
		}
		return true;
	}

	private bool CheckHeightDifference(FindPoint findPoint, FindPointCheckParam param)
	{
		if (Mathf.Abs(findPoint.placePoint.y - param.targetPoint.y) > param.maxHeightDiff)
		{
			return false;
		}
		return true;
	}

	private bool CheckAirWall(FindPoint findPoint, FindPointCheckParam param)
	{
		int num = Physics.OverlapSphereNonAlloc(findPoint.placePoint, param.checkAirWallRadius, m_colliders);
		for (int i = 0; i < num; i++)
		{
			if (m_colliders[i].gameObject.layer == m_airWallLayerIndex)
			{
				return false;
			}
		}
		return true;
	}

	private bool ComputeInflatedMTD(ColliderProbe checkCollider, float mtdInflation, Collider hitCollider, Transform hitTransform, out Vector3 mtdDirection, out float mtdDistance)
	{
		mtdDirection = Vector3.zero;
		mtdDistance = 0f;
		float radius = checkCollider.collider.radius;
		float height = checkCollider.collider.height;
		checkCollider.collider.radius = radius + mtdInflation * 1f;
		checkCollider.collider.height = height + mtdInflation * 2f;
		bool flag = Physics.ComputePenetration(checkCollider.collider, checkCollider.transform.position, checkCollider.transform.rotation, hitCollider, hitTransform.position, hitTransform.rotation, out var direction, out var distance);
		if (flag && IsFinite(direction))
		{
			mtdDirection = direction;
			mtdDistance = Mathf.Max(Mathf.Abs(distance) - mtdInflation, 0f) + 0.0001f;
		}
		checkCollider.collider.radius = radius;
		checkCollider.collider.height = height;
		return flag;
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

	private bool CheckColliderIgnoreType(EColliderDefinitionType currentType, Collider collider, bool includeDefault, bool includeSpatial)
	{
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		if (entityFromCollider.entityHandle == null)
		{
			if (collider.TryGetComponent<CollisionSoundTag>(out var component))
			{
				bool flag = component.colliderType == EColliderDefinitionType.Default || component.colliderType == EColliderDefinitionType.DefaultNull;
				if (!(includeDefault & flag) && (component.colliderType & currentType) == 0)
				{
					if (includeSpatial)
					{
						return CheckMask(currentType, component.colliderType, ECollisionDefinitionType.Ignore);
					}
					return false;
				}
				return true;
			}
			return false;
		}
		int? num = entityFromCollider.entityHandle.entity?.data.collisionType;
		bool flag2 = num == 1 || num == 0;
		if (!(includeDefault & flag2) && ((uint?)num & (uint)currentType) == 0)
		{
			return CheckMask(currentType, (EColliderDefinitionType)num.Value, ECollisionDefinitionType.Ignore);
		}
		return true;
	}

	private bool CheckMask(EColliderDefinitionType currentType, EColliderDefinitionType passiveType, ECollisionDefinitionType type)
	{
		foreach (CollisionDefinitionData initiative in BattleConfigManager.GetCharacterCommonControlConfig().initiativeList)
		{
			if (currentType == initiative.colliderDefinitionType && (((initiative.CanPush & passiveType) > EColliderDefinitionType.DefaultNull && type == ECollisionDefinitionType.CanPush) || ((initiative.Ignore & passiveType) > EColliderDefinitionType.DefaultNull && type == ECollisionDefinitionType.Ignore) || ((initiative.FullyBlocked & passiveType) > EColliderDefinitionType.DefaultNull && type == ECollisionDefinitionType.FullyBlocked)))
			{
				return true;
			}
		}
		return false;
	}
}
