using System;
using System.Collections.Generic;
using System.Diagnostics;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.PhysicUtil;
using CustomGamePlay;
using Entitas;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace CSnap.Client;

public class UnityPhysicsService : IPhysicsService, IService
{
	private const int MaxExpectedHits = 20;

	private Collider[] colliders = new Collider[20];

	private RaycastHit[] hitResults = new RaycastHit[20];

	private NativeArray<ColliderData> colliderDatas;

	private NativeArray<CapsuleHitResult> jobResults;

	private Comparison<ImpactInfo> _ComparisonByDistance;

	public EServiceType ServiceType => EServiceType.PhysicsService;

	public void Initialize()
	{
		InitComparison();
		ResizeArrays(30);
	}

	private void InitComparison()
	{
		_ComparisonByDistance = CompareByDistance;
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		if (colliderDatas.IsCreated)
		{
			colliderDatas.Dispose();
		}
		if (jobResults.IsCreated)
		{
			jobResults.Dispose();
		}
	}

	public void Reset()
	{
	}

	private void ResizeArrays(int newSize)
	{
		if (colliderDatas.IsCreated)
		{
			colliderDatas.Dispose();
		}
		if (jobResults.IsCreated)
		{
			jobResults.Dispose();
		}
		colliderDatas = new NativeArray<ColliderData>(newSize, Allocator.Persistent);
		jobResults = new NativeArray<CapsuleHitResult>(newSize, Allocator.Persistent);
	}

	public bool SingleLineCheck(World world, float3 startTrace, float3 endTrace, int traceFlag, ref ImpactInfo impactInfo)
	{
		float3 float5 = endTrace - startTrace;
		float distance = math.length(float5);
		return SingleLineCheck(world, startTrace, float5, distance, traceFlag, ref impactInfo);
	}

	public bool SingleLineCheck(World world, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo, bool bDrawLine = false, DebugColor debugColor = DebugColor.kColorGreen, float duration = 5f)
	{
		int layerMask = UnityLayersUtil.GetLayerMask(traceFlag);
		if (distance > 0f && Physics.Raycast(startTrace.ToVector3(), direction.ToVector3(), out var hitInfo, distance, layerMask) && hitInfo.collider != null)
		{
			impactInfo.HitLocation = hitInfo.point.ToFloat3();
			impactInfo.HitObjPosition = hitInfo.collider.transform.position.ToFloat3();
			impactInfo.HitNormal = hitInfo.normal.ToFloat3();
			impactInfo.RayDir = direction;
			impactInfo.StartPosition = startTrace;
			impactInfo.ActorLayer = UnityLayersUtil.LayerNameToLayerType(hitInfo.collider.gameObject.layer);
			impactInfo.Distance = hitInfo.distance;
			impactInfo.HitGroup = EHitGroup.Default;
			impactInfo.InstanceId = hitInfo.collider.GetInstanceID();
			impactInfo.materialId = GetColliderPhysicalMaterialID(world, hitInfo.collider.sharedMaterial);
			if (impactInfo.ActorLayer != LayerType.kTypeStaticActor)
			{
				ColliderActorBinder component = hitInfo.collider.GetComponent<ColliderActorBinder>();
				if (component != null && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
				{
					impactInfo.HitEntityId = component.OwnerEntityActor.OwnerEntity.ID;
				}
			}
			if (impactInfo.ActorLayer == LayerType.kTypeObstacleItem)
			{
				impactInfo.ObstacleOcclusionType = UnityLayersUtil.GetObstacleItemOcclusionType(hitInfo.collider.gameObject);
			}
			return true;
		}
		return false;
	}

	public bool SingleLineCheckWithIgnore(World world, float3 startTrace, float3 endTrace, int traceFlag, ref ImpactInfo impactInfo, List<uint> entityIdsToIgnore)
	{
		float3 float5 = endTrace - startTrace;
		float distance = math.length(float5);
		return SingleLineCheckWithIgnore(world, startTrace, float5, distance, traceFlag, ref impactInfo, entityIdsToIgnore);
	}

	public bool SingleLineCheckWithIgnore(World world, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo, List<uint> entityIdsToIgnore, bool bDrawLine = false, DebugColor debugColor = DebugColor.kColorGreen, float duration = 5f)
	{
		int layerMask = UnityLayersUtil.GetLayerMask(traceFlag);
		float num = 0.0001f;
		float3 float5 = math.normalizesafe(direction) * num;
		RaycastHit hitInfo;
		while (distance > 0f && Physics.Raycast(startTrace.ToVector3(), direction.ToVector3(), out hitInfo, distance, layerMask))
		{
			if (hitInfo.collider != null)
			{
				bool flag = false;
				LayerType layerType = UnityLayersUtil.LayerNameToLayerType(hitInfo.collider.gameObject.layer);
				uint num2 = 0u;
				ColliderActorBinder component = null;
				if (layerType != LayerType.kTypeStaticActor && hitInfo.collider.TryGetComponent<ColliderActorBinder>(out component) && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
				{
					num2 = component.OwnerEntityActor.OwnerEntity.ID;
					if (entityIdsToIgnore != null && entityIdsToIgnore.Contains(num2))
					{
						flag = true;
					}
				}
				float3 float6 = hitInfo.point.ToFloat3();
				float distance2 = hitInfo.distance;
				if (!flag)
				{
					impactInfo.HitLocation = float6;
					impactInfo.HitObjPosition = hitInfo.collider.transform.position.ToFloat3();
					impactInfo.HitNormal = hitInfo.normal.ToFloat3();
					impactInfo.RayDir = direction;
					impactInfo.StartPosition = startTrace;
					impactInfo.ActorLayer = layerType;
					impactInfo.Distance = distance2;
					impactInfo.HitGroup = EHitGroup.Default;
					impactInfo.InstanceId = hitInfo.collider.GetInstanceID();
					impactInfo.materialId = GetColliderPhysicalMaterialID(world, hitInfo.collider.sharedMaterial);
					if (impactInfo.ActorLayer != LayerType.kTypeStaticActor && component != null && num2 != 0)
					{
						impactInfo.HitEntityId = num2;
					}
					if (impactInfo.ActorLayer == LayerType.kTypeObstacleItem)
					{
						impactInfo.ObstacleOcclusionType = UnityLayersUtil.GetObstacleItemOcclusionType(hitInfo.collider.gameObject);
					}
					return true;
				}
				startTrace = float6 + float5;
				distance -= distance2 + num;
				continue;
			}
			return false;
		}
		return false;
	}

	public int SingleLineCheckNonAllocWithIgnore(World world, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList, int maxCheckCount, List<uint> entityIdsToIgnore, bool bDrawLine = false, DebugColor debugColor = DebugColor.kColorGreen, float duration = 5f)
	{
		int layerMask = UnityLayersUtil.GetLayerMask(traceFlag);
		float num = 0.0001f;
		_ = math.normalizesafe(direction) * num;
		int num2 = Physics.RaycastNonAlloc(startTrace.ToVector3(), direction.ToVector3(), hitResults, distance, layerMask);
		InsertionSortByDistance(hitResults, num2);
		for (int i = 0; i < num2; i++)
		{
			RaycastHit raycastHit = hitResults[i];
			if (!(raycastHit.collider != null))
			{
				continue;
			}
			ImpactInfo item = new ImpactInfo();
			item.HitLocation = raycastHit.point.ToFloat3();
			item.HitObjPosition = raycastHit.collider.transform.position.ToFloat3();
			item.HitNormal = raycastHit.normal.ToFloat3();
			item.RayDir = direction;
			item.StartPosition = startTrace;
			item.ActorLayer = UnityLayersUtil.LayerNameToLayerType(raycastHit.collider.gameObject.layer);
			item.Distance = raycastHit.distance;
			item.HitGroup = EHitGroup.Default;
			item.InstanceId = raycastHit.collider.GetInstanceID();
			item.materialId = GetColliderPhysicalMaterialID(world, raycastHit.collider.sharedMaterial);
			bool flag = true;
			if (item.ActorLayer != LayerType.kTypeStaticActor && raycastHit.collider.TryGetComponent<ColliderActorBinder>(out var component) && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
			{
				item.HitEntityId = component.OwnerEntityActor.OwnerEntity.ID;
				if (entityIdsToIgnore != null && entityIdsToIgnore.Contains(item.HitEntityId))
				{
					continue;
				}
			}
			if (item.ActorLayer == LayerType.kTypeObstacleItem)
			{
				item.ObstacleOcclusionType = UnityLayersUtil.GetObstacleItemOcclusionType(raycastHit.collider.gameObject);
			}
			if (BDUtils.CheckNan(item.HitNormal))
			{
				item.HitNormal = math.normalizesafe(-1f * direction, float3.forward);
			}
			if (flag)
			{
				impactList.Add(item);
			}
			if (impactList.Count >= maxCheckCount)
			{
				break;
			}
		}
		Array.Clear(hitResults, 0, hitResults.Length);
		return impactList.Count;
	}

	public bool MultiLineCheck(World world, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList, bool blockByStaticActor = false)
	{
		impactList.Clear();
		if (distance <= 0f)
		{
			return false;
		}
		float num = 0.0001f;
		Vector3 vector = direction.ToVector3().normalized * num;
		int layerMask = UnityLayersUtil.GetLayerMask(traceFlag);
		float num2 = 0f;
		float num3 = distance;
		Collider collider = null;
		int num4 = 0;
		Vector3 origin = startTrace.ToVector3();
		RaycastHit hitInfo;
		while (Physics.Raycast(origin, direction.ToVector3(), out hitInfo, distance, layerMask))
		{
			ImpactInfo item = new ImpactInfo();
			item.HitLocation = hitInfo.point.ToFloat3();
			item.HitObjPosition = hitInfo.collider.transform.position.ToFloat3();
			item.HitNormal = hitInfo.normal.ToFloat3();
			item.RayDir = direction;
			item.StartPosition = startTrace;
			item.ActorLayer = UnityLayersUtil.LayerNameToLayerType(hitInfo.collider.gameObject.layer);
			item.Distance = hitInfo.distance;
			item.materialId = GetColliderPhysicalMaterialID(world, hitInfo.collider.sharedMaterial);
			origin = hitInfo.point + vector;
			num2 += hitInfo.distance + num;
			distance = num3 - num2;
			if (item.ActorLayer != LayerType.kTypeStaticActor)
			{
				ColliderActorBinder component = hitInfo.collider.GetComponent<ColliderActorBinder>();
				if (component != null && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
				{
					item.HitEntityId = component.OwnerEntityActor.OwnerEntity.ID;
				}
			}
			if (blockByStaticActor && UnityLayersUtil.IsStaticActor(hitInfo.collider.gameObject.layer))
			{
				break;
			}
			if (collider == hitInfo.collider)
			{
				num4++;
				if (num4 > 10 && Vector3.Dot(direction.ToVector3().normalized, item.HitNormal.ToVector3()) < 1E-05f)
				{
					break;
				}
			}
			else
			{
				num4 = 0;
			}
			collider = hitInfo.collider;
			impactList.Add(item);
		}
		return impactList.Count > 0;
	}

	public bool SphereCheck(World world, float3 startTrace, float3 endTrace, float radius, int traceFlag, ref float3 hitPosition)
	{
		float3 hitNormal = float3.zero;
		bool flag = SphereCheck(world, startTrace, endTrace, radius, traceFlag, ref hitPosition, ref hitNormal);
		if (flag)
		{
			hitPosition += math.normalizesafe(hitNormal) * radius;
		}
		return flag;
	}

	public bool SphereCheck(World world, float3 startTrace, float3 endTrace, float radius, int traceFlag, ref float3 hitPosition, ref float3 hitNormal)
	{
		float3 float5 = endTrace - startTrace;
		float distance = math.length(float5);
		return SphereCheck(world, startTrace, float5, radius, distance, traceFlag, ref hitPosition, ref hitNormal);
	}

	public bool SphereCheck(World world, float3 startTrace, float3 direction, float radius, float distance, int traceFlag, ref float3 hitPosition, ref float3 hitNormal)
	{
		int layerMask = UnityLayersUtil.GetLayerMask(traceFlag);
		if (distance > 0f && Physics.SphereCast(startTrace.ToVector3(), radius, direction.ToVector3(), out var hitInfo, distance, layerMask))
		{
			if (hitInfo.collider != null)
			{
				hitPosition = hitInfo.point.ToFloat3();
				hitNormal = hitInfo.normal.ToFloat3();
				return true;
			}
			return false;
		}
		return false;
	}

	public bool SphereCheck(World world, float3 startTrace, float3 direction, float radius, float distance, int traceFlag, ref ImpactInfo impactInfo)
	{
		int layerMask = UnityLayersUtil.GetLayerMask(traceFlag);
		Vector3 origin = startTrace.ToVector3();
		if (distance > 0f && Physics.SphereCast(origin, radius, direction.ToVector3(), out var hitInfo, distance, layerMask) && hitInfo.collider != null)
		{
			impactInfo.HitLocation = hitInfo.point.ToFloat3();
			impactInfo.HitObjPosition = hitInfo.collider.transform.position.ToFloat3();
			impactInfo.HitNormal = hitInfo.normal.ToFloat3();
			impactInfo.RayDir = direction;
			impactInfo.StartPosition = startTrace;
			impactInfo.ActorLayer = UnityLayersUtil.LayerNameToLayerType(hitInfo.collider.gameObject.layer);
			impactInfo.Distance = hitInfo.distance;
			impactInfo.HitGroup = EHitGroup.Default;
			impactInfo.materialId = GetColliderPhysicalMaterialID(world, hitInfo.collider.sharedMaterial);
			if (impactInfo.ActorLayer == LayerType.kTypeObstacleItem)
			{
				impactInfo.ObstacleOcclusionType = UnityLayersUtil.GetObstacleItemOcclusionType(hitInfo.collider.gameObject);
			}
			return true;
		}
		return false;
	}

	public int OverlapSphereNonAlloc(World world, float3 startPos, float radius, int traceFlag, ref List<ImpactInfo> impactList, int maxCount, bool bIsIgnoreDetailCheck = false, bool isDrawDebug = false, DebugColor color = DebugColor.kColorBlue, float duration = 0f)
	{
		impactList.Clear();
		Array.Clear(colliders, 0, colliders.Length);
		int layerMask = UnityLayersUtil.GetLayerMask(traceFlag);
		Vector3 vector = new Vector3(startPos.x, startPos.y, startPos.z);
		int num = Physics.OverlapSphereNonAlloc(vector, radius, colliders, layerMask);
		int num2 = math.min(num, maxCount);
		impactList.Capacity = num2;
		for (int i = 0; i < num2; i++)
		{
			Collider collider = colliders[i];
			ImpactInfo item = new ImpactInfo();
			item.HitObjPosition = collider.transform.position.ToFloat3();
			item.StartPosition = startPos;
			item.Distance = Vector3.Distance(vector, collider.transform.position);
			item.ActorLayer = UnityLayersUtil.LayerNameToLayerType(collider.gameObject.layer);
			item.HitGroup = EHitGroup.Default;
			item.InstanceId = collider.GetInstanceID();
			item.materialId = GetColliderPhysicalMaterialID(world, collider.sharedMaterial);
			if (item.ActorLayer != LayerType.kTypeStaticActor)
			{
				ColliderActorBinder component = collider.GetComponent<ColliderActorBinder>();
				if (component != null && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
				{
					item.HitEntityId = component.OwnerEntityActor.OwnerEntity.ID;
				}
			}
			if (item.ActorLayer == LayerType.kTypeObstacleItem)
			{
				item.ObstacleOcclusionType = UnityLayersUtil.GetObstacleItemOcclusionType(collider.gameObject);
			}
			impactList.Add(item);
		}
		Array.Clear(colliders, 0, colliders.Length);
		return num;
	}

	public int BoxCastNonAlloc(World world, float3 startPos, float3 halfExtents, float3 direction, quaternion orientation, float maxDistance, int traceFlag, ref List<ImpactInfo> impactList, int maxCheckCount, bool bIsIgnoreDetailCheck = false, bool isDrawDebug = false, DebugColor color = DebugColor.kColorBlue, float duration = 0f)
	{
		if (GameExportDefine.CurrentQuality <= QualityForDevice.Low)
		{
			bIsIgnoreDetailCheck = true;
		}
		impactList.Clear();
		Array.Clear(hitResults, 0, hitResults.Length);
		int layerMask = UnityLayersUtil.GetLayerMask(traceFlag);
		int num = Physics.BoxCastNonAlloc(new Vector3(startPos.x, startPos.y, startPos.z), new Vector3(halfExtents.x, halfExtents.y, halfExtents.z), new Vector3(direction.x, direction.y, direction.z), orientation: new Quaternion(orientation.x, orientation.y, orientation.z, orientation.w), results: hitResults, maxDistance: maxDistance, layerMask: layerMask);
		InsertionSortByDistance(hitResults, num);
		for (int i = 0; i < math.min(num, maxCheckCount); i++)
		{
			RaycastHit raycastHit = hitResults[i];
			if (!(raycastHit.collider != null))
			{
				continue;
			}
			ImpactInfo impactInfo = new ImpactInfo();
			impactInfo.HitLocation = raycastHit.point.ToFloat3();
			impactInfo.HitObjPosition = raycastHit.collider.transform.position.ToFloat3();
			impactInfo.HitNormal = raycastHit.normal.ToFloat3();
			impactInfo.RayDir = direction;
			impactInfo.StartPosition = startPos;
			impactInfo.ActorLayer = UnityLayersUtil.LayerNameToLayerType(raycastHit.collider.gameObject.layer);
			impactInfo.Distance = raycastHit.distance;
			impactInfo.HitGroup = EHitGroup.Default;
			impactInfo.InstanceId = raycastHit.collider.GetInstanceID();
			impactInfo.materialId = GetColliderPhysicalMaterialID(world, raycastHit.collider.sharedMaterial);
			bool flag = true;
			if (impactInfo.ActorLayer != LayerType.kTypeStaticActor && raycastHit.collider.TryGetComponent<ColliderActorBinder>(out var component) && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
			{
				impactInfo.HitEntityId = component.OwnerEntityActor.OwnerEntity.ID;
				if (!bIsIgnoreDetailCheck)
				{
					float3 float5 = startPos;
					if (math.length(float5) < 0.01f)
					{
						float5 = startPos - direction * 1f;
					}
					flag = BoxCheckNoPhysics(world, impactInfo.HitEntityId, float5, halfExtents, direction, 50f, traceFlag, ref impactInfo);
				}
			}
			if (impactInfo.ActorLayer == LayerType.kTypeObstacleItem)
			{
				impactInfo.ObstacleOcclusionType = UnityLayersUtil.GetObstacleItemOcclusionType(raycastHit.collider.gameObject);
			}
			if (BDUtils.CheckNan(impactInfo.HitNormal))
			{
				impactInfo.HitNormal = math.normalizesafe(-1f * direction, float3.forward);
			}
			if (flag)
			{
				impactList.Add(impactInfo);
			}
		}
		Array.Clear(hitResults, 0, hitResults.Length);
		return impactList.Count;
	}

	private static void InsertionSortByDistance(RaycastHit[] hits, int count)
	{
		for (int i = 1; i < count; i++)
		{
			RaycastHit raycastHit = hits[i];
			float distance = raycastHit.distance;
			int num = i - 1;
			while (num >= 0 && hits[num].distance > distance)
			{
				hits[num + 1] = hits[num];
				num--;
			}
			hits[num + 1] = raycastHit;
		}
	}

	public int OverlapBoxNonAlloc(World world, float3 startPos, float3 halfExtents, quaternion orientation, int traceFlag, ref List<ImpactInfo> impactList, int maxCount, bool bIsIgnoreDetailCheck = false, bool isDrawDebug = false, DebugColor color = DebugColor.kColorWhite, float duration = 0f)
	{
		impactList.Clear();
		Array.Clear(colliders, 0, colliders.Length);
		int layerMask = UnityLayersUtil.GetLayerMask(traceFlag);
		Vector3 vector = new Vector3(startPos.x, startPos.y, startPos.z);
		int num = Physics.OverlapBoxNonAlloc(halfExtents: new Vector3(halfExtents.x, halfExtents.y, halfExtents.z), orientation: new Quaternion(orientation.x, orientation.y, orientation.z, orientation.w), center: vector, results: colliders, mask: layerMask);
		for (int i = 0; i < math.min(num, maxCount); i++)
		{
			Collider collider = colliders[i];
			ImpactInfo item = new ImpactInfo();
			item.HitObjPosition = collider.transform.position.ToFloat3();
			item.StartPosition = startPos;
			item.Distance = Vector3.Distance(vector, collider.transform.position);
			item.ActorLayer = UnityLayersUtil.LayerNameToLayerType(collider.gameObject.layer);
			item.HitGroup = EHitGroup.Default;
			item.InstanceId = collider.GetInstanceID();
			item.materialId = GetColliderPhysicalMaterialID(world, collider.sharedMaterial);
			if (item.ActorLayer != LayerType.kTypeStaticActor)
			{
				ColliderActorBinder component = collider.GetComponent<ColliderActorBinder>();
				if (component != null && component.IsBinded && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
				{
					item.HitEntityId = component.OwnerEntityActor.OwnerEntity.ID;
				}
			}
			if (item.ActorLayer == LayerType.kTypeObstacleItem)
			{
				item.ObstacleOcclusionType = UnityLayersUtil.GetObstacleItemOcclusionType(collider.gameObject);
			}
			impactList.Add(item);
		}
		Array.Clear(colliders, 0, colliders.Length);
		return num;
	}

	public void DrawLine(float3 start, float3 end, DebugColor color, float duration = 0f)
	{
	}

	public bool BoxCheckNoPhysics(World world, uint detailEntityId, float3 boxPosition, float3 boxExtend, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo)
	{
		Entity entity = world.GetEntity(detailEntityId);
		if (entity != null)
		{
			if (world.GetEntityActor<EntityActor>(entity) is IBeAttackAbleColliderDetailHandler beAttackAbleColliderDetailHandler)
			{
				List<ImpactInfo> list = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
				ImpactInfo target = new ImpactInfo();
				ImpactInfo.Copy(impactInfo, ref target);
				if (beAttackAbleColliderDetailHandler.SingleLineCheckDetails(world, detailEntityId, boxPosition, direction, distance, traceFlag, ref target) && beAttackAbleColliderDetailHandler.SingleLineCheckDetails(world, detailEntityId, boxPosition, direction, distance, traceFlag, ref target))
				{
					list.Add(target);
				}
				List<float3> directionVerticesByBox = GetDirectionVerticesByBox(boxPosition, boxExtend, direction);
				for (int i = 0; i < directionVerticesByBox.Count; i++)
				{
					target = new ImpactInfo();
					ImpactInfo.Copy(impactInfo, ref target);
					if (beAttackAbleColliderDetailHandler.SingleLineCheckDetails(world, detailEntityId, directionVerticesByBox.get_Item(i), direction, distance, traceFlag, ref target))
					{
						list.Add(target);
					}
				}
				if (list.Count < 1)
				{
					CollectionPool<List<float3>, float3>.Release(directionVerticesByBox);
					CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(list);
					return false;
				}
				list.Sort((ImpactInfo a, ImpactInfo b) => a.Distance.CompareTo(b.Distance));
				impactInfo = list.get_Item(0);
				CollectionPool<List<float3>, float3>.Release(directionVerticesByBox);
				CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(list);
				return true;
			}
			return true;
		}
		return false;
	}

	private List<float3> GetDirectionVerticesByBox(float3 boxCenter, float3 boxExtend, float3 direction)
	{
		List<float3> list = CollectionPool<List<float3>, float3>.Get();
		list.Add(boxCenter + new float3(0f - boxExtend.x, 0f - boxExtend.y, 0f - boxExtend.z));
		list.Add(boxCenter + new float3(boxExtend.x, 0f - boxExtend.y, 0f - boxExtend.z));
		list.Add(boxCenter + new float3(0f - boxExtend.x, boxExtend.y, 0f - boxExtend.z));
		list.Add(boxCenter + new float3(boxExtend.x, boxExtend.y, 0f - boxExtend.z));
		list.Add(boxCenter + new float3(0f - boxExtend.x, 0f - boxExtend.y, boxExtend.z));
		list.Add(boxCenter + new float3(boxExtend.x, 0f - boxExtend.y, boxExtend.z));
		list.Add(boxCenter + new float3(0f - boxExtend.x, boxExtend.y, boxExtend.z));
		list.Add(boxCenter + new float3(boxExtend.x, boxExtend.y, boxExtend.z));
		List<float3> list2 = CollectionPool<List<float3>, float3>.Get();
		for (int i = 0; i < list.Count; i++)
		{
			if (math.dot(list.get_Item(i) - boxCenter, direction) > 0f)
			{
				list2.Add(list.get_Item(i));
			}
		}
		CollectionPool<List<float3>, float3>.Release(list);
		return list2;
	}

	public bool MultiLineCheckNoPhysics(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList)
	{
		try
		{
			Entity entity = world.GetEntity(detailEntityID);
			if (entity != null && world.GetEntityActor<EntityActor>(entity) is IBeAttackAbleColliderDetailHandler beAttackAbleColliderDetailHandler)
			{
				return beAttackAbleColliderDetailHandler.MultiLineCheckDetails(world, detailEntityID, startTrace, direction, distance, traceFlag, ref impactList);
			}
			return false;
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
			throw;
		}
	}

	public bool SingleLineCheckNoPhysics(World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo)
	{
		try
		{
			Entity entity = world.GetEntity(detailEntityID);
			if (entity != null && world.GetEntityActor<EntityActor>(entity) is IBeAttackAbleColliderDetailHandler beAttackAbleColliderDetailHandler)
			{
				return beAttackAbleColliderDetailHandler.SingleLineCheckDetails(world, detailEntityID, startTrace, direction, distance, traceFlag, ref impactInfo);
			}
			return false;
		}
		catch (Exception value)
		{
			Console.WriteLine(value);
			throw;
		}
	}

	public bool SingleLineCheckNoPhysics(World world, uint pawnEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo, bool bDrawLine = false, DebugColor color = DebugColor.kColorGray, float duration = 5f)
	{
		return SingleLineCheckNoPhysics(world, pawnEntityID, startTrace, direction, distance, traceFlag, ref impactInfo);
	}

	public bool SingleLineCheckDetailNoPhysics(List<Collider> detailColliders, List<ColliderResolver> detailColliderResolvers, World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref ImpactInfo impactInfo)
	{
		int num = 0;
		if (detailColliders.Count > colliderDatas.Length)
		{
			ResizeArrays(detailColliders.Count);
		}
		Transform transform = null;
		Collider collider = null;
		for (int i = 0; i < detailColliders.Count; i++)
		{
			ColliderData value = new ColliderData
			{
				index = i
			};
			collider = detailColliders.get_Item(i);
			transform = collider.transform;
			value.Scale = transform.lossyScale.ToFloat3();
			value.Rotation = transform.rotation.ToQuaternion();
			if (collider is CapsuleCollider capsuleCollider)
			{
				value.ColliderType = ColliderType.Capsule;
				value.Height = capsuleCollider.height;
				value.Direction = capsuleCollider.direction;
				value.Radiu = capsuleCollider.radius;
				value.Center = transform.TransformPoint(capsuleCollider.center).ToFloat3();
			}
			else if (collider is BoxCollider boxCollider)
			{
				value.ColliderType = ColliderType.Box;
				value.Extent = boxCollider.size.ToFloat3() * 0.5f;
				value.Center = transform.TransformPoint(boxCollider.center).ToFloat3();
			}
			colliderDatas.set_Item(num, value);
			num++;
		}
		new RaycastJob
		{
			Colliders = colliderDatas,
			StartTrace = startTrace,
			Direction = direction,
			Distance = distance,
			Results = jobResults
		}.Schedule(num, 32).Complete();
		int num2 = -1;
		float num3 = float.MaxValue;
		for (int j = 0; j < num; j++)
		{
			CapsuleHitResult capsuleHitResult = jobResults.get_Item(j);
			if (capsuleHitResult.hit && capsuleHitResult.distance < num3)
			{
				num3 = capsuleHitResult.distance;
				num2 = j;
			}
		}
		if (num2 >= 0)
		{
			CapsuleHitResult capsuleHitResult2 = jobResults.get_Item(num2);
			collider = detailColliders.get_Item(num2);
			string name = detailColliderResolvers.get_Item(capsuleHitResult2.Index).Name;
			string tag = detailColliderResolvers.get_Item(capsuleHitResult2.Index).Tag;
			EHitGroup hitGroup = HitGroupName.NameToEnum(name);
			int num4 = HitTypeMask.Tag2HitMask(tag);
			impactInfo.HitTypeMask = 0;
			impactInfo.HitTypeMask |= num4;
			impactInfo.RayDir = direction;
			impactInfo.StartPosition = startTrace;
			impactInfo.ActorLayer = UnityLayersUtil.LayerNameToLayerType(collider.gameObject.layer);
			impactInfo.HitGroup = hitGroup;
			impactInfo.HitEntityId = detailEntityID;
			impactInfo.materialId = GetColliderPhysicalMaterialID(world, collider.sharedMaterial);
			impactInfo.HitBodyPartID = 0;
			if (impactInfo.ActorLayer == LayerType.kTypeObstacleItem)
			{
				impactInfo.ObstacleOcclusionType = UnityLayersUtil.GetObstacleItemOcclusionType(collider.gameObject);
			}
			CombatActor combatActor = null;
			Entity entity = world.GetEntity(detailEntityID);
			if (entity != null)
			{
				BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent, Game>();
				if (component != null)
				{
					combatActor = component.BaseCombatActor;
				}
			}
			if (combatActor != null && combatActor.TryGetFireBodyPartID(name, out var bodyPartID))
			{
				impactInfo.HitBodyPartID = bodyPartID;
			}
			if (impactInfo.HitGroup != EHitGroup.Default || impactInfo.HitTypeMask > 1)
			{
				impactInfo.Distance = capsuleHitResult2.distance;
				impactInfo.HitLocation = capsuleHitResult2.hitPoint;
				impactInfo.HitNormal = capsuleHitResult2.hitNormal;
				impactInfo.RayDir = direction;
				impactInfo.StartPosition = startTrace;
			}
			return true;
		}
		return false;
	}

	public bool MultiLineCheckDetailNoPhysics(List<Collider> detailColliders, List<ColliderResolver> detailColliderResolvers, World world, uint detailEntityID, float3 startTrace, float3 direction, float distance, int traceFlag, ref List<ImpactInfo> impactList)
	{
		CombatActor combatActor = null;
		int num = 0;
		impactList.Clear();
		if (detailColliders.Count > colliderDatas.Length)
		{
			ResizeArrays(detailColliders.Count);
		}
		Entity entity = world.GetEntity(detailEntityID);
		if (entity != null)
		{
			BaseCombatActorComponent component = entity.GetComponent<BaseCombatActorComponent, Game>();
			if (component != null)
			{
				combatActor = component.BaseCombatActor;
			}
		}
		Transform transform = null;
		Collider collider = null;
		for (int i = 0; i < detailColliders.Count; i++)
		{
			ColliderData value = new ColliderData
			{
				index = i
			};
			collider = detailColliders.get_Item(i);
			if (collider == null)
			{
				num++;
				colliderDatas.set_Item(num, value);
				continue;
			}
			transform = collider.transform;
			value.Scale = transform.lossyScale.ToFloat3();
			value.Rotation = transform.rotation.ToQuaternion();
			value.Center = collider.bounds.center.ToFloat3();
			if (collider is CapsuleCollider capsuleCollider)
			{
				value.ColliderType = ColliderType.Capsule;
				value.Height = capsuleCollider.height;
				value.Direction = capsuleCollider.direction;
				value.Radiu = capsuleCollider.radius;
			}
			else if (collider is BoxCollider boxCollider)
			{
				value.ColliderType = ColliderType.Box;
				value.Extent = boxCollider.size.ToFloat3() * 0.5f;
			}
			colliderDatas.set_Item(num, value);
			num++;
		}
		JobHandle jobHandle = new RaycastJob
		{
			Colliders = colliderDatas,
			StartTrace = startTrace,
			Direction = direction,
			Distance = distance,
			Results = jobResults
		}.Schedule(num, 32);
		JobHandle.ScheduleBatchedJobs();
		jobHandle.Complete();
		bool result = false;
		for (int j = 0; j < num; j++)
		{
			CapsuleHitResult capsuleHitResult = jobResults.get_Item(j);
			if (capsuleHitResult.hit)
			{
				string name = detailColliderResolvers.get_Item(capsuleHitResult.Index).Name;
				string tag = detailColliderResolvers.get_Item(capsuleHitResult.Index).Tag;
				collider = detailColliders.get_Item(capsuleHitResult.Index);
				EHitGroup hitGroup = HitGroupName.NameToEnum(name);
				int num2 = HitTypeMask.Tag2HitMask(tag);
				ImpactInfo item = new ImpactInfo();
				item.HitTypeMask = 0;
				item.HitTypeMask |= num2;
				item.RayDir = direction;
				item.StartPosition = startTrace;
				item.ActorLayer = LayerType.kDefault;
				item.HitGroup = hitGroup;
				item.HitEntityId = detailEntityID;
				item.HitBodyPartID = 0;
				item.Distance = capsuleHitResult.distance;
				item.HitLocation = capsuleHitResult.hitPoint;
				item.HitNormal = capsuleHitResult.hitNormal;
				if (combatActor != null && combatActor.TryGetFireBodyPartID(name, out var bodyPartID))
				{
					item.HitBodyPartID = bodyPartID;
				}
				if (item.HitGroup != EHitGroup.Default || item.HitTypeMask > 1)
				{
					result = true;
					impactList.Add(item);
				}
			}
		}
		impactList.Sort(_ComparisonByDistance);
		return result;
	}

	private int CompareByDistance(ImpactInfo a, ImpactInfo b)
	{
		return a.Distance.CompareTo(b.Distance);
	}

	public void FilterCannotPenetrateColliders(World world, int bulletPenetrateLevel, ref List<ImpactInfo> impactList)
	{
		int num = impactList.Count;
		for (int i = 0; i < impactList.Count; i++)
		{
			int materialPenetrateLevel = PhysicsUtil.GetMaterialPenetrateLevel(world, impactList.get_Item(i).materialId);
			if (bulletPenetrateLevel < materialPenetrateLevel)
			{
				num = i;
				break;
			}
		}
		for (int num2 = impactList.Count - 1; num2 > num; num2--)
		{
			impactList.RemoveAt(num2);
		}
	}

	public bool ScreenDiskDetect(World world, float diameterRatio, float maxDistance, IMatcher matcher, ref List<Entity> entityList)
	{
		entityList.Clear();
		Entity cameraEntity = CameraUtil.GetCameraEntity(world);
		Camera camera = ((cameraEntity == null) ? null : cameraEntity.GetEntityActor<CameraEntityActor4Client>()?.Camera);
		if (camera == null)
		{
			return false;
		}
		float3 camPos = camera.transform.position.ToFloat3();
		float3 float5 = camera.ViewportToScreenPoint(new Vector3(0.5f, 0.5f, 0f)).ToFloat3();
		float num = float5.y * diameterRatio;
		Entity[] entities = world.GetContexts().GetContext<Game>().GetEntities(matcher);
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return false;
		}
		float3 x = float3.zero;
		CombatActor combatActor = entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
		if (combatActor != null)
		{
			x = combatActor.GetLogicPos();
		}
		List<(float, Entity)> list = CollectionPool<List<(float, Entity)>, (float, Entity)>.Get();
		Entity[] array = entities;
		foreach (Entity entity2 in array)
		{
			if (!(world.GetEntityActor<IEntityActor>(entity2) is IVisibleProxy visibleProxy) || visibleProxy.GetVisibleState() != IVisibleProxy.VisibleState.Visible)
			{
				continue;
			}
			CombatActor combatActor2 = entity2.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;
			if (combatActor2 != null)
			{
				float3 float6 = combatActor2.GetLogicPos() + AIViewUtility.GetHeight(entity2) * 0.5f * float3.up;
				float num2 = math.length(camera.WorldToScreenPoint(float6.ToVector3()).ToFloat3() - float5);
				if (!(num2 > num) && !(math.distance(x, combatActor2.GetLogicPos()) > maxDistance) && !ScreenCheckBlock(world, entity, entity2, float6, camPos))
				{
					list.Add((num2, entity2));
				}
			}
		}
		list.Sort(((float, Entity) a, (float, Entity) b) => a.Item1.CompareTo(b.Item1));
		foreach (var item in list)
		{
			entityList.Add(item.Item2);
		}
		CollectionPool<List<(float, Entity)>, (float, Entity)>.Release(list);
		return true;
	}

	public static uint GetColliderPhysicalMaterialID(World world, PhysicMaterial material)
	{
		uint result = 0u;
		if (material != null)
		{
			result = (uint)material.dynamicFriction;
		}
		return result;
	}

	private bool ScreenCheckBlock(World world, Entity self, Entity entity, float3 centerWorldPos, float3 camPos)
	{
		ImpactInfo impactInfo = new ImpactInfo();
		List<uint> list = CollectionPool<List<uint>, uint>.Get();
		list.Add(self.ID);
		list.Add(entity.ID);
		int bulletCheckAllFlag = PhysicsLayerDefine.GetBulletCheckAllFlag((ETeam)TeamUtils.GetTeamGroupId(world, self), EBulletCheckLayerType.Environment);
		bool result = SingleLineCheckWithIgnore(world, camPos, centerWorldPos, bulletCheckAllFlag, ref impactInfo, list);
		CollectionPool<List<uint>, uint>.Release(list);
		return result;
	}

	public int GetLayerMask(int traceFlag)
	{
		return UnityLayersUtil.GetLayerMask(traceFlag);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	public static void AssertColliderTypeForClosestPoint(Collider collider)
	{
	}
}
