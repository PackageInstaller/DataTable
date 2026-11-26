using System;
using System.Collections.Generic;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class SoundCellModuleRuntime : ICellModuleRuntime, IDisposable
{
	private WPSoundRuntimeData m_runtimeData;

	private Dictionary<int, CellStatus> m_cellStates = new Dictionary<int, CellStatus>();

	public void Initialize(WPSoundRuntimeData data)
	{
		m_runtimeData = data;
	}

	public void OnRuntimeContextInit(RuntimeContext context)
	{
	}

	public CellStatus GetCurrentState(int cellIndex)
	{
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
		case CellStatus.Activated:
			LoadCell(cellIndex);
			m_cellStates.set_Item(cellIndex, targetState);
			break;
		case CellStatus.Unloaded:
			UnloadCell(cellIndex);
			m_cellStates.Remove(cellIndex);
			break;
		}
	}

	private void LoadCell(int cellIndex)
	{
		if (!m_cellStates.ContainsKey(cellIndex) && m_runtimeData.HasCell(cellIndex))
		{
			WorldSceneSoundManager.RegisterCellSounds(cellIndex, ref m_runtimeData.GetCellInfo(cellIndex));
		}
	}

	private void UnloadCell(int cellIndex)
	{
		WorldSceneSoundManager.UnregisterCellSounds(cellIndex);
	}

	public CellModuleMemoryReport GetCellMemoryReport(int cellIndex)
	{
		if (!m_runtimeData.HasCell(cellIndex))
		{
			return new CellModuleMemoryReport
			{
				ModuleName = "Sound"
			};
		}
		ref WPSoundRuntimeData.CellSoundRuntimeInfo cellInfo = ref m_runtimeData.GetCellInfo(cellIndex);
		long num = 0L;
		num += (long)cellInfo.sounds.Length * 68L;
		num += (long)cellInfo.areas.Length * 92L;
		num += (long)cellInfo.areaPoints.Length * 12L;
		num += (long)cellInfo.areaSoundHashIds.Length * 4L;
		if (cellInfo.multiSoundGroups != null)
		{
			num += (long)cellInfo.multiSoundGroups.Length * 12L;
			num += (long)cellInfo.multiGroupSounds.Length * 68L;
		}
		return new CellModuleMemoryReport
		{
			ModuleName = "Sound",
			RuntimeOverheadBytes = num
		};
	}

	public void Dispose()
	{
		foreach (int key in m_cellStates.Keys)
		{
			WorldSceneSoundManager.UnregisterCellSounds(key);
		}
		m_cellStates.Clear();
		m_runtimeData = null;
	}
}
