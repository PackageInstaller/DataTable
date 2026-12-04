using System.Collections.Generic;
using System.Threading;
using IQIGame.Collections;
using IQIGame.Rendering;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Extension;

public sealed class Vegetation
{
	public class VegetationRenderingData
	{
		[BurstCompile]
		private struct LODGridCountJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> cullingResult;

			[ReadOnly]
			public NativeKeyValueArrays<VegetationGridKey, UnsafeList<float3x3>> pointsKeyValues;

			[ReadOnly]
			public NativeHashMap<VegetationGridKey, VegetationBlock.VegetationGridBounds> gridBoundsMap;

			public float3 cameraPosition;

			public float lod0SqrDistance;

			public float lod1SqrDistance;

			public float lod2SqrDistance;

			public int validLODMask;

			[WriteOnly]
			public NativeArray<int> gridLODIndices;

			[NativeDisableParallelForRestriction]
			public NativeArray<int> lodCounters;

			public void Execute(int index)
			{
				int num = cullingResult.get_Item(index);
				if (num <= 0)
				{
					gridLODIndices.set_Item(index, -1);
					return;
				}
				int gridLODLevel = GetGridLODLevel(index);
				gridLODIndices.set_Item(index, gridLODLevel);
				if (gridLODLevel == -1)
				{
					return;
				}
				if (gridLODLevel >= 0)
				{
					if (IsValidLOD(gridLODLevel))
					{
						AddCounter(gridLODLevel, num);
					}
					return;
				}
				UnsafeList<float3x3> unsafeList = pointsKeyValues.Values.get_Item(index);
				for (int i = 0; i < num; i++)
				{
					int pointLODLevel = GetPointLODLevel(unsafeList.get_Item(i).c0);
					if (IsValidLOD(pointLODLevel))
					{
						AddCounter(pointLODLevel, 1);
					}
				}
			}

			private int GetGridLODLevel(int gridIndex)
			{
				VegetationGridKey key = pointsKeyValues.Keys.get_Item(gridIndex);
				if (!gridBoundsMap.TryGetValue(key, out var item))
				{
					return -2;
				}
				int distanceLODLevel = GetDistanceLODLevel(GetClosestBoundsDistanceSq(item.Min, item.Max, cameraPosition));
				int distanceLODLevel2 = GetDistanceLODLevel(GetFarthestBoundsDistanceSq(item.Min, item.Max, cameraPosition));
				if (distanceLODLevel != distanceLODLevel2)
				{
					return -2;
				}
				return distanceLODLevel;
			}

			private int GetPointLODLevel(float3 point)
			{
				return GetDistanceLODLevel(GetHorizontalDistanceSq(point, cameraPosition));
			}

			private int GetDistanceLODLevel(float sqrDistance)
			{
				if (sqrDistance <= lod0SqrDistance)
				{
					return 0;
				}
				if (sqrDistance <= lod1SqrDistance)
				{
					return 1;
				}
				if (sqrDistance <= lod2SqrDistance)
				{
					return 2;
				}
				return -1;
			}

			private bool IsValidLOD(int lod)
			{
				if (lod >= 0 && lod < 3)
				{
					return (validLODMask & (1 << lod)) != 0;
				}
				return false;
			}

			private unsafe void AddCounter(int lod, int count)
			{
				int* unsafePtr = (int*)lodCounters.GetUnsafePtr();
				Interlocked.Add(ref unsafePtr[lod], count);
			}

			private static float GetClosestBoundsDistanceSq(float3 min, float3 max, float3 point)
			{
				float num;
				if (point.x < min.x)
				{
					num = min.x - point.x;
				}
				else
				{
					num = ((point.x > max.x) ? (point.x - max.x) : 0f);
				}
				float num2;
				if (point.z < min.z)
				{
					num2 = min.z - point.z;
				}
				else
				{
					num2 = ((point.z > max.z) ? (point.z - max.z) : 0f);
				}
				return num * num + num2 * num2;
			}

			private static float GetFarthestBoundsDistanceSq(float3 min, float3 max, float3 point)
			{
				float num = math.max(math.abs(point.x - min.x), math.abs(point.x - max.x));
				float num2 = math.max(math.abs(point.z - min.z), math.abs(point.z - max.z));
				return num * num + num2 * num2;
			}

			private static float GetHorizontalDistanceSq(float3 point, float3 cameraPosition)
			{
				float num = point.x - cameraPosition.x;
				float num2 = point.z - cameraPosition.z;
				return num * num + num2 * num2;
			}
		}

		[BurstCompile]
		private struct LODGridFillJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<int> cullingResult;

			[ReadOnly]
			public NativeKeyValueArrays<VegetationGridKey, UnsafeList<float3x3>> pointsKeyValues;

			[ReadOnly]
			public NativeArray<int> gridLODIndices;

			public float3 cameraPosition;

			public float lod0SqrDistance;

			public float lod1SqrDistance;

			public float lod2SqrDistance;

			public int validLODMask;

			[NativeDisableParallelForRestriction]
			public NativeArray<int> lodWriteOffsets;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3x3> lod0Points;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3x3> lod1Points;

			[NativeDisableParallelForRestriction]
			public NativeArray<float3x3> lod2Points;

			public void Execute(int index)
			{
				int num = cullingResult.get_Item(index);
				if (num <= 0)
				{
					return;
				}
				int num2 = gridLODIndices.get_Item(index);
				if (num2 == -1)
				{
					return;
				}
				UnsafeList<float3x3> unsafeList = pointsKeyValues.Values.get_Item(index);
				if (num2 >= 0)
				{
					if (IsValidLOD(num2))
					{
						for (int i = 0; i < num; i++)
						{
							WritePoint(num2, unsafeList.get_Item(i));
						}
					}
					return;
				}
				for (int j = 0; j < num; j++)
				{
					float3x3 point = unsafeList.get_Item(j);
					int pointLODLevel = GetPointLODLevel(point.c0);
					if (IsValidLOD(pointLODLevel))
					{
						WritePoint(pointLODLevel, point);
					}
				}
			}

			private int GetPointLODLevel(float3 point)
			{
				float horizontalDistanceSq = GetHorizontalDistanceSq(point, cameraPosition);
				if (horizontalDistanceSq <= lod0SqrDistance)
				{
					return 0;
				}
				if (horizontalDistanceSq <= lod1SqrDistance)
				{
					return 1;
				}
				if (horizontalDistanceSq <= lod2SqrDistance)
				{
					return 2;
				}
				return -1;
			}

			private bool IsValidLOD(int lod)
			{
				if (lod >= 0 && lod < 3)
				{
					return (validLODMask & (1 << lod)) != 0;
				}
				return false;
			}

			private unsafe void WritePoint(int lod, float3x3 point)
			{
				int* unsafePtr = (int*)lodWriteOffsets.GetUnsafePtr();
				int index = Interlocked.Increment(ref unsafePtr[lod]) - 1;
				switch (lod)
				{
				case 0:
					lod0Points.set_Item(index, point);
					break;
				case 1:
					lod1Points.set_Item(index, point);
					break;
				default:
					lod2Points.set_Item(index, point);
					break;
				}
			}

			private static float GetHorizontalDistanceSq(float3 point, float3 cameraPosition)
			{
				float num = point.x - cameraPosition.x;
				float num2 = point.z - cameraPosition.z;
				return num * num + num2 * num2;
			}
		}

		[BurstCompile]
		private struct LODSplitJob : IJobParallelFor
		{
			[ReadOnly]
			public NativeArray<float3x3> points;

			public float3 cameraPosition;

			public float lod0SqrDistance;

			public float lod1SqrDistance;

			public float lod2SqrDistance;

			[WriteOnly]
			public NativeArray<int> lodIndices;

			[NativeDisableParallelForRestriction]
			public NativeArray<int> lodCounters;

			public unsafe void Execute(int index)
			{
				float horizontalDistanceSq = GetHorizontalDistanceSq(points.get_Item(index).c0, cameraPosition);
				int num = -1;
				if (horizontalDistanceSq <= lod0SqrDistance)
				{
					num = 0;
				}
				else if (horizontalDistanceSq <= lod1SqrDistance)
				{
					num = 1;
				}
				else if (horizontalDistanceSq <= lod2SqrDistance)
				{
					num = 2;
				}
				lodIndices.set_Item(index, num);
				if (num >= 0)
				{
					int* unsafePtr = (int*)lodCounters.GetUnsafePtr();
					Interlocked.Increment(ref unsafePtr[num]);
				}
			}

			private static float GetHorizontalDistanceSq(float3 point, float3 cameraPosition)
			{
				float num = point.x - cameraPosition.x;
				float num2 = point.z - cameraPosition.z;
				return num * num + num2 * num2;
			}
		}

		private const int LODCount = 3;

		private const int MixedLOD = -2;

		private const int CullLOD = -1;

		private const float LOD0MaxDistance = 30f;

		private const float LOD1MaxDistance = 60f;

		private const float LOD2MaxDistance = 120f;

		private const int LODGridJobPointThreshold = 512;

		private readonly bool lodEnabled;

		private readonly Mesh[] lodMeshes = new Mesh[3];

		private readonly Material[] lodMaterials = new Material[3];

		private readonly List<Material> runtimeMaterials = new List<Material>(3);

		private readonly Dictionary<Material, Material> runtimeMaterialMap = new Dictionary<Material, Material>(3);

		private readonly Dictionary<Material, bool> originalMaterialInstancingMap = new Dictionary<Material, bool>(3);

		private readonly float lod0SqrDistance;

		private readonly float lod1SqrDistance;

		private readonly float lod2SqrDistance;

		private NativeHashMap<VegetationGridKey, UnsafeList<float3x3>> batchGridMap;

		private NativeHashMap<VegetationGridKey, VegetationBlock.VegetationGridBounds> batchGridBoundsMap;

		private NativeHashMap<VegetationGridKey, UnsafeList<float4>> batchGridPosMap;

		private NativeHashMap<VegetationGridKey, UnsafeList<float4>> batchGridColorMap;

		private NativeHashMap<VegetationGridKey, UnsafeList<float4>> batchGridGroundMap;

		private NativeKeyValueArrays<VegetationGridKey, UnsafeList<float3x3>> pointsKeyValues;

		private bool pointsKeyValuesCreated;

		private NativeList<float3x3> noCullingPoints;

		private NativeList<float4> noCullingPos;

		private NativeList<float4> noCullingColor;

		private NativeList<float4> noCullingGround;

		private NativeList<float4> instancingPos;

		private NativeList<float4> instancingColor;

		private NativeList<float4> instancingGround;

		private Vector4[] posInfoArr;

		private Vector4[] colorInfoArr;

		private Vector4[] groundInfoArr;

		private MaterialPropertyBlock property;

		private MaterialPropertyBlock indirectProperty;

		private ComputeBuffer pointsBuffer;

		private ComputeBuffer cullingBuffer;

		private ComputeBuffer argsBuffer;

		private readonly bool useD3D11OrderedUpload;

		private ComputeBuffer[] lodCullingBuffers;

		private ComputeBuffer[] lodArgsBuffers;

		private uint[][] lodArgs;

		private int lodBufferCapacity;

		private float lodReduceTimer;

		private uint[] args = new uint[5];

		private VegetationCulling cullingAction;

		private NativeList<float4>[] lodInstancingPos;

		private NativeList<float4>[] lodInstancingColor;

		private NativeList<float4>[] lodInstancingGround;

		private NativeList<float3x3>[] lodPointScratchLists;

		private NativeArray<int> gridLODIndicesScratch;

		private NativeArray<int> lodCountersScratch;

		private NativeArray<int> lodWriteOffsetsScratch;

		private NativeArray<float3x3> lod0PointsScratch;

		private NativeArray<float3x3> lod1PointsScratch;

		private NativeArray<float3x3> lod2PointsScratch;

		private NativeArray<float3x3> pointsUploadScratch;

		private NativeArray<int> pointLODIndicesScratch;

		private NativeArray<int> pointLODCountersScratch;

		private VegetationBlock.VegetationData previewSrcData;

		private float reduceTimer;

		private const float maxReduceTime = 5f;

		private const float expandRatio = 1.1f;

		private const float reduceRatio = 1.2f;

		private static readonly Vector4[] AlwaysVisiblePlanes = new Vector4[6]
		{
			new Vector4(1f, 0f, 0f, 1000000f),
			new Vector4(-1f, 0f, 0f, 1000000f),
			new Vector4(0f, 1f, 0f, 1000000f),
			new Vector4(0f, -1f, 0f, 1000000f),
			new Vector4(0f, 0f, 1f, 1000000f),
			new Vector4(0f, 0f, -1f, 1000000f)
		};

		public Mesh DrawingMesh { get; private set; }

		public Material DrawingMaterial { get; private set; }

		public VegetationRenderingData(VegetationBlock.DrawingData drawingData)
		{
			useD3D11OrderedUpload = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Direct3D11;
			DrawingMesh = drawingData.DrawingMesh;
			DrawingMaterial = CloneRuntimeMaterial(drawingData.DrawingMaterial);
			lodEnabled = drawingData.UseLOD && drawingData.DrawingMesh != null && drawingData.DrawingMaterial != null;
			SetupLODLevels(drawingData);
			for (int i = 0; i < 3; i++)
			{
				_ = lodMaterials[i] == null;
			}
			lod0SqrDistance = 900f;
			lod1SqrDistance = 3600f;
			lod2SqrDistance = 14400f;
			batchGridMap = new NativeHashMap<VegetationGridKey, UnsafeList<float3x3>>(0, Allocator.Persistent);
			batchGridBoundsMap = new NativeHashMap<VegetationGridKey, VegetationBlock.VegetationGridBounds>(0, Allocator.Persistent);
			batchGridPosMap = new NativeHashMap<VegetationGridKey, UnsafeList<float4>>(0, Allocator.Persistent);
			batchGridColorMap = new NativeHashMap<VegetationGridKey, UnsafeList<float4>>(0, Allocator.Persistent);
			batchGridGroundMap = new NativeHashMap<VegetationGridKey, UnsafeList<float4>>(0, Allocator.Persistent);
			noCullingPoints = new NativeList<float3x3>(Allocator.Persistent);
			noCullingPos = new NativeList<float4>(Allocator.Persistent);
			noCullingColor = new NativeList<float4>(Allocator.Persistent);
			noCullingGround = new NativeList<float4>(Allocator.Persistent);
			instancingPos = new NativeList<float4>(Allocator.Persistent);
			instancingColor = new NativeList<float4>(Allocator.Persistent);
			instancingGround = new NativeList<float4>(Allocator.Persistent);
			lodInstancingPos = new NativeList<float4>[3];
			lodInstancingColor = new NativeList<float4>[3];
			lodInstancingGround = new NativeList<float4>[3];
			lodPointScratchLists = new NativeList<float3x3>[3];
			lodCullingBuffers = new ComputeBuffer[3];
			lodArgsBuffers = new ComputeBuffer[3];
			lodArgs = new uint[3][];
			lodCountersScratch = new NativeArray<int>(3, Allocator.Persistent);
			lodWriteOffsetsScratch = new NativeArray<int>(3, Allocator.Persistent);
			pointLODCountersScratch = new NativeArray<int>(3, Allocator.Persistent);
			for (int j = 0; j < 3; j++)
			{
				lodInstancingPos[j] = new NativeList<float4>(Allocator.Persistent);
				lodInstancingColor[j] = new NativeList<float4>(Allocator.Persistent);
				lodInstancingGround[j] = new NativeList<float4>(Allocator.Persistent);
				lodPointScratchLists[j] = new NativeList<float3x3>(Allocator.Persistent);
				lodArgs[j] = new uint[5];
			}
			posInfoArr = new Vector4[GameRender.MaxInstancedCount];
			colorInfoArr = new Vector4[GameRender.MaxInstancedCount];
			groundInfoArr = new Vector4[GameRender.MaxInstancedCount];
			property = new MaterialPropertyBlock();
			indirectProperty = new MaterialPropertyBlock();
			cullingAction = new VegetationCulling();
			reduceTimer = 0f;
		}

		private Material CloneRuntimeMaterial(Material source)
		{
			if (source == null)
			{
				return null;
			}
			if (Application.isPlaying)
			{
				if (!originalMaterialInstancingMap.ContainsKey(source))
				{
					originalMaterialInstancingMap.Add(source, source.enableInstancing);
				}
				source.enableInstancing = true;
				return source;
			}
			if (runtimeMaterialMap.TryGetValue(source, out var value))
			{
				return value;
			}
			Material material = new Material(source)
			{
				name = source.name + " (Vegetation Runtime)",
				hideFlags = HideFlags.HideAndDontSave,
				enableInstancing = true
			};
			runtimeMaterialMap.Add(source, material);
			runtimeMaterials.Add(material);
			return material;
		}

		private void SetupLODLevels(VegetationBlock.DrawingData drawingData)
		{
			if (!lodEnabled)
			{
				lodMeshes[0] = DrawingMesh;
				lodMaterials[0] = DrawingMaterial;
				return;
			}
			if (drawingData.LODMask == 0)
			{
				lodMeshes[0] = DrawingMesh;
				lodMeshes[1] = drawingData.LOD1Mesh;
				lodMeshes[2] = drawingData.LOD2Mesh;
				lodMaterials[0] = DrawingMaterial;
				lodMaterials[1] = CloneRuntimeMaterial(drawingData.LOD1Material);
				lodMaterials[2] = CloneRuntimeMaterial(drawingData.LOD2Material);
				return;
			}
			if ((drawingData.LODMask & 1) != 0)
			{
				lodMeshes[0] = DrawingMesh;
				lodMaterials[0] = DrawingMaterial;
			}
			if ((drawingData.LODMask & 2) != 0)
			{
				lodMeshes[1] = ((drawingData.LOD1Mesh != null) ? drawingData.LOD1Mesh : DrawingMesh);
				lodMaterials[1] = ((drawingData.LOD1Material != null) ? CloneRuntimeMaterial(drawingData.LOD1Material) : DrawingMaterial);
			}
			if ((drawingData.LODMask & 4) != 0)
			{
				lodMeshes[2] = ((drawingData.LOD2Mesh != null) ? drawingData.LOD2Mesh : DrawingMesh);
				lodMaterials[2] = ((drawingData.LOD2Material != null) ? CloneRuntimeMaterial(drawingData.LOD2Material) : DrawingMaterial);
			}
		}

		public void Dispose()
		{
			if (batchGridMap.IsCreated)
			{
				foreach (KeyValue<VegetationGridKey, UnsafeList<float3x3>> item in batchGridMap)
				{
					item.Value.Dispose();
				}
				batchGridMap.Dispose();
			}
			if (batchGridBoundsMap.IsCreated)
			{
				batchGridBoundsMap.Dispose();
			}
			DisposeFloat4GridMap(batchGridPosMap);
			DisposeFloat4GridMap(batchGridColorMap);
			DisposeFloat4GridMap(batchGridGroundMap);
			if (pointsKeyValuesCreated)
			{
				pointsKeyValues.Dispose();
				pointsKeyValuesCreated = false;
			}
			if (noCullingPoints.IsCreated)
			{
				noCullingPoints.Dispose();
			}
			if (noCullingPos.IsCreated)
			{
				noCullingPos.Dispose();
			}
			if (noCullingColor.IsCreated)
			{
				noCullingColor.Dispose();
			}
			if (noCullingGround.IsCreated)
			{
				noCullingGround.Dispose();
			}
			if (instancingPos.IsCreated)
			{
				instancingPos.Dispose();
			}
			if (instancingColor.IsCreated)
			{
				instancingColor.Dispose();
			}
			if (instancingGround.IsCreated)
			{
				instancingGround.Dispose();
			}
			if (lodInstancingPos != null)
			{
				for (int i = 0; i < 3; i++)
				{
					if (lodInstancingPos[i].IsCreated)
					{
						lodInstancingPos[i].Dispose();
					}
					if (lodInstancingColor[i].IsCreated)
					{
						lodInstancingColor[i].Dispose();
					}
					if (lodInstancingGround[i].IsCreated)
					{
						lodInstancingGround[i].Dispose();
					}
					if (lodPointScratchLists[i].IsCreated)
					{
						lodPointScratchLists[i].Dispose();
					}
				}
			}
			cullingAction?.Dispose();
			DisposeScratchArray(ref gridLODIndicesScratch);
			DisposeScratchArray(ref lodCountersScratch);
			DisposeScratchArray(ref lodWriteOffsetsScratch);
			DisposeScratchArray(ref lod0PointsScratch);
			DisposeScratchArray(ref lod1PointsScratch);
			DisposeScratchArray(ref lod2PointsScratch);
			DisposeScratchArray(ref pointsUploadScratch);
			DisposeScratchArray(ref pointLODIndicesScratch);
			DisposeScratchArray(ref pointLODCountersScratch);
			ReleaseBuffer();
			DestroyRuntimeMaterials();
		}

		private void DestroyRuntimeMaterials()
		{
			for (int i = 0; i < runtimeMaterials.Count; i++)
			{
				Material material = runtimeMaterials.get_Item(i);
				if (!(material == null))
				{
					if (Application.isPlaying)
					{
						Object.Destroy(material);
					}
					else
					{
						Object.DestroyImmediate(material);
					}
				}
			}
			runtimeMaterialMap.Clear();
			runtimeMaterials.Clear();
			foreach (KeyValuePair<Material, bool> item in originalMaterialInstancingMap)
			{
				if (item.Key != null)
				{
					item.Key.enableInstancing = item.Value;
				}
			}
			originalMaterialInstancingMap.Clear();
		}

		private void ReleaseBuffer()
		{
			pointsBuffer?.Release();
			pointsBuffer = null;
			cullingBuffer?.Release();
			cullingBuffer = null;
			argsBuffer?.Release();
			argsBuffer = null;
			if (lodCullingBuffers != null)
			{
				for (int i = 0; i < 3; i++)
				{
					lodCullingBuffers[i]?.Release();
					lodCullingBuffers[i] = null;
					lodArgsBuffers[i]?.Release();
					lodArgsBuffers[i] = null;
				}
			}
			lodBufferCapacity = 0;
			lodReduceTimer = 0f;
		}

		private void DisposeFloat4GridMap(NativeHashMap<VegetationGridKey, UnsafeList<float4>> map)
		{
			if (!map.IsCreated)
			{
				return;
			}
			foreach (KeyValue<VegetationGridKey, UnsafeList<float4>> item in map)
			{
				item.Value.Dispose();
			}
			map.Dispose();
		}

		public void SetPreview(VegetationBlock.VegetationData preview)
		{
			previewSrcData = preview;
		}

		public void AddGridsData(NativeHashMap<VegetationGridKey, UnsafeList<float3x3>> grids, NativeHashMap<VegetationGridKey, VegetationBlock.VegetationGridBounds> gridBounds, bool supportBuffer)
		{
			if (!grids.IsCreated)
			{
				return;
			}
			foreach (KeyValue<VegetationGridKey, UnsafeList<float3x3>> item3 in grids)
			{
				VegetationGridKey key = item3.Key;
				if (!batchGridMap.TryGetValue(key, out var item))
				{
					item = new UnsafeList<float3x3>(0, Allocator.Persistent);
					batchGridMap.TryAdd(key, item);
				}
				UnsafeList<float3x3> destination = batchGridMap.get_Item(key);
				NativeContainerEx.AddRangeList(item3.Value, ref destination);
				batchGridMap.set_Item(key, destination);
				if (!supportBuffer && !lodEnabled)
				{
					AddGridInstancingData(key, item3.Value);
				}
				if (gridBounds.IsCreated && gridBounds.TryGetValue(key, out var item2))
				{
					AddGridBounds(key, item2);
				}
			}
		}

		private void AddGridInstancingData(VegetationGridKey cell, UnsafeList<float3x3> points)
		{
			if (!batchGridPosMap.TryGetValue(cell, out var item))
			{
				item = new UnsafeList<float4>(0, Allocator.Persistent);
				batchGridPosMap.TryAdd(cell, item);
			}
			if (!batchGridColorMap.TryGetValue(cell, out var item2))
			{
				item2 = new UnsafeList<float4>(0, Allocator.Persistent);
				batchGridColorMap.TryAdd(cell, item2);
			}
			if (!batchGridGroundMap.TryGetValue(cell, out var item3))
			{
				item3 = new UnsafeList<float4>(0, Allocator.Persistent);
				batchGridGroundMap.TryAdd(cell, item3);
			}
			int length = item.Length;
			int length2 = points.Length;
			item.Resize(length + length2);
			item2.Resize(length + length2);
			item3.Resize(length + length2);
			for (int i = 0; i < length2; i++)
			{
				float3x3 float3x5 = points.get_Item(i);
				item.set_Item(length + i, new float4(float3x5.c0, 0f));
				item2.set_Item(length + i, new float4(float3x5.c1, 0f));
				item3.set_Item(length + i, new float4(float3x5.c2, 0f));
			}
			batchGridPosMap.set_Item(cell, item);
			batchGridColorMap.set_Item(cell, item2);
			batchGridGroundMap.set_Item(cell, item3);
		}

		private void AddGridBounds(VegetationGridKey cell, VegetationBlock.VegetationGridBounds incomingBounds)
		{
			if (!batchGridBoundsMap.TryGetValue(cell, out var item))
			{
				batchGridBoundsMap.TryAdd(cell, incomingBounds);
				return;
			}
			item.Min = math.min(item.Min, incomingBounds.Min);
			item.Max = math.max(item.Max, incomingBounds.Max);
			batchGridBoundsMap.set_Item(cell, item);
		}

		public void AddPointsData(NativeList<float3x3> points, bool supportBuffer)
		{
			if (supportBuffer || lodEnabled)
			{
				noCullingPoints.AddRange(points);
			}
			if (!supportBuffer && !lodEnabled)
			{
				AddInstancingPoints(points, ref noCullingPos, ref noCullingColor, ref noCullingGround);
			}
		}

		private void AddInstancingPoints(NativeList<float3x3> points, ref NativeList<float4> posList, ref NativeList<float4> colorList, ref NativeList<float4> groundList)
		{
			int length = posList.Length;
			int length2 = points.Length;
			posList.Resize(length + length2, NativeArrayOptions.UninitializedMemory);
			colorList.Resize(length + length2, NativeArrayOptions.UninitializedMemory);
			groundList.Resize(length + length2, NativeArrayOptions.UninitializedMemory);
			for (int i = 0; i < length2; i++)
			{
				float3x3 float3x5 = points.get_Item(i);
				posList.set_Item(length + i, new float4(float3x5.c0, 0f));
				colorList.set_Item(length + i, new float4(float3x5.c1, 0f));
				groundList.set_Item(length + i, new float4(float3x5.c2, 0f));
			}
		}

		private void SetInstancingPoints(NativeArray<float3x3> points, ref NativeList<float4> posList, ref NativeList<float4> colorList, ref NativeList<float4> groundList)
		{
			posList.Clear();
			colorList.Clear();
			groundList.Clear();
			int length = points.Length;
			if (length > posList.Capacity)
			{
				posList.Capacity = length;
				colorList.Capacity = length;
				groundList.Capacity = length;
			}
			for (int i = 0; i < length; i++)
			{
				float3x3 float3x5 = points.get_Item(i);
				posList.Add(new float4(float3x5.c0, 0f));
				colorList.Add(new float4(float3x5.c1, 0f));
				groundList.Add(new float4(float3x5.c2, 0f));
			}
		}

		public void DrawPoints(CommandBuffer cmd, ComputeShader cs, int passIndex, bool supportBuffer, bool computeCulling, Matrix4x4[] emptyMatrix, Vector3 cameraPosition)
		{
			if (lodEnabled)
			{
				DrawLODPoints(cmd, cs, passIndex, supportBuffer, computeCulling, emptyMatrix, cameraPosition);
				return;
			}
			if (!supportBuffer)
			{
				if (previewSrcData != null)
				{
					SetInstancingPoints(previewSrcData.NativePointsData.AsArray(), ref instancingPos, ref instancingColor, ref instancingGround);
					DrawInstacing(cmd, passIndex, emptyMatrix, instancingPos, instancingColor, instancingGround);
				}
				else
				{
					DrawInstacing(cmd, passIndex, emptyMatrix, noCullingPos, noCullingColor, noCullingGround);
				}
				return;
			}
			NativeList<float3x3> nativeList = ((previewSrcData == null) ? noCullingPoints : previewSrcData.NativePointsData);
			int length = nativeList.Length;
			if (length >= 1)
			{
				ResetBuffer(length, culling: false);
				UploadPointsBuffer(cmd, nativeList.AsArray(), length);
				DrawIndirect(cmd, passIndex, culling: false);
			}
		}

		private bool AllocateBatchedMap()
		{
			if (!batchGridMap.IsCreated || batchGridMap.IsEmpty)
			{
				return false;
			}
			if (pointsKeyValuesCreated)
			{
				return pointsKeyValues.Length > 0;
			}
			pointsKeyValues = batchGridMap.GetKeyValueArrays(Allocator.Persistent);
			pointsKeyValuesCreated = true;
			return pointsKeyValues.Length > 0;
		}

		public void DrawGrids(CommandBuffer cmd, ComputeShader cs, Vector4[] cullingPlanes, int passIndex, bool supportBuffer, bool computeCulling, Matrix4x4[] emptyMatrix, Vector3 cameraPosition)
		{
			if (!AllocateBatchedMap())
			{
				return;
			}
			NativeArray<int> cullingResult = default;
			int num = cullingAction.GridCulling(cullingPlanes, pointsKeyValues, batchGridBoundsMap, out cullingResult);
			if (num < 1)
			{
				return;
			}
			if (lodEnabled)
			{
				DrawLODGrids(cmd, cs, cullingPlanes, cullingResult, num, passIndex, supportBuffer, computeCulling, emptyMatrix, cameraPosition);
			}
			else if (supportBuffer)
			{
				PrepareBuffer(num);
				SetBufferData(cmd, cullingResult, num);
				if (computeCulling)
				{
					BufferCulling(cmd, cs, cullingPlanes, num);
					DrawIndirect(cmd, passIndex, culling: true);
				}
				else
				{
					SetIndirectInstanceCount(cmd, num);
					DrawIndirect(cmd, passIndex, culling: false);
				}
			}
			else
			{
				SetInstancingData(cullingResult, num);
				DrawInstacing(cmd, passIndex, emptyMatrix, instancingPos, instancingColor, instancingGround);
			}
		}

		private void DrawLODPoints(CommandBuffer cmd, ComputeShader cs, int passIndex, bool supportBuffer, bool computeCulling, Matrix4x4[] emptyMatrix, Vector3 cameraPosition)
		{
			NativeList<float3x3> nativeList = ((previewSrcData == null) ? noCullingPoints : previewSrcData.NativePointsData);
			int length = nativeList.Length;
			if (length >= 1)
			{
				if (supportBuffer & computeCulling)
				{
					ResetBuffer(length, culling: false);
					UploadPointsBuffer(cmd, nativeList.AsArray(), length);
					DrawLODIndirect(cmd, cs, null, passIndex, length, exactFrustumCulling: false, cameraPosition);
				}
				else
				{
					SplitLODPointsToInstancingLists(nativeList.AsArray(), cameraPosition);
					DrawLODInstancing(cmd, passIndex, emptyMatrix);
				}
			}
		}

		private void DrawLODGrids(CommandBuffer cmd, ComputeShader cs, Vector4[] cullingPlanes, NativeArray<int> cullingResult, int pointCount, int passIndex, bool supportBuffer, bool computeCulling, Matrix4x4[] emptyMatrix, Vector3 cameraPosition)
		{
			NativeList<float3x3>[] lODPointScratchLists = GetLODPointScratchLists();
			BuildLODPointListsFromGrids(cullingResult, pointCount, cameraPosition, lODPointScratchLists);
			if (supportBuffer)
			{
				DrawLODPointListsIndirect(cmd, passIndex, lODPointScratchLists);
				return;
			}
			FillLODInstancingLists(lODPointScratchLists);
			DrawLODInstancing(cmd, passIndex, emptyMatrix);
		}

		private NativeList<float3x3>[] GetLODPointScratchLists()
		{
			for (int i = 0; i < 3; i++)
			{
				lodPointScratchLists[i].Clear();
			}
			return lodPointScratchLists;
		}

		private void BuildLODPointListsFromGrids(NativeArray<int> cullingResult, int pointCount, Vector3 cameraPosition, NativeList<float3x3>[] lodPointLists)
		{
			if (pointCount >= 512)
			{
				BuildLODPointListsFromGridsJob(cullingResult, cameraPosition, lodPointLists);
			}
			else
			{
				BuildLODPointListsFromGridsMainThread(cullingResult, cameraPosition, lodPointLists);
			}
		}

		private void BuildLODPointListsFromGridsMainThread(NativeArray<int> cullingResult, Vector3 cameraPosition, NativeList<float3x3>[] lodPointLists)
		{
			float3 cameraPosition2 = new float3(cameraPosition.x, cameraPosition.y, cameraPosition.z);
			for (int i = 0; i < cullingResult.Length; i++)
			{
				int num = cullingResult.get_Item(i);
				if (num <= 0)
				{
					continue;
				}
				int gridLODLevel = GetGridLODLevel(i, cameraPosition2);
				if (gridLODLevel == -1)
				{
					continue;
				}
				UnsafeList<float3x3> src = pointsKeyValues.Values.get_Item(i);
				if (gridLODLevel >= 0)
				{
					if (HasLODLevel(gridLODLevel))
					{
						AddUnsafeListRangeToLOD(src, num, ref lodPointLists[gridLODLevel]);
					}
					continue;
				}
				for (int j = 0; j < num; j++)
				{
					float3x3 value = src.get_Item(j);
					int pointLODLevel = GetPointLODLevel(value.c0, cameraPosition2);
					if (pointLODLevel >= 0 && HasLODLevel(pointLODLevel))
					{
						lodPointLists[pointLODLevel].Add(in value);
					}
				}
			}
		}

		private void BuildLODPointListsFromGridsJob(NativeArray<int> cullingResult, Vector3 cameraPosition, NativeList<float3x3>[] lodPointLists)
		{
			int length = cullingResult.Length;
			EnsureScratchCapacity(ref gridLODIndicesScratch, length);
			ClearScratchCounters(lodCountersScratch);
			int validLODMask = GetValidLODMask();
			float3 cameraPosition2 = new float3(cameraPosition.x, cameraPosition.y, cameraPosition.z);
			new LODGridCountJob
			{
				cullingResult = cullingResult,
				pointsKeyValues = pointsKeyValues,
				gridBoundsMap = batchGridBoundsMap,
				cameraPosition = cameraPosition2,
				lod0SqrDistance = lod0SqrDistance,
				lod1SqrDistance = lod1SqrDistance,
				lod2SqrDistance = lod2SqrDistance,
				validLODMask = validLODMask,
				gridLODIndices = gridLODIndicesScratch,
				lodCounters = lodCountersScratch
			}.Schedule(length, 32).Complete();
			int num = lodCountersScratch.get_Item(0);
			int num2 = lodCountersScratch.get_Item(1);
			int num3 = lodCountersScratch.get_Item(2);
			EnsureScratchCapacity(ref lod0PointsScratch, num);
			EnsureScratchCapacity(ref lod1PointsScratch, num2);
			EnsureScratchCapacity(ref lod2PointsScratch, num3);
			ClearScratchCounters(lodWriteOffsetsScratch);
			NativeArray<float3x3> subArray = lod0PointsScratch.GetSubArray(0, num);
			NativeArray<float3x3> subArray2 = lod1PointsScratch.GetSubArray(0, num2);
			NativeArray<float3x3> subArray3 = lod2PointsScratch.GetSubArray(0, num3);
			new LODGridFillJob
			{
				cullingResult = cullingResult,
				pointsKeyValues = pointsKeyValues,
				cameraPosition = cameraPosition2,
				lod0SqrDistance = lod0SqrDistance,
				lod1SqrDistance = lod1SqrDistance,
				lod2SqrDistance = lod2SqrDistance,
				validLODMask = validLODMask,
				gridLODIndices = gridLODIndicesScratch,
				lodWriteOffsets = lodWriteOffsetsScratch,
				lod0Points = subArray,
				lod1Points = subArray2,
				lod2Points = subArray3
			}.Schedule(length, 32).Complete();
			AddNativeArrayToLODList(subArray, ref lodPointLists[0]);
			AddNativeArrayToLODList(subArray2, ref lodPointLists[1]);
			AddNativeArrayToLODList(subArray3, ref lodPointLists[2]);
		}

		private static void EnsureScratchCapacity<T>(ref NativeArray<T> array, int requiredLength) where T : struct
		{
			if (!array.IsCreated || array.Length < requiredLength)
			{
				int num = (array.IsCreated ? array.Length : 0);
				int length = Mathf.Max(requiredLength, Mathf.Max(1, num * 2));
				DisposeScratchArray(ref array);
				array = new NativeArray<T>(length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			}
		}

		private static void DisposeScratchArray<T>(ref NativeArray<T> array) where T : struct
		{
			if (array.IsCreated)
			{
				array.Dispose();
			}
			array = default;
		}

		private static void ClearScratchCounters(NativeArray<int> counters)
		{
			for (int i = 0; i < counters.Length; i++)
			{
				counters.set_Item(i, 0);
			}
		}

		private int GetValidLODMask()
		{
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				if (HasLODLevel(i))
				{
					num |= 1 << i;
				}
			}
			return num;
		}

		private static void AddNativeArrayToLODList(NativeArray<float3x3> src, ref NativeList<float3x3> dst)
		{
			int length = src.Length;
			if (length >= 1)
			{
				int length2 = dst.Length;
				dst.Resize(length2 + length, NativeArrayOptions.UninitializedMemory);
				NativeArray<float3x3>.Copy(src, 0, dst.AsArray(), length2, length);
			}
		}

		private int GetGridLODLevel(int gridIndex, float3 cameraPosition)
		{
			VegetationGridKey key = pointsKeyValues.Keys.get_Item(gridIndex);
			if (!batchGridBoundsMap.TryGetValue(key, out var item))
			{
				return -2;
			}
			int distanceLODLevel = GetDistanceLODLevel(GetClosestBoundsDistanceSq(item.Min, item.Max, cameraPosition));
			int distanceLODLevel2 = GetDistanceLODLevel(GetFarthestBoundsDistanceSq(item.Min, item.Max, cameraPosition));
			if (distanceLODLevel != distanceLODLevel2)
			{
				return -2;
			}
			return distanceLODLevel;
		}

		private static float GetClosestBoundsDistanceSq(float3 min, float3 max, float3 point)
		{
			float num;
			if (point.x < min.x)
			{
				num = min.x - point.x;
			}
			else
			{
				num = ((point.x > max.x) ? (point.x - max.x) : 0f);
			}
			float num2;
			if (point.z < min.z)
			{
				num2 = min.z - point.z;
			}
			else
			{
				num2 = ((point.z > max.z) ? (point.z - max.z) : 0f);
			}
			return num * num + num2 * num2;
		}

		private static float GetFarthestBoundsDistanceSq(float3 min, float3 max, float3 point)
		{
			float num = math.max(math.abs(point.x - min.x), math.abs(point.x - max.x));
			float num2 = math.max(math.abs(point.z - min.z), math.abs(point.z - max.z));
			return num * num + num2 * num2;
		}

		private int GetPointLODLevel(float3 point, float3 cameraPosition)
		{
			return GetDistanceLODLevel(GetHorizontalDistanceSq(point, cameraPosition));
		}

		private static float GetHorizontalDistanceSq(float3 point, float3 cameraPosition)
		{
			float num = point.x - cameraPosition.x;
			float num2 = point.z - cameraPosition.z;
			return num * num + num2 * num2;
		}

		private int GetDistanceLODLevel(float sqrDistance)
		{
			if (sqrDistance <= lod0SqrDistance)
			{
				return 0;
			}
			if (sqrDistance <= lod1SqrDistance)
			{
				return 1;
			}
			if (sqrDistance <= lod2SqrDistance)
			{
				return 2;
			}
			return -1;
		}

		private bool HasLODLevel(int lod)
		{
			if (lod >= 0 && lod < 3 && lodMeshes[lod] != null)
			{
				return lodMaterials[lod] != null;
			}
			return false;
		}

		private void AddUnsafeListRangeToLOD(UnsafeList<float3x3> src, int length, ref NativeList<float3x3> dst)
		{
			for (int i = 0; i < length; i++)
			{
				dst.Add(src.get_Item(i));
			}
		}

		private void FillLODInstancingLists(NativeList<float3x3>[] lodPointLists)
		{
			ClearLODInstancingLists();
			for (int i = 0; i < 3; i++)
			{
				int length = lodPointLists[i].Length;
				if (length >= 1)
				{
					if (length > lodInstancingPos[i].Capacity)
					{
						lodInstancingPos[i].Capacity = length;
						lodInstancingColor[i].Capacity = length;
						lodInstancingGround[i].Capacity = length;
					}
					NativeArray<float3x3> nativeArray = lodPointLists[i].AsArray();
					for (int j = 0; j < length; j++)
					{
						float3x3 float3x5 = nativeArray.get_Item(j);
						lodInstancingPos[i].Add(new float4(float3x5.c0, 0f));
						lodInstancingColor[i].Add(new float4(float3x5.c1, 0f));
						lodInstancingGround[i].Add(new float4(float3x5.c2, 0f));
					}
				}
			}
		}

		private void DrawLODPointListsIndirect(CommandBuffer cmd, int passIndex, NativeList<float3x3>[] lodPointLists)
		{
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				if (lodPointLists[i].Length > num)
				{
					num = lodPointLists[i].Length;
				}
			}
			if (num < 1)
			{
				return;
			}
			PrepareLODBuffers(num);
			for (int j = 0; j < 3; j++)
			{
				int length = lodPointLists[j].Length;
				if (length < 1)
				{
					continue;
				}
				Mesh mesh = lodMeshes[j];
				Material material = lodMaterials[j];
				if (!(mesh == null) && !(material == null))
				{
					if (useD3D11OrderedUpload)
					{
						cmd.SetBufferData(lodCullingBuffers[j], lodPointLists[j].AsArray(), 0, 0, length);
					}
					else
					{
						lodCullingBuffers[j].SetData(lodPointLists[j].AsArray(), 0, 0, length);
					}
					lodArgs[j][0] = mesh.GetIndexCount(0);
					lodArgs[j][1] = (uint)length;
					lodArgs[j][2] = mesh.GetIndexStart(0);
					lodArgs[j][3] = mesh.GetBaseVertex(0);
					lodArgs[j][4] = 0u;
					if (useD3D11OrderedUpload)
					{
						cmd.SetBufferData(lodArgsBuffers[j], lodArgs[j]);
					}
					else
					{
						lodArgsBuffers[j].SetData(lodArgs[j]);
					}
					indirectProperty.Clear();
					indirectProperty.SetBuffer(GameRender.ShaderKeywords.VegetaionPointsInfo, lodCullingBuffers[j]);
					cmd.DrawMeshInstancedIndirect(mesh, 0, material, passIndex, lodArgsBuffers[j], 0, indirectProperty);
				}
			}
		}

		private void SplitLODPointsToInstancingLists(NativeArray<float3x3> points, Vector3 cameraPosition)
		{
			ClearLODInstancingLists();
			int length = points.Length;
			if (length < 1)
			{
				return;
			}
			EnsureScratchCapacity(ref pointLODIndicesScratch, length);
			ClearScratchCounters(pointLODCountersScratch);
			new LODSplitJob
			{
				points = points,
				cameraPosition = new float3(cameraPosition.x, cameraPosition.y, cameraPosition.z),
				lod0SqrDistance = lod0SqrDistance,
				lod1SqrDistance = lod1SqrDistance,
				lod2SqrDistance = lod2SqrDistance,
				lodIndices = pointLODIndicesScratch,
				lodCounters = pointLODCountersScratch
			}.Schedule(length, 64).Complete();
			for (int i = 0; i < 3; i++)
			{
				int num = pointLODCountersScratch.get_Item(i);
				if (num > lodInstancingPos[i].Capacity)
				{
					lodInstancingPos[i].Capacity = num;
					lodInstancingColor[i].Capacity = num;
					lodInstancingGround[i].Capacity = num;
				}
			}
			for (int j = 0; j < length; j++)
			{
				int num2 = pointLODIndicesScratch.get_Item(j);
				if (num2 >= 0 && num2 < 3)
				{
					float3x3 float3x5 = points.get_Item(j);
					lodInstancingPos[num2].Add(new float4(float3x5.c0, 0f));
					lodInstancingColor[num2].Add(new float4(float3x5.c1, 0f));
					lodInstancingGround[num2].Add(new float4(float3x5.c2, 0f));
				}
			}
		}

		private void ClearLODInstancingLists()
		{
			for (int i = 0; i < 3; i++)
			{
				lodInstancingPos[i].Clear();
				lodInstancingColor[i].Clear();
				lodInstancingGround[i].Clear();
			}
		}

		private void DrawLODInstancing(CommandBuffer cmd, int passIndex, Matrix4x4[] emptyMatrix)
		{
			for (int i = 0; i < 3; i++)
			{
				Mesh mesh = lodMeshes[i];
				Material material = lodMaterials[i];
				if (!(mesh == null) && !(material == null))
				{
					DrawInstacing(cmd, passIndex, emptyMatrix, lodInstancingPos[i], lodInstancingColor[i], lodInstancingGround[i], mesh, material);
				}
			}
		}

		private void PrepareBuffer(int pointCount)
		{
			reduceTimer += Time.deltaTime;
			int num = pointsBuffer?.count ?? 0;
			if (pointCount > num)
			{
				num = (int)((float)pointCount * 1.1f);
			}
			else if (pointCount < num && reduceTimer >= 5f)
			{
				int num2 = (int)((float)pointCount * 1.2f);
				if (num > num2)
				{
					num = num2;
					reduceTimer = 0f;
				}
			}
			ResetBuffer(num, culling: true);
		}

		private void ResetBuffer(int count, bool culling)
		{
			int num = pointsBuffer?.count ?? 0;
			if (count == num && count > 0)
			{
				return;
			}
			ReleaseBuffer();
			if (count >= 1)
			{
				if (useD3D11OrderedUpload)
				{
					pointsBuffer = new ComputeBuffer(count, 36, ComputeBufferType.Structured);
				}
				else
				{
					pointsBuffer = new ComputeBuffer(count, 36, ComputeBufferType.Counter, ComputeBufferMode.Dynamic);
				}
				if (culling)
				{
					cullingBuffer = new ComputeBuffer(count, 36, ComputeBufferType.Append);
				}
				argsBuffer = new ComputeBuffer(1, args.Length * 4, ComputeBufferType.DrawIndirect);
				args[0] = DrawingMesh.GetIndexCount(0);
				args[1] = (uint)count;
				args[2] = DrawingMesh.GetIndexStart(0);
				args[3] = DrawingMesh.GetBaseVertex(0);
				argsBuffer.SetData(args);
			}
		}

		private void SetBufferData(CommandBuffer cmd, NativeArray<int> cullingResult, int pointCount)
		{
			if (pointsBuffer == null || pointsBuffer.count < 1)
			{
				return;
			}
			if (previewSrcData != null)
			{
				NativeArray<float3x3> source = previewSrcData.NativePointsData.AsArray();
				UploadPointsBuffer(cmd, source, source.Length);
				return;
			}
			EnsureScratchCapacity(ref pointsUploadScratch, pointCount);
			NativeArray<float3x3> dest = pointsUploadScratch.GetSubArray(0, pointCount);
			int num = 0;
			for (int i = 0; i < cullingResult.Length; i++)
			{
				int num2 = cullingResult.get_Item(i);
				if (num2 > 0)
				{
					NativeContainerEx.CopyRangeFromUnsafeList(pointsKeyValues.Values.get_Item(i), 0, num2, num, ref dest);
					num += num2;
				}
			}
			UploadPointsBuffer(cmd, pointsUploadScratch, pointCount);
		}

		private void UploadPointsBuffer(CommandBuffer cmd, NativeArray<float3x3> source, int count)
		{
			if (useD3D11OrderedUpload)
			{
				cmd.SetBufferData(pointsBuffer, source, 0, 0, count);
			}
			else
			{
				pointsBuffer.SetData(source, 0, 0, count);
			}
		}

		private void SetIndirectInstanceCount(CommandBuffer cmd, int pointCount)
		{
			args[1] = (uint)pointCount;
			if (useD3D11OrderedUpload)
			{
				cmd.SetBufferData(argsBuffer, args);
			}
			else
			{
				argsBuffer.SetData(args);
			}
		}

		private void SetInstancingData(NativeArray<int> cullingResult, int pointCount)
		{
			instancingPos.Clear();
			instancingColor.Clear();
			instancingGround.Clear();
			if (pointCount > instancingPos.Capacity)
			{
				instancingPos.Capacity = pointCount;
				instancingColor.Capacity = pointCount;
				instancingGround.Capacity = pointCount;
			}
			for (int i = 0; i < cullingResult.Length; i++)
			{
				if (cullingResult.get_Item(i) > 0)
				{
					VegetationGridKey key = pointsKeyValues.Keys.get_Item(i);
					if (batchGridPosMap.TryGetValue(key, out var item) && batchGridColorMap.TryGetValue(key, out var item2) && batchGridGroundMap.TryGetValue(key, out var item3))
					{
						NativeContainerEx.AddRangeFormUnsafeList(item, ref instancingPos);
						NativeContainerEx.AddRangeFormUnsafeList(item2, ref instancingColor);
						NativeContainerEx.AddRangeFormUnsafeList(item3, ref instancingGround);
					}
				}
			}
		}

		public void BufferCulling(CommandBuffer cmd, ComputeShader cs, Vector4[] cullingPlanes, int dataCount)
		{
			if (pointsBuffer != null)
			{
				cullingAction.SetupBuffers(pointsBuffer, cullingBuffer, argsBuffer);
				cullingAction.Culling(cmd, cs, cullingPlanes, dataCount);
			}
		}

		private void DrawLODIndirect(CommandBuffer cmd, ComputeShader cs, Vector4[] cullingPlanes, int passIndex, int dataCount, bool exactFrustumCulling, Vector3 cameraPosition)
		{
			if (cs == null || pointsBuffer == null || dataCount < 1)
			{
				return;
			}
			PrepareLODBuffers(dataCount);
			int kernelIndex = cs.FindKernel(GameRender.ComputeShaderKeys.LODCullingMain);
			int threadGroupsX = Mathf.Max(1, (dataCount + 511) / 512);
			Vector4[] values = ((exactFrustumCulling && cullingPlanes != null) ? cullingPlanes : AlwaysVisiblePlanes);
			if (useD3D11OrderedUpload)
			{
				for (int i = 0; i < 3; i++)
				{
					cmd.SetBufferCounterValue(lodCullingBuffers[i], 0u);
				}
				cmd.SetComputeIntParam(cs, GameRender.ComputeShaderKeys.VegetationMaxPointsCount, dataCount);
				cmd.SetComputeVectorParam(cs, GameRender.ComputeShaderKeys.VegetationLODCameraPosition, new Vector4(cameraPosition.x, cameraPosition.y, cameraPosition.z, 0f));
				cmd.SetComputeFloatParam(cs, GameRender.ComputeShaderKeys.VegetationLOD0SqrDistance, lod0SqrDistance);
				cmd.SetComputeFloatParam(cs, GameRender.ComputeShaderKeys.VegetationLOD1SqrDistance, lod1SqrDistance);
				cmd.SetComputeFloatParam(cs, GameRender.ComputeShaderKeys.VegetationLOD2SqrDistance, lod2SqrDistance);
				cmd.SetComputeVectorArrayParam(cs, GameRender.ComputeShaderKeys.VegetationCullingPlanes, values);
				cmd.SetComputeBufferParam(cs, kernelIndex, GameRender.ComputeShaderKeys.VegetationPointsBuffer, pointsBuffer);
				cmd.SetComputeBufferParam(cs, kernelIndex, GameRender.ComputeShaderKeys.VegetationLOD0Buffer, lodCullingBuffers[0]);
				cmd.SetComputeBufferParam(cs, kernelIndex, GameRender.ComputeShaderKeys.VegetationLOD1Buffer, lodCullingBuffers[1]);
				cmd.SetComputeBufferParam(cs, kernelIndex, GameRender.ComputeShaderKeys.VegetationLOD2Buffer, lodCullingBuffers[2]);
				cmd.DispatchCompute(cs, kernelIndex, threadGroupsX, 1, 1);
				for (int j = 0; j < 3; j++)
				{
					cmd.CopyCounterValue(lodCullingBuffers[j], lodArgsBuffers[j], 4u);
				}
			}
			else
			{
				for (int k = 0; k < 3; k++)
				{
					lodCullingBuffers[k].SetCounterValue(0u);
				}
				cs.SetInt(GameRender.ComputeShaderKeys.VegetationMaxPointsCount, dataCount);
				cs.SetVector(GameRender.ComputeShaderKeys.VegetationLODCameraPosition, new Vector4(cameraPosition.x, cameraPosition.y, cameraPosition.z, 0f));
				cs.SetFloat(GameRender.ComputeShaderKeys.VegetationLOD0SqrDistance, lod0SqrDistance);
				cs.SetFloat(GameRender.ComputeShaderKeys.VegetationLOD1SqrDistance, lod1SqrDistance);
				cs.SetFloat(GameRender.ComputeShaderKeys.VegetationLOD2SqrDistance, lod2SqrDistance);
				cs.SetVectorArray(GameRender.ComputeShaderKeys.VegetationCullingPlanes, values);
				cs.SetBuffer(kernelIndex, GameRender.ComputeShaderKeys.VegetationPointsBuffer, pointsBuffer);
				cs.SetBuffer(kernelIndex, GameRender.ComputeShaderKeys.VegetationLOD0Buffer, lodCullingBuffers[0]);
				cs.SetBuffer(kernelIndex, GameRender.ComputeShaderKeys.VegetationLOD1Buffer, lodCullingBuffers[1]);
				cs.SetBuffer(kernelIndex, GameRender.ComputeShaderKeys.VegetationLOD2Buffer, lodCullingBuffers[2]);
				cs.Dispatch(kernelIndex, threadGroupsX, 1, 1);
				for (int l = 0; l < 3; l++)
				{
					ComputeBuffer.CopyCount(lodCullingBuffers[l], lodArgsBuffers[l], 4);
				}
			}
			for (int m = 0; m < 3; m++)
			{
				Mesh mesh = lodMeshes[m];
				Material material = lodMaterials[m];
				if (!(mesh == null) && !(material == null))
				{
					indirectProperty.Clear();
					indirectProperty.SetBuffer(GameRender.ShaderKeywords.VegetaionPointsInfo, lodCullingBuffers[m]);
					cmd.DrawMeshInstancedIndirect(mesh, 0, material, passIndex, lodArgsBuffers[m], 0, indirectProperty);
				}
			}
		}

		private void PrepareLODBuffers(int count)
		{
			if (count < 1)
			{
				return;
			}
			lodReduceTimer += Time.deltaTime;
			int num = lodBufferCapacity;
			if (count > lodBufferCapacity)
			{
				num = Mathf.CeilToInt((float)count * 1.1f);
				lodReduceTimer = 0f;
			}
			else if (lodCullingBuffers[0] != null)
			{
				if (count < lodBufferCapacity && lodReduceTimer >= 5f)
				{
					int num2 = Mathf.CeilToInt((float)count * 1.2f);
					if (lodBufferCapacity > num2)
					{
						num = Mathf.Max(count, num2);
						lodReduceTimer = 0f;
					}
				}
				if (num == lodBufferCapacity)
				{
					return;
				}
			}
			for (int i = 0; i < 3; i++)
			{
				lodCullingBuffers[i]?.Release();
				lodArgsBuffers[i]?.Release();
				if (useD3D11OrderedUpload)
				{
					lodCullingBuffers[i] = new ComputeBuffer(num, 36, ComputeBufferType.Append);
					lodArgsBuffers[i] = new ComputeBuffer(1, lodArgs[i].Length * 4, ComputeBufferType.DrawIndirect);
				}
				else
				{
					lodCullingBuffers[i] = new ComputeBuffer(num, 36, ComputeBufferType.Append, ComputeBufferMode.SubUpdates);
					lodArgsBuffers[i] = new ComputeBuffer(1, lodArgs[i].Length * 4, ComputeBufferType.DrawIndirect);
				}
				lodArgs[i][0] = ((lodMeshes[i] != null) ? lodMeshes[i].GetIndexCount(0) : 0u);
				lodArgs[i][1] = 0u;
				lodArgs[i][2] = ((lodMeshes[i] != null) ? lodMeshes[i].GetIndexStart(0) : 0u);
				lodArgs[i][3] = ((lodMeshes[i] != null) ? lodMeshes[i].GetBaseVertex(0) : 0u);
				lodArgs[i][4] = 0u;
				lodArgsBuffers[i].SetData(lodArgs[i]);
			}
			lodBufferCapacity = num;
		}

		public void DrawIndirect(CommandBuffer cmd, int passIndex, bool culling)
		{
			if (argsBuffer != null && pointsBuffer != null && pointsBuffer.count >= 1)
			{
				indirectProperty.Clear();
				indirectProperty.SetBuffer(GameRender.ShaderKeywords.VegetaionPointsInfo, culling ? cullingBuffer : pointsBuffer);
				cmd.DrawMeshInstancedIndirect(DrawingMesh, 0, DrawingMaterial, passIndex, argsBuffer, 0, indirectProperty);
			}
		}

		public void DrawInstacing(CommandBuffer cmd, int passIndex, Matrix4x4[] emptyMatrix, NativeList<float4> posList, NativeList<float4> colorList, NativeList<float4> groundList)
		{
			DrawInstacing(cmd, passIndex, emptyMatrix, posList, colorList, groundList, DrawingMesh, DrawingMaterial);
		}

		private void DrawInstacing(CommandBuffer cmd, int passIndex, Matrix4x4[] emptyMatrix, NativeList<float4> posList, NativeList<float4> colorList, NativeList<float4> groundList, Mesh mesh, Material material)
		{
			if (posList.IsCreated && posList.Length >= 1 && posList.Length == colorList.Length && posList.Length == groundList.Length && !(mesh == null) && !(material == null))
			{
				int length = posList.Length;
				int num = (length + GameRender.MaxInstancedCount - 1) / GameRender.MaxInstancedCount;
				int size = UnsafeUtility.SizeOf<float4>();
				for (int i = 0; i < num; i++)
				{
					int num2 = i * GameRender.MaxInstancedCount;
					int num3 = ((num2 + GameRender.MaxInstancedCount > length) ? (length - num2) : GameRender.MaxInstancedCount);
					NativeContainerEx.MemCpy(posInfoArr, posList.AsArray(), num2, num3, size);
					NativeContainerEx.MemCpy(colorInfoArr, colorList.AsArray(), num2, num3, size);
					NativeContainerEx.MemCpy(groundInfoArr, groundList.AsArray(), num2, num3, size);
					property.SetVectorArray(GameRender.ShaderKeywords.VegetaionPosInfo, posInfoArr);
					property.SetVectorArray(GameRender.ShaderKeywords.VegetaionColorInfo, colorInfoArr);
					property.SetVectorArray(GameRender.ShaderKeywords.VegetaionGroundInfo, groundInfoArr);
					cmd.DrawMeshInstanced(mesh, 0, material, passIndex, emptyMatrix, num3, property);
				}
			}
		}
	}

	private static Vegetation instance;

	private HashSet<VegetationBlock> drawingVegetaionSet;

	private bool rebatchVegetationMap;

	private Dictionary<VegetationBlock.DrawingData, VegetationRenderingData> batchedVegetationMap;

	private Dictionary<Material, Mesh> batchedMaterialMap;

	private Dictionary<VegetationBlock.DrawingData, VegetationRenderingData> previewVegetationMap;

	private VegetationBlock previewBlock;

	private Vector4[] cameraCullingPlanes;

	private Plane[] cameraFrustumPlanes;

	private Matrix4x4[] emptyMatrix;

	private Matrix4x4[] pointsGlobalMatrix;

	private RenderTargetHandle cameraSourceColor;

	private RenderTargetHandle cameraSourceDepth;

	private bool lastCulling;

	private bool lastSupportBuffer;

	private bool surportComputeBuffer;

	private bool computeCullingEnabled;

	public static Vegetation Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new Vegetation();
			}
			return instance;
		}
	}

	private bool EnabledVegetationShadow => true;

	public ComputeShader CullingCS { get; private set; }

	private Vegetation()
	{
	}

	public void Init(ComputeShader cs)
	{
		if (drawingVegetaionSet == null)
		{
			drawingVegetaionSet = new HashSet<VegetationBlock>();
		}
		if (batchedVegetationMap == null)
		{
			batchedVegetationMap = new Dictionary<VegetationBlock.DrawingData, VegetationRenderingData>();
		}
		if (batchedMaterialMap == null)
		{
			batchedMaterialMap = new Dictionary<Material, Mesh>();
		}
		if (previewVegetationMap == null)
		{
			previewVegetationMap = new Dictionary<VegetationBlock.DrawingData, VegetationRenderingData>();
		}
		if (emptyMatrix == null)
		{
			emptyMatrix = new Matrix4x4[GameRender.MaxInstancedCount];
		}
		if (pointsGlobalMatrix == null)
		{
			pointsGlobalMatrix = new Matrix4x4[GameRender.MaxInstancedCount];
		}
		for (int i = 0; i < emptyMatrix.Length; i++)
		{
			emptyMatrix[i] = Matrix4x4.identity;
		}
		cameraCullingPlanes = new Vector4[6];
		cameraFrustumPlanes = new Plane[6];
		CullingCS = cs;
	}

	public void OnCameraSetup(RenderTargetIdentifier color, RenderTargetIdentifier depth)
	{
		cameraSourceColor = new RenderTargetHandle(color);
		cameraSourceDepth = new RenderTargetHandle(depth);
	}

	public void RemoveVegetation(VegetationBlock vegetation)
	{
		if (!(vegetation == null) && drawingVegetaionSet.Contains(vegetation))
		{
			vegetation.Dispose();
			drawingVegetaionSet.Remove(vegetation);
			rebatchVegetationMap = true;
		}
	}

	public void LoadVegetation(VegetationBlock vegetation)
	{
		if (!(vegetation == null) && !drawingVegetaionSet.Contains(vegetation))
		{
			drawingVegetaionSet.Add(vegetation);
			rebatchVegetationMap = true;
		}
	}

	public void EnterPreviewMode(VegetationBlock preview)
	{
		if (previewBlock != null && previewBlock != preview)
		{
			previewBlock.Dispose();
			ClearPreviewBatchedMap();
		}
		previewBlock = preview;
	}

	public void ExitPreviewMode()
	{
		previewBlock?.Dispose();
		previewBlock = null;
		ClearPreviewBatchedMap();
	}

	private void ClearPreviewBatchedMap()
	{
		if (previewVegetationMap == null)
		{
			return;
		}
		foreach (KeyValuePair<VegetationBlock.DrawingData, VegetationRenderingData> item in previewVegetationMap)
		{
			item.Value.Dispose();
		}
		previewVegetationMap.Clear();
	}

	private void ClearRuntimeBatchedMap()
	{
		foreach (KeyValuePair<VegetationBlock.DrawingData, VegetationRenderingData> item in batchedVegetationMap)
		{
			item.Value.Dispose();
		}
		batchedVegetationMap.Clear();
		batchedMaterialMap.Clear();
	}

	public void ClearVegetation()
	{
		ClearRuntimeBatchedMap();
		ClearPreviewBatchedMap();
		foreach (VegetationBlock item in drawingVegetaionSet)
		{
			item.Dispose();
		}
		drawingVegetaionSet.Clear();
	}

	public void TryRefreshBatchBuffer(bool culling, bool supportBuffer, bool forcely = false)
	{
		if (!forcely && !rebatchVegetationMap)
		{
			return;
		}
		ClearRuntimeBatchedMap();
		foreach (VegetationBlock item in drawingVegetaionSet)
		{
			BatchBlock(batchedVegetationMap, item, culling, supportBuffer, isPreview: false);
		}
		rebatchVegetationMap = false;
	}

	private void BatchBlock(Dictionary<VegetationBlock.DrawingData, VegetationRenderingData> map, VegetationBlock block, bool culling, bool supportBuffer, bool isPreview)
	{
		List<VegetationBlock.DrawingData> vegetation = block.vegetation;
		if (vegetation == null)
		{
			return;
		}
		for (int i = 0; i < vegetation.Count; i++)
		{
			VegetationBlock.DrawingData drawingData = vegetation.get_Item(i);
			if (drawingData.DrawingMesh == null || drawingData.DrawingMaterial == null)
			{
				continue;
			}
			if (!map.ContainsKey(drawingData))
			{
				if (!isPreview && batchedMaterialMap.ContainsKey(drawingData.DrawingMaterial))
				{
					continue;
				}
				batchedMaterialMap.set_Item(drawingData.DrawingMaterial, drawingData.DrawingMesh);
				map.set_Item(drawingData, new VegetationRenderingData(drawingData));
			}
			if (isPreview)
			{
				map.get_Item(drawingData).SetPreview(block.GetVegetation(i));
			}
			else if (culling)
			{
				map.get_Item(drawingData).AddGridsData(block.GetAllVegetationGrids(i), block.GetAllVegetationGridBounds(i), supportBuffer);
			}
			else
			{
				map.get_Item(drawingData).AddPointsData(block.GetAllVegetationPoints(i), supportBuffer);
			}
		}
		if (!isPreview)
		{
			block.Dispose();
		}
	}

	private void CalcCameraCullingPlanes(Camera c, float length, float tolerance)
	{
		float nearClipPlane = c.nearClipPlane;
		float zFar = Mathf.Max(nearClipPlane + 0.01f, length);
		GeometryUtility.CalculateFrustumPlanes((c.orthographic ? Matrix4x4.Ortho((0f - c.orthographicSize) * c.aspect, c.orthographicSize * c.aspect, 0f - c.orthographicSize, c.orthographicSize, nearClipPlane, zFar) : Matrix4x4.Perspective(c.fieldOfView, c.aspect, nearClipPlane, zFar)) * c.worldToCameraMatrix, cameraFrustumPlanes);
		for (int i = 0; i < cameraFrustumPlanes.Length; i++)
		{
			Plane plane = cameraFrustumPlanes[i];
			Vector3 normal = plane.normal;
			cameraCullingPlanes[i] = new Vector4(normal.x, normal.y, normal.z, plane.distance + tolerance);
		}
	}

	public void Execute(CommandBuffer cmd, CameraData cameraData, float length, float width, bool culling, bool surportBuffer)
	{
		Camera camera = cameraData.camera;
		surportComputeBuffer = surportBuffer;
		computeCullingEnabled = surportBuffer && CullingCS != null;
		if (previewBlock != null)
		{
			DrawPreviewBlock(cmd, camera);
			return;
		}
		bool flag = lastCulling != culling;
		flag |= lastSupportBuffer != surportBuffer;
		TryRefreshBatchBuffer(culling, surportBuffer, flag);
		lastCulling = culling;
		lastSupportBuffer = surportBuffer;
		if (batchedVegetationMap.Count >= 1)
		{
			Vector3 cameraPosition = ((camera != null) ? camera.transform.position : Vector3.zero);
			if (culling && camera != null)
			{
				CalcCameraCullingPlanes(camera, length, width);
			}
			DrawBatchedVegetation(cmd, batchedVegetationMap, culling, 0, cameraPosition);
		}
	}

	private void DrawPreviewBlock(CommandBuffer cmd, Camera camera)
	{
		List<VegetationBlock.DrawingData> vegetation = previewBlock.vegetation;
		bool flag = previewVegetationMap.Count != vegetation.Count;
		if (!flag)
		{
			for (int i = 0; i < vegetation.Count; i++)
			{
				VegetationBlock.DrawingData key = vegetation.get_Item(i);
				if (!previewVegetationMap.ContainsKey(key))
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			ClearPreviewBatchedMap();
			BatchBlock(previewVegetationMap, previewBlock, culling: false, supportBuffer: true, isPreview: true);
		}
		Vector3 cameraPosition = ((camera != null) ? camera.transform.position : Vector3.zero);
		DrawBatchedVegetation(cmd, previewVegetationMap, culling: false, 0, cameraPosition);
	}

	private void DrawBatchedVegetation(CommandBuffer cmd, Dictionary<VegetationBlock.DrawingData, VegetationRenderingData> drawingMap, bool culling, int passIndex, Vector3 cameraPosition)
	{
		if (drawingMap.Count < 1)
		{
			return;
		}
		foreach (KeyValuePair<VegetationBlock.DrawingData, VegetationRenderingData> item in drawingMap)
		{
			VegetationRenderingData value = item.Value;
			if (!(value.DrawingMesh == null) && !(value.DrawingMaterial == null))
			{
				if (culling)
				{
					value.DrawGrids(cmd, CullingCS, cameraCullingPlanes, passIndex, surportComputeBuffer, computeCullingEnabled, emptyMatrix, cameraPosition);
				}
				else
				{
					value.DrawPoints(cmd, CullingCS, passIndex, surportComputeBuffer, computeCullingEnabled, emptyMatrix, cameraPosition);
				}
			}
		}
	}

	public void Dispose()
	{
		ClearVegetation();
	}
}
