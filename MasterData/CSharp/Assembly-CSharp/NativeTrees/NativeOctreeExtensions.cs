using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace NativeTrees;

public static class NativeOctreeExtensions
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct RayAABBIntersecter<T> : IOctreeRayIntersecter<T>
	{
		public bool IntersectRay(in PrecomputedRay ray, T obj, AABB objBounds, out float distance)
		{
			return objBounds.IntersectsRay(in ray, out distance);
		}

		bool IOctreeRayIntersecter<T>.IntersectRay(in PrecomputedRay ray, T obj, AABB objBounds, out float distance)
		{
			return IntersectRay(in ray, obj, objBounds, out distance);
		}
	}

	private struct RangeAABBVisitor<T> : IOctreeRangeVisitor<T> where T : unmanaged
	{
		public NativeList<T> results;

		public bool OnVisit(T obj, AABB objBounds, AABB queryRange)
		{
			if (objBounds.Overlaps(in queryRange))
			{
				results.Add(in obj);
			}
			return true;
		}
	}

	private struct RangeAABBUniqueVisitor<T> : IOctreeRangeVisitor<T> where T : unmanaged, IEquatable<T>
	{
		public NativeParallelHashSet<T> results;

		public bool OnVisit(T obj, AABB objBounds, AABB queryRange)
		{
			if (objBounds.Overlaps(in queryRange))
			{
				results.Add(obj);
			}
			return true;
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct AABBDistanceSquaredProvider<T> : IOctreeDistanceProvider<T>
	{
		public float DistanceSquared(float3 point, T obj, AABB bounds)
		{
			return bounds.DistanceSquared(point);
		}
	}

	private struct OctreeNearestAABBVisitor<T> : IOctreeNearestVisitor<T>
	{
		public T nearest;

		public bool found;

		public bool OnVist(T obj)
		{
			found = true;
			nearest = obj;
			return false;
		}
	}

	public static bool RaycastAABB<T>(this NativeOctree<T> octree, Ray ray, out OctreeRaycastHit<T> hit, float maxDistance = float.PositiveInfinity) where T : unmanaged
	{
		return octree.Raycast<RayAABBIntersecter<T>>(ray, out hit, default, maxDistance);
	}

	public static void RangeAABB<T>(this NativeOctree<T> octree, AABB range, NativeList<T> results) where T : unmanaged
	{
		RangeAABBVisitor<T> visitor = new RangeAABBVisitor<T>
		{
			results = results
		};
		octree.Range(in range, ref visitor);
	}

	public static void RangeAABBUnique<T>(this NativeOctree<T> octree, AABB range, NativeParallelHashSet<T> results) where T : unmanaged, IEquatable<T>
	{
		RangeAABBUniqueVisitor<T> visitor = new RangeAABBUniqueVisitor<T>
		{
			results = results
		};
		octree.Range(in range, ref visitor);
	}

	public static bool TryGetNearestAABB<T>(this NativeOctree<T> octree, float3 point, float maxDistance, out T nearest) where T : unmanaged
	{
		OctreeNearestAABBVisitor<T> visitor = default;
		octree.Nearest<OctreeNearestAABBVisitor<T>, AABBDistanceSquaredProvider<T>>(point, maxDistance, ref visitor);
		nearest = visitor.nearest;
		return visitor.found;
	}

	public static bool TryGetNearestAABB<T>(this NativeOctree<T>.NearestNeighbourCache queryCache, ref NativeOctree<T> octree, float3 point, float maxDistance, out T nearest) where T : unmanaged
	{
		OctreeNearestAABBVisitor<T> visitor = default;
		queryCache.Nearest<OctreeNearestAABBVisitor<T>, AABBDistanceSquaredProvider<T>>(ref octree, point, maxDistance, ref visitor);
		nearest = visitor.nearest;
		return visitor.found;
	}
}
