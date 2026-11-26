using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace WorldPartition;

public class CellManager : ICellManager, IDisposable
{
	private RuntimeDataProvider dataProvider;

	private unsafe CellStateData* cellStatesPtr;

	private List<ICellModuleRuntime> modules = new List<ICellModuleRuntime>();

	public IReadOnlyList<ICellModuleRuntime> Modules => modules;

	public int CellCount => dataProvider.Cell.Count;

	public unsafe void Initialize(RuntimeDataProvider provider)
	{
		dataProvider = provider;
		cellStatesPtr = (CellStateData*)NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(provider.Cell.CellStates);
	}

	public void RegisterModule(ICellModuleRuntime module)
	{
		modules.Add(module);
	}

	public void UpdateDesiredStates()
	{
		new UpdateDesiredStatesJob
		{
			cellInfos = dataProvider.Cell.CellInfos,
			cellDataLayerIndices = dataProvider.Cell.CellDataLayerIndices,
			dataLayerStates = dataProvider.DataLayer.EffectiveStates,
			cellStates = dataProvider.Cell.CellStates
		}.Run();
	}

	public NativeSlice<int> GetCellsInGridCell(int gridCellId)
	{
		if (gridCellId < 0 || gridCellId >= dataProvider.GridCell.GridCellInfos.Length)
		{
			return default;
		}
		GridCellCellInfo gridCellCellInfo = dataProvider.GridCell.GridCellInfos.get_Item(gridCellId);
		return new NativeSlice<int>(dataProvider.GridCell.GridCellCellIndices, gridCellCellInfo.CellStart, gridCellCellInfo.CellCount);
	}

	public unsafe ref CellStateData GetCellState(int cellIndex)
	{
		return ref cellStatesPtr[cellIndex];
	}

	public CellRuntimeInfo GetCellInfo(int cellIndex)
	{
		return dataProvider.Cell.CellInfos.get_Item(cellIndex);
	}

	public CellStatus GetCurrentStatus(int cellIndex)
	{
		ref CellStateData cellState = ref GetCellState(cellIndex);
		if (cellState.ShouldBeActivated && AllModulesInState(cellIndex, CellStatus.Activated))
		{
			return CellStatus.Activated;
		}
		if (cellState.ShouldBeLoaded && AllModulesInState(cellIndex, CellStatus.Loaded))
		{
			return CellStatus.Loaded;
		}
		return CellStatus.Unloaded;
	}

	public void Load(int cellIndex)
	{
		ref CellStateData cellState = ref GetCellState(cellIndex);
		if (cellState.ShouldBeLoaded && !cellState.ShouldBeActivated)
		{
			NotifyModulesIfNotAllInState(cellIndex, CellStatus.Loaded);
			return;
		}
		cellState.ShouldBeLoaded = true;
		cellState.ShouldBeActivated = false;
		NotifyModules(cellIndex, CellStatus.Loaded);
	}

	public void Activate(int cellIndex)
	{
		ref CellStateData cellState = ref GetCellState(cellIndex);
		if (cellState.ShouldBeActivated)
		{
			NotifyModulesIfNotAllInState(cellIndex, CellStatus.Activated);
			return;
		}
		cellState.ShouldBeLoaded = true;
		cellState.ShouldBeActivated = true;
		NotifyModules(cellIndex, CellStatus.Activated);
	}

	public void Deactivate(int cellIndex)
	{
		ref CellStateData cellState = ref GetCellState(cellIndex);
		if (cellState.ShouldBeActivated)
		{
			cellState.ShouldBeActivated = false;
			NotifyModules(cellIndex, CellStatus.Loaded);
		}
	}

	public void Unload(int cellIndex)
	{
		ref CellStateData cellState = ref GetCellState(cellIndex);
		if (cellState.ShouldBeLoaded || cellState.ShouldBeActivated)
		{
			cellState.ShouldBeLoaded = false;
			cellState.ShouldBeActivated = false;
			NotifyModules(cellIndex, CellStatus.Unloaded);
		}
	}

	private void NotifyModules(int cellIndex, CellStatus targetState)
	{
		for (int i = 0; i < modules.Count; i++)
		{
			modules.get_Item(i).SetCellState(cellIndex, targetState);
		}
	}

	private void NotifyModulesIfNotAllInState(int cellIndex, CellStatus targetState)
	{
		bool flag = true;
		for (int i = 0; i < modules.Count; i++)
		{
			CellStatus currentState = modules.get_Item(i).GetCurrentState(cellIndex);
			if (currentState != CellStatus.NoData && currentState < targetState)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			NotifyModules(cellIndex, targetState);
		}
	}

	public CellStatus GetModuleStatus(int cellIndex)
	{
		CellStatus cellStatus = CellStatus.Activated;
		bool flag = false;
		for (int i = 0; i < modules.Count; i++)
		{
			CellStatus currentState = modules.get_Item(i).GetCurrentState(cellIndex);
			if (currentState != CellStatus.NoData)
			{
				flag = true;
				if (currentState < cellStatus)
				{
					cellStatus = currentState;
				}
			}
		}
		if (!flag)
		{
			return CellStatus.NoData;
		}
		return cellStatus;
	}

	private bool AllModulesInState(int cellIndex, CellStatus state)
	{
		for (int i = 0; i < modules.Count; i++)
		{
			CellStatus currentState = modules.get_Item(i).GetCurrentState(cellIndex);
			if (currentState != CellStatus.NoData && currentState < state)
			{
				return false;
			}
		}
		return true;
	}

	public unsafe void Dispose()
	{
		for (int i = 0; i < modules.Count; i++)
		{
			modules.get_Item(i).Dispose();
		}
		modules.Clear();
		cellStatesPtr = null;
	}
}
