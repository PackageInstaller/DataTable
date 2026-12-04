using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering.InstancedObjects;

internal sealed class InstanceRenderer : IDisposable
{
	private enum SubmissionType
	{
		Forward,
		ShadowCaster,
		SelectionMask
	}

	private sealed class RenderBatch : IDisposable
	{
		public readonly InstanceRenderBatchKey Key;

		public readonly NativeList<InstanceRenderItem> AllItems;

		public readonly NativeList<GpuInstanceData> GpuData;

		public readonly NativeList<DirectInstanceData> DirectData;

		public readonly NativeList<uint> ForwardVisibleIndices;

		public readonly NativeList<uint> ShadowVisibleIndices;

		public readonly NativeList<uint> SelectionVisibleIndices;

		public readonly MaterialPropertyBlock PropertyBlock;

		public readonly uint[] Args;

		public readonly Material RuntimeMaterial;

		public readonly bool OwnsRuntimeMaterial;

		public ComputeBuffer InstanceBuffer;

		public ComputeBuffer VisibleIndicesBuffer;

		public ComputeBuffer ArgsBuffer;

		public int UploadedFrameVersion;

		private int _instanceBufferCapacity;

		private int _visibleIndicesBufferCapacity;

		private bool _disposed;

		public RenderBatch(InstanceRenderBatchKey key, bool useIndirect)
		{
			Key = key;
			AllItems = default;
			GpuData = default;
			DirectData = default;
			ForwardVisibleIndices = default;
			ShadowVisibleIndices = default;
			SelectionVisibleIndices = default;
			PropertyBlock = null;
			Args = null;
			RuntimeMaterial = null;
			OwnsRuntimeMaterial = false;
			UploadedFrameVersion = -1;
			_disposed = false;
			try
			{
				AllItems = new NativeList<InstanceRenderItem>(16, Allocator.Persistent);
				if (useIndirect)
				{
					GpuData = new NativeList<GpuInstanceData>(16, Allocator.Persistent);
				}
				else
				{
					DirectData = new NativeList<DirectInstanceData>(16, Allocator.Persistent);
				}
				ForwardVisibleIndices = new NativeList<uint>(16, Allocator.Persistent);
				ShadowVisibleIndices = new NativeList<uint>(16, Allocator.Persistent);
				SelectionVisibleIndices = new NativeList<uint>(4, Allocator.Persistent);
				PropertyBlock = new MaterialPropertyBlock();
				Args = (useIndirect ? new uint[5] : null);
				Material material = null;
				try
				{
					material = new Material(key.Material);
					material.name = key.Material.name + " (InstancedObject Runtime)";
					material.hideFlags = HideFlags.HideAndDontSave;
					material.enableInstancing = true;
					material.SetFloat(ReceiveShadowsPropertyId, key.ReceiveShadows ? 1f : 0f);
					float value = ((key.ShadowCastingMode == ShadowCastingMode.TwoSided) ? 0f : (material.HasProperty(CullPropertyId) ? material.GetFloat(CullPropertyId) : 2f));
					material.SetFloat(ShadowCullPropertyId, value);
				}
				catch
				{
					DestroyRuntimeMaterial(material);
					throw;
				}
				RuntimeMaterial = material;
				OwnsRuntimeMaterial = true;
			}
			catch
			{
				try
				{
					Dispose();
				}
				catch
				{
				}
				throw;
			}
		}

		public void ClearFrameData()
		{
			AllItems.Clear();
			if (GpuData.IsCreated)
			{
				GpuData.Clear();
			}
			if (DirectData.IsCreated)
			{
				DirectData.Clear();
			}
			ForwardVisibleIndices.Clear();
			ShadowVisibleIndices.Clear();
			SelectionVisibleIndices.Clear();
		}

		public void EnsureIndirectBuffers(int requiredInstanceCapacity, int requiredVisibleIndicesCapacity)
		{
			if (InstanceBuffer == null || _instanceBufferCapacity < requiredInstanceCapacity)
			{
				int num = math.max(1, math.ceilpow2(requiredInstanceCapacity));
				ComputeBuffer computeBuffer = new ComputeBuffer(num, UnsafeUtility.SizeOf<GpuInstanceData>(), ComputeBufferType.Structured);
				computeBuffer.name = "InstancedObjects " + Key.Mesh.name + " Instances";
				if (InstanceBuffer != null)
				{
					InstanceBuffer.Release();
				}
				InstanceBuffer = computeBuffer;
				_instanceBufferCapacity = num;
				UploadedFrameVersion = -1;
			}
			if (VisibleIndicesBuffer == null || _visibleIndicesBufferCapacity < requiredVisibleIndicesCapacity)
			{
				int num2 = math.max(1, math.ceilpow2(requiredVisibleIndicesCapacity));
				ComputeBuffer computeBuffer2 = new ComputeBuffer(num2, 4, ComputeBufferType.Structured);
				computeBuffer2.name = "InstancedObjects " + Key.Mesh.name + " Visible Indices";
				if (VisibleIndicesBuffer != null)
				{
					VisibleIndicesBuffer.Release();
				}
				VisibleIndicesBuffer = computeBuffer2;
				_visibleIndicesBufferCapacity = num2;
			}
			if (ArgsBuffer == null)
			{
				ArgsBuffer = new ComputeBuffer(1, 20, ComputeBufferType.DrawIndirect);
				ArgsBuffer.name = "InstancedObjects " + Key.Mesh.name + " Args";
			}
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				if (AllItems.IsCreated)
				{
					AllItems.Dispose();
				}
				if (GpuData.IsCreated)
				{
					GpuData.Dispose();
				}
				if (DirectData.IsCreated)
				{
					DirectData.Dispose();
				}
				if (ForwardVisibleIndices.IsCreated)
				{
					ForwardVisibleIndices.Dispose();
				}
				if (ShadowVisibleIndices.IsCreated)
				{
					ShadowVisibleIndices.Dispose();
				}
				if (SelectionVisibleIndices.IsCreated)
				{
					SelectionVisibleIndices.Dispose();
				}
				if (InstanceBuffer != null)
				{
					InstanceBuffer.Release();
					InstanceBuffer = null;
				}
				if (VisibleIndicesBuffer != null)
				{
					VisibleIndicesBuffer.Release();
					VisibleIndicesBuffer = null;
				}
				if (ArgsBuffer != null)
				{
					ArgsBuffer.Release();
					ArgsBuffer = null;
				}
				if (OwnsRuntimeMaterial && RuntimeMaterial != null)
				{
					DestroyRuntimeMaterial(RuntimeMaterial);
				}
				_disposed = true;
			}
		}

		private static void DestroyRuntimeMaterial(Material material)
		{
			if (!(material == null))
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(material);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(material);
				}
			}
		}
	}

	public const string InstanceBufferPropertyName = "_IQIInstanceData";

	public const string VisibleInstanceIndicesPropertyName = "_IQIVisibleInstanceIndices";

	public const string ShaderCompatibilityTagName = "IQIInstancedObject";

	public const int MaxDirectInstanceCount = 1023;

	private const string ForwardPassName = "ForwardLit";

	private const string ShadowCasterPassName = "ShadowCaster";

	private const string SelectionMaskPassName = "SelectionMask";

	private const string SelectionCompositePassName = "SelectionComposite";

	private static readonly int InstanceBufferPropertyId = Shader.PropertyToID("_IQIInstanceData");

	private static readonly int VisibleInstanceIndicesPropertyId = Shader.PropertyToID("_IQIVisibleInstanceIndices");

	private static readonly int SelectionIntensityPropertyId = Shader.PropertyToID("_IQISelectionIntensity");

	private static readonly int InvalidIntensityPropertyId = Shader.PropertyToID("_IQIInvalidIntensity");

	private static readonly int SelectionColorPropertyId = Shader.PropertyToID("_SelectionColor");

	private static readonly int InvalidColorPropertyId = Shader.PropertyToID("_InvalidColor");

	private static readonly int ReceiveShadowsPropertyId = Shader.PropertyToID("_IQIReceiveShadows");

	private static readonly int ShadowCullPropertyId = Shader.PropertyToID("_IQIShadowCull");

	private static readonly int CullPropertyId = Shader.PropertyToID("_Cull");

	private static readonly ProfilerMarker GridCullingMarker = new ProfilerMarker("InstancedObjects.GridCullingJob");

	private static readonly ProfilerMarker MatrixBuildMarker = new ProfilerMarker("InstancedObjects.BuildMatricesJob");

	private static readonly ProfilerMarker BufferUploadMarker = new ProfilerMarker("InstancedObjects.BufferSetData");

	private static readonly ProfilerMarker IndirectDrawMarker = new ProfilerMarker("InstancedObjects.IndirectDraw");

	private static readonly ProfilerMarker DirectDrawMarker = new ProfilerMarker("InstancedObjects.DirectDraw");

	private readonly InstanceWorld _world;

	private readonly InstanceSpatialGrid _grid;

	private readonly bool _useIndirect;

	private readonly List<InstanceRenderPartData> _renderParts;

	private readonly Dictionary<InstanceRenderBatchKey, RenderBatch> _batchMap;

	private readonly List<RenderBatch> _batches;

	private readonly Plane[] _managedFrustumPlanes;

	private readonly Matrix4x4[] _directMatrices;

	private readonly float[] _directSelectionIntensities;

	private readonly float[] _directInvalidIntensities;

	private NativeArray<float4> _frustumPlanes;

	private NativeList<float4> _shadowFrustumPlanes;

	private NativeList<float4x4> _renderPartLocalToRoot;

	private JobHandle _pendingMatrixHandle;

	private bool _hasPendingMatrixJobs;

	private bool _hasPreparedFrame;

	private bool _hasPreparedForward;

	private bool _hasPreparedShadow;

	private bool _hasSelectionCandidates;

	private int _preparedRenderVersion;

	private int _preparedFrameVersion;

	private Color _selectionOutlineValidColor;

	private Color _selectionOutlineInvalidColor;

	private bool _hasSelectionOutlineColorOverride;

	private bool _disposed;

	internal int BatchCount => _batches.Count;

	internal bool HasPreparedSelection
	{
		get
		{
			if (_hasPreparedFrame && !_disposed)
			{
				return _hasSelectionCandidates;
			}
			return false;
		}
	}

	internal InstanceRenderer(InstanceWorld world, InstanceSpatialGrid grid, InstanceDefinitionSnapshot snapshot, Allocator allocator, bool useIndirect)
	{
		_world = world ?? throw new ArgumentNullException("world");
		_grid = grid ?? throw new ArgumentNullException("grid");
		_useIndirect = useIndirect;
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		if (_useIndirect && UnsafeUtility.SizeOf<GpuInstanceData>() != 144)
		{
			throw new InvalidOperationException("GpuInstanceData must use the fixed 144-byte cross-API layout.");
		}
		ValidateRenderPartsForBackend(snapshot.RenderParts);
		_renderParts = new List<InstanceRenderPartData>(snapshot.RenderParts.Length);
		_renderParts.AddRange(snapshot.RenderParts);
		_batchMap = new Dictionary<InstanceRenderBatchKey, RenderBatch>();
		_batches = new List<RenderBatch>();
		_managedFrustumPlanes = new Plane[6];
		_directMatrices = (_useIndirect ? null : new Matrix4x4[1023]);
		_directSelectionIntensities = (_useIndirect ? null : new float[1023]);
		_directInvalidIntensities = (_useIndirect ? null : new float[1023]);
		_pendingMatrixHandle = default;
		_hasPendingMatrixJobs = false;
		_hasPreparedFrame = false;
		_hasPreparedForward = false;
		_hasPreparedShadow = false;
		_hasSelectionCandidates = false;
		_preparedRenderVersion = -1;
		_preparedFrameVersion = 0;
		try
		{
			_frustumPlanes = new NativeArray<float4>(6, allocator);
			_shadowFrustumPlanes = new NativeList<float4>(6, allocator);
			_renderPartLocalToRoot = new NativeList<float4x4>(_renderParts.Count, allocator);
			for (int i = 0; i < _renderParts.Count; i++)
			{
				ref NativeList<float4x4> renderPartLocalToRoot = ref _renderPartLocalToRoot;
				InstanceRenderPartData instanceRenderPartData = _renderParts.get_Item(i);
				renderPartLocalToRoot.Add(GpuInstanceUtility.ToFloat4x4(in instanceRenderPartData.LocalToRoot));
			}
			PrebuildCatalogBatches();
		}
		catch
		{
			try
			{
				Dispose();
			}
			catch
			{
			}
			throw;
		}
	}

	public void Prepare()
	{
		EnsureNotDisposed();
		_world.CompletePendingJobs();
		int renderVersionNoSync = _world.RenderVersionNoSync;
		if (!_hasPreparedFrame || _preparedRenderVersion != renderVersionNoSync)
		{
			_hasPreparedFrame = false;
			_hasPreparedForward = false;
			_hasPreparedShadow = false;
			_hasSelectionCandidates = false;
			_preparedFrameVersion = ((_preparedFrameVersion == int.MaxValue) ? 1 : (_preparedFrameVersion + 1));
			CompletePendingMatrixJobs();
			ClearBatches();
			if (!SystemInfo.supportsInstancing)
			{
				_preparedRenderVersion = renderVersionNoSync;
				_hasPreparedFrame = true;
				return;
			}
			_grid.RebuildDirtyBounds();
			CollectRenderItems();
			BuildRenderData();
			_preparedRenderVersion = renderVersionNoSync;
			_hasPreparedFrame = true;
		}
	}

	internal void EnsureDefinitionCapacity(InstanceDefinitionSnapshot snapshot)
	{
		EnsureNotDisposed();
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		ValidateRenderPartsForBackend(snapshot.RenderParts);
		CompletePendingMatrixJobs();
		int num = checked(_renderParts.Count + snapshot.RenderParts.Length);
		if (_renderParts.Capacity < num)
		{
			_renderParts.Capacity = num;
		}
		if (_renderPartLocalToRoot.Capacity < num)
		{
			_renderPartLocalToRoot.Capacity = num;
		}
	}

	internal int AppendDefinition(InstanceDefinitionSnapshot snapshot)
	{
		EnsureNotDisposed();
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		int count = _renderParts.Count;
		for (int i = 0; i < snapshot.RenderParts.Length; i++)
		{
			InstanceRenderPartData item = snapshot.RenderParts[i];
			_renderParts.Add(item);
			_renderPartLocalToRoot.Add(GpuInstanceUtility.ToFloat4x4(in item.LocalToRoot));
		}
		return count;
	}

	public void PrepareForward(Camera camera, bool skipGridCulling = false)
	{
		EnsureNotDisposed();
		_hasPreparedForward = false;
		ClearForwardVisibleIndices();
		if (!_hasPreparedFrame || camera == null || !SystemInfo.supportsInstancing)
		{
			return;
		}
		if (!skipGridCulling)
		{
			ExtractFrustumPlanes(camera);
			using (GridCullingMarker.Auto())
			{
				_grid.ScheduleCulling(_frustumPlanes).Complete();
			}
		}
		BuildForwardVisibleIndices(camera, skipGridCulling);
		_hasPreparedForward = true;
	}

	public void Submit(CommandBuffer commandBuffer)
	{
		EnsureNotDisposed();
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		if (_hasPreparedFrame && _hasPreparedForward && SystemInfo.supportsInstancing)
		{
			DrawBatches(commandBuffer, SubmissionType.Forward);
		}
	}

	public void PrepareShadowCaster(in ShadowSplitData splitData)
	{
		EnsureNotDisposed();
		_hasPreparedShadow = false;
		if (_hasPreparedFrame && SystemInfo.supportsInstancing)
		{
			int cullingPlaneCount = splitData.cullingPlaneCount;
			_shadowFrustumPlanes.ResizeUninitialized(cullingPlaneCount);
			for (int i = 0; i < cullingPlaneCount; i++)
			{
				Plane cullingPlane = splitData.GetCullingPlane(i);
				Vector3 normal = cullingPlane.normal;
				_shadowFrustumPlanes.set_Item(i, new float4(normal.x, normal.y, normal.z, cullingPlane.distance));
			}
			using (GridCullingMarker.Auto())
			{
				_grid.ScheduleCulling(_shadowFrustumPlanes.AsArray()).Complete();
			}
			BuildShadowVisibleIndices();
			_hasPreparedShadow = true;
		}
	}

	public void SubmitShadowCaster(CommandBuffer commandBuffer)
	{
		EnsureNotDisposed();
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		if (_hasPreparedFrame && _hasPreparedShadow && SystemInfo.supportsInstancing)
		{
			DrawBatches(commandBuffer, SubmissionType.ShadowCaster);
		}
	}

	public void SubmitSelectionMask(CommandBuffer commandBuffer)
	{
		EnsureNotDisposed();
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		if (_hasPreparedFrame && _hasPreparedForward && SystemInfo.supportsInstancing)
		{
			DrawBatches(commandBuffer, SubmissionType.SelectionMask);
		}
	}

	public void SubmitSelectionComposite(CommandBuffer commandBuffer)
	{
		EnsureNotDisposed();
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		if (!_hasPreparedFrame || !_hasPreparedForward || !SystemInfo.supportsInstancing)
		{
			return;
		}
		for (int i = 0; i < _batches.Count; i++)
		{
			RenderBatch renderBatch = _batches.get_Item(i);
			if (renderBatch.SelectionVisibleIndices.Length != 0 && renderBatch.Key.ShadowCastingMode != ShadowCastingMode.ShadowsOnly)
			{
				int num = renderBatch.RuntimeMaterial.FindPass("SelectionComposite");
				if (num >= 0)
				{
					commandBuffer.DrawProcedural(Matrix4x4.identity, renderBatch.RuntimeMaterial, num, MeshTopology.Triangles, 3, 1);
					break;
				}
			}
		}
	}

	internal void SetSelectionOutlineColors(Color validColor, Color invalidColor)
	{
		EnsureNotDisposed();
		validColor.a = 1f;
		invalidColor.a = 1f;
		_selectionOutlineValidColor = validColor;
		_selectionOutlineInvalidColor = invalidColor;
		_hasSelectionOutlineColorOverride = true;
		for (int i = 0; i < _batches.Count; i++)
		{
			ApplySelectionOutlineColors(_batches.get_Item(i).RuntimeMaterial);
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		Exception ex = null;
		try
		{
			CompletePendingMatrixJobs();
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		for (int i = 0; i < _batches.Count; i++)
		{
			try
			{
				_batches.get_Item(i).Dispose();
			}
			catch (Exception ex3)
			{
				if (ex == null)
				{
					ex = ex3;
				}
			}
		}
		_batches.Clear();
		_batchMap.Clear();
		_hasPreparedFrame = false;
		try
		{
			if (_frustumPlanes.IsCreated)
			{
				_frustumPlanes.Dispose();
			}
		}
		catch (Exception ex4)
		{
			if (ex == null)
			{
				ex = ex4;
			}
		}
		try
		{
			if (_shadowFrustumPlanes.IsCreated)
			{
				_shadowFrustumPlanes.Dispose();
			}
		}
		catch (Exception ex5)
		{
			if (ex == null)
			{
				ex = ex5;
			}
		}
		try
		{
			if (_renderPartLocalToRoot.IsCreated)
			{
				_renderPartLocalToRoot.Dispose();
			}
		}
		catch (Exception ex6)
		{
			if (ex == null)
			{
				ex = ex6;
			}
		}
		_disposed = true;
		if (ex == null)
		{
			return;
		}
		throw ex;
	}

	private void ExtractFrustumPlanes(Camera camera)
	{
		GeometryUtility.CalculateFrustumPlanes(camera.cullingMatrix, _managedFrustumPlanes);
		for (int i = 0; i < _managedFrustumPlanes.Length; i++)
		{
			Plane plane = _managedFrustumPlanes[i];
			Vector3 normal = plane.normal;
			_frustumPlanes.set_Item(i, new float4(normal.x, normal.y, normal.z, plane.distance));
		}
	}

	private void ClearBatches()
	{
		for (int i = 0; i < _batches.Count; i++)
		{
			_batches.get_Item(i).ClearFrameData();
		}
	}

	private void CollectRenderItems()
	{
		NativeArray<byte> visibilityNoSync = _world.VisibilityNoSync;
		NativeArray<float> selectionIntensitiesNoSync = _world.SelectionIntensitiesNoSync;
		NativeArray<byte> invalidFlagsNoSync = _world.InvalidFlagsNoSync;
		for (int i = 0; i < _grid.JobCellCount; i++)
		{
			IReadOnlyList<InstanceHandle> membersByJobIndex = _grid.GetMembersByJobIndex(i);
			for (int j = 0; j < membersByJobIndex.Count; j++)
			{
				InstanceHandle handle = membersByJobIndex.get_Item(j);
				if (!_world.TryGetRenderDataNoSync(handle, out var _, out var definition, out var denseIndex) || visibilityNoSync.get_Item(denseIndex) == 0)
				{
					continue;
				}
				int num = definition.RenderPartStart + definition.RenderPartCount;
				for (int k = definition.RenderPartStart; k < num; k++)
				{
					if ((uint)k >= (uint)_renderParts.Count)
					{
						continue;
					}
					InstanceRenderPartData part = _renderParts.get_Item(k);
					if (IsValidRenderPart(in part))
					{
						RenderBatch orCreateBatch = GetOrCreateBatch(in part);
						InstanceRenderItem value = new InstanceRenderItem
						{
							DenseIndex = denseIndex,
							RenderPartIndex = k,
							CellIndex = i
						};
						orCreateBatch.AllItems.Add(in value);
						if (selectionIntensitiesNoSync.get_Item(denseIndex) > 0f || invalidFlagsNoSync.get_Item(denseIndex) != 0)
						{
							_hasSelectionCandidates = true;
						}
					}
				}
			}
		}
	}

	private void ClearForwardVisibleIndices()
	{
		for (int i = 0; i < _batches.Count; i++)
		{
			_batches.get_Item(i).ForwardVisibleIndices.Clear();
			_batches.get_Item(i).SelectionVisibleIndices.Clear();
		}
	}

	private void BuildForwardVisibleIndices(Camera camera, bool skipGridCulling)
	{
		NativeArray<byte> jobVisibility = _grid.JobVisibility;
		for (int i = 0; i < _batches.Count; i++)
		{
			RenderBatch renderBatch = _batches.get_Item(i);
			if ((camera.cullingMask & (1 << renderBatch.Key.Layer)) == 0)
			{
				continue;
			}
			NativeArray<InstanceRenderItem> nativeArray = renderBatch.AllItems.AsArray();
			for (int j = 0; j < nativeArray.Length; j++)
			{
				int cellIndex = nativeArray.get_Item(j).CellIndex;
				if (skipGridCulling || ((uint)cellIndex < (uint)jobVisibility.Length && jobVisibility.get_Item(cellIndex) != 0))
				{
					uint value = (uint)j;
					renderBatch.ForwardVisibleIndices.Add(in value);
					float num = (_useIndirect ? renderBatch.GpuData.get_Item(j).SelectionIntensity : renderBatch.DirectData.get_Item(j).SelectionIntensity);
					float num2 = (_useIndirect ? renderBatch.GpuData.get_Item(j).InvalidIntensity : renderBatch.DirectData.get_Item(j).InvalidIntensity);
					if (num > 0f || num2 > 0f)
					{
						renderBatch.SelectionVisibleIndices.Add(in value);
					}
				}
			}
		}
	}

	private void BuildShadowVisibleIndices()
	{
		NativeArray<byte> jobVisibility = _grid.JobVisibility;
		for (int i = 0; i < _batches.Count; i++)
		{
			RenderBatch renderBatch = _batches.get_Item(i);
			renderBatch.ShadowVisibleIndices.Clear();
			if (renderBatch.Key.ShadowCastingMode == ShadowCastingMode.Off)
			{
				continue;
			}
			NativeArray<InstanceRenderItem> nativeArray = renderBatch.AllItems.AsArray();
			for (int j = 0; j < nativeArray.Length; j++)
			{
				int cellIndex = nativeArray.get_Item(j).CellIndex;
				if ((uint)cellIndex < (uint)jobVisibility.Length && jobVisibility.get_Item(cellIndex) != 0)
				{
					NativeList<uint> shadowVisibleIndices = renderBatch.ShadowVisibleIndices;
					uint value = (uint)j;
					shadowVisibleIndices.Add(in value);
				}
			}
		}
	}

	private void BuildRenderData()
	{
		CompletePendingMatrixJobs();
		using (MatrixBuildMarker.Auto())
		{
			try
			{
				for (int i = 0; i < _batches.Count; i++)
				{
					RenderBatch renderBatch = _batches.get_Item(i);
					int length = renderBatch.AllItems.Length;
					if (length != 0)
					{
						JobHandle jobHandle;
						if (_useIndirect)
						{
							renderBatch.GpuData.ResizeUninitialized(length);
							jobHandle = new JobBuildGpuInstanceData
							{
								Poses = _world.PosesNoSync,
								SelectionIntensities = _world.SelectionIntensitiesNoSync,
								InvalidFlags = _world.InvalidFlagsNoSync,
								RenderPartLocalToRoot = _renderPartLocalToRoot.AsArray(),
								Items = renderBatch.AllItems.AsArray(),
								Output = renderBatch.GpuData.AsArray()
							}.Schedule(length, 64);
						}
						else
						{
							renderBatch.DirectData.ResizeUninitialized(length);
							jobHandle = new JobBuildDirectInstanceData
							{
								Poses = _world.PosesNoSync,
								SelectionIntensities = _world.SelectionIntensitiesNoSync,
								InvalidFlags = _world.InvalidFlagsNoSync,
								RenderPartLocalToRoot = _renderPartLocalToRoot.AsArray(),
								Items = renderBatch.AllItems.AsArray(),
								Output = renderBatch.DirectData.AsArray()
							}.Schedule(length, 64);
						}
						_pendingMatrixHandle = (_hasPendingMatrixJobs ? JobHandle.CombineDependencies(_pendingMatrixHandle, jobHandle) : jobHandle);
						_hasPendingMatrixJobs = true;
					}
				}
			}
			finally
			{
				CompletePendingMatrixJobs();
			}
		}
	}

	private void CompletePendingMatrixJobs()
	{
		if (!_hasPendingMatrixJobs)
		{
			return;
		}
		try
		{
			_pendingMatrixHandle.Complete();
		}
		finally
		{
			_pendingMatrixHandle = default;
			_hasPendingMatrixJobs = false;
		}
	}

	private void DrawBatches(CommandBuffer commandBuffer, SubmissionType submissionType)
	{
		for (int i = 0; i < _batches.Count; i++)
		{
			RenderBatch renderBatch = _batches.get_Item(i);
			NativeArray<uint> visibleIndices = submissionType switch
			{
				SubmissionType.ShadowCaster => renderBatch.ShadowVisibleIndices.AsArray(), 
				SubmissionType.SelectionMask => renderBatch.SelectionVisibleIndices.AsArray(), 
				_ => renderBatch.ForwardVisibleIndices.AsArray(), 
			};
			if (visibleIndices.Length == 0 || (submissionType == SubmissionType.ShadowCaster && renderBatch.Key.ShadowCastingMode == ShadowCastingMode.Off) || (submissionType != SubmissionType.ShadowCaster && renderBatch.Key.ShadowCastingMode == ShadowCastingMode.ShadowsOnly))
			{
				continue;
			}
			int num = submissionType switch
			{
				SubmissionType.ShadowCaster => renderBatch.RuntimeMaterial.FindPass("ShadowCaster"), 
				SubmissionType.SelectionMask => renderBatch.RuntimeMaterial.FindPass("SelectionMask"), 
				_ => renderBatch.RuntimeMaterial.FindPass("ForwardLit"), 
			};
			if (num >= 0)
			{
				if (_useIndirect)
				{
					DrawIndirect(commandBuffer, renderBatch, renderBatch.GpuData.AsArray(), visibleIndices, _preparedFrameVersion, num);
				}
				else
				{
					DrawDirect(commandBuffer, renderBatch, renderBatch.DirectData.AsArray(), visibleIndices, _directMatrices, _directSelectionIntensities, _directInvalidIntensities, num);
				}
			}
		}
	}

	private static void DrawIndirect(CommandBuffer commandBuffer, RenderBatch batch, NativeArray<GpuInstanceData> gpuData, NativeArray<uint> visibleIndices, int preparedFrameVersion, int passIndex)
	{
		int length = visibleIndices.Length;
		batch.EnsureIndirectBuffers(gpuData.Length, gpuData.Length);
		using (BufferUploadMarker.Auto())
		{
			if (batch.UploadedFrameVersion != preparedFrameVersion)
			{
				commandBuffer.SetBufferData(batch.InstanceBuffer, gpuData, 0, 0, gpuData.Length);
				batch.UploadedFrameVersion = preparedFrameVersion;
			}
			commandBuffer.SetBufferData(batch.VisibleIndicesBuffer, visibleIndices, 0, 0, length);
			InstanceIndirectArgsUtility.Fill(batch.Args, batch.Key.Mesh.GetIndexCount(batch.Key.SubMeshIndex), batch.Key.Mesh.GetIndexStart(batch.Key.SubMeshIndex), batch.Key.Mesh.GetBaseVertex(batch.Key.SubMeshIndex), (uint)length);
			commandBuffer.SetBufferData(batch.ArgsBuffer, batch.Args);
			batch.PropertyBlock.SetBuffer(InstanceBufferPropertyId, batch.InstanceBuffer);
			batch.PropertyBlock.SetBuffer(VisibleInstanceIndicesPropertyId, batch.VisibleIndicesBuffer);
		}
		using (IndirectDrawMarker.Auto())
		{
			commandBuffer.DrawMeshInstancedIndirect(batch.Key.Mesh, batch.Key.SubMeshIndex, batch.RuntimeMaterial, passIndex, batch.ArgsBuffer, 0, batch.PropertyBlock);
		}
	}

	private static void DrawDirect(CommandBuffer commandBuffer, RenderBatch batch, NativeArray<DirectInstanceData> directData, NativeArray<uint> visibleIndices, Matrix4x4[] directMatrices, float[] directSelectionIntensities, float[] directInvalidIntensities, int passIndex)
	{
		int length = visibleIndices.Length;
		using (DirectDrawMarker.Auto())
		{
			int num;
			for (int i = 0; i < length; i += num)
			{
				num = math.min(1023, length - i);
				for (int j = 0; j < num; j++)
				{
					uint index = visibleIndices.get_Item(i + j);
					DirectInstanceData directInstanceData = directData.get_Item((int)index);
					directMatrices[j] = GpuInstanceUtility.ToUnityObjectToWorld(in directInstanceData.ObjectToWorld);
					directSelectionIntensities[j] = directInstanceData.SelectionIntensity;
					directInvalidIntensities[j] = directInstanceData.InvalidIntensity;
				}
				batch.PropertyBlock.SetFloatArray(SelectionIntensityPropertyId, directSelectionIntensities);
				batch.PropertyBlock.SetFloatArray(InvalidIntensityPropertyId, directInvalidIntensities);
				commandBuffer.DrawMeshInstanced(batch.Key.Mesh, batch.Key.SubMeshIndex, batch.RuntimeMaterial, passIndex, directMatrices, num, batch.PropertyBlock);
			}
		}
	}

	private RenderBatch GetOrCreateBatch(in InstanceRenderPartData renderPart)
	{
		InstanceRenderBatchKey key = new InstanceRenderBatchKey(in renderPart);
		if (_batchMap.TryGetValue(key, out var value))
		{
			return value;
		}
		value = null;
		try
		{
			if (_useIndirect && !ShaderSupportsIndirect(renderPart.Material))
			{
				throw new InvalidOperationException("Material '" + renderPart.Material.name + "' does not support the fixed Indirect backend.");
			}
			value = new RenderBatch(key, _useIndirect);
			if (_hasSelectionOutlineColorOverride)
			{
				ApplySelectionOutlineColors(value.RuntimeMaterial);
			}
			_batchMap.Add(key, value);
			try
			{
				_batches.Add(value);
			}
			catch
			{
				_batchMap.Remove(key);
				throw;
			}
			return value;
		}
		catch
		{
			value?.Dispose();
			throw;
		}
	}

	private void PrebuildCatalogBatches()
	{
		for (int i = 0; i < _renderParts.Count; i++)
		{
			InstanceRenderPartData part = _renderParts.get_Item(i);
			if (IsValidRenderPart(in part))
			{
				GetOrCreateBatch(in part);
			}
		}
	}

	private void ApplySelectionOutlineColors(Material runtimeMaterial)
	{
		if (runtimeMaterial.HasProperty(SelectionColorPropertyId))
		{
			runtimeMaterial.SetColor(SelectionColorPropertyId, _selectionOutlineValidColor);
		}
		if (runtimeMaterial.HasProperty(InvalidColorPropertyId))
		{
			runtimeMaterial.SetColor(InvalidColorPropertyId, _selectionOutlineInvalidColor);
		}
	}

	private static bool ShaderSupportsIndirect(Material material)
	{
		return string.Equals(material.GetTag("IQIInstancedObject", searchFallbacks: false, "False"), "True", StringComparison.OrdinalIgnoreCase);
	}

	private void ValidateRenderPartsForBackend(InstanceRenderPartData[] renderParts)
	{
		if (!_useIndirect || renderParts == null)
		{
			return;
		}
		for (int i = 0; i < renderParts.Length; i++)
		{
			InstanceRenderPartData part = renderParts[i];
			if (IsValidRenderPart(in part) && !ShaderSupportsIndirect(part.Material))
			{
				throw new InvalidOperationException("Material '" + part.Material.name + "' does not support the fixed Indirect backend.");
			}
		}
	}

	private static bool IsValidRenderPart(in InstanceRenderPartData part)
	{
		if (part.Mesh != null && part.Material != null && (uint)part.SubMeshIndex < (uint)part.Mesh.subMeshCount)
		{
			return (uint)part.Layer < 32u;
		}
		return false;
	}

	private void EnsureNotDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("InstanceRenderer");
		}
	}
}
