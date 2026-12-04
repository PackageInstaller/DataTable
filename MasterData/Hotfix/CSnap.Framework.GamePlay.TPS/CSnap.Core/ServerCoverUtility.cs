#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Core;

public static class ServerCoverUtility
{
	public const string LevelBoundName = "LevelBound";

	public const string CoverTagName = "Cover";

	public static int CoverLayer => UnityLayersUtil.LayerMask_StaticActor;

	public static int CoverLayerMask => LayerMask.GetMask("Default", "GamePlay/Layer_StaticActor");

	public static ServerNavMeshDataComponent GetData(World world)
	{
		return NavMeshUtilityCommon.GetNavMeshDataComponent(world);
	}

	public static void InitializeCover(World world)
	{
		ServerNavMeshDataComponent data = GetData(world);
		CollectAllObjectInBounds(data, data.LevelBound.center, data.LevelBound.extents);
		Vector3 size = data.LevelBound.size;
		float initialWorldSize = Mathf.Max(Mathf.Max(size.x, size.y), size.z);
		data.Octree = new BoundsOctree<FOctreeCoverData>(initialWorldSize, data.LevelBound.center, 1f, 1.25f);
	}

	public static void ClearCover(World world)
	{
		ServerNavMeshDataComponent data = GetData(world);
		DestoryAllObjectInBounds(data);
		data.Octree = null;
	}

	public static bool GetCoverDataByHandle(World world, FCoverDataHandle handle, out FOctreeCoverData outData)
	{
		ServerNavMeshDataComponent data = GetData(world);
		if (handle.IsValid(world))
		{
			outData = data.CoverPointList.get_Item(handle.Index);
			return true;
		}
		outData = default;
		return false;
	}

	public static void AddObject(World world, int entityId, List<Bounds> boundsList)
	{
		ServerNavMeshDataComponent data = GetData(world);
		if (!data.ObjectCollection.ContainsKey(entityId))
		{
			data.ObjectCollection.Add(entityId, CollectionPool<List<Bounds>, Bounds>.Get());
		}
		NavMeshUtilityCommon.MarkAsDynamicObstacle(world, (uint)entityId);
		data.ObjectCollection.get_Item(entityId).AddRange(boundsList);
		MarkUpdate(world, (uint)entityId);
	}

	public static void RemoveObject(World world, uint entityId)
	{
		MarkCoverPreDestroy(world, entityId);
	}

	public static void CollectAllObjectInBounds(ServerNavMeshDataComponent _navMeshDataCom, Vector3 center, Vector3 halfExtends)
	{
	}

	public static void DestoryAllObjectInBounds(ServerNavMeshDataComponent _navMeshDataCom)
	{
		if (_navMeshDataCom == null)
		{
			return;
		}
		Dictionary<int, List<Bounds>> objectCollection = _navMeshDataCom.ObjectCollection;
		foreach (List<Bounds> value in objectCollection.Values)
		{
			CollectionPool<List<Bounds>, Bounds>.Release(value);
		}
		objectCollection.Clear();
	}

	public static bool TakeCover(World world, ref FCoverDataHandle coverDataHandle)
	{
		if (world.IsRunningClient())
		{
			Log.Error("Server方法不允许在客户端调用");
			return false;
		}
		if (!IsValidCoverDataHandle(world, ref coverDataHandle))
		{
			return false;
		}
		ServerNavMeshDataComponent data = GetData(world);
		int index = coverDataHandle.Index;
		FOctreeCoverData value = data.CoverPointList.get_Item(index);
		bool result = value.Take();
		data.CoverPointList.set_Item(index, value);
		return result;
	}

	public static void ReleaseCover(World world, ref FCoverDataHandle coverDataHandle)
	{
		if (world.IsRunningClient())
		{
			Log.Error("Server方法不允许在客户端调用");
		}
		else if (IsValidCoverDataHandle(world, ref coverDataHandle))
		{
			ServerNavMeshDataComponent data = GetData(world);
			int index = coverDataHandle.Index;
			FOctreeCoverData value = data.CoverPointList.get_Item(index);
			value.Release();
			data.CoverPointList.set_Item(index, value);
		}
	}

	public static bool IsCoverTaken(World world, ref FCoverDataHandle coverDataHandle)
	{
		if (world.IsRunningClient())
		{
			Log.Error("Server方法不允许在客户端调用");
			return false;
		}
		if (!IsValidCoverDataHandle(world, ref coverDataHandle))
		{
			return false;
		}
		return GetData(world).CoverPointList.get_Item(coverDataHandle.Index).IsTaken;
	}

	public static bool IsValidCoverDataHandle(World world, ref FCoverDataHandle coverDataHandle)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			ServerNavMeshDataComponent data = GetData(world);
			if (coverDataHandle.Index >= 0)
			{
				return coverDataHandle.Index < data.CoverPointList.Count;
			}
			return false;
		}
		Log.Error("[Node]:Client 非单机不允许调用");
		return false;
	}

	public static void MarkCoverPreDestroy(World world, uint entityId)
	{
		if (world.IsRunningClient())
		{
			Log.Error("Server方法不允许在客户端调用");
			return;
		}
		ServerNavMeshDataComponent data = GetData(world);
		NavMeshUtilityCommon.UnMarkDynamicObstacle(world, entityId);
		MarkUpdate(world, entityId);
		data.ObjectCollection.Remove((int)entityId);
	}

	private static void MarkUpdate(World world, uint entityId)
	{
		ServerNavMeshDataComponent data = GetData(world);
		if (data.ObjectCollection.TryGetValue((int)entityId, out var value))
		{
			value.ForEach((Bounds b) =>
			{
				data.UpdateBounds.Add(b);
			});
		}
	}

	[Obsolete]
	public static void MarkCoverPreDestroy(World world, GameObject coverGameObject)
	{
		if (world.IsRunningClient())
		{
			Log.Error("Server方法不允许在客户端调用");
			return;
		}
		ServerNavMeshDataComponent data = GetData(world);
		List<Bounds> value;
		if (coverGameObject == null)
		{
			Log.Error("[掩体]掩体预摧毁时，传入的掩体GameObject为空");
		}
		else if (data.ObjectCollection.TryGetValue(coverGameObject.GetInstanceID(), out value))
		{
			value.ForEach((Bounds b) =>
			{
				data.UpdateBounds.Add(b);
			});
			data.ObjectCollection.Remove(coverGameObject.GetInstanceID());
		}
	}
}
