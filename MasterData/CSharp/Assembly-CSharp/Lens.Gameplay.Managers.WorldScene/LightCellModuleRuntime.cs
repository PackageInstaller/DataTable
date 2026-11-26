using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using AzurEngine.Streamix;
using Lens.Framework;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering.Azur.Internal;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene;

public class LightCellModuleRuntime : LightStreamingModule, ICellModuleRuntime
{
	private LightConfigData m_configData;

	private AssetOperation m_configHandle;

	private Dictionary<int, int> m_existBlocks;

	private Dictionary<int, BlockLightData> m_blockLightDatas;

	private HashSet<int> m_activatedCells = new HashSet<int>();

	private Dictionary<ushort, int> m_lightRefCounts = new Dictionary<ushort, int>();

	private bool m_dirty = true;

	private bool m_inited;

	private NativeDoubleBufferList<ushort> m_visibleAddedIds;

	private NativeDoubleBufferList<ushort> m_visibleRemovedIds;

	private HashSet<ushort> m_dedupSet = new HashSet<ushort>();

	public bool Inited => m_inited;

	private NativeList<ushort> VisibleAddedIdsWrite => m_visibleAddedIds.WriteBuffer;

	private NativeList<ushort> VisibleRemovedIdsWrite => m_visibleRemovedIds.WriteBuffer;

	public override byte OwnerId()
	{
		return 1;
	}

	public void OnRuntimeContextInit(RuntimeContext context)
	{
	}

	public CellStatus GetCurrentState(int cellIndex)
	{
		if (m_activatedCells.Contains(cellIndex))
		{
			return CellStatus.Activated;
		}
		if (GetBlock(cellIndex) == null)
		{
			return CellStatus.NoData;
		}
		return CellStatus.Loaded;
	}

	public void SetCellState(int cellIndex, CellStatus targetState)
	{
		if (targetState == CellStatus.Activated)
		{
			if (m_activatedCells.Add(cellIndex))
			{
				AddCellLights(cellIndex);
				m_dirty = true;
			}
		}
		else if (m_activatedCells.Remove(cellIndex))
		{
			RemoveCellLights(cellIndex);
			m_dirty = true;
		}
	}

	public CellModuleMemoryReport GetCellMemoryReport(int cellIndex)
	{
		return default;
	}

	public void Dispose()
	{
		Clear();
	}

	public Dictionary<ushort, int> GetActiveLightDict()
	{
		return m_lightRefCounts;
	}

	public void Initialize(string sceneName, string platformName, StreamixHandle streamixHandle, Camera camera)
	{
		if (m_inited)
		{
			return;
		}
		m_lightRenderer.Initialize(OwnerId(), "[WorldPartition-MultiLight]", LightConstants.GetWPConfigDir(sceneName, platformName), streamixHandle, camera);
		string wPConfigPath = LightConstants.GetWPConfigPath(sceneName, platformName);
		if (AzurAssets.CheckLocationValid(wPConfigPath))
		{
			m_configHandle = AssetManager.Instance.LoadAssetAsync<LightConfigData>(wPConfigPath, EAssetOperationModule.World, (AssetOperation operation) =>
			{
				m_configData = operation.GetAsset<LightConfigData>();
				OnConfigLoaded();
			}, AssetLoadPriority.GetPriority("Scene_Light"));
		}
	}

	private void OnConfigLoaded()
	{
		LightCollectorData collector = GetCollector();
		m_lightRenderer.InitNativeList(collector.lightBakingInfos, collector.extraLightBakingInfos);
		int initialCapacity = Math.Max(1, collector.lightBakingInfos.Count);
		if (!m_visibleAddedIds.ReadBuffer.IsCreated)
		{
			m_visibleAddedIds = new NativeDoubleBufferList<ushort>(initialCapacity, Allocator.Persistent, NativeTagId.LightStreaming);
		}
		if (!m_visibleRemovedIds.ReadBuffer.IsCreated)
		{
			m_visibleRemovedIds = new NativeDoubleBufferList<ushort>(initialCapacity, Allocator.Persistent, NativeTagId.LightStreaming);
		}
		FillExistedBlocks();
		FillBlockLightDatas();
		m_inited = true;
	}

	public override void Clear()
	{
		base.Clear();
		m_existBlocks = null;
		m_blockLightDatas = null;
		m_activatedCells.Clear();
		m_lightRefCounts.Clear();
		if (m_visibleAddedIds.ReadBuffer.IsCreated)
		{
			m_visibleAddedIds.Dispose();
		}
		if (m_visibleRemovedIds.ReadBuffer.IsCreated)
		{
			m_visibleRemovedIds.Dispose();
		}
		if (m_configHandle.IsValid)
		{
			m_configHandle.Dispose();
		}
		m_configData = null;
		m_dedupSet.Clear();
		m_dirty = true;
		m_inited = false;
	}

	private void AddCellLights(int cellIndex)
	{
		BlockLightData block = GetBlock(cellIndex);
		if (block == null)
		{
			return;
		}
		foreach (ushort blockAllLightId in block.blockAllLightIds)
		{
			m_lightRefCounts.TryGetValue(blockAllLightId, out var value);
			m_lightRefCounts.set_Item(blockAllLightId, value + 1);
			if (value == 0)
			{
				VisibleAddedIdsWrite.AddNoResize(blockAllLightId);
			}
		}
	}

	private void RemoveCellLights(int cellIndex)
	{
		BlockLightData block = GetBlock(cellIndex);
		if (block == null)
		{
			return;
		}
		foreach (ushort blockAllLightId in block.blockAllLightIds)
		{
			if (m_lightRefCounts.TryGetValue(blockAllLightId, out var value))
			{
				if (value <= 1)
				{
					m_lightRefCounts.Remove(blockAllLightId);
					VisibleRemovedIdsWrite.AddNoResize(blockAllLightId);
				}
				else
				{
					m_lightRefCounts.set_Item(blockAllLightId, value - 1);
				}
			}
		}
	}

	public override void UpdateInMainThread(Transform transmit, NativeArray<float> weatherMaxGroupLightArray)
	{
		base.UpdateInMainThread(transmit, weatherMaxGroupLightArray);
		FlushPendingLights();
	}

	public override void OnJobCompleted()
	{
		m_lightRenderer.OnJobCompleted();
	}

	private void FlushPendingLights()
	{
		if (m_inited && (VisibleAddedIdsWrite.Length != 0 || VisibleRemovedIdsWrite.Length != 0))
		{
			if (VisibleRemovedIdsWrite.Length > 0 && VisibleAddedIdsWrite.Length > 0)
			{
				DeduplicatePendingLights();
			}
			if (VisibleAddedIdsWrite.Length > 0 || VisibleRemovedIdsWrite.Length > 0)
			{
				m_lightRenderer.RegisterIncrementLights(VisibleAddedIdsWrite.AsArray(), VisibleRemovedIdsWrite.AsArray());
			}
			m_visibleAddedIds.Flip();
			m_visibleRemovedIds.Flip();
			VisibleAddedIdsWrite.Clear();
			VisibleRemovedIdsWrite.Clear();
		}
	}

	private void DeduplicatePendingLights()
	{
		m_dedupSet.Clear();
		int num = 0;
		NativeList<ushort> nativeList;
		while (true)
		{
			int num2 = num;
			nativeList = VisibleRemovedIdsWrite;
			if (num2 >= nativeList.Length)
			{
				break;
			}
			HashSet<ushort> dedupSet = m_dedupSet;
			nativeList = VisibleRemovedIdsWrite;
			dedupSet.Add(nativeList.get_Item(num));
			num++;
		}
		int num3 = 0;
		while (true)
		{
			int num4 = num3;
			nativeList = VisibleAddedIdsWrite;
			if (num4 >= nativeList.Length)
			{
				break;
			}
			HashSet<ushort> dedupSet2 = m_dedupSet;
			nativeList = VisibleAddedIdsWrite;
			if (dedupSet2.Remove(nativeList.get_Item(num3)))
			{
				nativeList = VisibleAddedIdsWrite;
				int index = nativeList.Length - 1;
				nativeList = VisibleAddedIdsWrite;
				ref ushort reference = ref nativeList.ElementAt(num3);
				nativeList = VisibleAddedIdsWrite;
				reference = nativeList.get_Item(index);
				nativeList = VisibleAddedIdsWrite;
				nativeList.RemoveAt(index);
			}
			else
			{
				num3++;
			}
		}
		m_dedupSet.Clear();
		int num5 = 0;
		while (true)
		{
			int num6 = num5;
			nativeList = VisibleAddedIdsWrite;
			if (num6 >= nativeList.Length)
			{
				break;
			}
			HashSet<ushort> dedupSet3 = m_dedupSet;
			nativeList = VisibleAddedIdsWrite;
			dedupSet3.Add(nativeList.get_Item(num5));
			num5++;
		}
		int num7 = 0;
		while (true)
		{
			int num8 = num7;
			nativeList = VisibleRemovedIdsWrite;
			if (num8 >= nativeList.Length)
			{
				break;
			}
			HashSet<ushort> dedupSet4 = m_dedupSet;
			nativeList = VisibleRemovedIdsWrite;
			if (dedupSet4.Contains(nativeList.get_Item(num7)))
			{
				nativeList = VisibleRemovedIdsWrite;
				int index2 = nativeList.Length - 1;
				nativeList = VisibleRemovedIdsWrite;
				ref ushort reference2 = ref nativeList.ElementAt(num7);
				nativeList = VisibleRemovedIdsWrite;
				reference2 = nativeList.get_Item(index2);
				nativeList = VisibleRemovedIdsWrite;
				nativeList.RemoveAt(index2);
			}
			else
			{
				num7++;
			}
		}
		m_dedupSet.Clear();
	}

	private LightCollectorData GetCollector()
	{
		return m_configData.lightCollectorDatas.get_Item(0);
	}

	public LightBakingInfo GetLightBakingInfo(int lightId)
	{
		LightCollectorData collector = GetCollector();
		if (lightId < 0 || lightId >= collector.lightBakingInfos.Count)
		{
			return default;
		}
		return collector.lightBakingInfos.get_Item(lightId);
	}

	private void FillExistedBlocks()
	{
		m_existBlocks = new Dictionary<int, int>();
		LightCollectorData collector = GetCollector();
		if (collector.resultBlocks != null && collector.resultBlocks.Count == collector.existBlocks.Count)
		{
			for (int i = 0; i < collector.resultBlocks.Count; i++)
			{
				m_existBlocks.Add(collector.existBlocks.get_Item(i), collector.resultBlocks.get_Item(i));
			}
		}
		else
		{
			for (int j = 0; j < collector.existBlocks.Count; j++)
			{
				m_existBlocks.Add(collector.existBlocks.get_Item(j), collector.existBlocks.get_Item(j));
			}
		}
	}

	private void FillBlockLightDatas()
	{
		m_blockLightDatas = new Dictionary<int, BlockLightData>();
		foreach (BlockLightData blockLightData in GetCollector().blockLightDatas)
		{
			m_blockLightDatas.Add(blockLightData.blockId, blockLightData);
		}
	}

	private BlockLightData GetBlock(int blockId)
	{
		if (m_existBlocks != null && m_existBlocks.TryGetValue(blockId, out var value))
		{
			m_blockLightDatas.TryGetValue(value, out var value2);
			return value2;
		}
		return null;
	}
}
