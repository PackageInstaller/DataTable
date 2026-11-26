using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class FootstepAreaLayerManager
{
	private string sceneName;

	private string platformName;

	private FootstepAreaGroupStreaming baseLayer;

	private Dictionary<string, FootstepAreaGroupStreaming> activeLayers;

	private HashSet<string> loadedLayerNames;

	private List<string> layerPriorityOrder;

	public FootstepAreaLayerManager()
	{
		activeLayers = new Dictionary<string, FootstepAreaGroupStreaming>();
		loadedLayerNames = new HashSet<string>();
		layerPriorityOrder = new List<string>();
	}

	public void Initialize(string _sceneName, string _platformName)
	{
		sceneName = _sceneName;
		platformName = _platformName;
		baseLayer = new FootstepAreaGroupStreaming();
		baseLayer.Initialize(sceneName, platformName);
		if (baseLayer.binaryConfigValid)
		{
			loadedLayerNames.Add("base");
			layerPriorityOrder.Add("base");
		}
	}

	public bool LoadLayer(string layerName)
	{
		if (string.IsNullOrEmpty(layerName) || layerName == "base")
		{
			return false;
		}
		if (activeLayers.ContainsKey(layerName))
		{
			return true;
		}
		FootstepAreaGroupStreaming footstepAreaGroupStreaming = new FootstepAreaGroupStreaming();
		footstepAreaGroupStreaming.Initialize(sceneName, platformName, layerName);
		if (!footstepAreaGroupStreaming.binaryConfigValid)
		{
			return false;
		}
		activeLayers.set_Item(layerName, footstepAreaGroupStreaming);
		loadedLayerNames.Add(layerName);
		if (!layerPriorityOrder.Contains(layerName))
		{
			int num = layerPriorityOrder.IndexOf("base");
			if (num >= 0)
			{
				layerPriorityOrder.Insert(num, layerName);
			}
			else
			{
				layerPriorityOrder.Add(layerName);
			}
		}
		return true;
	}

	public void UnloadLayer(string layerName)
	{
		if (!string.IsNullOrEmpty(layerName) && !(layerName == "base") && activeLayers.TryGetValue(layerName, out var value))
		{
			value.Clear();
			activeLayers.Remove(layerName);
			loadedLayerNames.Remove(layerName);
			layerPriorityOrder.Remove(layerName);
		}
	}

	public bool IsLayerLoaded(string layerName)
	{
		return loadedLayerNames.Contains(layerName);
	}

	public IEnumerable<string> GetLoadedLayers()
	{
		return loadedLayerNames;
	}

	public void Update(Vector3 position)
	{
		baseLayer?.Update(position);
		foreach (FootstepAreaGroupStreaming value in activeLayers.Values)
		{
			value.Update(position);
		}
	}

	public uint GetFootstepIndex(Vector3 position)
	{
		return QueryFootstepInfo(position).footstepIndex;
	}

	public uint GetGrassIndex(Vector3 position)
	{
		return QueryFootstepInfo(position).grassIndex;
	}

	public void GetFootstepInfoIndex(Vector3 position, out uint footstepIndex, out uint grassIndex)
	{
		FootstepLayerQueryResult footstepLayerQueryResult = QueryFootstepInfo(position);
		footstepIndex = footstepLayerQueryResult.footstepIndex;
		grassIndex = footstepLayerQueryResult.grassIndex;
	}

	private FootstepLayerQueryResult QueryFootstepInfo(Vector3 position)
	{
		uint num = 0u;
		uint num2 = 0u;
		foreach (string item in layerPriorityOrder)
		{
			if (item == "base")
			{
				continue;
			}
			if (activeLayers.TryGetValue(item, out var value))
			{
				value.GetFootstepInfoIndex(position, out var footstepIndex, out var footGrassIndex);
				if (num == 0 && footstepIndex != 0)
				{
					num = footstepIndex;
				}
				if (num2 == 0 && footGrassIndex != 0)
				{
					num2 = footGrassIndex;
				}
			}
			if (num != 0 && num2 != 0)
			{
				break;
			}
		}
		if ((num == 0 || num2 == 0) && baseLayer != null && baseLayer.binaryConfigValid)
		{
			baseLayer.GetFootstepInfoIndex(position, out var footstepIndex2, out var footGrassIndex2);
			if (num == 0)
			{
				num = footstepIndex2;
			}
			if (num2 == 0)
			{
				num2 = footGrassIndex2;
			}
		}
		return new FootstepLayerQueryResult
		{
			footstepIndex = num,
			grassIndex = num2
		};
	}

	public void Clear()
	{
		baseLayer?.Clear();
		baseLayer = null;
		foreach (FootstepAreaGroupStreaming value in activeLayers.Values)
		{
			value.Clear();
		}
		activeLayers.Clear();
		loadedLayerNames.Clear();
		layerPriorityOrder.Clear();
	}

	public void OnDrawGizmos()
	{
		baseLayer?.OnDrawGizmos();
		foreach (FootstepAreaGroupStreaming value in activeLayers.Values)
		{
			value.OnDrawGizmos();
		}
	}
}
