using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene.Utils;
using Unity.Mathematics;
using WorldPartition;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantCellModuleRuntime : ICellModuleRuntime, IDisposable
{
	private PlantWPBakeData bakeData;

	private PlantManager plantManager;

	private string assetPath;

	private ICellManager cellManager;

	private FileStream wpBinaryStream;

	private BinaryReader wpBinaryReader;

	private long cellDataSegmentOffset = -1L;

	private Dictionary<int, CellStatus> cellStates = new Dictionary<int, CellStatus>();

	private Dictionary<int, PlantGroupData> loadedGroups = new Dictionary<int, PlantGroupData>();

	private Dictionary<int, AssetOperation> loadedGroupHandles = new Dictionary<int, AssetOperation>();

	private Dictionary<int, int> groupRefCounts = new Dictionary<int, int>();

	private Dictionary<int, WPPlantCellData> cellPlantData = new Dictionary<int, WPPlantCellData>();

	private Dictionary<int, PlantWPBakeData.CellPlantEntry> cellIndexToEntry = new Dictionary<int, PlantWPBakeData.CellPlantEntry>();

	private HashSet<int> loadingCells = new HashSet<int>();

	private StreamReadScheduler streamReader;

	private bool useAsyncRead = true;

	public void OnRuntimeContextInit(RuntimeContext context)
	{
	}

	public void Initialize(PlantWPBakeData data, PlantManager manager, string wpAssetPath, ICellManager cManager)
	{
		bakeData = data;
		plantManager = manager;
		assetPath = wpAssetPath;
		cellManager = cManager;
		if (bakeData.CellEntries != null)
		{
			PlantWPBakeData.CellPlantEntry[] cellEntries = bakeData.CellEntries;
			for (int i = 0; i < cellEntries.Length; i++)
			{
				PlantWPBakeData.CellPlantEntry value = cellEntries[i];
				cellIndexToEntry.set_Item(value.CellIndex, value);
			}
		}
		OpenBinaryStream();
	}

	private void OpenBinaryStream()
	{
		if (bakeData == null || string.IsNullOrEmpty(bakeData.BinaryDataPath))
		{
			return;
		}
		string binaryDataPath = bakeData.BinaryDataPath;
		if (!PlantAssetLoader.CheckRawLocationValid(binaryDataPath))
		{
			MJLog.LogError("[PlantWP] Binary raw location invalid: {0}", binaryDataPath);
			return;
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(binaryDataPath);
		if (rawFileHandle == null)
		{
			MJLog.LogError("[PlantWP] Failed to load binary raw file: {0}", binaryDataPath);
			return;
		}
		string rawFilePath = rawFileHandle.GetRawFilePath();
		rawFileHandle?.Release();
		if (File.Exists(rawFilePath))
		{
			wpBinaryStream = new FileStream(rawFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			wpBinaryReader = new BinaryReader(wpBinaryStream);
			wpBinaryStream.Seek(12L, SeekOrigin.Begin);
			cellDataSegmentOffset = wpBinaryReader.ReadInt64();
			wpBinaryStream.Seek(0L, SeekOrigin.Begin);
			if (useAsyncRead)
			{
				streamReader = new StreamReadScheduler(rawFilePath);
				if (!PlantConstants.SKIP_READER_WARMUP)
				{
					streamReader.PrewarmBufferPool();
				}
			}
		}
		else
		{
			MJLog.LogError("[PlantWP] Binary file not found: {0}", rawFilePath);
		}
	}

	public CellStatus GetCurrentState(int cellIndex)
	{
		if (loadingCells.Contains(cellIndex))
		{
			return CellStatus.Unloaded;
		}
		if (cellStates.TryGetValue(cellIndex, out var value))
		{
			return value;
		}
		if (!cellIndexToEntry.ContainsKey(cellIndex))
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
			if (cellStates.TryGetValue(cellIndex, out var value) && value == CellStatus.Activated)
			{
				DeactivateCell(cellIndex);
			}
			else if (!loadingCells.Contains(cellIndex))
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

	public CellModuleMemoryReport GetCellMemoryReport(int cellIndex)
	{
		if (cellIndexToEntry.TryGetValue(cellIndex, out var value))
		{
			return new CellModuleMemoryReport
			{
				ModuleName = "Plant",
				BakeDataBytes = value.DataSize,
				UnityObjectBytes = 0L,
				RuntimeOverheadBytes = 48L
			};
		}
		return new CellModuleMemoryReport
		{
			ModuleName = "Plant",
			BakeDataBytes = 0L,
			UnityObjectBytes = 0L,
			RuntimeOverheadBytes = 0L
		};
	}

	private void LoadCell(int cellIndex)
	{
		if (cellStates.ContainsKey(cellIndex) || !cellIndexToEntry.TryGetValue(cellIndex, out var value))
		{
			return;
		}
		if (useAsyncRead && streamReader != null)
		{
			if (!loadingCells.Contains(cellIndex))
			{
				EnsureGroupsLoaded(value.GroupIndices);
				IncrementGroupRefCounts(value.GroupIndices);
				loadingCells.Add(cellIndex);
				long num = cellDataSegmentOffset + value.DataOffset;
				(int, int)[] ranges = new (int, int)[1] { ((int)num, value.DataSize) };
				streamReader.ReadBatch(ranges, new int2(cellIndex, 0), int4.zero, OnCellDataLoaded);
			}
		}
		else
		{
			EnsureGroupsLoaded(value.GroupIndices);
			IncrementGroupRefCounts(value.GroupIndices);
			WPPlantCellData wPPlantCellData = LoadCellDataFromBinary(value);
			cellPlantData.set_Item(cellIndex, wPPlantCellData);
			plantManager.LoadWPCell(cellIndex, wPPlantCellData, BuildGroupArray(value.GroupIndices));
			cellStates.set_Item(cellIndex, CellStatus.Loaded);
		}
	}

	private void DeactivateCell(int cellIndex)
	{
		plantManager.DeactivateWPCell(cellIndex);
		cellStates.set_Item(cellIndex, CellStatus.Loaded);
	}

	private void ActivateCell(int cellIndex)
	{
		if (loadingCells.Contains(cellIndex))
		{
			return;
		}
		if (!cellStates.TryGetValue(cellIndex, out var value))
		{
			LoadCell(cellIndex);
			if (!cellStates.TryGetValue(cellIndex, out value))
			{
				return;
			}
		}
		if (value >= CellStatus.Loaded)
		{
			plantManager.ActivateWPCell(cellIndex);
			cellStates.set_Item(cellIndex, CellStatus.Activated);
		}
	}

	private void UnloadCell(int cellIndex)
	{
		CellStatus value2;
		if (loadingCells.Contains(cellIndex))
		{
			loadingCells.Remove(cellIndex);
			streamReader?.Cancel(new int2(cellIndex, 0), 0);
			if (cellIndexToEntry.TryGetValue(cellIndex, out var value))
			{
				ReleaseGroupRefCounts(value.GroupIndices);
			}
		}
		else if (cellStates.TryGetValue(cellIndex, out value2))
		{
			plantManager.UnloadWPCell(cellIndex);
			if (cellPlantData.TryGetValue(cellIndex, out var value3))
			{
				value3.Dispose();
				cellPlantData.Remove(cellIndex);
			}
			if (cellIndexToEntry.TryGetValue(cellIndex, out var value4))
			{
				ReleaseGroupRefCounts(value4.GroupIndices);
			}
			cellStates.Remove(cellIndex);
		}
	}

	private void EnsureGroupsLoaded(int[] groupIndices)
	{
		if (groupIndices == null)
		{
			return;
		}
		foreach (int num in groupIndices)
		{
			if (!loadedGroups.ContainsKey(num) && num >= 0 && num < bakeData.GroupEntries.Length)
			{
				AssetOperation value = PlantAssetLoader.LoadAssetSync<PlantGroupData>(assetPath + bakeData.GroupEntries[num].GroupDataPath, EAssetOperationModule.World);
				loadedGroups.set_Item(num, value.GetAsset<PlantGroupData>());
				loadedGroupHandles.set_Item(num, value);
			}
		}
	}

	private void IncrementGroupRefCounts(int[] groupIndices)
	{
		if (groupIndices == null)
		{
			return;
		}
		foreach (int key in groupIndices)
		{
			if (!groupRefCounts.ContainsKey(key))
			{
				groupRefCounts.set_Item(key, 1);
			}
			else
			{
				groupRefCounts.get_Item(key)++;
			}
		}
	}

	private void ReleaseGroupRefCounts(int[] groupIndices)
	{
		if (groupIndices == null)
		{
			return;
		}
		foreach (int key in groupIndices)
		{
			if (!groupRefCounts.ContainsKey(key))
			{
				continue;
			}
			groupRefCounts.get_Item(key)--;
			if (groupRefCounts.get_Item(key) <= 0)
			{
				loadedGroups.Remove(key);
				if (loadedGroupHandles.ContainsKey(key))
				{
					loadedGroupHandles.get_Item(key).Dispose();
					loadedGroupHandles.Remove(key);
				}
				groupRefCounts.Remove(key);
			}
		}
	}

	private Dictionary<int, PlantGroupData> BuildGroupArray(int[] groupIndices)
	{
		Dictionary<int, PlantGroupData> dictionary = new Dictionary<int, PlantGroupData>();
		if (groupIndices == null)
		{
			return dictionary;
		}
		foreach (int key in groupIndices)
		{
			loadedGroups.TryGetValue(key, out var value);
			dictionary.set_Item(key, value);
		}
		return dictionary;
	}

	private WPPlantCellData LoadCellDataFromBinary(PlantWPBakeData.CellPlantEntry entry)
	{
		if (wpBinaryReader == null)
		{
			MJLog.LogError("[PlantWP] Binary reader not initialized");
			return new WPPlantCellData();
		}
		long num = ReadCellDataSegmentOffset();
		wpBinaryStream.Seek(num + entry.DataOffset, SeekOrigin.Begin);
		return WPPlantCellData.FromBinary(wpBinaryReader.ReadBytes(entry.DataSize));
	}

	private void OnCellDataLoaded(int2 pos, int4 group, byte[] bytes)
	{
		int x = pos.x;
		loadingCells.Remove(x);
		if (cellIndexToEntry.TryGetValue(x, out var value))
		{
			WPPlantCellData wPPlantCellData = WPPlantCellData.FromBinary(bytes);
			cellPlantData.set_Item(x, wPPlantCellData);
			plantManager.LoadWPCell(x, wPPlantCellData, BuildGroupArray(value.GroupIndices));
			cellStates.set_Item(x, CellStatus.Loaded);
			if (cellManager.GetCellState(x).ShouldBeActivated)
			{
				plantManager.ActivateWPCell(x);
				cellStates.set_Item(x, CellStatus.Activated);
			}
		}
	}

	private long ReadCellDataSegmentOffset()
	{
		return cellDataSegmentOffset;
	}

	public void Dispose()
	{
		if (plantManager != null)
		{
			foreach (KeyValuePair<int, CellStatus> cellState in cellStates)
			{
				plantManager.UnloadWPCell(cellState.Key);
			}
		}
		streamReader?.Dispose();
		streamReader = null;
		foreach (KeyValuePair<int, WPPlantCellData> cellPlantDatum in cellPlantData)
		{
			cellPlantDatum.Value.Dispose();
		}
		cellPlantData.Clear();
		foreach (AssetOperation value in loadedGroupHandles.Values)
		{
			value.Dispose();
		}
		wpBinaryReader?.Dispose();
		wpBinaryStream?.Dispose();
		cellStates.Clear();
		loadedGroups.Clear();
		loadedGroupHandles.Clear();
		groupRefCounts.Clear();
		cellIndexToEntry.Clear();
		loadingCells.Clear();
	}
}
