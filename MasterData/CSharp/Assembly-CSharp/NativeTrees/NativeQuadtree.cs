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

public struct NativeQuadtree<T> : INativeDisposable, IDisposable where T : unmanaged
{
	private readonly struct ObjWrapper(T obj, AABB2D bounds)
	{
		public readonly AABB2D bounds = bounds;

		public readonly T obj = obj;
	}

	private readonly struct QuarterSizeBounds(float2 nodeCenter, float2 nodeQuarterSize)
	{
		public readonly float2 nodeCenter = nodeCenter;

		public readonly float2 nodeQuarterSize = nodeQuarterSize;

		[MethodImpl((MethodImplOptions)256)]
		public static QuarterSizeBounds GetQuad(in QuarterSizeBounds parent, int index)
		{
			return new QuarterSizeBounds(parent.nodeCenter + NativeQuadtree<T>.QuadCenterOffsets[index] * parent.nodeQuarterSize, 0.5f * parent.nodeQuarterSize);
		}
	}

	private readonly struct ExtentsBounds(float2 nodeCenter, float2 nodeExtents)
	{
		public readonly float2 nodeCenter = nodeCenter;

		public readonly float2 nodeExtents = nodeExtents;

		[MethodImpl((MethodImplOptions)256)]
		public static ExtentsBounds GetQuad(in ExtentsBounds parent, int index)
		{
			float2 float5 = 0.5f * parent.nodeExtents;
			return new ExtentsBounds(parent.nodeCenter + NativeQuadtree<T>.QuadCenterOffsets[index] * float5, float5);
		}

		[MethodImpl((MethodImplOptions)256)]
		public bool Contains(float2 point)
		{
			return math.all(math.abs(nodeCenter - point) <= nodeExtents);
		}

		[MethodImpl((MethodImplOptions)256)]
		public static AABB2D GetBounds(in ExtentsBounds ce)
		{
			return new AABB2D(ce.nodeCenter - ce.nodeExtents, ce.nodeCenter + ce.nodeExtents);
		}
	}

	public struct NearestNeighbourQuery : INativeDisposable, IDisposable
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

		public NearestNeighbourQuery(Allocator allocator)
			: this(0, allocator)
		{
		}

		public NearestNeighbourQuery(int initialCapacity, Allocator allocator)
		{
			nodeList = NativeTagFactory.CreateList<NodeWrapper>(initialCapacity, allocator, "NativeQuadtreeNearestQuery");
			objList = NativeTagFactory.CreateList<ObjWrapper>(initialCapacity, allocator, "NativeQuadtreeNearestQuery");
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

		public void Nearest<U, V>(ref NativeQuadtree<T> quadtree, float2 point, float maxDistance, ref U visitor, V distanceSquaredProvider = default(V)) where U : struct, IQuadtreeNearestVisitor<T> where V : struct, IQuadtreeDistanceProvider<T>
		{
			float maxDistanceSquared = maxDistance * maxDistance;
			minHeap.Clear();
			nodeList.Clear();
			objList.Clear();
			NodeWrapper nodeWrapper = new NodeWrapper(1u, 0, 0, new ExtentsBounds(quadtree.boundsCenter, quadtree.boundsExtents));
			NearestNodeNext(ref quadtree, point, ref nodeWrapper, maxDistanceSquared, 0);
			DistanceAndIndexWrapper value;
			while (minHeap.TryPop(out value))
			{
				if (value.isNode)
				{
					NearestNode(ref quadtree, point, maxDistanceSquared, in value, distanceSquaredProvider);
				}
				else if (!visitor.OnVist(objList.get_Item(value.objIndex).obj))
				{
					break;
				}
			}
		}

		private void NearestNode<V>(ref NativeQuadtree<T> quadtree, float2 point, float maxDistanceSquared, in DistanceAndIndexWrapper distanceAndIndexWrapper, V distanceProvider = default(V)) where V : struct, IQuadtreeDistanceProvider<T>
		{
			ref NodeWrapper reference = ref nodeList.ElementAt(distanceAndIndexWrapper.nodeIndex);
			ref NativeParallelMultiHashMap<uint, ObjWrapper> objects = ref quadtree.objects;
			if (reference.nodeCounter <= quadtree.objectsPerNode || reference.nodeDepth == quadtree.maxDepth)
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
				NearestNodeNext(ref quadtree, point, ref reference, maxDistanceSquared, reference.nodeDepth);
			}
		}

		private void NearestNodeNext(ref NativeQuadtree<T> quadtree, float2 point, ref NodeWrapper nodeWrapper, float maxDistanceSquared, int parentDepth)
		{
			parentDepth++;
			for (int i = 0; i < 4; i++)
			{
				uint quadId = NativeQuadtree<T>.GetQuadId(nodeWrapper.nodeId, i);
				if (quadtree.nodes.TryGetValue(quadId, out var item))
				{
					ExtentsBounds ce = ExtentsBounds.GetQuad(in nodeWrapper.ExtentsBounds, i);
					float num = ExtentsBounds.GetBounds(in ce).DistanceSquared(point);
					if (!(num > maxDistanceSquared))
					{
						int length = nodeList.Length;
						nodeList.Add(new NodeWrapper(quadId, parentDepth, item, in ce));
						minHeap.Push(new DistanceAndIndexWrapper(num, 0, length, isNode: true));
					}
				}
			}
		}
	}

	private readonly int maxDepth;

	private readonly int objectsPerNode;

	private AABB2D bounds;

	private readonly float2 boundsCenter;

	private readonly float2 boundsExtents;

	private readonly float2 boundsQuarterSize;

	private NativeParallelHashMap<uint, int> nodes;

	private NativeParallelMultiHashMap<uint, ObjWrapper> objects;

	public const int MaxDepth = 15;

	private static readonly int[] QuadMasks = new int[4] { 3, 6, 9, 12 };

	private static readonly float2[] QuadCenterOffsets = new float2[4]
	{
		new float2(-1f, -1f),
		new float2(1f, -1f),
		new float2(-1f, 1f),
		new float2(1f, 1f)
	};

	public AABB2D Bounds => bounds;

	public NativeQuadtree(AABB2D bounds, Allocator allocator)
		: this(bounds, 16, 8, allocator)
	{
	}

	public NativeQuadtree(AABB2D bounds, int objectsPerNode, int maxDepth, Allocator allocator, int initialCapacity = 0)
	{
		if (maxDepth <= 1 || maxDepth > 15)
		{
			throw new ArgumentOutOfRangeException("maxDepth", "Max depth is " + 15);
		}
		if (!bounds.IsValid)
		{
			throw new ArgumentException("Bounds max must be greater than min");
		}
		objects = NativeTagFactory.CreateParallelMultiHashMap<uint, ObjWrapper>(initialCapacity, allocator, "NativeQuadtree");
		nodes = NativeTagFactory.CreateParallelHashMap<uint, int>(initialCapacity / objectsPerNode, allocator, "NativeQuadtree");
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
	public void Insert(T obj, AABB2D bounds)
	{
		ObjWrapper objWrapper = new ObjWrapper(obj, bounds);
		InsertNext(1u, new QuarterSizeBounds(boundsCenter, boundsQuarterSize), in objWrapper, 0);
	}

	public void InsertPoint(T obj, float2 point)
	{
		ObjWrapper objWrapper = new ObjWrapper(obj, new AABB2D(point, point));
		QuarterSizeBounds parent = new QuarterSizeBounds(boundsCenter, boundsQuarterSize);
		int i = 1;
		uint num = 1u;
		for (; i <= maxDepth; i++)
		{
			int num2 = PointToQuadIndex(point, parent.nodeCenter);
			parent = QuarterSizeBounds.GetQuad(in parent, num2);
			num = GetQuadId(num, num2);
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
		for (int i = 0; i < 4; i++)
		{
			int num = QuadMasks[i];
			if ((boundsMask & num) == num)
			{
				uint quadId = GetQuadId(nodeid, i);
				QuarterSizeBounds extents = QuarterSizeBounds.GetQuad(in quarterSizeBounds, i);
				if (!TryInsert(quadId, in extents, in objWrapper, parentDepth))
				{
					InsertNext(quadId, in extents, in objWrapper, parentDepth);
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
		FixedList32Bytes<int> fixedList32Bytes = new FixedList32Bytes<int>
		{
			Length = 4
		};
		objects.Remove(nodeId);
		for (int i = 0; i < num; i++)
		{
			ObjWrapper item = arr.get_Item(i);
			int boundsMask = GetBoundsMask(quarterSizeBounds.nodeCenter, item.bounds);
			for (int j = 0; j < 4; j++)
			{
				int num2 = QuadMasks[j];
				if ((boundsMask & num2) == num2)
				{
					objects.Add(GetQuadId(nodeId, j), item);
					fixedList32Bytes.get_Item(j)++;
				}
			}
		}
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
		depth++;
		for (int k = 0; k < 4; k++)
		{
			int num3 = fixedList32Bytes.get_Item(k);
			if (num3 > 0)
			{
				uint quadId = GetQuadId(nodeId, k);
				nodes.set_Item(quadId, num3);
				if (num3 > objectsPerNode && depth < maxDepth)
				{
					Subdivide(quadId, QuarterSizeBounds.GetQuad(in quarterSizeBounds, k), depth);
				}
			}
		}
	}

	[MethodImpl((MethodImplOptions)256)]
	private static int PointToQuadIndex(float2 point, float2 nodeCenter)
	{
		return math.bitmask((point >= nodeCenter).xyxy) >> 2;
	}

	[MethodImpl((MethodImplOptions)256)]
	public static uint GetQuadId(uint parent, int quadIndex)
	{
		return (parent << 2) | (uint)quadIndex;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static int GetBoundsMask(float2 nodeCenter, AABB2D AABB2D)
	{
		return (math.bitmask(AABB2D.min.xyxy <= nodeCenter.xyxy) >> 2) | (math.bitmask(AABB2D.max.xyxy >= nodeCenter.xyxy) << 2);
	}

	public void CopyFrom(NativeQuadtree<T> source)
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
		for (int i = 0; i < 4; i++)
		{
			uint quadId = GetQuadId(nodeId, i);
			if (nodes.TryGetValue(quadId, out var item))
			{
				Gizmos(quadId, ExtentsBounds.GetQuad(in quarterSizeBounds, i), item, parentDepth);
			}
		}
	}

	private void Gizmos(uint nodeId, in ExtentsBounds quarterSizeBounds, int objectCount, int depth)
	{
		if (objectCount <= objectsPerNode || depth == maxDepth)
		{
			UnityEngine.Gizmos.DrawWireCube((Vector2)quarterSizeBounds.nodeCenter, (Vector2)quarterSizeBounds.nodeExtents * 2f);
		}
		else
		{
			GizmosNext(nodeId, in quarterSizeBounds, depth);
		}
	}

	public void Nearest<U, V>(float2 point, float maxDistance, ref U visitor, V distanceSquaredProvider = default(V)) where U : struct, IQuadtreeNearestVisitor<T> where V : struct, IQuadtreeDistanceProvider<T>
	{
		NearestNeighbourQuery nearestNeighbourQuery = new NearestNeighbourQuery(Allocator.Temp);
		nearestNeighbourQuery.Nearest(ref this, point, maxDistance, ref visitor, distanceSquaredProvider);
		nearestNeighbourQuery.Dispose();
	}

	[MethodImpl((MethodImplOptions)256)]
	public void Range<U>(in AABB2D range, ref U visitor) where U : struct, IQuadtreeRangeVisitor<T>
	{
		RangeNext(in range, 1u, new QuarterSizeBounds(boundsCenter, boundsQuarterSize), ref visitor, 0);
	}

	private bool RangeNext<U>(in AABB2D range, uint nodeId, in QuarterSizeBounds quarterSizeBounds, ref U visitor, int parentDepth) where U : struct, IQuadtreeRangeVisitor<T>
	{
		parentDepth++;
		int boundsMask = GetBoundsMask(quarterSizeBounds.nodeCenter, range);
		for (int i = 0; i < 4; i++)
		{
			int num = QuadMasks[i];
			if ((boundsMask & num) == num)
			{
				uint quadId = GetQuadId(nodeId, i);
				if (nodes.TryGetValue(quadId, out var item) && !Range(in range, quadId, QuarterSizeBounds.GetQuad(in quarterSizeBounds, i), item, ref visitor, parentDepth))
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool Range<U>(in AABB2D range, uint nodeId, in QuarterSizeBounds quarterSizeBounds, int objectCount, ref U visitor, int depth) where U : struct, IQuadtreeRangeVisitor<T>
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

	public bool Raycast<U>(Ray2D ray, out QuadtreeRaycastHit<T> hit, U intersecter = default(U), float maxDistance = float.PositiveInfinity) where U : struct, IQuadtreeRayIntersecter<T>
	{
		PrecomputedRay2D source = new PrecomputedRay2D(ray);
		if (!bounds.IntersectsRay(in source.origin, in source.invDir, out var tMin) || tMin > maxDistance)
		{
			hit = default;
			return false;
		}
		maxDistance -= tMin;
		float2 newOrigin = source.origin + source.dir * tMin;
		return RaycastNext(new PrecomputedRay2D(source, newOrigin), 1u, new ExtentsBounds(boundsCenter, boundsExtents), out hit, ref intersecter, maxDistance, 0);
	}

	private bool RaycastNext<U>(in PrecomputedRay2D ray, uint nodeId, in ExtentsBounds extentsBounds, out QuadtreeRaycastHit<T> hit, ref U visitor, float maxDistance, int parentDepth) where U : struct, IQuadtreeRayIntersecter<T>
	{
		parentDepth++;
		float2 float5 = PlaneHits(in ray, extentsBounds.nodeCenter);
		int num = PointToQuadIndex(ray.origin, extentsBounds.nodeCenter);
		float2 newOrigin = ray.origin;
		float num2 = 0f;
		for (int i = 0; i < 3; i++)
		{
			uint quadId = GetQuadId(nodeId, num);
			if (nodes.TryGetValue(quadId, out var item) && Raycast(new PrecomputedRay2D(ray, newOrigin), quadId, ExtentsBounds.GetQuad(in extentsBounds, num), item, out hit, ref visitor, maxDistance - num2, parentDepth))
			{
				return true;
			}
			int num3 = -1;
			float num4 = maxDistance;
			for (int j = 0; j < 2; j++)
			{
				float num5 = float5.get_Item(j);
				if (!(num5 > num4) && !(num5 < 0f))
				{
					float2 float6 = ray.origin + num5 * ray.dir;
					if (extentsBounds.Contains(float6))
					{
						newOrigin = float6;
						num3 = j;
						num4 = (num2 = num5);
					}
				}
			}
			if (num3 == -1)
			{
				break;
			}
			num ^= 1 << num3;
			float5.set_Item(num3, float.PositiveInfinity);
		}
		hit = default;
		return false;
	}

	private bool Raycast<U>(in PrecomputedRay2D ray, uint nodeId, in ExtentsBounds extentsBounds, int objectCount, out QuadtreeRaycastHit<T> hit, ref U visitor, float maxDistance, int depth) where U : struct, IQuadtreeRayIntersecter<T>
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
					if (visitor.IntersectRay(in ray, item.obj, item.bounds, out var distance) && distance < num)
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
		return RaycastNext(in ray, nodeId, in extentsBounds, out hit, ref visitor, maxDistance, depth);
	}

	[MethodImpl((MethodImplOptions)256)]
	private static float2 PlaneHits(in PrecomputedRay2D ray, float2 nodeCenter)
	{
		return (nodeCenter - ray.origin) * ray.invDir;
	}
}
