using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Rendering.InstancedObjects;

public sealed class InstancedObject : IDisposable
{
	public const float GridCellSize = 4f;

	private static InstancedObject _instance;

	private InstanceWorld _world;

	private InstanceSpatialGrid _grid;

	private InstanceRenderer _renderer;

	private InstanceCutoutManager _cutoutManager;

	private IInstanceAnimationBackend _animationBackend;

	private float _cutoutNormalRange;

	private bool _hasCutoutNormalRange;

	private bool _isUpdateSubscribed;

	private bool _disposed;

	public static InstancedObject Instance => _instance ?? (_instance = new InstancedObject());

	public bool IsInitialized
	{
		get
		{
			if (_world != null && _world.IsCreated)
			{
				return !_disposed;
			}
			return false;
		}
	}

	public int Count => RequireWorld().Count;

	internal bool HasPreparedSelection
	{
		get
		{
			if (IsInitialized)
			{
				return _renderer.HasPreparedSelection;
			}
			return false;
		}
	}

	private InstancedObject()
	{
	}

	public void Initialize(InstanceDefinitionRegistry registry, int initialCapacity = 64, IInstanceAnimationBackend animationBackend = null, bool forceDirectRendering = false)
	{
		if (registry == null)
		{
			throw new ArgumentNullException("registry");
		}
		if (registry.Count == 0)
		{
			throw new ArgumentException("Runtime definition registry must contain at least one definition.", "registry");
		}
		ValidateInitialization(initialCapacity);
		_cutoutNormalRange = registry.CutoutNormalRange;
		_hasCutoutNormalRange = registry.HasCutoutNormalRange;
		InitializeSnapshot(registry.CreateSnapshot(), initialCapacity, animationBackend, forceDirectRendering);
	}

	private void ValidateInitialization(int initialCapacity)
	{
		if (initialCapacity < 0)
		{
			throw new ArgumentOutOfRangeException("initialCapacity");
		}
		if (IsInitialized)
		{
			throw new InvalidOperationException("InstancedObject is already initialized.");
		}
	}

	private void InitializeSnapshot(InstanceDefinitionSnapshot snapshot, int initialCapacity, IInstanceAnimationBackend animationBackend, bool forceDirectRendering)
	{
		_disposed = false;
		_animationBackend = animationBackend ?? new NullAnimationBackend();
		try
		{
			_world = new InstanceWorld(snapshot, Allocator.Persistent, initialCapacity);
			_grid = new InstanceSpatialGrid(_world, Allocator.Persistent);
			bool useIndirect = InstanceRendererCapabilities.ShouldUseIndirect(GameRenderLOD.Instance.SupportComputeBuffer, forceDirectRendering);
			_renderer = new InstanceRenderer(_world, _grid, snapshot, Allocator.Persistent, useIndirect);
			_cutoutManager = new InstanceCutoutManager(snapshot, Allocator.Persistent, initialCapacity);
			SubscribeUpdate();
		}
		catch
		{
			CleanupFailedInitialization();
			throw;
		}
	}

	private void CleanupFailedInitialization()
	{
		try
		{
			UnsubscribeUpdate();
		}
		catch
		{
		}
		try
		{
			if (_cutoutManager != null)
			{
				_cutoutManager.Dispose();
			}
		}
		catch
		{
		}
		try
		{
			if (_renderer != null)
			{
				_renderer.Dispose();
			}
		}
		catch
		{
		}
		try
		{
			if (_grid != null)
			{
				_grid.Dispose();
			}
		}
		catch
		{
		}
		try
		{
			if (_world != null)
			{
				_world.Dispose();
			}
		}
		catch
		{
		}
		try
		{
			if (_animationBackend != null)
			{
				_animationBackend.Dispose();
			}
		}
		catch
		{
		}
		_renderer = null;
		_cutoutManager = null;
		_grid = null;
		_world = null;
		_animationBackend = null;
		_cutoutNormalRange = 0f;
		_hasCutoutNormalRange = false;
		_disposed = true;
	}

	public InstanceHandle Create(InstanceDefinitionId id, in InstancePose pose)
	{
		InstanceWorld instanceWorld = RequireWorld();
		InstanceHandle instanceHandle = instanceWorld.Create(id, in pose);
		bool flag = false;
		try
		{
			_grid.AddInstance(instanceHandle);
			flag = true;
			_cutoutManager.AddInstance(instanceHandle, id, in pose);
			return instanceHandle;
		}
		catch
		{
			_cutoutManager.RemoveInstance(instanceHandle);
			if (flag)
			{
				_grid.RemoveInstance(instanceHandle);
			}
			instanceWorld.Destroy(instanceHandle);
			throw;
		}
	}

	public bool RegisterPrefab(InstanceDefinitionId id, GameObject prefab)
	{
		InstanceWorld instanceWorld = RequireWorld();
		if (instanceWorld.ContainsDefinition(id))
		{
			return false;
		}
		InstanceDefinitionSnapshot snapshot = InstanceDefinitionRegistry.CreatePrefabSnapshot(id, prefab, _cutoutNormalRange, _hasCutoutNormalRange);
		instanceWorld.EnsureDefinitionCapacity(snapshot);
		_renderer.EnsureDefinitionCapacity(snapshot);
		_cutoutManager.EnsureDefinitionCapacity(snapshot);
		int renderPartStart = _renderer.AppendDefinition(snapshot);
		instanceWorld.AppendDefinition(id, snapshot, renderPartStart);
		_cutoutManager.AppendDefinitions(snapshot);
		return true;
	}

	public void Destroy(InstanceHandle handle)
	{
		InstanceWorld instanceWorld = RequireWorld();
		if (instanceWorld.IsAlive(handle))
		{
			_grid.RemoveInstance(handle);
			if (instanceWorld.Destroy(handle))
			{
				_cutoutManager.RemoveInstance(handle);
				_animationBackend.Remove(handle);
			}
		}
	}

	public bool SetPose(InstanceHandle handle, in InstancePose pose)
	{
		InstanceWorld instanceWorld = RequireWorld();
		if (!instanceWorld.TryGetPose(handle, out var pose2))
		{
			return false;
		}
		if (pose2.Equals(pose))
		{
			return true;
		}
		if (!instanceWorld.SetPose(handle, in pose))
		{
			return false;
		}
		_grid.UpdateInstancePose(handle, in pose2, in pose);
		_cutoutManager.SetPose(handle, in pose);
		return true;
	}

	public bool SetVisible(InstanceHandle handle, bool visible)
	{
		bool flag = RequireWorld().SetVisible(handle, visible);
		if (flag)
		{
			_cutoutManager.SetVisible(handle, visible);
		}
		return flag;
	}

	public bool SetSelectionIntensity(InstanceHandle handle, float intensity)
	{
		return RequireWorld().SetSelectionIntensity(handle, intensity);
	}

	public void SetSelectionOutlineColors(Color validColor, Color invalidColor)
	{
		RequireWorld();
		_renderer.SetSelectionOutlineColors(validColor, invalidColor);
	}

	public bool SetInvalid(InstanceHandle handle, bool invalid)
	{
		return RequireWorld().SetInvalid(handle, invalid);
	}

	public bool IsInvalid(InstanceHandle handle)
	{
		return RequireWorld().IsInvalid(handle);
	}

	public bool TryGetPose(InstanceHandle handle, out InstancePose pose)
	{
		return RequireWorld().TryGetPose(handle, out pose);
	}

	public void SetAnimationState(InstanceHandle handle, in InstanceAnimationState state)
	{
		if (RequireWorld().SetAnimationState(handle, in state))
		{
			_animationBackend.SetAnimationState(handle, in state);
		}
	}

	public JobHandle ScheduleRaycast(NativeArray<InstanceRayQuery> queries, NativeArray<InstanceRaycastHit> results, JobHandle dependency = default(JobHandle))
	{
		return RequireWorld().ScheduleRaycast(queries, results, dependency);
	}

	public bool RaycastClosest(in InstanceRayQuery query, out InstanceRaycastHit hit)
	{
		return RequireWorld().RaycastClosest(in query, out hit);
	}

	public void Update()
	{
		RequireWorld();
		_renderer.Prepare();
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (IsInitialized)
		{
			Update();
		}
	}

	private void SubscribeUpdate()
	{
		if (!_isUpdateSubscribed)
		{
			GameRender.Instance.UpdateEvent += OnUpdate;
			_isUpdateSubscribed = true;
		}
	}

	private void UnsubscribeUpdate()
	{
		if (_isUpdateSubscribed)
		{
			GameRender.Instance.UpdateEvent -= OnUpdate;
			_isUpdateSubscribed = false;
		}
	}

	internal void PrepareForward(Camera camera, bool skipGridCulling = false)
	{
		RequireWorld();
		_renderer.PrepareForward(camera, skipGridCulling);
	}

	internal void PrepareCutouts(Camera camera, bool includeAllVisible = false)
	{
		RequireWorld();
		_cutoutManager.Prepare(camera, includeAllVisible);
	}

	internal void UploadCutouts(CommandBuffer commandBuffer)
	{
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		RequireWorld();
		_cutoutManager.Upload(commandBuffer);
	}

	internal void Execute(CommandBuffer commandBuffer)
	{
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		RequireWorld();
		_renderer.Submit(commandBuffer);
	}

	internal void PrepareShadowCaster(in ShadowSplitData splitData)
	{
		RequireWorld();
		_renderer.PrepareShadowCaster(in splitData);
	}

	internal void ExecuteShadowCaster(CommandBuffer commandBuffer)
	{
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		RequireWorld();
		_renderer.SubmitShadowCaster(commandBuffer);
	}

	internal void ExecuteSelectionMask(CommandBuffer commandBuffer)
	{
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		RequireWorld();
		_renderer.SubmitSelectionMask(commandBuffer);
	}

	internal void ExecuteSelectionComposite(CommandBuffer commandBuffer)
	{
		if (commandBuffer == null)
		{
			throw new ArgumentNullException("commandBuffer");
		}
		RequireWorld();
		_renderer.SubmitSelectionComposite(commandBuffer);
	}

	public void Dispose()
	{
		if (_disposed)
		{
			return;
		}
		UnsubscribeUpdate();
		Exception ex = null;
		try
		{
			if (_cutoutManager != null)
			{
				_cutoutManager.Dispose();
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		try
		{
			if (_renderer != null)
			{
				_renderer.Dispose();
			}
		}
		catch (Exception ex3)
		{
			if (ex == null)
			{
				ex = ex3;
			}
		}
		try
		{
			if (_grid != null)
			{
				_grid.Dispose();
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
			if (_world != null)
			{
				_world.Dispose();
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
			if (_animationBackend != null)
			{
				_animationBackend.Dispose();
			}
		}
		catch (Exception ex6)
		{
			if (ex == null)
			{
				ex = ex6;
			}
		}
		_renderer = null;
		_cutoutManager = null;
		_grid = null;
		_world = null;
		_animationBackend = null;
		_cutoutNormalRange = 0f;
		_hasCutoutNormalRange = false;
		_disposed = true;
		if (ex == null)
		{
			return;
		}
		throw ex;
	}

	private InstanceWorld RequireWorld()
	{
		if (!IsInitialized)
		{
			throw new InvalidOperationException("InstancedObject must be initialized before use.");
		}
		return _world;
	}
}
