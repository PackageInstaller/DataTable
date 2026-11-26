using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace WorldPartition;

public class GridCellManager : IDisposable
{
	private GridCellData gridCellData;

	private NativeArray<int> parentGridCellIds;

	private BurstGridCellSpatialQuery spatialQuery;

	private NativeHashSet<int> activeGridCellIds;

	private NativeHashSet<int> previousActiveGridCellIds;

	private NativeHashMap<int, float> pendingUnloadTimers;

	private float cacheUnloadDelay;

	private NativeList<int> activeCellIds;

	private NativeHashSet<int> externalActiveGridCellIds;

	private NativeArray<float4> cameraFrustumPlanes;

	private NativeHashSet<int> culledGridCellIds;

	private bool enableFrustumCulling;

	private bool disposed;

	public NativeList<int> NewlyActiveIds { get; private set; }

	public NativeList<int> NewlyPendingUnloadIds { get; private set; }

	public NativeList<int> NewlyInactiveIds { get; private set; }

	public NativeHashSet<int> ActiveGridCellIdSet => activeGridCellIds;

	public bool EnableFrustumCulling
	{
		get
		{
			return enableFrustumCulling;
		}
		set
		{
			enableFrustumCulling = value;
		}
	}

	public float CacheUnloadDelay => cacheUnloadDelay;

	public void Initialize(ref GridCellData data)
	{
		gridCellData = data;
		cacheUnloadDelay = data.CacheUnloadDelay;
		int count = data.Count;
		parentGridCellIds = data.ParentGridCellIds;
		int initialCapacity = math.max(16, count / 4);
		activeGridCellIds = new NativeHashSet<int>(initialCapacity, Allocator.Persistent);
		previousActiveGridCellIds = new NativeHashSet<int>(initialCapacity, Allocator.Persistent);
		pendingUnloadTimers = new NativeHashMap<int, float>(initialCapacity, Allocator.Persistent);
		NewlyActiveIds = new NativeList<int>(initialCapacity, Allocator.Persistent);
		NewlyPendingUnloadIds = new NativeList<int>(initialCapacity, Allocator.Persistent);
		NewlyInactiveIds = new NativeList<int>(initialCapacity, Allocator.Persistent);
		activeCellIds = new NativeList<int>(initialCapacity, Allocator.Persistent);
		externalActiveGridCellIds = new NativeHashSet<int>(initialCapacity, Allocator.Persistent);
		cameraFrustumPlanes = new NativeArray<float4>(6, Allocator.Persistent);
		culledGridCellIds = new NativeHashSet<int>(initialCapacity, Allocator.Persistent);
		enableFrustumCulling = false;
		spatialQuery = new BurstGridCellSpatialQuery(data.LoadingBoundsData, data.NeighborStartIndices, data.NeighborCounts, data.NeighborIndices, data.Count);
	}

	public void Update(float3 playerPosition, float deltaTime)
	{
		SwapAndClearActiveSets();
		spatialQuery.GetActiveGridCellIds(playerPosition, activeCellIds, activeGridCellIds);
		RunPostSpatialUpdate(deltaTime);
	}

	public void UpdateExternal(float deltaTime)
	{
		SwapAndClearActiveSets();
		activeCellIds.Clear();
		foreach (int externalActiveGridCellId in externalActiveGridCellIds)
		{
			int value = externalActiveGridCellId;
			activeGridCellIds.Add(value);
			activeCellIds.Add(in value);
		}
		RunPostSpatialUpdate(deltaTime);
	}

	private void SwapAndClearActiveSets()
	{
		NativeHashSet<int> nativeHashSet = previousActiveGridCellIds;
		previousActiveGridCellIds = activeGridCellIds;
		activeGridCellIds = nativeHashSet;
		activeGridCellIds.Clear();
		NewlyActiveIds.Clear();
		NewlyPendingUnloadIds.Clear();
		NewlyInactiveIds.Clear();
	}

	private void RunPostSpatialUpdate(float deltaTime)
	{
		new UpdateUnloadTimersJob
		{
			activeGridCellIds = activeGridCellIds,
			previousActiveGridCellIds = previousActiveGridCellIds,
			deltaTime = deltaTime,
			cacheUnloadDelay = cacheUnloadDelay,
			pendingUnloadTimers = pendingUnloadTimers,
			newlyActiveIds = NewlyActiveIds,
			newlyPendingUnloadIds = NewlyPendingUnloadIds,
			newlyInactiveIds = NewlyInactiveIds
		}.Run();
		if (gridCellData.HasHierarchy)
		{
			new ParentChildConstraintJob
			{
				parentGridCellIds = parentGridCellIds,
				activeGridCellIds = activeGridCellIds,
				pendingUnloadTimers = pendingUnloadTimers,
				newlyActiveIds = NewlyActiveIds,
				newlyPendingUnloadIds = NewlyPendingUnloadIds,
				newlyInactiveIds = NewlyInactiveIds
			}.Run();
		}
		if (enableFrustumCulling)
		{
			culledGridCellIds.Clear();
			new FrustumCullGridCellsJob
			{
				cullingBoundsData = gridCellData.CullingBoundsData,
				cameraPlanes = cameraFrustumPlanes,
				activeGridCellIds = activeCellIds,
				culledGridCellIds = culledGridCellIds
			}.Run();
		}
	}

	public void SetGridCellActive(int gridCellId, bool active)
	{
		if (active)
		{
			externalActiveGridCellIds.Add(gridCellId);
		}
		else
		{
			externalActiveGridCellIds.Remove(gridCellId);
		}
	}

	public void SetAllGridCellsInactive()
	{
		externalActiveGridCellIds.Clear();
	}

	public bool IsGridCellExternallyActive(int gridCellId)
	{
		return externalActiveGridCellIds.Contains(gridCellId);
	}

	public void SetCameraFrustumPlanes(Plane[] planes)
	{
		for (int i = 0; i < 6 && i < planes.Length; i++)
		{
			Vector3 normal = planes[i].normal;
			cameraFrustumPlanes.set_Item(i, new float4(normal.x, normal.y, normal.z, planes[i].distance));
		}
	}

	public bool IsFrustumCulled(int gridCellId)
	{
		if (!enableFrustumCulling)
		{
			return false;
		}
		return culledGridCellIds.Contains(gridCellId);
	}

	public bool IsActive(int gridCellId)
	{
		if (!activeGridCellIds.Contains(gridCellId))
		{
			return pendingUnloadTimers.ContainsKey(gridCellId);
		}
		return true;
	}

	public bool IsPendingUnload(int gridCellId)
	{
		return pendingUnloadTimers.ContainsKey(gridCellId);
	}

	public float GetCacheProgress(int gridCellId)
	{
		if (cacheUnloadDelay <= 0f)
		{
			return 0f;
		}
		if (pendingUnloadTimers.TryGetValue(gridCellId, out var item))
		{
			return Mathf.Clamp01(item / cacheUnloadDelay);
		}
		return 0f;
	}

	public void Dispose()
	{
		if (!disposed)
		{
			disposed = true;
			spatialQuery?.Dispose();
			if (activeGridCellIds.IsCreated)
			{
				activeGridCellIds.Dispose();
			}
			if (previousActiveGridCellIds.IsCreated)
			{
				previousActiveGridCellIds.Dispose();
			}
			if (pendingUnloadTimers.IsCreated)
			{
				pendingUnloadTimers.Dispose();
			}
			if (NewlyActiveIds.IsCreated)
			{
				NewlyActiveIds.Dispose();
			}
			if (NewlyPendingUnloadIds.IsCreated)
			{
				NewlyPendingUnloadIds.Dispose();
			}
			if (NewlyInactiveIds.IsCreated)
			{
				NewlyInactiveIds.Dispose();
			}
			if (activeCellIds.IsCreated)
			{
				activeCellIds.Dispose();
			}
			if (externalActiveGridCellIds.IsCreated)
			{
				externalActiveGridCellIds.Dispose();
			}
			if (cameraFrustumPlanes.IsCreated)
			{
				cameraFrustumPlanes.Dispose();
			}
			if (culledGridCellIds.IsCreated)
			{
				culledGridCellIds.Dispose();
			}
		}
	}
}
