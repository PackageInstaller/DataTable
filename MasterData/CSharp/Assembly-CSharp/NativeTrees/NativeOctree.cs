using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace NativeTrees;

public struct NativeOctree<T> : INativeDisposable, IDisposable where T : unmanaged
{
	private readonly struct ObjWrapper(T obj, AABB bounds)
	{
		public readonly AABB bounds = bounds;

		public readonly T obj = obj;
	}

	private readonly struct QuarterSizeBounds(float3 nodeCenter, float3 nodeQuarterSize)
	{
		public readonly float3 nodeCenter = nodeCenter;

		public readonly float3 nodeQuarterSize = nodeQuarterSize;

		[MethodImpl((MethodImplOptions)256)]
		public static QuarterSizeBounds GetOctant(in QuarterSizeBounds parent, int index)
		{
			return new QuarterSizeBounds(parent.nodeCenter + NativeOctree<T>.OctantCenterOffsets[index] * parent.nodeQuarterSize, 0.5f * parent.nodeQuarterSize);
		}
	}

	private readonly struct ExtentsBounds(float3 nodeCenter, float3 nodeExtents)
	{
		public readonly float3 nodeCenter = nodeCenter;

		public readonly float3 nodeExtents = nodeExtents;

		[MethodImpl((MethodImplOptions)256)]
		public static ExtentsBounds GetOctant(in ExtentsBounds parent, int index)
		{
			float3 float5 = 0.5f * parent.nodeExtents;
			return new ExtentsBounds(parent.nodeCenter + NativeOctree<T>.OctantCenterOffsets[index] * float5, float5);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Contains(float3 point)
		{
			return math.all(math.abs(nodeCenter - point) <= nodeExtents);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static AABB GetBounds(in ExtentsBounds ce)
		{
			return new AABB(ce.nodeCenter - ce.nodeExtents, ce.nodeCenter + ce.nodeExtents);
		}
	}

	public struct NearestNeighbourCache : INativeDisposable, IDisposable
	{
		private readonly struct DistanceAndIndexWrapper(float distanceSquared, int objIndex, int nodeIndex, bool isNode)
		{
			public readonly float distanceSquared = distanceSquared;

			public readonly int objIndex = objIndex;

			public readonly int nodeIndex = nodeIndex;

			public readonly bool isNode = isNode;
		}

		private readonly struct NodeWrapper(uint nodeId, int nodeDepth, int nodeCounter, in ExtentsBounds extentsBounds)
		{
			public readonly uint nodeId = nodeId;

			public readonly int nodeDepth = nodeDepth;

			public readonly int nodeCounter = nodeCounter;

			public readonly ExtentsBounds ExtentsBounds = extentsBounds;
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct NearestComp : IComparer<DistanceAndIndexWrapper>
		{
			[MethodImpl((MethodImplOptions)256)]
			public int Compare(DistanceAndIndexWrapper x, DistanceAndIndexWrapper y)
			{
				float distanceSquared = x.distanceSquared;
				return distanceSquared.CompareTo(y.distanceSquared);
			}
		}

		private NativeList<ObjWrapper> objList;

		private NativeList<NodeWrapper> nodeList;

		private NativeMinHeap<DistanceAndIndexWrapper, NearestComp> minHeap;

		public NearestNeighbourCache(Allocator allocator)
			: this(0, allocator)
		{
		}

		public NearestNeighbourCache(int initialCapacity, Allocator allocator)
		{
			nodeList = NativeTagFactory.CreateList<NodeWrapper>(initialCapacity, allocator, "NativeOctreeNearestQuery");
			objList = NativeTagFactory.CreateList<ObjWrapper>(initialCapacity, allocator, "NativeOctreeNearestQuery");
			minHeap = new NativeMinHeap<DistanceAndIndexWrapper, NearestComp>(default, allocator);
		}

		public void Dispose()
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref objList);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref nodeList);
			minHeap.Dispose();
		}

		public JobHandle Dispose(JobHandle inputDeps)
		{
			return JobHandle.CombineDependencies(objList.Dispose(inputDeps), nodeList.Dispose(inputDeps), minHeap.Dispose(inputDeps));
		}

		public void Nearest<U, V>(ref NativeOctree<T> octree, float3 point, float maxDistance, ref U visitor, V distanceSquaredProvider = default(V)) where U : struct, IOctreeNearestVisitor<T> where V : struct, IOctreeDistanceProvider<T>
		{
			float maxDistanceSquared = maxDistance * maxDistance;
			minHeap.Clear();
			nodeList.Clear();
			objList.Clear();
			NodeWrapper nodeWrapper = new NodeWrapper(1u, 0, 0, new ExtentsBounds(octree.boundsCenter, octree.boundsExtents));
			NearestNodeNext(ref octree, point, ref nodeWrapper, maxDistanceSquared, 0);
			DistanceAndIndexWrapper value;
			while (minHeap.TryPop(out value))
			{
				if (value.isNode)
				{
					NearestNode(ref octree, point, maxDistanceSquared, in value, distanceSquaredProvider);
				}
				else if (!visitor.OnVist(objList.get_Item(value.objIndex).obj))
				{
					break;
				}
			}
		}

		private void NearestNode<V>(ref NativeOctree<T> octree, float3 point, float maxDistanceSquared, in DistanceAndIndexWrapper distanceAndIndexWrapper, V distanceProvider = default(V)) where V : struct, IOctreeDistanceProvider<T>
		{
			ref NodeWrapper reference = ref nodeList.ElementAt(distanceAndIndexWrapper.nodeIndex);
			ref NativeParallelMultiHashMap<uint, ObjWrapper> objects = ref octree.objects;
			if (reference.nodeCounter <= octree.objectsPerNode || reference.nodeDepth == octree.maxDepth)
			{
				if (!objects.TryGetFirstValue(reference.nodeId, out var item, out var it))
				{
					return;
				}
				do
				{
					float num = distanceProvider.DistanceSquared(point, item.obj, item.bounds);
					if (!(num > maxDistanceSquared))
					{
						int length = objList.Length;
						objList.Add(in item);
						minHeap.Push(new DistanceAndIndexWrapper(num, length, 0, isNode: false));
					}
				}
				while (objects.TryGetNextValue(out item, ref it));
			}
			else
			{
				NearestNodeNext(ref octree, point, ref reference, maxDistanceSquared, reference.nodeDepth);
			}
		}

		private void NearestNodeNext(ref NativeOctree<T> octree, float3 point, ref NodeWrapper nodeWrapper, float maxDistanceSquared, int parentDepth)
		{
			parentDepth++;
			for (int i = 0; i < 8; i++)
			{
				uint octantId = NativeOctree<T>.GetOctantId(nodeWrapper.nodeId, i);
				if (octree.nodes.TryGetValue(octantId, out var item))
				{
					ExtentsBounds ce = ExtentsBounds.GetOctant(in nodeWrapper.ExtentsBounds, i);
					float num = ExtentsBounds.GetBounds(in ce).DistanceSquared(point);
					if (!(num > maxDistanceSquared))
					{
						int length = nodeList.Length;
						nodeList.Add(new NodeWrapper(octantId, parentDepth, item, in ce));
						minHeap.Push(new DistanceAndIndexWrapper(num, 0, length, isNode: true));
					}
				}
			}
		}
	}

	private readonly int maxDepth;

	private readonly int objectsPerNode;

	private AABB bounds;

	private readonly float3 boundsCenter;

	private readonly float3 boundsExtents;

	private readonly float3 boundsQuarterSize;

	private NativeParallelHashMap<uint, int> nodes;

	private NativeParallelMultiHashMap<uint, ObjWrapper> objects;

	public const int MaxDepth = 10;

	private static readonly int[] OctantMasks = new int[8] { 7, 14, 21, 28, 35, 42, 49, 56 };

	private static readonly float3[] OctantCenterOffsets = new float3[8]
	{
		new float3(-1),
		new float3(1f, -1f, -1f),
		new float3(-1f, 1f, -1f),
		new float3(1f, 1f, -1f),
		new float3(-1f, -1f, 1f),
		new float3(1f, -1f, 1f),
		new float3(-1f, 1f, 1f),
		new float3(1)
	};

	public AABB Bounds => bounds;

	public NativeOctree(AABB bounds, Allocator allocator)
		: this(bounds, 16, 8, allocator)
	{
	}

	public NativeOctree(AABB bounds, int objectsPerNode, int maxDepth, Allocator allocator, int initialCapacity = 0)
	{
		if (maxDepth <= 1 || maxDepth > 10)
		{
			throw new ArgumentOutOfRangeException("maxDepth", "Max depth is " + 10);
		}
		if (!bounds.IsValid)
		{
			throw new ArgumentException("Bounds max must be greater than min");
		}
		objects = NativeTagFactory.CreateParallelMultiHashMap<uint, ObjWrapper>(initialCapacity, allocator, "NativeOctree");
		nodes = NativeTagFactory.CreateParallelHashMap<uint, int>(initialCapacity / objectsPerNode, allocator, "NativeOctree");
		this.objectsPerNode = objectsPerNode;
		this.maxDepth = maxDepth;
		this.bounds = bounds;
		boundsCenter = bounds.Center;
		boundsExtents = bounds.Size / 2f;
		boundsQuarterSize = boundsExtents / 2f;
	}

	public void Clear()
	{
		objects.Clear();
		nodes.Clear();
	}

	[MethodImpl((MethodImplOptions)256)]
	public void Insert(T obj, AABB bounds)
	{
		ObjWrapper objWrapper = new ObjWrapper(obj, bounds);
		InsertNext(1u, new QuarterSizeBounds(boundsCenter, boundsQuarterSize), in objWrapper, 0);
	}

	public void InsertPoint(T obj, float3 point)
	{
		ObjWrapper objWrapper = new ObjWrapper(obj, new AABB(point, point));
		QuarterSizeBounds parent = new QuarterSizeBounds(boundsCenter, boundsQuarterSize);
		int i = 1;
		uint num = 1u;
		for (; i <= maxDepth; i++)
		{
			int num2 = PointToOctantIndex(point, parent.nodeCenter);
			parent = QuarterSizeBounds.GetOctant(in parent, num2);
			num = GetOctantId(num, num2);
			if (TryInsert(num, in parent, in objWrapper, i))
			{
				break;
			}
		}
	}

	private void InsertNext(uint nodeid, in QuarterSizeBounds quarterSizeBounds, in ObjWrapper objWrapper, int parentDepth)
	{
		parentDepth++;
		int boundsMask = GetBoundsMask(quarterSizeBounds.nodeCenter, objWrapper.bounds);
		for (int i = 0; i < 8; i++)
		{
			int num = OctantMasks[i];
			if ((boundsMask & num) == num)
			{
				uint octantId = GetOctantId(nodeid, i);
				QuarterSizeBounds extents = QuarterSizeBounds.GetOctant(in quarterSizeBounds, i);
				if (!TryInsert(octantId, in extents, in objWrapper, parentDepth))
				{
					InsertNext(octantId, in extents, in objWrapper, parentDepth);
				}
			}
		}
	}

	private bool TryInsert(uint nodeId, in QuarterSizeBounds extents, in ObjWrapper objWrapper, int depth)
	{
		nodes.TryGetValue(nodeId, out var item);
		if (item <= objectsPerNode || depth == maxDepth)
		{
			item++;
			objects.Add(nodeId, objWrapper);
			nodes.set_Item(nodeId, item);
			if (item > objectsPerNode && depth < maxDepth)
			{
				Subdivide(nodeId, in extents, depth);
			}
			return true;
		}
		return false;
	}

	private void Subdivide(uint nodeId, in QuarterSizeBounds quarterSizeBounds, int depth)
	{
		int num = 0;
		NativeArray<ObjWrapper> arr = new NativeArray<ObjWrapper>(objectsPerNode + 1, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
		foreach (ObjWrapper item2 in objects.GetValuesForKey(nodeId))
		{
			arr.set_Item(num++, item2);
		}
		FixedList64Bytes<int> fixedList64Bytes = new FixedList64Bytes<int>
		{
			Length = 8
		};
		objects.Remove(nodeId);
		for (int i = 0; i < num; i++)
		{
			ObjWrapper item = arr.get_Item(i);
			int boundsMask = GetBoundsMask(quarterSizeBounds.nodeCenter, item.bounds);
			for (int j = 0; j < 8; j++)
			{
				int num2 = OctantMasks[j];
				if ((boundsMask & num2) == num2)
				{
					objects.Add(GetOctantId(nodeId, j), item);
					fixedList64Bytes.get_Item(j)++;
				}
			}
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
		depth++;
		for (int k = 0; k < 8; k++)
		{
			int num3 = fixedList64Bytes.get_Item(k);
			if (num3 > 0)
			{
				uint octantId = GetOctantId(nodeId, k);
				nodes.set_Item(octantId, num3);
				if (num3 > objectsPerNode && depth < maxDepth)
				{
					Subdivide(octantId, QuarterSizeBounds.GetOctant(in quarterSizeBounds, k), depth);
				}
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	private static int PointToOctantIndex(float3 point, float3 nodeCenter)
	{
		return math.bitmask((point >= nodeCenter).xxyz) >> 1;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static uint GetOctantId(uint parent, int octantIndex)
	{
		return (parent << 3) | (uint)octantIndex;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static int GetBoundsMask(float3 nodeCenter, AABB aabb)
	{
		return (math.bitmask(aabb.min.xxyz <= nodeCenter.xxyz) >> 1) | (math.bitmask(aabb.max.xyzz >= nodeCenter.xyzz) << 3);
	}

	public void CopyFrom(NativeOctree<T> source)
	{
		if (maxDepth != source.maxDepth || objectsPerNode != source.objectsPerNode)
		{
			throw new ArgumentException("Source maxDepth and objectsPerNode must be the same as destination");
		}
		if (!boundsCenter.Equals(source.boundsCenter) || !boundsExtents.Equals(source.boundsExtents))
		{
			throw new ArgumentException("Source bounds must be equal");
		}
		objects.Clear();
		nodes.Clear();
		NativeKeyValueArrays<uint, ObjWrapper> keyValueArrays = source.objects.GetKeyValueArrays(Allocator.Temp);
		for (int i = 0; i < keyValueArrays.Length; i++)
		{
			objects.Add(keyValueArrays.Keys.get_Item(i), keyValueArrays.Values.get_Item(i));
		}
		NativeKeyValueArrays<uint, int> keyValueArrays2 = source.nodes.GetKeyValueArrays(Allocator.Temp);
		for (int j = 0; j < keyValueArrays2.Length; j++)
		{
			nodes.Add(keyValueArrays2.Keys.get_Item(j), keyValueArrays2.Values.get_Item(j));
		}
		keyValueArrays.Dispose();
		keyValueArrays2.Dispose();
	}

	public void Dispose()
	{
		NativeTaggedDisposeExtensions.DisposeWithStat(ref nodes);
		NativeTaggedDisposeExtensions.DisposeWithStat(ref objects);
	}

	public JobHandle Dispose(JobHandle inputDeps)
	{
		return JobHandle.CombineDependencies(nodes.Dispose(inputDeps), objects.Dispose(inputDeps));
	}

	public void DrawGizmos()
	{
		GizmosNext(1u, new ExtentsBounds(boundsCenter, boundsExtents), 0);
	}

	private void GizmosNext(uint nodeId, in ExtentsBounds quarterSizeBounds, int parentDepth)
	{
		parentDepth++;
		for (int i = 0; i < 8; i++)
		{
			uint octantId = GetOctantId(nodeId, i);
			if (nodes.TryGetValue(octantId, out var item))
			{
				Gizmos(octantId, ExtentsBounds.GetOctant(in quarterSizeBounds, i), item, parentDepth);
			}
		}
	}

	private void Gizmos(uint nodeId, in ExtentsBounds quarterSizeBounds, int objectCount, int depth)
	{
		if (objectCount <= objectsPerNode || depth == maxDepth)
		{
			UnityEngine.Gizmos.DrawWireCube(quarterSizeBounds.nodeCenter, (Vector3)quarterSizeBounds.nodeExtents * 2f);
		}
		else
		{
			GizmosNext(nodeId, in quarterSizeBounds, depth);
		}
	}

	public void Nearest<U, V>(float3 point, float maxDistance, ref U visitor, V distanceSquaredProvider = default(V)) where U : struct, IOctreeNearestVisitor<T> where V : struct, IOctreeDistanceProvider<T>
	{
		NearestNeighbourCache nearestNeighbourCache = new NearestNeighbourCache(Allocator.Temp);
		nearestNeighbourCache.Nearest(ref this, point, maxDistance, ref visitor, distanceSquaredProvider);
		nearestNeighbourCache.Dispose();
	}

	[MethodImpl((MethodImplOptions)256)]
	public void Range<U>(in AABB range, ref U visitor) where U : struct, IOctreeRangeVisitor<T>
	{
		RangeNext(in range, 1u, new QuarterSizeBounds(boundsCenter, boundsQuarterSize), ref visitor, 0);
	}

	private bool RangeNext<U>(in AABB range, uint nodeId, in QuarterSizeBounds quarterSizeBounds, ref U visitor, int parentDepth) where U : struct, IOctreeRangeVisitor<T>
	{
		parentDepth++;
		int boundsMask = GetBoundsMask(quarterSizeBounds.nodeCenter, range);
		for (int i = 0; i < 8; i++)
		{
			int num = OctantMasks[i];
			if ((boundsMask & num) == num)
			{
				uint octantId = GetOctantId(nodeId, i);
				if (nodes.TryGetValue(octantId, out var item) && !Range(in range, octantId, QuarterSizeBounds.GetOctant(in quarterSizeBounds, i), item, ref visitor, parentDepth))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool Range<U>(in AABB range, uint nodeId, in QuarterSizeBounds quarterSizeBounds, int objectCount, ref U visitor, int depth) where U : struct, IOctreeRangeVisitor<T>
	{
		if (objectCount <= objectsPerNode || depth == maxDepth)
		{
			if (objects.TryGetFirstValue(nodeId, out var item, out var it))
			{
				do
				{
					if (!visitor.OnVisit(item.obj, item.bounds, range))
					{
						return false;
					}
				}
				while (objects.TryGetNextValue(out item, ref it));
			}
			return true;
		}
		return RangeNext(in range, nodeId, in quarterSizeBounds, ref visitor, depth);
	}

	public bool Raycast<U>(Ray ray, out OctreeRaycastHit<T> hit, U intersecter = default(U), float maxDistance = float.PositiveInfinity) where U : struct, IOctreeRayIntersecter<T>
	{
		PrecomputedRay source = new PrecomputedRay(ray);
		if (!bounds.IntersectsRay(in source.origin, in source.invDir, out var tMin) || tMin > maxDistance)
		{
			hit = default;
			return false;
		}
		maxDistance -= tMin;
		float3 newOrigin = source.origin + source.dir * tMin;
		return RaycastNext(new PrecomputedRay(source, newOrigin), 1u, new ExtentsBounds(boundsCenter, boundsExtents), out hit, ref intersecter, 0, maxDistance);
	}

	private bool RaycastNext<U>(in PrecomputedRay ray, uint nodeId, in ExtentsBounds extentsBounds, out OctreeRaycastHit<T> hit, ref U intersecter, int parentDepth, float maxDistance) where U : struct, IOctreeRayIntersecter<T>
	{
		parentDepth++;
		float3 float5 = PlaneHits(in ray, extentsBounds.nodeCenter);
		int num = PointToOctantIndex(ray.origin, extentsBounds.nodeCenter);
		float3 newOrigin = ray.origin;
		float num2 = 0f;
		for (int i = 0; i < 4; i++)
		{
			uint octantId = GetOctantId(nodeId, num);
			if (nodes.TryGetValue(octantId, out var item) && Raycast(new PrecomputedRay(ray, newOrigin), octantId, ExtentsBounds.GetOctant(in extentsBounds, num), item, out hit, ref intersecter, maxDistance - num2, parentDepth))
			{
				return true;
			}
			float num3 = maxDistance;
			int num4 = -1;
			for (int j = 0; j < 3; j++)
			{
				float num5 = float5.get_Item(j);
				if (!(num5 > num3) && !(num5 < 0f))
				{
					float3 float6 = ray.origin + num5 * ray.dir;
					if (extentsBounds.Contains(float6))
					{
						newOrigin = float6;
						num4 = j;
						num3 = (num2 = num5);
					}
				}
			}
			if (num4 == -1)
			{
				break;
			}
			num ^= 1 << num4;
			float5.set_Item(num4, float.PositiveInfinity);
		}
		hit = default;
		return false;
	}

	private bool Raycast<U>(in PrecomputedRay ray, uint nodeId, in ExtentsBounds extentsBounds, int objectCount, out OctreeRaycastHit<T> hit, ref U intersecter, float maxDistance, int depth) where U : struct, IOctreeRayIntersecter<T>
	{
		if (objectCount <= objectsPerNode || depth == maxDepth)
		{
			hit = default;
			float num = maxDistance;
			bool flag = false;
			if (objects.TryGetFirstValue(nodeId, out var item, out var it))
			{
				do
				{
					if (intersecter.IntersectRay(in ray, item.obj, item.bounds, out var distance) && distance < num)
					{
						num = distance;
						hit.obj = item.obj;
						flag = true;
					}
				}
				while (objects.TryGetNextValue(out item, ref it));
			}
			if (flag)
			{
				hit.point = ray.origin + ray.dir * num;
				return true;
			}
			return false;
		}
		return RaycastNext(in ray, nodeId, in extentsBounds, out hit, ref intersecter, depth, maxDistance);
	}

	[MethodImpl((MethodImplOptions)256)]
	private static float3 PlaneHits(in PrecomputedRay ray, float3 nodeCenter)
	{
		return (nodeCenter - ray.origin) * ray.invDir;
	}
}
