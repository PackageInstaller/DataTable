using System;
using System.Collections.Generic;
using IQIGame.Extension;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering.InstancedObjects;

internal sealed class InstanceCutoutManager : IDisposable
{
	[BurstCompile]
	private struct JobSelectCutouts : IJob
	{
		[ReadOnly]
		public NativeArray<InstanceCutoutRecord> Instances;

		[ReadOnly]
		public NativeArray<InstanceCutoutRuntimeDefinition> Definitions;

		[ReadOnly]
		public NativeArray<float4> FrustumPlanes;

		[ReadOnly]
		public float3 CameraPosition;

		[ReadOnly]
		public byte IncludeAllVisible;

		public NativeArray<InstanceCutoutCandidate> SelectedCandidates;

		public NativeArray<int> SelectedCount;

		public void Execute()
		{
			int selectedCount = 0;
			for (int i = 0; i < Instances.Length; i++)
			{
				InstanceCutoutRecord instanceCutoutRecord = Instances.get_Item(i);
				if (instanceCutoutRecord.Visible != 0 && (uint)instanceCutoutRecord.DefinitionIndex < (uint)Definitions.Length)
				{
					InstanceCutoutRuntimeDefinition instanceCutoutRuntimeDefinition = Definitions.get_Item(instanceCutoutRecord.DefinitionIndex);
					float uniformScale = instanceCutoutRecord.Pose.UniformScale;
					float3 float5 = instanceCutoutRecord.Pose.Position + math.rotate(instanceCutoutRecord.Pose.Rotation, instanceCutoutRuntimeDefinition.LocalCenter * uniformScale);
					float radius = math.length(new float3(instanceCutoutRuntimeDefinition.Size.x * 0.5f * uniformScale, instanceCutoutRuntimeDefinition.Size.y * 0.5f * uniformScale, instanceCutoutRecord.CutoutNormalRange));
					if (IncludeAllVisible != 0 || IntersectsFrustum(float5, radius))
					{
						float3 x = float5 - CameraPosition;
						InstanceCutoutCandidate candidate = new InstanceCutoutCandidate
						{
							InstanceIndex = i,
							DistanceSquared = math.lengthsq(x),
							HandleIndex = instanceCutoutRecord.Handle.Index,
							HandleGeneration = instanceCutoutRecord.Handle.Generation
						};
						InsertCandidate(candidate, ref selectedCount);
					}
				}
			}
			SelectedCount.set_Item(0, selectedCount);
		}

		private bool IntersectsFrustum(float3 center, float radius)
		{
			for (int i = 0; i < FrustumPlanes.Length; i++)
			{
				float4 float5 = FrustumPlanes.get_Item(i);
				if (math.dot(float5.xyz, center) + float5.w < 0f - radius)
				{
					return false;
				}
			}
			return true;
		}

		private void InsertCandidate(InstanceCutoutCandidate candidate, ref int selectedCount)
		{
			int num;
			if (selectedCount < 16)
			{
				num = selectedCount;
				selectedCount++;
			}
			else
			{
				num = 15;
				if (!IsBefore(candidate, SelectedCandidates.get_Item(num)))
				{
					return;
				}
			}
			while (num > 0 && IsBefore(candidate, SelectedCandidates.get_Item(num - 1)))
			{
				SelectedCandidates.set_Item(num, SelectedCandidates.get_Item(num - 1));
				num--;
			}
			SelectedCandidates.set_Item(num, candidate);
		}

		private static bool IsBefore(InstanceCutoutCandidate left, InstanceCutoutCandidate right)
		{
			if (left.DistanceSquared < right.DistanceSquared)
			{
				return true;
			}
			if (left.DistanceSquared > right.DistanceSquared)
			{
				return false;
			}
			if (left.HandleIndex < right.HandleIndex)
			{
				return true;
			}
			if (left.HandleIndex > right.HandleIndex)
			{
				return false;
			}
			return left.HandleGeneration < right.HandleGeneration;
		}
	}

	internal const int MaskResolution = 256;

	internal const int MaxVisibleCutoutCount = 16;

	private readonly Dictionary<int, int> _definitionLookup;

	private readonly Dictionary<InstanceHandle, int> _instanceLookup;

	private readonly List<Texture2D> _definitionMasks;

	private readonly Plane[] _managedFrustumPlanes;

	private readonly OperableCutoutData[] _preparedCutouts;

	private bool _isSupported;

	private NativeList<InstanceCutoutRuntimeDefinition> _definitions;

	private NativeList<InstanceCutoutRecord> _instances;

	private NativeArray<float4> _frustumPlanes;

	private NativeArray<InstanceCutoutCandidate> _selectedCandidates;

	private NativeArray<int> _selectedCount;

	private Texture2DArray _maskArray;

	private int _maskArrayCapacity;

	private JobHandle _pendingJob;

	private bool _hasPendingJob;

	private int _stateVersion;

	private int _preparedStateVersion = -1;

	private int _preparedFrame = -1;

	private int _preparedCameraId;

	private byte _preparedIncludeAllVisible;

	private int _preparedCount;

	private bool _hasLoggedUnsupportedWarning;

	private bool _disposed;

	internal int Count
	{
		get
		{
			if (!_instances.IsCreated)
			{
				return 0;
			}
			return _instances.Length;
		}
	}

	internal Texture2DArray MaskArray => _maskArray;

	internal InstanceCutoutManager(InstanceDefinitionSnapshot snapshot, Allocator allocator, int initialInstanceCapacity)
	{
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		if (initialInstanceCapacity < 0)
		{
			throw new ArgumentOutOfRangeException("initialInstanceCapacity");
		}
		int num = math.max(1, snapshot.Cutouts.Length);
		_definitionLookup = new Dictionary<int, int>(num);
		_instanceLookup = new Dictionary<InstanceHandle, int>(math.max(1, initialInstanceCapacity));
		_definitionMasks = new List<Texture2D>(num);
		_managedFrustumPlanes = new Plane[6];
		_preparedCutouts = new OperableCutoutData[16];
		CopyTextureSupport copyTextureSupport = SystemInfo.copyTextureSupport;
		_isSupported = SystemInfo.supports2DArrayTextures && (copyTextureSupport & CopyTextureSupport.DifferentTypes) != 0 && SystemInfo.SupportsTextureFormat(TextureFormat.R8);
		try
		{
			_definitions = new NativeList<InstanceCutoutRuntimeDefinition>(num, allocator);
			_instances = new NativeList<InstanceCutoutRecord>(math.max(1, initialInstanceCapacity), allocator);
			_frustumPlanes = new NativeArray<float4>(6, allocator, NativeArrayOptions.UninitializedMemory);
			_selectedCandidates = new NativeArray<InstanceCutoutCandidate>(16, allocator, NativeArrayOptions.UninitializedMemory);
			_selectedCount = new NativeArray<int>(1, allocator);
			EnsureDefinitionCapacity(snapshot);
			AppendDefinitions(snapshot);
		}
		catch
		{
			Dispose();
			throw;
		}
	}

	internal void EnsureDefinitionCapacity(InstanceDefinitionSnapshot snapshot)
	{
		EnsureNotDisposed();
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		CompletePendingJob();
		int num = snapshot.Cutouts.Length;
		if (num == 0)
		{
			return;
		}
		if (!_isSupported)
		{
			if (!_hasLoggedUnsupportedWarning)
			{
				Debug.LogWarning("当前设备不支持 InstancedObject 门洞所需的 R8 Texture2DArray/CopyTexture，门洞镂空已禁用，其他 InstancedObject 继续正常工作。");
				_hasLoggedUnsupportedWarning = true;
			}
			return;
		}
		ValidatePendingDefinitions(snapshot.Cutouts);
		int num2 = checked(_definitions.Length + num);
		if (_definitions.Capacity < num2)
		{
			_definitions.Capacity = num2;
		}
		if (_definitionMasks.Capacity < num2)
		{
			_definitionMasks.Capacity = num2;
		}
		_definitionLookup.EnsureCapacity(num2);
		try
		{
			EnsureMaskArrayCapacity(num2);
			for (int i = 0; i < num; i++)
			{
				CopyMask(snapshot.Cutouts[i].Mask, _maskArray, _definitions.Length + i);
			}
		}
		catch (UnityException exception)
		{
			DisableCutouts(exception);
		}
		catch (ArgumentException exception2)
		{
			DisableCutouts(exception2);
		}
	}

	internal void AppendDefinitions(InstanceDefinitionSnapshot snapshot)
	{
		EnsureNotDisposed();
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		CompletePendingJob();
		if (_isSupported)
		{
			for (int i = 0; i < snapshot.Cutouts.Length; i++)
			{
				InstanceCutoutDefinitionData instanceCutoutDefinitionData = snapshot.Cutouts[i];
				int length = _definitions.Length;
				_definitions.Add(new InstanceCutoutRuntimeDefinition
				{
					LocalCenter = instanceCutoutDefinitionData.LocalCenter,
					LocalAxisX = instanceCutoutDefinitionData.LocalAxisX,
					LocalAxisY = instanceCutoutDefinitionData.LocalAxisY,
					LocalNormal = instanceCutoutDefinitionData.LocalNormal,
					Size = instanceCutoutDefinitionData.Size,
					HalfDepth = instanceCutoutDefinitionData.HalfDepth,
					MaskThreshold = instanceCutoutDefinitionData.MaskThreshold,
					MaskIndex = length,
					UsesWorldSpaceNormalRange = (byte)(instanceCutoutDefinitionData.UsesWorldSpaceNormalRange ? 1 : 0)
				});
				_definitionMasks.Add(instanceCutoutDefinitionData.Mask);
				_definitionLookup.Add(instanceCutoutDefinitionData.DefinitionId, length);
			}
			MarkDirty();
		}
	}

	internal void EnsureInstanceCapacity(int requiredCount)
	{
		EnsureNotDisposed();
		if (requiredCount < 0)
		{
			throw new ArgumentOutOfRangeException("requiredCount");
		}
		CompletePendingJob();
		if (_instances.Capacity < requiredCount)
		{
			_instances.Capacity = requiredCount;
		}
		_instanceLookup.EnsureCapacity(requiredCount);
	}

	internal void AddInstance(InstanceHandle handle, InstanceDefinitionId definitionId, in InstancePose pose)
	{
		EnsureNotDisposed();
		CompletePendingJob();
		if (!_definitionLookup.TryGetValue(definitionId.Value, out var value))
		{
			return;
		}
		if (_instanceLookup.ContainsKey(handle))
		{
			throw new ArgumentException($"Cutout instance handle {handle} is already registered.", "handle");
		}
		EnsureInstanceCapacity(checked(_instances.Length + 1));
		float cutoutNormalRange = ResolveCutoutNormalRange(_definitions.get_Item(value), pose.UniformScale);
		int length = _instances.Length;
		_instanceLookup.Add(handle, length);
		try
		{
			ref NativeList<InstanceCutoutRecord> instances = ref _instances;
			InstanceCutoutRecord value2 = new InstanceCutoutRecord
			{
				Handle = handle,
				DefinitionIndex = value,
				Pose = pose,
				CutoutNormalRange = cutoutNormalRange,
				Visible = 1
			};
			instances.Add(in value2);
			MarkDirty();
		}
		catch
		{
			_instanceLookup.Remove(handle);
			throw;
		}
	}

	internal void SetPose(InstanceHandle handle, in InstancePose pose)
	{
		EnsureNotDisposed();
		CompletePendingJob();
		if (_instanceLookup.TryGetValue(handle, out var value))
		{
			InstanceCutoutRecord value2 = _instances.get_Item(value);
			value2.Pose = pose;
			value2.CutoutNormalRange = ResolveCutoutNormalRange(_definitions.get_Item(value2.DefinitionIndex), pose.UniformScale);
			_instances.set_Item(value, value2);
			MarkDirty();
		}
	}

	internal void SetVisible(InstanceHandle handle, bool visible)
	{
		EnsureNotDisposed();
		CompletePendingJob();
		if (_instanceLookup.TryGetValue(handle, out var value))
		{
			InstanceCutoutRecord value2 = _instances.get_Item(value);
			value2.Visible = (byte)(visible ? 1 : 0);
			_instances.set_Item(value, value2);
			MarkDirty();
		}
	}

	internal void RemoveInstance(InstanceHandle handle)
	{
		if (_disposed)
		{
			return;
		}
		CompletePendingJob();
		if (_instanceLookup.TryGetValue(handle, out var value))
		{
			int num = _instances.Length - 1;
			InstanceCutoutRecord instanceCutoutRecord = _instances.get_Item(num);
			_instances.RemoveAtSwapBack(value);
			_instanceLookup.Remove(handle);
			if (value != num)
			{
				_instanceLookup.set_Item(instanceCutoutRecord.Handle, value);
			}
			MarkDirty();
		}
	}

	internal void Prepare(Camera camera, bool includeAllVisible)
	{
		EnsureNotDisposed();
		if (camera == null)
		{
			throw new ArgumentNullException("camera");
		}
		CompletePendingJob();
		int instanceID = camera.GetInstanceID();
		byte b = (byte)(includeAllVisible ? 1 : 0);
		if (_preparedFrame == Time.frameCount && _preparedCameraId == instanceID && _preparedIncludeAllVisible == b && _preparedStateVersion == _stateVersion)
		{
			return;
		}
		if (_instances.Length == 0)
		{
			_preparedCount = 0;
			_preparedFrame = Time.frameCount;
			_preparedCameraId = instanceID;
			_preparedIncludeAllVisible = b;
			_preparedStateVersion = _stateVersion;
			return;
		}
		if (!includeAllVisible)
		{
			GeometryUtility.CalculateFrustumPlanes(camera.cullingMatrix, _managedFrustumPlanes);
			for (int i = 0; i < _managedFrustumPlanes.Length; i++)
			{
				Plane plane = _managedFrustumPlanes[i];
				Vector3 normal = plane.normal;
				_frustumPlanes.set_Item(i, new float4(normal.x, normal.y, normal.z, plane.distance));
			}
		}
		JobSelectCutouts jobData = new JobSelectCutouts
		{
			Instances = _instances.AsArray(),
			Definitions = _definitions.AsArray(),
			FrustumPlanes = _frustumPlanes,
			CameraPosition = camera.transform.position,
			IncludeAllVisible = (byte)(includeAllVisible ? 1 : 0),
			SelectedCandidates = _selectedCandidates,
			SelectedCount = _selectedCount
		};
		_pendingJob = jobData.Schedule();
		_hasPendingJob = true;
		CompletePendingJob();
		_preparedCount = math.clamp(_selectedCount.get_Item(0), 0, 16);
		for (int j = 0; j < _preparedCount; j++)
		{
			BuildPreparedCutout(_selectedCandidates.get_Item(j).InstanceIndex, out _preparedCutouts[j]);
		}
		_preparedFrame = Time.frameCount;
		_preparedCameraId = instanceID;
		_preparedIncludeAllVisible = b;
		_preparedStateVersion = _stateVersion;
	}

	internal void Upload(CommandBuffer commandBuffer)
	{
		EnsureNotDisposed();
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		CompletePendingJob();
		Operable.Instance.SetCutouts(commandBuffer, _preparedCutouts, _preparedCount, _maskArray);
	}

	internal void CompletePendingJob()
	{
		if (!_hasPendingJob)
		{
			return;
		}
		try
		{
			_pendingJob.Complete();
		}
		finally
		{
			_pendingJob = default;
			_hasPendingJob = false;
		}
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		try
		{
			CompletePendingJob();
		}
		finally
		{
			if (_instances.IsCreated)
			{
				_instances.Dispose();
			}
			if (_definitions.IsCreated)
			{
				_definitions.Dispose();
			}
			if (_frustumPlanes.IsCreated)
			{
				_frustumPlanes.Dispose();
			}
			if (_selectedCandidates.IsCreated)
			{
				_selectedCandidates.Dispose();
			}
			if (_selectedCount.IsCreated)
			{
				_selectedCount.Dispose();
			}
			DestroyTextureArray(_maskArray);
			_maskArray = null;
			_maskArrayCapacity = 0;
			_instanceLookup?.Clear();
			_definitionLookup?.Clear();
			_definitionMasks?.Clear();
			try
			{
				Operable.Instance.ClearCutouts();
			}
			finally
			{
				_disposed = true;
			}
		}
	}

	private void ValidatePendingDefinitions(InstanceCutoutDefinitionData[] cutouts)
	{
		for (int i = 0; i < cutouts.Length; i++)
		{
			InstanceCutoutDefinitionData instanceCutoutDefinitionData = cutouts[i];
			if (_definitionLookup.ContainsKey(instanceCutoutDefinitionData.DefinitionId))
			{
				throw new ArgumentException($"Duplicate cutout DefinitionId {instanceCutoutDefinitionData.DefinitionId}.", "cutouts");
			}
			for (int j = 0; j < i; j++)
			{
				if (cutouts[j].DefinitionId == instanceCutoutDefinitionData.DefinitionId)
				{
					throw new ArgumentException($"Duplicate cutout DefinitionId {instanceCutoutDefinitionData.DefinitionId}.", "cutouts");
				}
			}
			ValidateMask(instanceCutoutDefinitionData.Mask, instanceCutoutDefinitionData.DefinitionId);
		}
	}

	private void BuildPreparedCutout(int instanceIndex, out OperableCutoutData cutout)
	{
		InstanceCutoutRecord instanceCutoutRecord = _instances.get_Item(instanceIndex);
		InstanceCutoutRuntimeDefinition instanceCutoutRuntimeDefinition = _definitions.get_Item(instanceCutoutRecord.DefinitionIndex);
		float uniformScale = instanceCutoutRecord.Pose.UniformScale;
		quaternion rotation = instanceCutoutRecord.Pose.Rotation;
		float3 float5 = instanceCutoutRecord.Pose.Position + math.rotate(rotation, instanceCutoutRuntimeDefinition.LocalCenter * uniformScale);
		float3 float6 = math.rotate(rotation, instanceCutoutRuntimeDefinition.LocalAxisX);
		float3 float7 = math.rotate(rotation, instanceCutoutRuntimeDefinition.LocalAxisY);
		float3 float8 = math.rotate(rotation, instanceCutoutRuntimeDefinition.LocalNormal);
		cutout = new OperableCutoutData
		{
			CenterWS = float5,
			AxisXWS = float6,
			AxisYWS = float7,
			NormalWS = float8,
			Size = instanceCutoutRuntimeDefinition.Size * uniformScale,
			HalfDepth = instanceCutoutRecord.CutoutNormalRange,
			Shape = OperableCutoutShape.Mask,
			MaskIndex = instanceCutoutRuntimeDefinition.MaskIndex,
			MaskThreshold = instanceCutoutRuntimeDefinition.MaskThreshold
		};
	}

	private static float ResolveCutoutNormalRange(in InstanceCutoutRuntimeDefinition definition, float uniformScale)
	{
		if (definition.UsesWorldSpaceNormalRange == 0)
		{
			return definition.HalfDepth * uniformScale;
		}
		return definition.HalfDepth;
	}

	private void MarkDirty()
	{
		_stateVersion = ((_stateVersion == int.MaxValue) ? 1 : (_stateVersion + 1));
	}

	private static void ValidateMask(Texture2D mask, int definitionId)
	{
		if (mask == null)
		{
			throw new ArgumentException($"Cutout definition {definitionId} has no mask.");
		}
		if (mask.width != 256 || mask.height != 256)
		{
			throw new ArgumentException($"Cutout definition {definitionId} mask must be {256}x{256}.");
		}
		if (mask.format != TextureFormat.R8)
		{
			throw new ArgumentException($"Cutout definition {definitionId} mask must use TextureFormat.R8.");
		}
		int num = CalculateMipCount(256);
		if (mask.mipmapCount != num)
		{
			throw new ArgumentException($"Cutout definition {definitionId} mask must contain {num} mip levels.");
		}
	}

	private void EnsureMaskArrayCapacity(int requiredCount)
	{
		if (_maskArray != null && _maskArrayCapacity >= requiredCount)
		{
			return;
		}
		int num = math.max(1, math.ceilpow2(requiredCount));
		Texture2DArray texture2DArray = new Texture2DArray(256, 256, num, TextureFormat.R8, mipChain: true, linear: true)
		{
			name = "Instanced Object Cutout Masks",
			hideFlags = HideFlags.HideAndDontSave,
			wrapMode = TextureWrapMode.Clamp,
			filterMode = FilterMode.Bilinear,
			anisoLevel = 0
		};
		try
		{
			for (int i = 0; i < _definitionMasks.Count; i++)
			{
				CopyMask(_definitionMasks.get_Item(i), texture2DArray, i);
			}
		}
		catch
		{
			DestroyTextureArray(texture2DArray);
			throw;
		}
		Texture2DArray maskArray = _maskArray;
		_maskArray = texture2DArray;
		_maskArrayCapacity = num;
		DestroyTextureArray(maskArray);
	}

	private static void CopyMask(Texture2D source, Texture2DArray destination, int destinationSlice)
	{
		for (int i = 0; i < source.mipmapCount; i++)
		{
			Graphics.CopyTexture(source, 0, i, destination, destinationSlice, i);
		}
	}

	private void DisableCutouts(Exception exception)
	{
		_isSupported = false;
		_preparedCount = 0;
		if (_instances.IsCreated)
		{
			_instances.Clear();
		}
		if (_definitions.IsCreated)
		{
			_definitions.Clear();
		}
		_instanceLookup.Clear();
		_definitionLookup.Clear();
		_definitionMasks.Clear();
		DestroyTextureArray(_maskArray);
		_maskArray = null;
		_maskArrayCapacity = 0;
		MarkDirty();
		Operable.Instance.ClearCutouts();
		if (!_hasLoggedUnsupportedWarning)
		{
			Debug.LogWarning("InstancedObject 门洞 Mask 复制失败，门洞镂空已禁用，其他 InstancedObject 继续正常工作。 原因：" + exception.Message);
			_hasLoggedUnsupportedWarning = true;
		}
	}

	private static int CalculateMipCount(int size)
	{
		int num = 1;
		while (size > 1)
		{
			size >>= 1;
			num++;
		}
		return num;
	}

	private static void DestroyTextureArray(Texture2DArray texture)
	{
		if (!(texture == null))
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(texture);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(texture);
			}
		}
	}

	private void EnsureNotDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("InstanceCutoutManager");
		}
	}
}
