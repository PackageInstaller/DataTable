using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace SamDriver.Decal;

public class MeshProjection
{
	private struct TrimTriangleParallelJob(RawMesh inputMesh_, NativeArray<Triangle> output_, int maxTriangleCount_, float minSkipAngle, float minNormalDiff) : IJobParallelFor
	{
		private readonly RawMesh inputMesh = inputMesh_;

		private readonly int maxTriangleCount = maxTriangleCount_;

		private readonly float minSkipAngle = minSkipAngle;

		private readonly float minNormalDiff = minNormalDiff;

		[NativeDisableContainerSafetyRestriction]
		private NativeArray<Triangle> output = output_;

		public void Execute(int originalTriangleIndex)
		{
			Triangle originalTriangle = ConstructTriangleFromRawMesh(inputMesh, originalTriangleIndex);
			if ((originalTriangle.A.Normal - originalTriangle.B.Normal).MagnitudeSquared > minNormalDiff || (originalTriangle.A.Normal - originalTriangle.C.Normal).MagnitudeSquared > minNormalDiff || originalTriangle.GeometryNormal.z >= 0f || Vector3.Angle(originalTriangle.GeometryNormal.AsVector3, new Vector3(0f, 0f, -1f)) >= minSkipAngle)
			{
				return;
			}
			int num = 0;
			foreach (Triangle item in TrimTriangle(originalTriangle))
			{
				if (num > maxTriangleCount)
				{
					Debug.LogWarning($"Trimming a triangle created more than the expected maximum of {maxTriangleCount}, discarding excess.");
					break;
				}
				output.set_Item(originalTriangleIndex * maxTriangleCount + num, item);
				num++;
			}
		}
	}

	private const int maxUInt16VertexCount = 65534;

	private const int maxTrianglesFromTrimmedTriangle = 5;

	private IEnumerable<MeshFilter> meshFilters;

	private Transform decalTransform;

	private bool expectToTakeMoreThanFourFrames;

	private List<RawMesh> rawMeshes;

	private List<NativeArray<Triangle>> allResultingTriangles;

	private List<JobHandle> trimJobHandles;

	public bool IsReadyToComplete
	{
		get
		{
			if (trimJobHandles != null)
			{
				return trimJobHandles.All((JobHandle handle) => handle.IsCompleted);
			}
			return false;
		}
	}

	public bool InProgress { get; private set; }

	public MeshProjection(IEnumerable<MeshFilter> meshFilters_, Transform decalTransform_, bool expectToTakeMoreThanFourFrames_ = false)
	{
		meshFilters = meshFilters_;
		decalTransform = decalTransform_;
		expectToTakeMoreThanFourFrames = expectToTakeMoreThanFourFrames_;
	}

	public void Begin(bool immediatelyStart = false)
	{
		if (!InProgress)
		{
			rawMeshes = new List<RawMesh>();
			allResultingTriangles = new List<NativeArray<Triangle>>();
			trimJobHandles = new List<JobHandle>();
			ScheduleTrimJobs(ref rawMeshes, ref allResultingTriangles, ref trimJobHandles, decalTransform, meshFilters, expectToTakeMoreThanFourFrames, immediatelyStart);
			InProgress = true;
		}
	}

	public void Abort()
	{
		if (!InProgress)
		{
			return;
		}
		foreach (JobHandle trimJobHandle in trimJobHandles)
		{
			trimJobHandle.Complete();
		}
		allResultingTriangles.DisposeAllWithStat();
		rawMeshes.ForEach((RawMesh rawMesh) =>
		{
			rawMesh.Dispose();
		});
		InProgress = false;
	}

	public Mesh Complete()
	{
		List<Triangle> triangles = ReceiveTrimResults(allResultingTriangles, trimJobHandles).ToList();
		allResultingTriangles.DisposeAllWithStat();
		foreach (RawMesh rawMesh in rawMeshes)
		{
			rawMesh.Dispose();
		}
		InProgress = false;
		return BuildMesh(triangles, new Float3(decalTransform.localScale), new Vector4(1f, 1f, 0f, 0f));
	}

	private static void ScheduleTrimJobs(ref List<RawMesh> rawMeshes, ref List<NativeArray<Triangle>> allResultingTriangles, ref List<JobHandle> trimJobHandles, Transform decalTransform, IEnumerable<MeshFilter> meshFilters, bool shouldUsePersistentAllocation = false, bool immediatelyStart = false, float minSkipAngle = 80f, float minNormalDiff = 0.01f)
	{
		foreach (MeshFilter meshFilter in meshFilters)
		{
			Allocator allocator = (shouldUsePersistentAllocation ? Allocator.Persistent : Allocator.TempJob);
			Mesh sharedMesh = meshFilter.sharedMesh;
			if (Application.isPlaying && !sharedMesh.isReadable)
			{
				Debug.LogWarning("Unable to project against mesh of " + meshFilter.gameObject.name + " as it is not set to be readable.");
				continue;
			}
			for (int i = 0; i < sharedMesh.subMeshCount; i++)
			{
				MeshTopology topology = sharedMesh.GetTopology(i);
				if (topology != MeshTopology.Triangles)
				{
					Debug.LogWarning("Projecting against mesh of " + meshFilter.gameObject.name + " which has an unsupported " + Enum.GetName(typeof(MeshTopology), topology) + " topology. May cause projected decal to be a mess.");
				}
			}
			NativeArray<int> indices_ = NativeTagFactory.CreateArray(sharedMesh.triangles, allocator, NativeTagId.MeshProjection);
			int vertexCount = sharedMesh.vertexCount;
			List<Vector3> list = new List<Vector3>();
			sharedMesh.GetVertices(list);
			NativeArray<Float3> positions_ = NativeTagFactory.CreateArray<Float3>(vertexCount, allocator, NativeTagId.MeshProjection);
			List<Vector3> list2 = new List<Vector3>();
			sharedMesh.GetNormals(list2);
			NativeArray<Float3> normals_ = NativeTagFactory.CreateArray<Float3>(vertexCount, allocator, NativeTagId.MeshProjection);
			Transform transform = meshFilter.transform;
			for (int j = 0; j < vertexCount; j++)
			{
				positions_.set_Item(j, TransformPointFromLocalAToLocalB(list.get_Item(j), transform, decalTransform));
				normals_.set_Item(j, TransformDirectionFromLocalAToLocalB(list2.get_Item(j), transform, decalTransform));
			}
			RawMesh rawMesh = new RawMesh(indices_, positions_, normals_);
			NativeArray<Triangle> nativeArray = NativeTagFactory.CreateArray<Triangle>(rawMesh.TriangleCount * 5, allocator, NativeTagId.MeshProjection);
			TrimTriangleParallelJob jobData = new TrimTriangleParallelJob(rawMesh, nativeArray, 5, minSkipAngle, minNormalDiff);
			int innerloopBatchCount = 1;
			JobHandle item = IJobParallelForExtensions.Schedule(jobData, rawMesh.TriangleCount, innerloopBatchCount);
			rawMeshes.Add(rawMesh);
			allResultingTriangles.Add(nativeArray);
			trimJobHandles.Add(item);
		}
		if (immediatelyStart)
		{
			JobHandle.ScheduleBatchedJobs();
		}
	}

	private static IEnumerable<Triangle> ReceiveTrimResults(List<NativeArray<Triangle>> allResultingTriangles, List<JobHandle> trimJobHandles)
	{
		int jobIndex = 0;
		while (jobIndex < trimJobHandles.Count)
		{
			trimJobHandles.get_Item(jobIndex).Complete();
			foreach (Triangle item in allResultingTriangles.get_Item(jobIndex))
			{
				if (item.IsPresent)
				{
					yield return item;
				}
			}
			int num = jobIndex + 1;
			jobIndex = num;
		}
	}

	public static Mesh GenerateProjectedDecalMesh(IEnumerable<MeshFilter> meshFilters, IEnumerable<Terrain> terrains, Transform decalTransform, Vector4 tillingAndOffset, float shift = 0.001f, float terrainStep = 0.1f, float minSkipAngle = 80f, float minNormalDiff = 0.01f)
	{
		List<RawMesh> list = new List<RawMesh>();
		List<NativeArray<Triangle>> list2 = new List<NativeArray<Triangle>>();
		List<JobHandle> list3 = new List<JobHandle>();
		ScheduleTrimJobs(ref list, ref list2, ref list3, decalTransform, meshFilters, shouldUsePersistentAllocation: false, immediatelyStart: true, minSkipAngle, minNormalDiff);
		ScheduleTrimJobs(ref list, ref list2, ref list3, decalTransform, terrains, terrainStep, shouldUsePersistentAllocation: false, immediatelyStart: true, minSkipAngle, minNormalDiff);
		List<Triangle> triangles = ReceiveTrimResults(list2, list3).ToList();
		list2.DisposeAllWithStat();
		foreach (RawMesh item in list)
		{
			item.Dispose();
		}
		return BuildMesh(triangles, new Float3(decalTransform.localScale), tillingAndOffset, shift);
	}

	private static void ScheduleTrimJobs(ref List<RawMesh> rawMeshes, ref List<NativeArray<Triangle>> allResultingTriangles, ref List<JobHandle> trimJobHandles, Transform decalTransform, IEnumerable<Terrain> terrains, float terrainStep, bool shouldUsePersistentAllocation = false, bool immediatelyStart = false, float minSkipAngle = 80f, float minNormalDiff = 0.01f)
	{
		Vector3 position = decalTransform.position;
		float sqrMagnitude = (decalTransform.TransformPoint(Vector3.one * 0.5f) - position).sqrMagnitude;
		float num = (float)Math.Sqrt(sqrMagnitude);
		float num2 = position.x - num;
		float num3 = position.z - num;
		float num4 = position.x + num;
		float num5 = position.z + num;
		foreach (Terrain terrain in terrains)
		{
			List<int> list = new List<int>();
			List<Vector3> list2 = new List<Vector3>();
			List<Vector3> list3 = new List<Vector3>();
			Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
			List<Bounds> list4 = NewBlock(terrain, bounds);
			int num6 = 0;
			foreach (Bounds item2 in list4)
			{
				Vector3 vector = item2.center + terrain.transform.position;
				float sqrMagnitude2 = (item2.max - vector).sqrMagnitude;
				if ((vector - position).sqrMagnitude > sqrMagnitude + sqrMagnitude2)
				{
					continue;
				}
				float val = item2.center.x - item2.size.x * 0.5f;
				float val2 = item2.center.z - item2.size.z * 0.5f;
				float val3 = item2.center.x + item2.size.x * 0.5f;
				float val4 = item2.center.z + item2.size.z * 0.5f;
				Vector2Int vector2Int = default;
				int num7 = 0;
				int num8 = 0;
				val = Math.Max(val, num2 - terrain.transform.position.x);
				val3 = Math.Min(val3, num4 - terrain.transform.position.x);
				val2 = Math.Max(val2, num3 - terrain.transform.position.z);
				val4 = Math.Min(val4, num5 - terrain.transform.position.z);
				new Vector3(val, 0f, val2);
				for (float num9 = val; num9 < val3; num9 += terrainStep)
				{
					for (float num10 = val2; num10 < val4; num10 += terrainStep)
					{
						AddVert(terrain, new Vector3(num9, 0f, num10), list2, list3);
						num8++;
					}
					AddVert(terrain, new Vector3(num9, 0f, val4), list2, list3);
					num8++;
					num7++;
					vector2Int.y = num8;
					num8 = 0;
				}
				for (float num11 = val2; num11 < val4; num11 += terrainStep)
				{
					AddVert(terrain, new Vector3(val3, 0f, num11), list2, list3);
					num8++;
				}
				AddVert(terrain, new Vector3(val3, 0f, val4), list2, list3);
				num8++;
				num7++;
				vector2Int.x = num7;
				for (int i = 0; i < vector2Int.x - 1; i++)
				{
					for (int j = 0; j < vector2Int.y - 1; j++)
					{
						int num12 = i * vector2Int.y + j;
						int num13 = i * vector2Int.y + (j + 1);
						int num14 = (i + 1) * vector2Int.y + j;
						int num15 = (i + 1) * vector2Int.y + (j + 1);
						list.Add(num6 + num12);
						list.Add(num6 + num13);
						list.Add(num6 + num14);
						list.Add(num6 + num14);
						list.Add(num6 + num13);
						list.Add(num6 + num15);
					}
				}
				num6 = list2.Count;
			}
			Allocator allocator = (shouldUsePersistentAllocation ? Allocator.Persistent : Allocator.TempJob);
			int count = list2.Count;
			NativeArray<Float3> positions_ = NativeTagFactory.CreateArray<Float3>(count, allocator, NativeTagId.MeshProjection);
			NativeArray<Float3> normals_ = NativeTagFactory.CreateArray<Float3>(count, allocator, NativeTagId.MeshProjection);
			NativeArray<int> indices_ = NativeTagFactory.CreateArray(list.ToArray(), allocator, NativeTagId.MeshProjection);
			Transform transform = terrain.transform;
			for (int k = 0; k < count; k++)
			{
				positions_.set_Item(k, TransformPointFromLocalAToLocalB(list2.get_Item(k), transform, decalTransform));
				normals_.set_Item(k, TransformDirectionFromLocalAToLocalB(list3.get_Item(k), transform, decalTransform));
			}
			RawMesh rawMesh = new RawMesh(indices_, positions_, normals_);
			NativeArray<Triangle> nativeArray = NativeTagFactory.CreateArray<Triangle>(rawMesh.TriangleCount * 5, allocator, NativeTagId.MeshProjection);
			TrimTriangleParallelJob jobData = new TrimTriangleParallelJob(rawMesh, nativeArray, 5, minSkipAngle, minNormalDiff);
			int innerloopBatchCount = 1;
			JobHandle item = IJobParallelForExtensions.Schedule(jobData, rawMesh.TriangleCount, innerloopBatchCount);
			rawMeshes.Add(rawMesh);
			allResultingTriangles.Add(nativeArray);
			trimJobHandles.Add(item);
		}
		if (immediatelyStart)
		{
			JobHandle.ScheduleBatchedJobs();
		}
	}

	private static void AddVert(Terrain terrain, Vector3 pos, List<Vector3> positions, List<Vector3> normals)
	{
		Vector3 size = terrain.terrainData.size;
		Vector3 position = terrain.GetPosition();
		Vector3 position2 = terrain.transform.position;
		float x = (pos.x + position2.x - position.x) / size.x;
		float y = (pos.z + position2.z - position.z) / size.z;
		float interpolatedHeight = terrain.terrainData.GetInterpolatedHeight(x, y);
		positions.Add(new Vector3(pos.x, interpolatedHeight, pos.z));
		normals.Add(terrain.terrainData.GetInterpolatedNormal(x, y));
	}

	private static List<Bounds> NewBlock(Terrain terrain, Bounds bounds)
	{
		List<Bounds> list = new List<Bounds>();
		Transform transform = terrain.transform;
		Vector3 size = terrain.terrainData.size;
		size.y = 0f;
		float num = 256f;
		float num2 = 1.8f;
		Vector3 vector = new Vector3(num, 0f, num);
		Vector3 vector2 = FormatBlockSize(bounds.size);
		Vector3 vector3 = bounds.center - vector2 * 0.5f - transform.position;
		Vector3 vector4 = bounds.center + vector2 * 0.5f - transform.position;
		for (float num3 = 0f; num3 < size.x; num3 += vector.x)
		{
			for (float num4 = 0f; num4 < size.z; num4 += vector.z)
			{
				float num5 = ((num3 + num < size.x) ? num : (size.x - num3));
				float num6 = ((num4 + num < size.z) ? num : (size.z - num4));
				if (size.x > 256f)
				{
					if (num3 < vector3.x)
					{
						if (num3 + num5 * num2 > vector3.x)
						{
							num5 = vector3.x - num3;
						}
					}
					else if (num3 >= vector4.x && num3 + num5 * num2 > size.x)
					{
						num5 = size.x - num3;
					}
				}
				if (size.z > 256f)
				{
					if (num4 < vector3.z)
					{
						if (num4 + num6 * num2 > vector3.z)
						{
							num6 = vector3.z - num4;
						}
					}
					else if (num4 >= vector4.z && num4 + num6 * num2 > size.z)
					{
						num6 = size.z - num4;
					}
				}
				vector.x = num5;
				vector.z = num6;
				Vector3 vector5 = new Vector3(num5, 0f, num6);
				Bounds item = new Bounds(new Vector3(num3, 0f, num4) + vector5 * 0.5f, vector5);
				list.Add(item);
			}
		}
		return list;
	}

	private static Vector3 FormatBlockSize(Vector3 size)
	{
		int num = Mathf.CeilToInt(size.x / 256f) * 256;
		int num2 = Mathf.CeilToInt(size.z / 256f) * 256;
		return new Vector3(num, 0f, num2);
	}

	private static Float3 TransformPointFromLocalAToLocalB(Vector3 localA, Transform transformA, Transform transformB)
	{
		Vector3 position = transformA.TransformPoint(localA);
		return new Float3(transformB.InverseTransformPoint(position));
	}

	private static Float3 TransformDirectionFromLocalAToLocalB(Vector3 localA, Transform transformA, Transform transformB)
	{
		Quaternion rotation = transformA.rotation;
		return new Float3(Quaternion.Inverse(transformB.rotation) * rotation * localA);
	}

	private static Triangle ConstructTriangleFromRawMesh(RawMesh rawMesh, int triangleIndex)
	{
		int index = rawMesh.Indices.get_Item(triangleIndex * 3);
		int index2 = rawMesh.Indices.get_Item(triangleIndex * 3 + 1);
		int index3 = rawMesh.Indices.get_Item(triangleIndex * 3 + 2);
		return new Triangle(new Vertex(rawMesh.Positions.get_Item(index), rawMesh.Normals.get_Item(index)), new Vertex(rawMesh.Positions.get_Item(index2), rawMesh.Normals.get_Item(index2)), new Vertex(rawMesh.Positions.get_Item(index3), rawMesh.Normals.get_Item(index3)));
	}

	private static IEnumerable<Vertex> VerticesOfTrimmedTriangle(Triangle originalTriangle)
	{
		bool isOriginalWhollyWithin = true;
		foreach (Vertex item in originalTriangle)
		{
			if (item.Position.x >= -0.5f && item.Position.x <= 0.5f && item.Position.y >= -0.5f && item.Position.y <= 0.5f && item.Position.z >= -0.5f && item.Position.z <= 0.5f)
			{
				yield return item;
			}
			else
			{
				isOriginalWhollyWithin = false;
			}
		}
		if (isOriginalWhollyWithin)
		{
			yield break;
		}
		Float2[] centeredUnitSquareCorners = Square.CenteredUnitSquareCorners;
		for (int i = 0; i < centeredUnitSquareCorners.Length; i++)
		{
			Float2 squareCorner = centeredUnitSquareCorners[i];
			if (originalTriangle.IsAxialXLineWithin(squareCorner.x, squareCorner.y))
			{
				float xAtYZ = originalTriangle.getXAtYZ(squareCorner.x, squareCorner.y);
				if (xAtYZ > -0.5f && xAtYZ < 0.5f)
				{
					Float3 @float = new Float3(xAtYZ, squareCorner.x, squareCorner.y);
					Float3 normal_ = originalTriangle.InterpolateNormal(@float);
					yield return new Vertex(@float, normal_);
				}
			}
			if (originalTriangle.IsAxialYLineWithin(squareCorner.x, squareCorner.y))
			{
				float yAtXZ = originalTriangle.getYAtXZ(squareCorner.x, squareCorner.y);
				if (yAtXZ > -0.5f && yAtXZ < 0.5f)
				{
					Float3 float2 = new Float3(squareCorner.x, yAtXZ, squareCorner.y);
					Float3 normal_2 = originalTriangle.InterpolateNormal(float2);
					yield return new Vertex(float2, normal_2);
				}
			}
			if (originalTriangle.IsAxialZLineWithin(squareCorner.x, squareCorner.y))
			{
				float zAtXY = originalTriangle.GetZAtXY(squareCorner.x, squareCorner.y);
				if (zAtXY > -0.5f && zAtXY < 0.5f)
				{
					Float3 float3 = new Float3(squareCorner.x, squareCorner.y, zAtXY);
					Float3 normal_3 = originalTriangle.InterpolateNormal(float3);
					yield return new Vertex(float3, normal_3);
				}
			}
		}
		foreach (Edge item2 in originalTriangle.EnumerateEdges())
		{
			foreach (Vertex item3 in CubeCrossings(item2))
			{
				yield return item3;
			}
		}
	}

	private static IEnumerable<Vertex> CubeCrossings(Edge edge)
	{
		foreach (Dimension dimension in Enum.GetValues(typeof(Dimension)))
		{
			foreach (Vertex item in BorderCrossing(edge, dimension, isBorderPositive: false))
			{
				yield return item;
			}
			foreach (Vertex item2 in BorderCrossing(edge, dimension, isBorderPositive: true))
			{
				yield return item2;
			}
		}
	}

	private static IEnumerable<Vertex> BorderCrossing(Edge edge, Dimension borderDimension, bool isBorderPositive)
	{
		float num = edge.InverseLerpDimension(isBorderPositive ? 0.5f : (-0.5f), borderDimension);
		if (!IsIn01RangeExclusive(num))
		{
			yield break;
		}
		bool flag = true;
		foreach (Dimension value in Enum.GetValues(typeof(Dimension)))
		{
			if (value != borderDimension && !IsInCenteredUnitRangeExclusive(edge.LerpDimension(num, value)))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			yield return edge.GetVertexBetween(num);
		}
	}

	private static IEnumerable<Triangle> TrimTriangle(Triangle originalTriangle)
	{
		List<Vertex> verticesList = VerticesOfTrimmedTriangle(originalTriangle).ToList();
		if (verticesList.Count < 3)
		{
			if (verticesList.Count > 0)
			{
				Debug.LogWarning($"Received {verticesList.Count} vertices which is unexpected. Shouldn't be a case where there's fewer than 3 but non-zero.");
			}
			yield break;
		}
		float midX = 0f;
		float midY = 0f;
		for (int i = 0; i < verticesList.Count; i++)
		{
			midX += verticesList.get_Item(i).Position.x;
			midY += verticesList.get_Item(i).Position.y;
		}
		midX /= verticesList.Count;
		midY /= verticesList.Count;
		verticesList.Sort((Vertex a, Vertex b) =>
		{
			float num2 = AngleToProjectedVertex(midX, midY, a);
			float value = AngleToProjectedVertex(midX, midY, b);
			return -num2.CompareTo(value);
		});
		int triangleCountToGenerate = verticesList.Count - 2;
		int triangleIndex = 0;
		while (triangleIndex < triangleCountToGenerate)
		{
			yield return new Triangle(verticesList.get_Item(0), verticesList.get_Item(triangleIndex + 1), verticesList.get_Item(triangleIndex + 2));
			int num = triangleIndex + 1;
			triangleIndex = num;
		}
	}

	private static float AngleToProjectedVertex(float midX, float midY, Vertex target)
	{
		float x = target.Position.x - midX;
		return Mathf.Atan2(target.Position.y - midY, x);
	}

	private static bool IsIn01RangeExclusive(float value)
	{
		if (value > 0f)
		{
			return value < 1f;
		}
		return false;
	}

	private static bool IsInCenteredUnitRangeExclusive(float value)
	{
		if (value > -0.5f)
		{
			return value < 0.5f;
		}
		return false;
	}

	private static void CalculateMeshTangents(Mesh mesh)
	{
		int[] triangles = mesh.triangles;
		Vector3[] vertices = mesh.vertices;
		Vector2[] uv = mesh.uv;
		Vector3[] normals = mesh.normals;
		int num = triangles.Length;
		int num2 = vertices.Length;
		Vector3[] array = new Vector3[num2];
		Vector3[] array2 = new Vector3[num2];
		Vector4[] array3 = new Vector4[num2];
		for (int i = 0; i < num; i += 3)
		{
			int num3 = triangles[i];
			int num4 = triangles[i + 1];
			int num5 = triangles[i + 2];
			Vector3 vector = vertices[num3];
			Vector3 vector2 = vertices[num4];
			Vector3 vector3 = vertices[num5];
			Vector2 vector4 = uv[num3];
			Vector2 vector5 = uv[num4];
			Vector2 vector6 = uv[num5];
			float num6 = vector2.x - vector.x;
			float num7 = vector3.x - vector.x;
			float num8 = vector2.y - vector.y;
			float num9 = vector3.y - vector.y;
			float num10 = vector2.z - vector.z;
			float num11 = vector3.z - vector.z;
			float num12 = vector5.x - vector4.x;
			float num13 = vector6.x - vector4.x;
			float num14 = vector5.y - vector4.y;
			float num15 = vector6.y - vector4.y;
			float num16 = num12 * num15 - num13 * num14;
			if (num16 == 0f)
			{
				num16 = 0.0001f;
			}
			float num17 = 1f / num16;
			Vector3 vector7 = new Vector3((num15 * num6 - num14 * num7) * num17, (num15 * num8 - num14 * num9) * num17, (num15 * num10 - num14 * num11) * num17);
			Vector3 vector8 = new Vector3((num12 * num7 - num13 * num6) * num17, (num12 * num9 - num13 * num8) * num17, (num12 * num11 - num13 * num10) * num17);
			array[num3] += vector7;
			array[num4] += vector7;
			array[num5] += vector7;
			array2[num3] += vector8;
			array2[num4] += vector8;
			array2[num5] += vector8;
		}
		for (long num18 = 0L; num18 < num2; num18++)
		{
			Vector3 normal = normals[num18];
			Vector3 tangent = array[num18];
			Vector3.OrthoNormalize(ref normal, ref tangent);
			array3[num18].x = tangent.x;
			array3[num18].y = tangent.y;
			array3[num18].z = tangent.z;
			array3[num18].w = ((Vector3.Dot(Vector3.Cross(normal, tangent), array2[num18]) < 0f) ? (-1f) : 1f);
		}
		mesh.tangents = array3;
	}

	private static Mesh BuildMesh(IEnumerable<Triangle> triangles, Float3 localScale, Vector4 tillingAndOffset, float shift = 0.001f)
	{
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<Vector3> list3 = new List<Vector3>();
		List<int> list4 = new List<int>();
		int num = 0;
		bool flag = false;
		foreach (Triangle triangle in triangles)
		{
			int num2 = 0;
			foreach (Vertex item in triangle)
			{
				Vector3 normalized = (item.Normal * localScale).AsVector3.normalized;
				Float3 position = item.Position;
				list.Add(position.AsVector3 + normalized * shift);
				list3.Add(normalized);
				list2.Add(new Vector2((item.Position.x + 0.5f) * tillingAndOffset.x + tillingAndOffset.z, (item.Position.y + 0.5f) * tillingAndOffset.y + tillingAndOffset.w));
				list4.Add(num * 3 + num2);
				num2++;
			}
			num++;
			if (num > 21844)
			{
				flag = true;
				if (num > 715827882)
				{
					Debug.LogWarning("MeshProjection attempting to create extremely large mesh with over " + num.ToString("N0") + " triangles, which cannot be represented in a single mesh. The excess triangles will be discarded.");
					break;
				}
			}
		}
		Mesh mesh = AssetManager.Instance.NewMesh("MeshProjection");
		if (flag)
		{
			mesh.indexFormat = IndexFormat.UInt32;
		}
		mesh.vertices = list.ToArray();
		mesh.normals = list3.ToArray();
		mesh.uv = list2.ToArray();
		mesh.triangles = list4.ToArray();
		CalculateMeshTangents(mesh);
		return mesh;
	}
}
