using System.Collections.Generic;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Core;

public static class ServerCoverHelper
{
	public static ServerNavMeshDataComponent GetData(World world)
	{
		return ServerCoverUtility.GetData(world);
	}

	public static bool CreateDataHandle(World world, Vector3 coverPosition, out FCoverDataHandle handle)
	{
		ServerNavMeshDataComponent data = GetData(world);
		Vector3 key = NavMeshUtilityCommon.MapVector3(coverPosition);
		if (data.CoverPositionMap.TryGetValue(key, out var value))
		{
			handle = new FCoverDataHandle(data.CoverPointList.get_Item(value));
			return true;
		}
		handle = new FCoverDataHandle(new FOctreeCoverData(-1));
		return false;
	}

	public static bool FindCoverWithBox(World world, Bounds bound, List<FCoverDataHandle> results)
	{
		ServerNavMeshDataComponent data = GetData(world);
		if (!data.Prepared || data.Octree == null)
		{
			return false;
		}
		List<FOctreeCoverData> list = CollectionPool<List<FOctreeCoverData>, FOctreeCoverData>.Get();
		data.Octree.GetColliding(list, bound);
		foreach (FOctreeCoverData item in list)
		{
			results.Add(new FCoverDataHandle(item));
		}
		list.Clear();
		CollectionPool<List<FOctreeCoverData>, FOctreeCoverData>.Release(list);
		return results.Count > 0;
	}

	public static bool EvaluateCoverPoint(World world, ref FCoverDataHandle dataHandle, float characterEyeHeight, float targetEnemyEyeHeight, uint callEntityId, uint targetEntityId, float traceLength, Bounds excludeBounds)
	{
		if (ServerCoverUtility.IsCoverTaken(world, ref dataHandle))
		{
			return true;
		}
		Entity entity = world.GetEntity(callEntityId);
		Entity entity2 = world.GetEntity(targetEntityId);
		if (entity == null || entity2 == null)
		{
			return false;
		}
		float coverPointGroundOffset = GetData(world).CoverPointGroundOffset;
		ITransformView transformView = entity.GetEntityActor<IEntityActor>() as ITransformView;
		Vector3 location = dataHandle.Location;
		ITransformView transformView2 = entity2.GetEntityActor<IEntityActor>() as ITransformView;
		Vector3 vector = ((transformView != null) ? (transformView.GetPosition().ToVector3() + new Vector3(0f, characterEyeHeight, 0f)) : (location + new Vector3(0f, characterEyeHeight - coverPointGroundOffset, 0f)));
		Vector3 vector2 = ((transformView2 != null) ? (transformView2.GetPosition().ToVector3() + new Vector3(0f, targetEnemyEyeHeight, 0f)) : (location + new Vector3(0f, targetEnemyEyeHeight - coverPointGroundOffset, 0f)));
		List<FCoverDataHandle> list = CollectionPool<List<FCoverDataHandle>, FCoverDataHandle>.Get();
		if (FindCoverWithBox(world, excludeBounds, list) && AnyInvalidCover(world, list))
		{
			return false;
		}
		Vector3 v = vector2 - vector;
		v.Normalize();
		IPhysicsService service = world.GetService<IPhysicsService>(EServiceType.PhysicsService);
		ImpactInfo impactInfo = new ImpactInfo();
		if (service.SingleLineCheck(world, vector.ToFloat3(), v.ToFloat3(), traceLength, PhysicsLayerDefine.GetVisionAllFlag(), ref impactInfo))
		{
			if ((uint)impactInfo.HitEntityId == targetEntityId)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static bool AnyInvalidCover(World world, List<FCoverDataHandle> coverDataHandles)
	{
		GetData(world);
		foreach (FCoverDataHandle coverDataHandle in coverDataHandles)
		{
			if (ServerCoverUtility.GetCoverDataByHandle(world, coverDataHandle, out var outData) && outData.IsTaken)
			{
				return true;
			}
		}
		return false;
	}
}
