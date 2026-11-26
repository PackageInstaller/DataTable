using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Lens.Framework;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering.Azur.Internal;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class StreamingLightSlicesLoader
{
	private string m_streamingDataPath;

	private Dictionary<int, List<AssetHandle>> m_loadingHandles = new Dictionary<int, List<AssetHandle>>();

	private Dictionary<int, List<AssetHandle>> m_loadedHandles = new Dictionary<int, List<AssetHandle>>();

	private Dictionary<int, List<Texture2D>> m_slicesDict = new Dictionary<int, List<Texture2D>>();

	private ILightSliceEventHandler m_eventHandler;

	private const int SLICE_UNLOAD_DELAY = 20;

	public Dictionary<int, List<Texture2D>> GetSlicesTextureDict()
	{
		return m_slicesDict;
	}

	public StreamingLightSlicesLoader(ILightSliceEventHandler eventHandler)
	{
		m_eventHandler = eventHandler;
	}

	public void Init(string streamingDataDir)
	{
		m_streamingDataPath = streamingDataDir;
	}

	public void Update()
	{
		ProcessLoadingSlices();
	}

	public void Clear()
	{
		foreach (KeyValuePair<int, List<AssetHandle>> loadingHandle in m_loadingHandles)
		{
			foreach (AssetHandle item in loadingHandle.Value)
			{
				item?.Release(20);
			}
		}
		m_loadingHandles.Clear();
		foreach (KeyValuePair<int, List<AssetHandle>> loadedHandle in m_loadedHandles)
		{
			foreach (AssetHandle item2 in loadedHandle.Value)
			{
				item2?.Release(20);
			}
		}
		m_loadedHandles.Clear();
		m_slicesDict.Clear();
	}

	public void OnLightListChanged(LightGroupSpan lightList, int totalLightCount)
	{
		NativeArray<byte> idVisitedFlags = new NativeArray<byte>(totalLightCount, Allocator.Temp);
		for (int i = 0; i < lightList.Length; i++)
		{
			int lightId = lightList.get_Item(i).lightId;
			if (!m_slicesDict.ContainsKey(lightId) && !m_loadingHandles.ContainsKey(lightId))
			{
				m_loadingHandles.Add(lightId, LoadShadowSlice(lightId, m_eventHandler.GetSliceCount(lightList.get_Item(i).GetLightType())));
			}
			idVisitedFlags.set_Item(lightId, (byte)1);
		}
		RemoveUnused(ref idVisitedFlags);
		idVisitedFlags.Dispose();
	}

	public void OnLightListChanged(List<int> lightIds, int totalLightCount, int perSliceCountOfLight)
	{
		NativeArray<byte> idVisitedFlags = new NativeArray<byte>(totalLightCount, Allocator.Temp);
		m_loadingHandles.Clear();
		foreach (int lightId in lightIds)
		{
			if (!m_slicesDict.ContainsKey(lightId) && !m_loadingHandles.ContainsKey(lightId))
			{
				m_loadingHandles.Add(lightId, LoadShadowSlice(lightId, perSliceCountOfLight));
			}
			idVisitedFlags.set_Item(lightId, (byte)1);
		}
		RemoveUnused(ref idVisitedFlags);
		idVisitedFlags.Dispose();
	}

	private void RemoveUnused(ref NativeArray<byte> idVisitedFlags)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, List<Texture2D>> item in m_slicesDict)
		{
			if (idVisitedFlags.get_Item(item.Key) == 0)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			m_slicesDict.Remove(item2);
			m_eventHandler.OnSlicesUnloaded(item2);
			if (!m_loadedHandles.TryGetValue(item2, out var value))
			{
				continue;
			}
			foreach (AssetHandle item3 in value)
			{
				item3?.Release(20);
			}
			m_loadedHandles.Remove(item2);
		}
		list.Clear();
		foreach (KeyValuePair<int, List<AssetHandle>> loadingHandle in m_loadingHandles)
		{
			if (idVisitedFlags.get_Item(loadingHandle.Key) == 0)
			{
				list.Add(loadingHandle.Key);
			}
		}
		foreach (int item4 in list)
		{
			if (!m_loadingHandles.TryGetValue(item4, out var value2))
			{
				continue;
			}
			foreach (AssetHandle item5 in value2)
			{
				item5?.Release(20);
			}
			m_loadingHandles.Remove(item4);
		}
	}

	private List<AssetHandle> LoadShadowSlice(int id, int sliceCount)
	{
		List<AssetHandle> list = new List<AssetHandle>();
		for (int i = 0; i < sliceCount; i++)
		{
			string location = m_streamingDataPath + m_eventHandler.GetAssetName(id, i);
			list.Add(AzurAssets.LoadAssetAsync<Texture2D>(location));
		}
		return list;
	}

	private void ProcessLoadingSlices()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		foreach (KeyValuePair<int, List<AssetHandle>> loadingHandle in m_loadingHandles)
		{
			bool flag = true;
			foreach (AssetHandle item in loadingHandle.Value)
			{
				if (item.Status != EOperationStatus.Succeed && item.Status != EOperationStatus.Failed)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			List<Texture2D> list2 = new List<Texture2D>(loadingHandle.Value.Count);
			foreach (AssetHandle item2 in loadingHandle.Value)
			{
				if (item2.Status == EOperationStatus.Succeed)
				{
					list2.Add(item2.GetAssetObject<Texture2D>());
					continue;
				}
				MJLog.LogError("[LightStreaming]Load shadow slice failed, id: {0}", loadingHandle.Key);
				list2.Add(null);
			}
			LightSliceData data = new LightSliceData
			{
				lightId = loadingHandle.Key,
				slices = list2
			};
			m_eventHandler.OnSlicesLoaded(data);
			list.Add(loadingHandle.Key);
		}
		foreach (int item3 in list)
		{
			if (m_loadingHandles.TryGetValue(item3, out var value))
			{
				m_loadedHandles.set_Item(item3, value);
				m_loadingHandles.Remove(item3);
			}
		}
		AzurCollectionPool<List<int>, int>.Release(list);
	}
}
