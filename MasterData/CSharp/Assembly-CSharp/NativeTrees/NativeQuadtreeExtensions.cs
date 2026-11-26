using System;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace NativeTrees;

public static class NativeQuadtreeExtensions
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	private struct RayAABBIntersecter<T> : IQuadtreeRayIntersecter<T> where T : unmanaged
	{
		public bool IntersectRay(in PrecomputedRay2D ray, T obj, AABB2D objBounds, out float distance)
		{
			return objBounds.IntersectsRay(in ray.origin, in ray.invDir, out distance);
		}

		bool IQuadtreeRayIntersecter<T>.IntersectRay(in PrecomputedRay2D ray, T obj, AABB2D objBounds, out float distance)
		{
			return IntersectRay(in ray, obj, objBounds, out distance);
		}
	}

	private struct RangeAABBVisitor<T> : IQuadtreeRangeVisitor<T> where T : unmanaged
	{
		public NativeList<T> results;

		public bool OnVisit(T obj, AABB2D objBounds, AABB2D queryRange)
		{
			if (objBounds.Overlaps(in queryRange))
			{
				results.Add(in obj);
			}
			return true;
		}
	}

	private struct RangeAABBUniqueVisitor<T> : IQuadtreeRangeVisitor<T> where T : unmanaged, IEquatable<T>
	{
		public NativeParallelHashSet<T> results;

		public bool OnVisit(T obj, AABB2D objBounds, AABB2D queryRange)
		{
			if (objBounds.Overlaps(in queryRange))
			{
				results.Add(obj);
			}
			return true;
		}
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct AABBDistanceSquaredProvider<T> : IQuadtreeDistanceProvider<T> where T : unmanaged
	{
		public float DistanceSquared(float2 point, T obj, AABB2D bounds)
		{
			return bounds.DistanceSquared(point);
		}
	}

	private struct QuadtreeNearestAABBVisitor<T> : IQuadtreeNearestVisitor<T> where T : unmanaged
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

	private struct RangeCircleVisitor<T> : IQuadtreeRangeVisitor<T> where T : unmanaged, IEquatable<T>
	{
		public NativeHashSet<T> results;

		public float distance;

		public bool OnVisit(T obj, AABB2D objBounds, AABB2D queryRange)
		{
			Vector2 vector = queryRange.Center - objBounds.Center;
			float2 float5 = objBounds.Size * 0.5f;
			float num = Mathf.Min(float5.x, float5.y) + distance;
			float num2 = num * num;
			if (vector.sqrMagnitude <= num2)
			{
				results.Add(obj);
			}
			return true;
		}
	}

	public static bool RaycastAABB<T>(this NativeQuadtree<T> quadtree, Ray2D ray, out QuadtreeRaycastHit<T> hit, float maxDistance = float.PositiveInfinity) where T : unmanaged
	{
		return quadtree.Raycast<RayAABBIntersecter<T>>(ray, out hit, default, maxDistance);
	}

	public static void RangeAABB<T>(this NativeQuadtree<T> quadtree, AABB2D range, NativeList<T> results) where T : unmanaged
	{
		RangeAABBVisitor<T> visitor = new RangeAABBVisitor<T>
		{
			results = results
		};
		quadtree.Range(in range, ref visitor);
	}

	public static void RangeAABBUnique<T>(this NativeQuadtree<T> quadtree, AABB2D range, NativeParallelHashSet<T> results) where T : unmanaged, IEquatable<T>
	{
		RangeAABBUniqueVisitor<T> visitor = new RangeAABBUniqueVisitor<T>
		{
			results = results
		};
		quadtree.Range(in range, ref visitor);
	}

	public static bool TryGetNearestAABB<T>(this NativeQuadtree<T> quadtree, float2 point, float maxDistance, out T nearest) where T : unmanaged
	{
		QuadtreeNearestAABBVisitor<T> visitor = default;
		quadtree.Nearest<QuadtreeNearestAABBVisitor<T>, AABBDistanceSquaredProvider<T>>(point, maxDistance, ref visitor);
		nearest = visitor.nearest;
		return visitor.found;
	}

	public static bool TryGetNearestAABB<T>(this NativeQuadtree<T>.NearestNeighbourQuery queryCache, ref NativeQuadtree<T> quadtree, float2 point, float maxDistance, out T nearest) where T : unmanaged
	{
		QuadtreeNearestAABBVisitor<T> visitor = default;
		queryCache.Nearest<QuadtreeNearestAABBVisitor<T>, AABBDistanceSquaredProvider<T>>(ref quadtree, point, maxDistance, ref visitor);
		nearest = visitor.nearest;
		return visitor.found;
	}

	public static void RangeCircle<T>(this NativeQuadtree<T> quadtree, AABB2D range, NativeHashSet<T> results, float distance) where T : unmanaged, IEquatable<T>
	{
		RangeCircleVisitor<T> visitor = new RangeCircleVisitor<T>
		{
			results = results,
			distance = distance
		};
		quadtree.Range(in range, ref visitor);
	}
}
