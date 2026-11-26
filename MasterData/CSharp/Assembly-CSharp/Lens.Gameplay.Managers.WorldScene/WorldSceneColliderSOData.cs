using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class WorldSceneColliderSOData : ScriptableObject
{
	public int buildVersion;

	public int blockSize = 64;

	public List<ColliderBlockInfo> blockInfos = new List<ColliderBlockInfo>();

	private Dictionary<int, List<string>> block2PrefabPathDic = new Dictionary<int, List<string>>();

	private Dictionary<int, Dictionary<string, List<string>>> block2LayerPrefabDic = new Dictionary<int, Dictionary<string, List<string>>>();

	public void Init()
	{
		for (int i = 0; i < blockInfos.Count; i++)
		{
			ColliderBlockInfo colliderBlockInfo = blockInfos.get_Item(i);
			block2PrefabPathDic.Add(colliderBlockInfo.blockId, colliderBlockInfo.prefabNames);
			if (colliderBlockInfo.layerPrefabs == null || colliderBlockInfo.layerPrefabs.Count <= 0)
			{
				continue;
			}
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			foreach (LayerPrefabGroup layerPrefab in colliderBlockInfo.layerPrefabs)
			{
				dictionary.set_Item(layerPrefab.layerName, layerPrefab.prefabNames);
			}
			block2LayerPrefabDic.set_Item(colliderBlockInfo.blockId, dictionary);
		}
	}

	public void Dispose()
	{
		block2PrefabPathDic.Clear();
		block2LayerPrefabDic.Clear();
	}

	public bool HasBlock(int blockId)
	{
		return block2PrefabPathDic.ContainsKey(blockId);
	}

	public List<string> GetBlockPrefabPathList(int blockId)
	{
		if (block2PrefabPathDic.TryGetValue(blockId, out var value))
		{
			return value;
		}
		return null;
	}

	public List<string> GetBlockLayerPrefabPathList(int blockId, string layerName)
	{
		if (block2LayerPrefabDic.TryGetValue(blockId, out var value) && value.TryGetValue(layerName, out var value2))
		{
			return value2;
		}
		return null;
	}
}
