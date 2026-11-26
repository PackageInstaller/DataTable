using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.ErrorCode;
using Lens.Framework;
using UnityEngine;
using WorldPartition;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.WP;

public class ColliderCellModuleRuntime : ICellModuleRuntime, IDisposable
{
	private WPColliderRuntimeData m_runtimeData;

	private ICellManager m_cellManager;

	private Dictionary<int, CellStatus> m_cellStates = new Dictionary<int, CellStatus>();

	private Dictionary<int, InstantiateHandle> m_cellInstantiateHandles = new Dictionary<int, InstantiateHandle>();

	private HashSet<int> m_loadingCells = new HashSet<int>();

	private Transform m_root;

	public void Initialize(WPColliderRuntimeData data, ICellManager cManager, Transform root)
	{
		m_runtimeData = data;
		m_cellManager = cManager;
		m_root = root;
	}

	public void OnRuntimeContextInit(RuntimeContext context)
	{
	}

	public CellStatus GetCurrentState(int cellIndex)
	{
		if (m_loadingCells.Contains(cellIndex))
		{
			return CellStatus.Unloaded;
		}
		if (m_cellStates.TryGetValue(cellIndex, out var value))
		{
			return value;
		}
		if (m_runtimeData == null || !m_runtimeData.HasCell(cellIndex))
		{
			return CellStatus.NoData;
		}
		return CellStatus.Unloaded;
	}

	public void SetCellState(int cellIndex, CellStatus targetState)
	{
		switch (targetState)
		{
		case CellStatus.Loaded:
		{
			if (m_cellStates.TryGetValue(cellIndex, out var value) && value == CellStatus.Activated)
			{
				DeactivateCell(cellIndex);
			}
			else
			{
				LoadCell(cellIndex);
			}
			break;
		}
		case CellStatus.Activated:
			ActivateCell(cellIndex);
			break;
		case CellStatus.Unloaded:
			UnloadCell(cellIndex);
			break;
		}
	}

	private void LoadCell(int cellIndex)
	{
		if (m_cellStates.ContainsKey(cellIndex) || !m_runtimeData.HasCell(cellIndex) || !m_loadingCells.Add(cellIndex))
		{
			return;
		}
		VString prefabPath = m_runtimeData.GetCellPrefabPath(cellIndex);
		InstantiateHandle instantiateHandle = AzurAssets.InstantiateAsyncVString(prefabPath, m_root, LoadPriority.Critical, isRealInstantiateAsync: true);
		instantiateHandle.Completed += (InstantiateHandle instantiateHandle2) =>
		{
			m_loadingCells.Remove(cellIndex);
			if (instantiateHandle2.Status == EOperationStatus.Succeed)
			{
				if (m_cellManager.GetCellState(cellIndex).ShouldBeActivated)
				{
					m_cellStates.set_Item(cellIndex, CellStatus.Activated);
				}
				else
				{
					instantiateHandle2.Result.SetActive(value: false);
					m_cellStates.set_Item(cellIndex, CellStatus.Loaded);
				}
			}
			else
			{
				ClientErrorCodeManager.Throw(EClientErrorCode.LoadSceneColliderFailed, $"碰撞Cell加载失败 cell:{cellIndex} path:{prefabPath}", _pasue: true);
			}
		};
		m_cellInstantiateHandles.set_Item(cellIndex, instantiateHandle);
	}

	private void ActivateCell(int cellIndex)
	{
		if (!m_loadingCells.Contains(cellIndex))
		{
			InstantiateHandle value2;
			if (!m_cellStates.TryGetValue(cellIndex, out var _))
			{
				LoadCell(cellIndex);
			}
			else if (m_cellInstantiateHandles.TryGetValue(cellIndex, out value2) && value2.Status == EOperationStatus.Succeed && !value2.Result.activeSelf)
			{
				value2.Result.SetActive(value: true);
				m_cellStates.set_Item(cellIndex, CellStatus.Activated);
			}
		}
	}

	private void DeactivateCell(int cellIndex)
	{
		if (m_cellInstantiateHandles.TryGetValue(cellIndex, out var value) && value.Status == EOperationStatus.Succeed)
		{
			if (value.Result.activeSelf)
			{
				value.Result.SetActive(value: false);
			}
			m_cellStates.set_Item(cellIndex, CellStatus.Loaded);
		}
	}

	private void UnloadCell(int cellIndex)
	{
		m_loadingCells.Remove(cellIndex);
		if (m_cellInstantiateHandles.TryGetValue(cellIndex, out var value))
		{
			value.Release(15);
			m_cellInstantiateHandles.Remove(cellIndex);
			m_cellStates.Remove(cellIndex);
		}
	}

	public CellModuleMemoryReport GetCellMemoryReport(int cellIndex)
	{
		if (!m_runtimeData.HasCell(cellIndex))
		{
			return new CellModuleMemoryReport
			{
				ModuleName = "Collider"
			};
		}
		return new CellModuleMemoryReport
		{
			ModuleName = "Collider",
			UnityObjectBytes = m_runtimeData.GetUnityObjectBytes(cellIndex),
			BakeDataBytes = m_runtimeData.GetBakeDataBytes(cellIndex)
		};
	}

	public void Dispose()
	{
		foreach (InstantiateHandle value in m_cellInstantiateHandles.Values)
		{
			value.Release();
		}
		m_root = null;
		m_runtimeData = null;
		m_cellManager = null;
		m_cellStates.Clear();
		m_cellInstantiateHandles.Clear();
		m_loadingCells.Clear();
	}
}
