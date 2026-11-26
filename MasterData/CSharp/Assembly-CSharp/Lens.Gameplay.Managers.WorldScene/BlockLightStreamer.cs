using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using AzurEngine.Events;
using AzurEngine.Streamix;
using Lens.Framework;
using Lens.Gameplay.Managers.WorldScene.Retile;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering.Azur.Internal;

namespace Lens.Gameplay.Managers.WorldScene;

public class BlockLightStreamer : LightStreamingModule
{
	private LightConfigData m_configData;

	private AssetOperation m_configHandle;

	private Dictionary<int, int> m_existBlocks;

	private Dictionary<int, BlockLightData> m_blockLightDatas;

	private Vector2Int m_currentCoord = new Vector2Int(int.MaxValue, int.MaxValue);

	private NativeDoubleBufferHashMap<ushort, int> m_lightRefCounts;

	private NativeList<ushort> m_visibleAddedIds;

	private NativeList<ushort> m_visibleRemovedIds;

	private List<Vector2Int> m_newAddBlocks = new List<Vector2Int>();

	private List<Vector2Int> m_newRemoveBlocks = new List<Vector2Int>();

	private bool m_inited;

	private bool m_rebuildDirty;

	private int retiledRange = -1;

	private int retiledSize = -1;

	private readonly int minRetiledSize = 10;

	private HomeVisibilityCondition homeVisibleCondition = new HomeVisibilityCondition(PrefabControlBitOffset.Home);

	private HomeVisibilityCondition homeTreeVisibleCondition = new HomeVisibilityCondition(PrefabControlBitOffset.HomeTree);

	private HomeVisibilityCondition lightControlGroupCondition = new HomeVisibilityCondition(PrefabControlBitOffset.LightControlGroup);

	public LightConfigData ConfigData => m_configData;

	public Vector2Int CurrentCoord => m_currentCoord;

	public bool Inited => m_inited;

	public override byte OwnerId()
	{
		return 0;
	}

	public void Initialize(string sceneName, string platformName, StreamixHandle streamixHandle, Camera camera)
	{
		string sceneBlockFolder = LightConstants.GetSceneBlockFolder(sceneName, platformName);
		m_lightRenderer.Initialize(OwnerId(), "[World-MultiLight]", sceneBlockFolder, streamixHandle, camera);
		string sceneConfigPath = LightConstants.GetSceneConfigPath(sceneName, platformName);
		if (AzurAssets.CheckLocationValid(sceneConfigPath))
		{
			m_configHandle = AssetManager.Instance.LoadAssetAsync<LightConfigData>(sceneConfigPath, EAssetOperationModule.World, (AssetOperation operation) =>
			{
				m_configData = operation.GetAsset<LightConfigData>();
				OnConfigLoaded();
			}, AssetLoadPriority.GetPriority("Scene_Light"));
		}
		RegisterEvent();
	}

	private void OnConfigLoaded()
	{
		if (m_configData.version < 1)
		{
			LightCollectorData item = new LightCollectorData();
			m_configData.lightCollectorDatas.Add(item);
		}
		LightCollectorData mainCollector = GetMainCollector();
		m_lightRenderer.InitNativeList(mainCollector.lightBakingInfos, mainCollector.extraLightBakingInfos);
		int initialCapacity = Math.Max(1, mainCollector.lightBakingInfos.Count);
		if (!m_lightRefCounts.ReadBuffer.IsCreated)
		{
			m_lightRefCounts = new NativeDoubleBufferHashMap<ushort, int>(initialCapacity, Allocator.Persistent, NativeTagId.LightStreaming);
		}
		if (!m_visibleAddedIds.IsCreated)
		{
			m_visibleAddedIds = NativeTagFactory.CreateList<ushort>(initialCapacity, Allocator.Persistent, NativeTagId.LightStreaming);
		}
		if (!m_visibleRemovedIds.IsCreated)
		{
			m_visibleRemovedIds = NativeTagFactory.CreateList<ushort>(initialCapacity, Allocator.Persistent, NativeTagId.LightStreaming);
		}
		FillExistedBlocks();
		FillBlockLightDatas();
		m_inited = true;
		RetileByGlobalConfig();
	}

	public override void Clear()
	{
		base.Clear();
		if (m_configHandle.IsValid)
		{
			m_configHandle.Dispose();
		}
		m_configData = null;
		m_existBlocks?.Clear();
		m_existBlocks = null;
		m_blockLightDatas = null;
		m_lightRenderer.Clear();
		m_newAddBlocks.Clear();
		m_newRemoveBlocks.Clear();
		m_currentCoord = new Vector2Int(int.MaxValue, int.MaxValue);
		if (m_lightRefCounts.ReadBuffer.IsCreated)
		{
			m_lightRefCounts.Dispose();
		}
		if (m_visibleAddedIds.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_visibleAddedIds);
		}
		if (m_visibleRemovedIds.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_visibleRemovedIds);
		}
		homeVisibleCondition.Clear();
		homeTreeVisibleCondition.Clear();
		lightControlGroupCondition.Clear();
		UnregisterEvents();
		m_rebuildDirty = false;
		m_inited = false;
	}

	public HomeVisibilityCondition GetControlGroupCondition()
	{
		return lightControlGroupCondition;
	}

	public bool GetControlGroupEnabled(int contorlGroupId)
	{
		if (contorlGroupId <= 0 || contorlGroupId >= lightControlGroupCondition.GetLevelVisibleArray().Length)
		{
			return false;
		}
		return lightControlGroupCondition.GetLevelVisibleArray()[contorlGroupId];
	}

	public void SetControlGroupEnabled(int contorlGroupId, bool enable)
	{
		if (contorlGroupId > 0 && contorlGroupId < lightControlGroupCondition.GetLevelVisibleArray().Length)
		{
			lightControlGroupCondition.OnVisibilityChanged(contorlGroupId, enable);
			MakeRebuildDirty();
		}
	}

	private void RegisterEvent()
	{
		EngineEventManager.AddListener<EngineEvents.EnableHomeLevel>(EnableHomeLevel);
	}

	private void UnregisterEvents()
	{
		EngineEventManager.RemoveListener<EngineEvents.EnableHomeLevel>(EnableHomeLevel);
	}

	private void EnableHomeLevel(EngineEvents.EnableHomeLevel obj)
	{
		if (obj.landscape)
		{
			ShowHomeTreeLevel(obj.lv, obj.enable);
		}
		else
		{
			ShowHomeLevel(obj.lv, obj.enable);
		}
	}

	private void ShowHomeLevel(int level, bool enable)
	{
		if (homeVisibleCondition.GetLevelVisibleArray()[level] != enable)
		{
			homeVisibleCondition.OnVisibilityChanged(level, enable);
			MakeRebuildDirty();
		}
	}

	private void ShowHomeTreeLevel(int level, bool enable)
	{
		if (homeTreeVisibleCondition.GetLevelVisibleArray()[level] != enable)
		{
			homeTreeVisibleCondition.OnVisibilityChanged(level, enable);
			MakeRebuildDirty();
		}
	}

	private bool CheckLightVisibility(int controlId)
	{
		if (controlId == 0)
		{
			return true;
		}
		if (!lightControlGroupCondition.CheckVisible(controlId) && !homeVisibleCondition.CheckVisible(controlId))
		{
			return homeTreeVisibleCondition.CheckVisible(controlId);
		}
		return true;
	}

	public override void UpdateInMainThread(Transform _transmit, NativeArray<float> weatherMaxGroupLightArray)
	{
		base.UpdateInMainThread(_transmit, weatherMaxGroupLightArray);
		if (!m_inited)
		{
			return;
		}
		TraceTransform = _transmit;
		Vector2Int sceneBlockCoord = LightCoordinateSystem.GetSceneBlockCoord(_transmit.position, GetTileSize());
		if (CurrentCoord != sceneBlockCoord || m_rebuildDirty)
		{
			m_visibleAddedIds.Clear();
			m_visibleRemovedIds.Clear();
			if (m_rebuildDirty)
			{
				RebuildAndComputeDelta(sceneBlockCoord);
			}
			else
			{
				ApplyBlockDiff(sceneBlockCoord);
			}
			if (m_visibleAddedIds.Length > 0 || m_visibleRemovedIds.Length > 0)
			{
				m_lightRenderer.RegisterIncrementLights(m_visibleAddedIds.AsArray(), m_visibleRemovedIds.AsArray());
			}
			m_currentCoord = sceneBlockCoord;
			m_rebuildDirty = false;
		}
	}

	public void MakeRebuildDirty()
	{
		m_rebuildDirty = true;
	}

	public bool IsRebuildDirty()
	{
		return m_rebuildDirty;
	}

	public void ResetCoord()
	{
		m_currentCoord = new Vector2Int(int.MaxValue, int.MaxValue);
	}

	private void ApplyBlockDiff(Vector2Int newCoord)
	{
		m_newAddBlocks.Clear();
		m_newRemoveBlocks.Clear();
		LightCoordinateSystem.ComputeBlockDiff(newCoord, m_currentCoord, GetLoadRange(), GetLoadRange(), m_newAddBlocks, m_newRemoveBlocks);
		NativeHashMap<ushort, int> readBuffer = m_lightRefCounts.ReadBuffer;
		for (int i = 0; i < m_newAddBlocks.Count; i++)
		{
			int sceneBlockId = LightCoordinateSystem.GetSceneBlockId(m_newAddBlocks.get_Item(i));
			BlockLightData block = GetBlock(sceneBlockId);
			if (block == null)
			{
				continue;
			}
			foreach (ushort blockAllLightId in block.blockAllLightIds)
			{
				if (readBuffer.TryGetValue(blockAllLightId, out var item))
				{
					readBuffer.set_Item(blockAllLightId, item + 1);
				}
				else if (CheckLightVisibility(GetLightBakingInfo(blockAllLightId).controlId))
				{
					readBuffer.set_Item(blockAllLightId, 1);
					m_visibleAddedIds.AddNoResize(blockAllLightId);
				}
			}
		}
		for (int j = 0; j < m_newRemoveBlocks.Count; j++)
		{
			int sceneBlockId2 = LightCoordinateSystem.GetSceneBlockId(m_newRemoveBlocks.get_Item(j));
			BlockLightData block2 = GetBlock(sceneBlockId2);
			if (block2 == null)
			{
				continue;
			}
			foreach (ushort blockAllLightId2 in block2.blockAllLightIds)
			{
				if (readBuffer.TryGetValue(blockAllLightId2, out var item2))
				{
					if (item2 <= 1)
					{
						readBuffer.Remove(blockAllLightId2);
						m_visibleRemovedIds.AddNoResize(blockAllLightId2);
					}
					else
					{
						readBuffer.set_Item(blockAllLightId2, item2 - 1);
					}
				}
			}
		}
	}

	private void RebuildAndComputeDelta(Vector2Int coord)
	{
		NativeHashMap<ushort, int> readBuffer = m_lightRefCounts.ReadBuffer;
		NativeHashMap<ushort, int> writeBuffer = m_lightRefCounts.WriteBuffer;
		writeBuffer.Clear();
		int sceneBlockId = LightCoordinateSystem.GetSceneBlockId(coord);
		int[] blockIdOffsetMatrix = LightCoordinateSystem.GetBlockIdOffsetMatrix(GetLoadRange());
		foreach (int num in blockIdOffsetMatrix)
		{
			int blockId = sceneBlockId + num;
			BlockLightData block = GetBlock(blockId);
			if (block == null)
			{
				continue;
			}
			foreach (ushort blockAllLightId in block.blockAllLightIds)
			{
				if (writeBuffer.TryGetValue(blockAllLightId, out var item))
				{
					writeBuffer.set_Item(blockAllLightId, item + 1);
				}
				else if (CheckLightVisibility(GetLightBakingInfo(blockAllLightId).controlId))
				{
					writeBuffer.set_Item(blockAllLightId, 1);
				}
			}
		}
		foreach (KVPair<ushort, int> item4 in writeBuffer)
		{
			if (!readBuffer.TryGetValue(item4.Key, out var item2) || item2 == 0)
			{
				m_visibleAddedIds.AddNoResize(item4.Key);
			}
		}
		foreach (KVPair<ushort, int> item5 in readBuffer)
		{
			if (!writeBuffer.TryGetValue(item5.Key, out var item3) || item3 == 0)
			{
				m_visibleRemovedIds.AddNoResize(item5.Key);
			}
		}
		m_lightRefCounts.Flip();
	}

	public void RebuildBlockData()
	{
		FillExistedBlocks();
		FillBlockLightDatas();
	}

	public IReadOnlyDictionary<int, BlockLightData> GetBlockLightDatas()
	{
		return m_blockLightDatas;
	}

	public LightBakingInfo GetLightBakingInfo(int lightId)
	{
		LightCollectorData mainCollector = GetMainCollector();
		if (lightId < 0 || lightId >= mainCollector.lightBakingInfos.Count)
		{
			return default;
		}
		return mainCollector.lightBakingInfos.get_Item(lightId);
	}

	private LightCollectorData GetMainCollector()
	{
		return m_configData.lightCollectorDatas.get_Item(0);
	}

	private int GetDefaultLoadRange()
	{
		return 1;
	}

	public int GetTileSize()
	{
		if (retiledSize < 0)
		{
			return LightCoordinateSystem.sceneBlockSize.x;
		}
		return retiledSize;
	}

	public int GetLoadRange()
	{
		if (retiledRange < 0)
		{
			return GetDefaultLoadRange();
		}
		return retiledRange;
	}

	public void FillEmptyConfig(RetileConfigs config)
	{
		if (!(null == m_configData))
		{
			if (config.Light == null)
			{
				config.Light = new CommonRetileConfig
				{
					Name = "Light"
				};
			}
			config.Light.TileSize = LightCoordinateSystem.sceneBlockSize.x;
			config.Light.LoadRange = GetDefaultLoadRange();
		}
	}

	public void RetileByGlobalConfig()
	{
		if (!(null == m_configData))
		{
			RetileConfigs config = RetileGlobalConfig.Config;
			if (config != null && config.Light != null && config.Light.IsValid)
			{
				RetileBySize(config.Light.TileSize, config.Light.LoadRange);
			}
		}
	}

	public void RetileBySize(int tileSize, int range = -1)
	{
		int tileSize2 = GetTileSize();
		int loadRange = GetLoadRange();
		if (tileSize >= 0)
		{
			retiledSize = Math.Max(minRetiledSize, tileSize);
		}
		if (range >= 0)
		{
			retiledRange = range;
		}
		DoRetile(tileSize2 != GetTileSize(), loadRange != GetLoadRange());
	}

	public void RetileByRatio(float tileRadio, int rangeBias = 0)
	{
		int tileSize = (int)((float)LightCoordinateSystem.sceneBlockSize.x * tileRadio);
		int range = Math.Max(0, GetDefaultLoadRange() + rangeBias);
		RetileBySize(tileSize, range);
	}

	private void DoRetile(bool sizeChanged, bool rangeChanged)
	{
		if (sizeChanged && m_configData != null)
		{
			foreach (LightCollectorData lightCollectorData in m_configData.lightCollectorDatas)
			{
				lightCollectorData.blockLightDatas.Clear();
				lightCollectorData.existBlocks.Clear();
				lightCollectorData.resultBlocks.Clear();
			}
			LightCoordinateSystem.CalculateStreamingTile(m_configData, GetTileSize());
			RebuildBlockData();
		}
		if (sizeChanged | rangeChanged)
		{
			m_currentCoord = new Vector2Int(int.MaxValue, int.MaxValue);
			MakeRebuildDirty();
		}
	}

	private void FillExistedBlocks()
	{
		m_existBlocks = new Dictionary<int, int>();
		LightCollectorData mainCollector = GetMainCollector();
		if (mainCollector.resultBlocks != null && mainCollector.resultBlocks.Count == mainCollector.existBlocks.Count)
		{
			for (int i = 0; i < mainCollector.resultBlocks.Count; i++)
			{
				m_existBlocks.Add(mainCollector.existBlocks.get_Item(i), mainCollector.resultBlocks.get_Item(i));
			}
		}
		else
		{
			for (int j = 0; j < mainCollector.existBlocks.Count; j++)
			{
				m_existBlocks.Add(mainCollector.existBlocks.get_Item(j), mainCollector.existBlocks.get_Item(j));
			}
		}
	}

	private void FillBlockLightDatas()
	{
		m_blockLightDatas = new Dictionary<int, BlockLightData>();
		foreach (BlockLightData blockLightData in GetMainCollector().blockLightDatas)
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
