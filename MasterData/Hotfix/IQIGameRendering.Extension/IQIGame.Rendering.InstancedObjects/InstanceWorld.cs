using System;
using System.Threading;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace IQIGame.Rendering.InstancedObjects;

internal sealed class InstanceWorld : IDisposable
{
	private const float QuaternionLengthSqEpsilon = 1E-12f;

	private const float QuaternionUnitTolerance = 0.001f;

	private static int s_lastIssuedGeneration;

	private NativeList<InstancePose> _poses;

	private NativeList<InstanceAnimationState> _animationStates;

	private NativeList<float> _selectionIntensities;

	private NativeList<byte> _invalidFlags;

	private NativeList<byte> _visibility;

	private NativeList<InstanceHandle> _handles;

	private NativeList<int> _definitionIndices;

	private NativeList<int> _slotToDense;

	private NativeList<int> _generations;

	private NativeList<int> _freeSlots;

	private NativeList<InstanceDefinitionData> _definitions;

	private NativeList<InstanceObbColliderData> _obbs;

	private NativeList<InstanceSphereColliderData> _spheres;

	private NativeArray<InstanceRayQuery> _singleRayQuery;

	private NativeArray<InstanceRaycastHit> _singleRaycastResult;

	private JobHandle _lastRaycastHandle;

	private int _renderVersion;

	private bool _disposed;

	public int Count
	{
		get
		{
			EnsureNotDisposed();
			CompleteRaycasts();
			return _poses.Length;
		}
	}

	public bool IsCreated
	{
		get
		{
			if (!_disposed)
			{
				return _poses.IsCreated;
			}
			return false;
		}
	}

	internal NativeArray<InstancePose> PosesNoSync => _poses.AsArray();

	internal NativeArray<float> SelectionIntensitiesNoSync => _selectionIntensities.AsArray();

	internal NativeArray<byte> InvalidFlagsNoSync => _invalidFlags.AsArray();

	internal NativeArray<byte> VisibilityNoSync => _visibility.AsArray();

	internal int RenderVersionNoSync => _renderVersion;

	internal InstanceWorld(InstanceDefinitionSnapshot snapshot, Allocator allocator, int initialCapacity = 16)
	{
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		if (initialCapacity < 0)
		{
			throw new ArgumentOutOfRangeException("initialCapacity");
		}
		if (allocator == Allocator.Invalid || allocator == Allocator.None || allocator == Allocator.Temp)
		{
			throw new ArgumentException("InstanceWorld requires an owning job-compatible allocator.", "allocator");
		}
		_lastRaycastHandle = default;
		_renderVersion = 0;
		_disposed = true;
		InstanceDefinitionData[] definitions = snapshot.Definitions;
		InstanceObbColliderData[] obbs = snapshot.Obbs;
		InstanceSphereColliderData[] spheres = snapshot.Spheres;
		try
		{
			_poses = new NativeList<InstancePose>(initialCapacity, allocator);
			_animationStates = new NativeList<InstanceAnimationState>(initialCapacity, allocator);
			_selectionIntensities = new NativeList<float>(initialCapacity, allocator);
			_invalidFlags = new NativeList<byte>(initialCapacity, allocator);
			_visibility = new NativeList<byte>(initialCapacity, allocator);
			_handles = new NativeList<InstanceHandle>(initialCapacity, allocator);
			_definitionIndices = new NativeList<int>(initialCapacity, allocator);
			_slotToDense = new NativeList<int>(initialCapacity, allocator);
			_generations = new NativeList<int>(initialCapacity, allocator);
			_freeSlots = new NativeList<int>(initialCapacity, allocator);
			_definitions = CreateNativeList(definitions, allocator);
			_obbs = CreateNativeList(obbs, allocator);
			_spheres = CreateNativeList(spheres, allocator);
			_singleRayQuery = new NativeArray<InstanceRayQuery>(1, allocator, NativeArrayOptions.UninitializedMemory);
			_singleRaycastResult = new NativeArray<InstanceRaycastHit>(1, allocator, NativeArrayOptions.UninitializedMemory);
			_disposed = false;
		}
		catch
		{
			DisposeNativeContainers(null);
			throw;
		}
	}

	public InstanceHandle Create(InstanceDefinitionId definitionId, in InstancePose pose)
	{
		return Create(definitionId, in pose, default);
	}

	public InstanceHandle Create(InstanceDefinitionId definitionId, in InstancePose pose, InstanceAnimationState animationState, bool visible = true)
	{
		EnsureNotDisposed();
		CompleteRaycasts();
		ValidatePose(in pose);
		int value = FindDefinitionIndex(definitionId);
		if (value < 0)
		{
			throw new ArgumentException($"Unknown InstanceDefinitionId {definitionId.Value}.", "definitionId");
		}
		int value2 = AllocateGlobalGeneration();
		int length = _freeSlots.Length;
		int index;
		if (length > 0)
		{
			index = _freeSlots.get_Item(length - 1);
			_freeSlots.RemoveAt(length - 1);
			_generations.set_Item(index, value2);
		}
		else
		{
			index = _slotToDense.Length;
			_slotToDense.Add(-1);
			_generations.Add(in value2);
		}
		int length2 = _poses.Length;
		InstanceHandle value3 = new InstanceHandle(index, value2);
		_slotToDense.set_Item(index, length2);
		_poses.Add(in pose);
		_animationStates.Add(in animationState);
		_selectionIntensities.Add(0f);
		_invalidFlags.Add((byte)0);
		_visibility.Add((byte)(visible ? 1 : 0));
		_handles.Add(in value3);
		_definitionIndices.Add(in value);
		MarkRenderDirty();
		return value3;
	}

	public bool Destroy(InstanceHandle handle)
	{
		EnsureNotDisposed();
		CompleteRaycasts();
		if (!TryGetDenseIndex(handle, out var denseIndex))
		{
			return false;
		}
		int num = _poses.Length - 1;
		if (denseIndex != num)
		{
			_poses.set_Item(denseIndex, _poses.get_Item(num));
			_animationStates.set_Item(denseIndex, _animationStates.get_Item(num));
			_selectionIntensities.set_Item(denseIndex, _selectionIntensities.get_Item(num));
			_invalidFlags.set_Item(denseIndex, _invalidFlags.get_Item(num));
			_visibility.set_Item(denseIndex, _visibility.get_Item(num));
			_handles.set_Item(denseIndex, _handles.get_Item(num));
			_definitionIndices.set_Item(denseIndex, _definitionIndices.get_Item(num));
			InstanceHandle instanceHandle = _handles.get_Item(denseIndex);
			_slotToDense.set_Item(instanceHandle.Index, denseIndex);
		}
		_poses.RemoveAt(num);
		_animationStates.RemoveAt(num);
		_selectionIntensities.RemoveAt(num);
		_invalidFlags.RemoveAt(num);
		_visibility.RemoveAt(num);
		_handles.RemoveAt(num);
		_definitionIndices.RemoveAt(num);
		_slotToDense.set_Item(handle.Index, -1);
		_generations.set_Item(handle.Index, 0);
		_freeSlots.Add(in handle.Index);
		MarkRenderDirty();
		return true;
	}

	public bool SetPose(InstanceHandle handle, in InstancePose pose)
	{
		EnsureNotDisposed();
		CompleteRaycasts();
		if (!TryGetDenseIndex(handle, out var denseIndex))
		{
			return false;
		}
		ValidatePose(in pose);
		if (_poses.get_Item(denseIndex).Equals(pose))
		{
			return true;
		}
		_poses.set_Item(denseIndex, pose);
		MarkRenderDirty();
		return true;
	}

	public bool SetVisible(InstanceHandle handle, bool visible)
	{
		EnsureNotDisposed();
		if (!TryGetDenseIndex(handle, out var denseIndex))
		{
			return false;
		}
		byte b = (byte)(visible ? 1 : 0);
		if (_visibility.get_Item(denseIndex) == b)
		{
			return true;
		}
		_visibility.set_Item(denseIndex, b);
		MarkRenderDirty();
		return true;
	}

	public bool SetSelectionIntensity(InstanceHandle handle, float intensity)
	{
		EnsureNotDisposed();
		if (!math.isfinite(intensity) || intensity < 0f || intensity > 1f)
		{
			throw new ArgumentOutOfRangeException("intensity", intensity, "Selection intensity must be finite and in the [0, 1] range.");
		}
		if (!TryGetDenseIndex(handle, out var denseIndex))
		{
			return false;
		}
		if (_selectionIntensities.get_Item(denseIndex).Equals(intensity))
		{
			return true;
		}
		_selectionIntensities.set_Item(denseIndex, intensity);
		MarkRenderDirty();
		return true;
	}

	public bool SetInvalid(InstanceHandle handle, bool invalid)
	{
		EnsureNotDisposed();
		if (!TryGetDenseIndex(handle, out var denseIndex))
		{
			return false;
		}
		byte b = (byte)(invalid ? 1 : 0);
		if (_invalidFlags.get_Item(denseIndex) == b)
		{
			return true;
		}
		_invalidFlags.set_Item(denseIndex, b);
		MarkRenderDirty();
		return true;
	}

	public bool IsInvalid(InstanceHandle handle)
	{
		EnsureNotDisposed();
		if (TryGetDenseIndex(handle, out var denseIndex))
		{
			return _invalidFlags.get_Item(denseIndex) != 0;
		}
		return false;
	}

	public bool SetAnimationState(InstanceHandle handle, in InstanceAnimationState animationState)
	{
		EnsureNotDisposed();
		if (!TryGetDenseIndex(handle, out var denseIndex))
		{
			return false;
		}
		_animationStates.set_Item(denseIndex, animationState);
		return true;
	}

	public bool TryGetPose(InstanceHandle handle, out InstancePose pose)
	{
		EnsureNotDisposed();
		CompleteRaycasts();
		if (TryGetDenseIndex(handle, out var denseIndex))
		{
			pose = _poses.get_Item(denseIndex);
			return true;
		}
		pose = default;
		return false;
	}

	public bool IsVisible(InstanceHandle handle)
	{
		EnsureNotDisposed();
		if (TryGetDenseIndex(handle, out var denseIndex))
		{
			return _visibility.get_Item(denseIndex) != 0;
		}
		return false;
	}

	public bool IsAlive(InstanceHandle handle)
	{
		EnsureNotDisposed();
		int denseIndex;
		return TryGetDenseIndex(handle, out denseIndex);
	}

	internal void CompletePendingJobs()
	{
		EnsureNotDisposed();
		CompleteRaycasts();
	}

	internal bool ContainsDefinition(InstanceDefinitionId definitionId)
	{
		EnsureNotDisposed();
		return FindDefinitionIndex(definitionId) >= 0;
	}

	internal void EnsureDefinitionCapacity(InstanceDefinitionSnapshot snapshot)
	{
		EnsureNotDisposed();
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		if (snapshot.Definitions.Length != 1)
		{
			throw new ArgumentException("Runtime registration requires exactly one definition.", "snapshot");
		}
		CompleteRaycasts();
		checked
		{
			EnsureCapacity(ref _definitions, _definitions.Length + 1);
			EnsureCapacity(ref _obbs, _obbs.Length + snapshot.Obbs.Length);
			EnsureCapacity(ref _spheres, _spheres.Length + snapshot.Spheres.Length);
		}
	}

	internal void AppendDefinition(InstanceDefinitionId id, InstanceDefinitionSnapshot snapshot, int renderPartStart)
	{
		EnsureNotDisposed();
		if (snapshot == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		if (snapshot.Definitions.Length != 1)
		{
			throw new ArgumentException("Runtime registration requires exactly one definition.", "snapshot");
		}
		if (ContainsDefinition(id))
		{
			throw new ArgumentException($"Duplicate InstanceDefinitionId {id.Value}.", "id");
		}
		int length = _obbs.Length;
		int length2 = _spheres.Length;
		for (int i = 0; i < snapshot.Obbs.Length; i++)
		{
			_obbs.Add(in snapshot.Obbs[i]);
		}
		for (int j = 0; j < snapshot.Spheres.Length; j++)
		{
			_spheres.Add(in snapshot.Spheres[j]);
		}
		InstanceDefinitionData value = snapshot.Definitions[0];
		value.DefinitionId = id.Value;
		value.RenderPartStart = renderPartStart;
		value.ObbStart = length;
		value.SphereStart = length2;
		_definitions.Add(in value);
	}

	internal bool TryGetRenderDataNoSync(InstanceHandle handle, out InstancePose pose, out InstanceDefinitionData definition, out int denseIndex)
	{
		EnsureNotDisposed();
		if (!TryGetDenseIndex(handle, out denseIndex))
		{
			pose = default;
			definition = default;
			return false;
		}
		pose = _poses.get_Item(denseIndex);
		definition = _definitions.get_Item(_definitionIndices.get_Item(denseIndex));
		return true;
	}

	public JobHandle ScheduleRaycast(NativeArray<InstanceRayQuery> queries, NativeArray<InstanceRaycastHit> results, JobHandle dependency = default(JobHandle))
	{
		EnsureNotDisposed();
		if (!queries.IsCreated)
		{
			throw new ArgumentException("Queries must be created.", "queries");
		}
		if (!results.IsCreated)
		{
			throw new ArgumentException("Results must be created.", "results");
		}
		if (results.Length < queries.Length)
		{
			throw new ArgumentException("Results must contain at least one element per query.", "results");
		}
		JobHandle dependsOn = JobHandle.CombineDependencies(_lastRaycastHandle, dependency);
		RaycastBatchJob jobData = new RaycastBatchJob
		{
			Queries = queries,
			Poses = _poses.AsArray(),
			Handles = _handles.AsArray(),
			DefinitionIndices = _definitionIndices.AsArray(),
			Definitions = _definitions.AsArray(),
			Obbs = _obbs.AsArray(),
			Spheres = _spheres.AsArray(),
			Results = results
		};
		_lastRaycastHandle = jobData.Schedule(queries.Length, 32, dependsOn);
		return _lastRaycastHandle;
	}

	public bool RaycastClosest(in InstanceRayQuery query, out InstanceRaycastHit hit)
	{
		EnsureNotDisposed();
		CompleteRaycasts();
		_singleRayQuery.set_Item(0, query);
		ScheduleRaycast(_singleRayQuery, _singleRaycastResult).Complete();
		hit = _singleRaycastResult.get_Item(0);
		return hit.HasHit;
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			Exception firstException = null;
			try
			{
				CompleteRaycasts();
			}
			catch (Exception ex)
			{
				firstException = ex;
			}
			firstException = DisposeNativeContainers(firstException);
			_disposed = true;
			if (firstException != null)
			{
				throw firstException;
			}
		}
	}

	private Exception DisposeNativeContainers(Exception firstException)
	{
		try
		{
			if (_poses.IsCreated)
			{
				_poses.Dispose();
			}
		}
		catch (Exception ex)
		{
			if (firstException == null)
			{
				firstException = ex;
			}
		}
		try
		{
			if (_animationStates.IsCreated)
			{
				_animationStates.Dispose();
			}
		}
		catch (Exception ex2)
		{
			if (firstException == null)
			{
				firstException = ex2;
			}
		}
		try
		{
			if (_selectionIntensities.IsCreated)
			{
				_selectionIntensities.Dispose();
			}
		}
		catch (Exception ex3)
		{
			if (firstException == null)
			{
				firstException = ex3;
			}
		}
		try
		{
			if (_invalidFlags.IsCreated)
			{
				_invalidFlags.Dispose();
			}
		}
		catch (Exception ex4)
		{
			if (firstException == null)
			{
				firstException = ex4;
			}
		}
		try
		{
			if (_visibility.IsCreated)
			{
				_visibility.Dispose();
			}
		}
		catch (Exception ex5)
		{
			if (firstException == null)
			{
				firstException = ex5;
			}
		}
		try
		{
			if (_handles.IsCreated)
			{
				_handles.Dispose();
			}
		}
		catch (Exception ex6)
		{
			if (firstException == null)
			{
				firstException = ex6;
			}
		}
		try
		{
			if (_definitionIndices.IsCreated)
			{
				_definitionIndices.Dispose();
			}
		}
		catch (Exception ex7)
		{
			if (firstException == null)
			{
				firstException = ex7;
			}
		}
		try
		{
			if (_slotToDense.IsCreated)
			{
				_slotToDense.Dispose();
			}
		}
		catch (Exception ex8)
		{
			if (firstException == null)
			{
				firstException = ex8;
			}
		}
		try
		{
			if (_generations.IsCreated)
			{
				_generations.Dispose();
			}
		}
		catch (Exception ex9)
		{
			if (firstException == null)
			{
				firstException = ex9;
			}
		}
		try
		{
			if (_freeSlots.IsCreated)
			{
				_freeSlots.Dispose();
			}
		}
		catch (Exception ex10)
		{
			if (firstException == null)
			{
				firstException = ex10;
			}
		}
		try
		{
			if (_definitions.IsCreated)
			{
				_definitions.Dispose();
			}
		}
		catch (Exception ex11)
		{
			if (firstException == null)
			{
				firstException = ex11;
			}
		}
		try
		{
			if (_obbs.IsCreated)
			{
				_obbs.Dispose();
			}
		}
		catch (Exception ex12)
		{
			if (firstException == null)
			{
				firstException = ex12;
			}
		}
		try
		{
			if (_spheres.IsCreated)
			{
				_spheres.Dispose();
			}
		}
		catch (Exception ex13)
		{
			if (firstException == null)
			{
				firstException = ex13;
			}
		}
		try
		{
			if (_singleRayQuery.IsCreated)
			{
				_singleRayQuery.Dispose();
			}
		}
		catch (Exception ex14)
		{
			if (firstException == null)
			{
				firstException = ex14;
			}
		}
		try
		{
			if (_singleRaycastResult.IsCreated)
			{
				_singleRaycastResult.Dispose();
			}
		}
		catch (Exception ex15)
		{
			if (firstException == null)
			{
				firstException = ex15;
			}
		}
		return firstException;
	}

	private int FindDefinitionIndex(InstanceDefinitionId definitionId)
	{
		for (int i = 0; i < _definitions.Length; i++)
		{
			if (_definitions.get_Item(i).DefinitionId == definitionId.Value)
			{
				return i;
			}
		}
		return -1;
	}

	private static NativeList<T> CreateNativeList<T>(T[] source, Allocator allocator) where T : unmanaged
	{
		NativeList<T> result = new NativeList<T>(source.Length, allocator);
		for (int i = 0; i < source.Length; i++)
		{
			result.Add(in source[i]);
		}
		return result;
	}

	private static void EnsureCapacity<T>(ref NativeList<T> list, int requiredCapacity) where T : unmanaged
	{
		if (list.Capacity < requiredCapacity)
		{
			list.Capacity = requiredCapacity;
		}
	}

	private bool TryGetDenseIndex(InstanceHandle handle, out int denseIndex)
	{
		if (handle.Index < 0 || handle.Index >= _slotToDense.Length)
		{
			denseIndex = -1;
			return false;
		}
		if (_generations.get_Item(handle.Index) != handle.Generation)
		{
			denseIndex = -1;
			return false;
		}
		denseIndex = _slotToDense.get_Item(handle.Index);
		if (denseIndex >= 0)
		{
			return denseIndex < _poses.Length;
		}
		return false;
	}

	private void CompleteRaycasts()
	{
		_lastRaycastHandle.Complete();
	}

	private static int AllocateGlobalGeneration()
	{
		int num;
		int num2;
		do
		{
			num = Volatile.Read(ref s_lastIssuedGeneration);
			if (num == int.MaxValue)
			{
				throw new InvalidOperationException("InstanceHandle generation space is exhausted; generations cannot be reused safely.");
			}
			num2 = num + 1;
		}
		while (Interlocked.CompareExchange(ref s_lastIssuedGeneration, num2, num) != num);
		return num2;
	}

	private void MarkRenderDirty()
	{
		_renderVersion++;
	}

	private static void ValidatePose(in InstancePose pose)
	{
		if (!math.all(math.isfinite(pose.Position)))
		{
			throw new ArgumentOutOfRangeException("pose", "InstancePose position must contain only finite values.");
		}
		float4 value = pose.Rotation.value;
		float num = math.lengthsq(value);
		if (!math.all(math.isfinite(value)) || !math.isfinite(num) || num <= 1E-12f || math.abs(num - 1f) > 0.001f)
		{
			throw new ArgumentOutOfRangeException("pose", "InstancePose rotation must be a finite, normalized quaternion.");
		}
		if (!(pose.UniformScale > 0f) || !math.isfinite(pose.UniformScale))
		{
			throw new ArgumentOutOfRangeException("pose", pose.UniformScale, "InstancePose uniform scale must be finite and greater than zero.");
		}
	}

	private void EnsureNotDisposed()
	{
		if (_disposed)
		{
			throw new ObjectDisposedException("InstanceWorld");
		}
	}
}
