using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Internal;
using YooAsset;

namespace AzurEngine;

public class GILoader
{
	public enum LoadState
	{
		Unloaded,
		Queued,
		Loading,
		Loaded,
		Failed
	}

	public struct SectorInfo
	{
		public GIOctreeEntry entry;

		public LoadState state;
	}

	public class LoaderSettings
	{
		public int maxConcurrentLoads = 2;

		public float loadDistance = 128f;

		public float unloadDistance = 192f;
	}

	private readonly GIConfig _giConfig;

	private readonly GIOctreeAsset _octreeAsset;

	private readonly GIOctreeQuery _octreeQuery;

	public readonly LoaderSettings settings;

	private readonly int _layerIndex;

	private readonly string _giSubPath;

	private readonly List<GIOctreeEntry> _queryResult = new List<GIOctreeEntry>(96);

	private readonly List<int> _sectorsToUnload = new List<int>();

	private readonly Dictionary<int, SectorInfo> sectorInfos = new Dictionary<int, SectorInfo>();

	private readonly HashSet<int> loadedSectors = new HashSet<int>();

	private readonly HashSet<int> loadingSectors = new HashSet<int>();

	private readonly Queue<int> loadQueue = new Queue<int>();

	private readonly Dictionary<int, RawFileHandle> _loadingHandles = new Dictionary<int, RawFileHandle>();

	private readonly HashSet<int> _currentFrameQuerySet = new HashSet<int>();

	private StringBuilder _stringBuilder;

	public LoaderSettings Settings => settings;

	public int LoadedSectorsCount => loadedSectors.Count;

	public int LoadingSectorsCount => loadingSectors.Count;

	public int QueuedSectorsCount => loadQueue.Count;

	public int TotalSectorsCount => sectorInfos.Count;

	public event Action<int, float> OnSectorLoaded;

	public event Action<int> OnSectorUnloaded;

	public GILoader(GIConfig config, GIOctreeAsset octreeAsset, LoaderSettings loaderSettings, int layerIndex = 0)
	{
		_giConfig = config;
		_octreeAsset = octreeAsset;
		settings = loaderSettings;
		_layerIndex = layerIndex;
		_giSubPath = ((layerIndex == 0) ? "GI" : "GI/WP");
		_stringBuilder = new StringBuilder();
		_stringBuilder.EnsureCapacity(256);
		_octreeQuery = new GIOctreeQuery();
		if (octreeAsset != null)
		{
			_octreeQuery.Init(octreeAsset);
			InitializeSectorInfos();
		}
	}

	private void InitializeSectorInfos()
	{
		if (_octreeAsset.entries == null)
		{
			return;
		}
		GIOctreeEntry[] entries = _octreeAsset.entries;
		for (int i = 0; i < entries.Length; i++)
		{
			GIOctreeEntry entry = entries[i];
			if (!sectorInfos.ContainsKey(entry.nodeId))
			{
				sectorInfos.set_Item(entry.nodeId, new SectorInfo
				{
					entry = entry,
					state = LoadState.Unloaded
				});
			}
		}
	}

	private string GetResourceName(int id, string sceneName)
	{
		int value = (id >> 24) & 0x3F;
		int value2 = (id >> 18) & 0x3F;
		int value3 = (id >> 12) & 0x3F;
		int value4 = (id >> 6) & 0x3F;
		int num = id & 0x3F;
		int num2 = (num >> 5) & 1;
		int num3 = num & 0x1F;
		int value5 = ((num2 == 1) ? (-num3) : num3);
		_stringBuilder.Length = 0;
		_stringBuilder.Append("Scene/Standalone/StreamingScene/");
		_stringBuilder.Append(sceneName);
		_stringBuilder.Append("/");
		_stringBuilder.Append(_giSubPath);
		_stringBuilder.Append("/BakePrtData/Tile_");
		_stringBuilder.Append(value);
		_stringBuilder.Append('_');
		_stringBuilder.Append(value2);
		_stringBuilder.Append("/s_");
		_stringBuilder.Append(value3);
		_stringBuilder.Append('_');
		_stringBuilder.Append(value4);
		_stringBuilder.Append('_');
		_stringBuilder.Append(value5);
		_stringBuilder.Append(".bytes");
		return _stringBuilder.ToString();
	}

	public void UpdateLoading(Vector3 cameraPosition, Plane[] frustumPlanes)
	{
		if (!(_giConfig == null))
		{
			PrtDataManager.Instance.SetGIConfig(_layerIndex, _giConfig);
			PrtDataManager.Instance.UpdateCameraData(cameraPosition, frustumPlanes, settings.loadDistance);
			ProcessEvictedSectors();
			List<GIOctreeEntry> sectorsToLoad = QuerySectorInRange(cameraPosition);
			UnloadDistantSectors(cameraPosition);
			LoadSectors(sectorsToLoad);
			ProcessLoadQueue();
		}
	}

	public void ClearLoad()
	{
		foreach (KeyValuePair<int, RawFileHandle> loadingHandle in _loadingHandles)
		{
			loadingHandle.Value?.Release();
		}
		_loadingHandles.Clear();
		loadedSectors.Clear();
		loadingSectors.Clear();
		loadQueue.Clear();
		_sectorsToUnload.Clear();
		_queryResult.Clear();
		_currentFrameQuerySet.Clear();
		foreach (int item in new List<int>(sectorInfos.Keys))
		{
			SectorInfo value = sectorInfos.get_Item(item);
			value.state = LoadState.Unloaded;
			sectorInfos.set_Item(item, value);
		}
	}

	private List<GIOctreeEntry> QuerySectorInRange(Vector3 cameraPosition)
	{
		Vector3 loadDistance = new Vector3(settings.loadDistance, settings.loadDistance, settings.loadDistance);
		List<GIOctreeEntry> list = _octreeQuery.QueryRange(cameraPosition, loadDistance);
		_currentFrameQuerySet.Clear();
		foreach (GIOctreeEntry item in list)
		{
			_currentFrameQuerySet.Add(item.nodeId);
		}
		return list;
	}

	private void LoadSectors(List<GIOctreeEntry> sectorsToLoad)
	{
		foreach (GIOctreeEntry item in sectorsToLoad)
		{
			int nodeId = item.nodeId;
			if (GetSectorState(nodeId) == LoadState.Unloaded)
			{
				EnsureSectorInfo(item);
				if (loadingSectors.Count < settings.maxConcurrentLoads)
				{
					StartLoadSector(item);
					continue;
				}
				SetSectorState(nodeId, LoadState.Queued);
				loadQueue.Enqueue(nodeId);
			}
		}
	}

	public void ProcessLoadQueue()
	{
		while (loadQueue.Count > 0 && loadingSectors.Count < settings.maxConcurrentLoads)
		{
			int num = loadQueue.Dequeue();
			if (GetSectorState(num) == LoadState.Queued && sectorInfos.TryGetValue(num, out var value))
			{
				StartLoadSector(value.entry);
			}
		}
	}

	private void StartLoadSector(GIOctreeEntry entry)
	{
		int nodeId = entry.nodeId;
		EnsureSectorInfo(entry);
		SetSectorState(nodeId, LoadState.Loading);
		loadingSectors.Add(nodeId);
		LoadSectorAsync(entry);
	}

	private void LoadSectorAsync(GIOctreeEntry entry)
	{
		int nodeId = entry.nodeId;
		float time = Time.time;
		string resourceName = GetResourceName(entry.nodeId, _giConfig.sceneName);
		LoadSectorAsyncBinary(nodeId, resourceName, time);
	}

	private void LoadSectorAsyncBinary(int sectorId, string assetPath, float startTime)
	{
		if (!AzurAssets.CheckRawLocationValid(assetPath))
		{
			loadingSectors.Remove(sectorId);
			SetSectorState(sectorId, LoadState.Failed);
			ProcessLoadQueue();
			return;
		}
		RawFileHandle handle = AzurAssets.LoadRawFileAsync(assetPath);
		_loadingHandles.set_Item(sectorId, handle);
		handle.Completed += (RawFileHandle h) =>
		{
			if (h.Status == EOperationStatus.Succeed)
			{
				_loadingHandles.Remove(sectorId);
				if (!loadingSectors.Contains(sectorId))
				{
					handle.Release();
					if (GetSectorState(sectorId) == LoadState.Loading)
					{
						SetSectorState(sectorId, LoadState.Unloaded);
					}
					return;
				}
				string rawFilePath = handle.GetRawFilePath();
				OnBinaryFileLoaded(sectorId, rawFilePath, startTime, assetPath);
			}
			else
			{
				loadingSectors.Remove(sectorId);
				SetSectorState(sectorId, LoadState.Failed);
				ProcessLoadQueue();
			}
			h.Release();
		};
	}

	private void OnBinaryFileLoaded(int sectorId, string filePath, float startTime, string assetPath)
	{
		float arg = Time.time - startTime;
		loadingSectors.Remove(sectorId);
		PrtRuntimeSectorData prtRuntimeSectorData = null;
		if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
		{
			prtRuntimeSectorData = PrtRuntimeSectorData.FromPath(filePath);
		}
		if (prtRuntimeSectorData != null)
		{
			loadedSectors.Add(sectorId);
			SetSectorState(sectorId, LoadState.Loaded);
			OnSectorLoaded?.Invoke(sectorId, arg);
			PrtDataManager.Instance.RegisterLoadedSector(sectorId, prtRuntimeSectorData, _layerIndex);
		}
		else
		{
			SetSectorState(sectorId, LoadState.Failed);
		}
		ProcessLoadQueue();
	}

	private void UnloadDistantSectors(Vector3 cameraPosition)
	{
		_sectorsToUnload.Clear();
		foreach (int loadedSector in loadedSectors)
		{
			if (!_currentFrameQuerySet.Contains(loadedSector) && sectorInfos.TryGetValue(loadedSector, out var value) && IsSectorOutOfUnloadRange(cameraPosition, value.entry))
			{
				_sectorsToUnload.Add(loadedSector);
			}
		}
		foreach (int item in _sectorsToUnload)
		{
			UnloadSector(item);
		}
		_sectorsToUnload.Clear();
		foreach (int loadingSector in loadingSectors)
		{
			if (!_currentFrameQuerySet.Contains(loadingSector) && sectorInfos.TryGetValue(loadingSector, out var value2) && IsSectorOutOfUnloadRange(cameraPosition, value2.entry))
			{
				_sectorsToUnload.Add(loadingSector);
			}
		}
		foreach (int item2 in _sectorsToUnload)
		{
			CancelLoadingSector(item2);
		}
		int count = loadQueue.Count;
		for (int i = 0; i < count; i++)
		{
			int num = loadQueue.Dequeue();
			if (GetSectorState(num) == LoadState.Queued)
			{
				SectorInfo value3;
				if (_currentFrameQuerySet.Contains(num))
				{
					loadQueue.Enqueue(num);
				}
				else if (!sectorInfos.TryGetValue(num, out value3) || IsSectorOutOfUnloadRange(cameraPosition, value3.entry))
				{
					SetSectorState(num, LoadState.Unloaded);
				}
				else
				{
					loadQueue.Enqueue(num);
				}
			}
		}
	}

	private bool IsSectorOutOfUnloadRange(Vector3 cameraPosition, GIOctreeEntry entry)
	{
		int num = ((_giConfig.placeProbeScene == PlaceProbeScene.InDoor) ? PrtGiConstants.InDoorSectorSize : PrtGiConstants.SectorSize);
		Vector3 worldPosition = entry.worldPosition;
		Vector3 vector = new Vector3(entry.worldPosition.x + (float)num, entry.worldPosition.y + (float)num, entry.worldPosition.z + (float)num);
		float unloadDistance = settings.unloadDistance;
		Vector3 vector2 = new Vector3(cameraPosition.x - unloadDistance, cameraPosition.y - unloadDistance, cameraPosition.z - unloadDistance);
		Vector3 vector3 = new Vector3(cameraPosition.x + unloadDistance, cameraPosition.y + unloadDistance, cameraPosition.z + unloadDistance);
		if (vector.x < vector2.x || worldPosition.x > vector3.x)
		{
			return true;
		}
		if (vector.y < vector2.y || worldPosition.y > vector3.y)
		{
			return true;
		}
		if (vector.z < vector2.z || worldPosition.z > vector3.z)
		{
			return true;
		}
		return false;
	}

	private void CancelLoadingSector(int sectorId)
	{
		loadingSectors.Remove(sectorId);
		if (_loadingHandles.TryGetValue(sectorId, out var value))
		{
			value.Release();
			_loadingHandles.Remove(sectorId);
		}
		SetSectorState(sectorId, LoadState.Unloaded);
	}

	private void UnloadSector(int sectorId)
	{
		if (loadedSectors.Remove(sectorId))
		{
			SetSectorState(sectorId, LoadState.Unloaded);
			OnSectorUnloaded?.Invoke(sectorId);
			PrtDataManager.Instance.UnregisterSector(sectorId, _layerIndex);
		}
	}

	private void EnsureSectorInfo(GIOctreeEntry entry)
	{
		if (!sectorInfos.ContainsKey(entry.nodeId))
		{
			sectorInfos.set_Item(entry.nodeId, new SectorInfo
			{
				entry = entry,
				state = LoadState.Unloaded
			});
		}
	}

	private void SetSectorState(int sectorId, LoadState state)
	{
		if (sectorInfos.TryGetValue(sectorId, out var value))
		{
			value.state = state;
			sectorInfos.set_Item(sectorId, value);
		}
	}

	private void ProcessEvictedSectors()
	{
		_sectorsToUnload.Clear();
		foreach (int loadedSector in loadedSectors)
		{
			if (PrtDataManager.Instance.IsGpuBufferEvicted(loadedSector, _layerIndex))
			{
				_sectorsToUnload.Add(loadedSector);
			}
		}
		foreach (int item in _sectorsToUnload)
		{
			loadedSectors.Remove(item);
			PrtDataManager.Instance.UnregisterSector(item, _layerIndex);
			SetSectorState(item, LoadState.Unloaded);
		}
	}

	public LoadState GetSectorState(int sectorId)
	{
		if (!sectorInfos.TryGetValue(sectorId, out var value))
		{
			return LoadState.Unloaded;
		}
		return value.state;
	}

	public SectorInfo? GetSectorInfo(int sectorId)
	{
		if (!sectorInfos.TryGetValue(sectorId, out var value))
		{
			return null;
		}
		return value;
	}

	public Dictionary<int, SectorInfo> GetAllSectorInfos()
	{
		return sectorInfos;
	}
}
