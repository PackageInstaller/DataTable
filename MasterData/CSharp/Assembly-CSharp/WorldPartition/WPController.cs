using System;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

namespace WorldPartition;

public class WPController : IDisposable
{
	private static readonly ProfilerMarker s_TickMarker = new ProfilerMarker("WPController.Tick");

	private static readonly ProfilerMarker s_DataLayerUpdateMarker = new ProfilerMarker("WPController.DataLayerUpdate");

	private static readonly ProfilerMarker s_GridCellUpdateMarker = new ProfilerMarker("WPController.GridCellUpdate");

	private CellManager cellManager;

	private GridCellManager gridCellManager;

	private DataLayerStateManager dataLayerStateManager;

	private RuntimeDataProvider runtimeDataProvider;

	private CellMemoryProfiler memoryProfiler;

	private RuntimeContext runtimeContext;

	private bool initialized;

	private Camera mainCamera;

	private Plane[] frustumPlanes = new Plane[6];

	private bool enableAutoPositionUpdate = true;

	private List<ICellModuleRuntime> pendingModules = new List<ICellModuleRuntime>();

	public bool EnableAutoPositionUpdate
	{
		get
		{
			return enableAutoPositionUpdate;
		}
		set
		{
			enableAutoPositionUpdate = value;
		}
	}

	public float3 LastFocusPosition { get; private set; }

	public DataLayerStateManager LayerStateManager => dataLayerStateManager;

	public GridCellManager GridCellMgr => gridCellManager;

	public CellManager CellMgr => cellManager;

	public RuntimeDataProvider RuntimeData => runtimeDataProvider;

	public CellMemoryProfiler MemoryProfiler => memoryProfiler;

	public RuntimeContext RuntimeContext => runtimeContext;

	public bool EnableFrustumCulling
	{
		get
		{
			return gridCellManager.EnableFrustumCulling;
		}
		set
		{
			gridCellManager.EnableFrustumCulling = value;
		}
	}

	public void RegisterModule(ICellModuleRuntime module)
	{
		if (cellManager != null)
		{
			cellManager.RegisterModule(module);
		}
		else
		{
			pendingModules.Add(module);
		}
		if (memoryProfiler != null)
		{
			memoryProfiler.RegisterModule(module);
		}
		if (initialized && runtimeContext != null)
		{
			module.OnRuntimeContextInit(runtimeContext);
		}
	}

	public void SetMainCamera(Camera camera)
	{
		mainCamera = camera;
	}

	public void Initialize(byte[] runtimeDataBytes)
	{
		if (initialized)
		{
			cellManager?.Dispose();
			gridCellManager?.Dispose();
			dataLayerStateManager?.Dispose();
			runtimeDataProvider?.Dispose();
		}
		if (runtimeDataBytes == null || runtimeDataBytes.Length == 0)
		{
			return;
		}
		InitializeBurstPipeline(runtimeDataBytes);
		foreach (ICellModuleRuntime pendingModule in pendingModules)
		{
			cellManager.RegisterModule(pendingModule);
			memoryProfiler.RegisterModule(pendingModule);
		}
		pendingModules.Clear();
		dataLayerStateManager.ApplyParentChildConstraint();
		cellManager.UpdateDesiredStates();
		dataLayerStateManager.ClearDirty();
		initialized = true;
		NotifyModulesRuntimeContextInit();
	}

	public void Initialize(string sceneName, string platformName)
	{
		runtimeContext = new RuntimeContext(sceneName, platformName);
		byte[] runtimeDataBytes = WPAssetLoader.LoadRuntimeDataBytes(WorldPartitionConstants.GetRuntimeDataBytesPath(sceneName, platformName));
		Initialize(runtimeDataBytes);
	}

	public void Tick(float3 playerPosition, float deltaTime)
	{
		if (!initialized)
		{
			return;
		}
		LastFocusPosition = playerPosition;
		using (s_TickMarker.Auto())
		{
			if (dataLayerStateManager.IsDirty)
			{
				ApplyDataLayerChanges();
			}
			if (EnableFrustumCulling)
			{
				Camera camera = mainCamera;
				if (camera != null)
				{
					GeometryUtility.CalculateFrustumPlanes(camera, frustumPlanes);
					gridCellManager.SetCameraFrustumPlanes(frustumPlanes);
				}
			}
			using (s_GridCellUpdateMarker.Auto())
			{
				if (enableAutoPositionUpdate)
				{
					gridCellManager.Update(playerPosition, deltaTime);
				}
				else
				{
					gridCellManager.UpdateExternal(deltaTime);
				}
				foreach (int newlyPendingUnloadId in gridCellManager.NewlyPendingUnloadIds)
				{
					foreach (int item in cellManager.GetCellsInGridCell(newlyPendingUnloadId))
					{
						cellManager.Deactivate(item);
					}
				}
				foreach (int newlyActiveId in gridCellManager.NewlyActiveIds)
				{
					foreach (int item2 in cellManager.GetCellsInGridCell(newlyActiveId))
					{
						UpdateCellTargetState(item2, inNewlyActive: true, inNewlyPendingUnload: false, inNewlyInactive: false);
					}
				}
				foreach (int newlyInactiveId in gridCellManager.NewlyInactiveIds)
				{
					foreach (int item3 in cellManager.GetCellsInGridCell(newlyInactiveId))
					{
						cellManager.Unload(item3);
					}
				}
			}
		}
	}

	public void ApplyDataLayerChanges()
	{
		if (!initialized || !dataLayerStateManager.IsDirty)
		{
			return;
		}
		using (s_DataLayerUpdateMarker.Auto())
		{
			dataLayerStateManager.ApplyParentChildConstraint();
			cellManager.UpdateDesiredStates();
			GridCellData gridCell = runtimeDataProvider.GridCell;
			foreach (int item in gridCellManager.ActiveGridCellIdSet)
			{
				GridCellCellInfo gridCellCellInfo = gridCell.GridCellInfos.get_Item(item);
				for (int i = 0; i < gridCellCellInfo.CellCount; i++)
				{
					int cellIndex = gridCell.GridCellCellIndices.get_Item(gridCellCellInfo.CellStart + i);
					UpdateCellTargetState(cellIndex, inNewlyActive: false, inNewlyPendingUnload: false, inNewlyInactive: false);
				}
			}
			dataLayerStateManager.ClearDirty();
		}
	}

	public void SetGridCellActive(int gridCellId, bool active)
	{
		gridCellManager.SetGridCellActive(gridCellId, active);
	}

	public void SetAllGridCellsInactive()
	{
		gridCellManager.SetAllGridCellsInactive();
	}

	public bool IsGridCellExternallyActive(int gridCellId)
	{
		return gridCellManager.IsGridCellExternallyActive(gridCellId);
	}

	public void SetCameraFrustumPlanes(Plane[] planes)
	{
		gridCellManager.SetCameraFrustumPlanes(planes);
	}

	private void InitializeBurstPipeline(byte[] runtimeDataBytes)
	{
		runtimeDataProvider = new RuntimeDataProvider();
		runtimeDataProvider.LoadFromBytes(runtimeDataBytes);
		dataLayerStateManager = new DataLayerStateManager();
		dataLayerStateManager.Initialize(ref runtimeDataProvider.DataLayer);
		gridCellManager = new GridCellManager();
		gridCellManager.Initialize(ref runtimeDataProvider.GridCell);
		cellManager = new CellManager();
		cellManager.Initialize(runtimeDataProvider);
		memoryProfiler = new CellMemoryProfiler();
		memoryProfiler.Initialize(cellManager, runtimeDataProvider);
	}

	private void NotifyModulesRuntimeContextInit()
	{
		if (runtimeContext == null)
		{
			return;
		}
		foreach (ICellModuleRuntime module in cellManager.Modules)
		{
			module.OnRuntimeContextInit(runtimeContext);
		}
	}

	private void UpdateCellTargetState(int cellIndex, bool inNewlyActive, bool inNewlyPendingUnload, bool inNewlyInactive)
	{
		DataLayerState dataLayerState = cellManager.GetCellState(cellIndex).DesiredState;
		CellRuntimeInfo cellInfo = cellManager.GetCellInfo(cellIndex);
		bool flag = gridCellManager.IsPendingUnload(cellInfo.GridCellId);
		bool flag2 = gridCellManager.IsFrustumCulled(cellInfo.GridCellId);
		if (flag && dataLayerState == DataLayerState.Activated)
		{
			dataLayerState = DataLayerState.Loaded;
		}
		if (flag2 && dataLayerState == DataLayerState.Activated)
		{
			dataLayerState = DataLayerState.Loaded;
		}
		switch (dataLayerState)
		{
		case DataLayerState.Activated:
			cellManager.Activate(cellIndex);
			break;
		case DataLayerState.Loaded:
			if (cellManager.GetCurrentStatus(cellIndex) == CellStatus.Activated)
			{
				cellManager.Deactivate(cellIndex);
			}
			else
			{
				cellManager.Load(cellIndex);
			}
			break;
		case DataLayerState.Unloaded:
			cellManager.Unload(cellIndex);
			break;
		}
	}

	public void Dispose()
	{
		cellManager?.Dispose();
		gridCellManager?.Dispose();
		dataLayerStateManager?.Dispose();
		runtimeDataProvider?.Dispose();
		memoryProfiler = null;
		pendingModules.Clear();
		initialized = false;
	}
}
