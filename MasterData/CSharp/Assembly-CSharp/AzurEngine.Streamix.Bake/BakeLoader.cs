using System;
using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace AzurEngine.Streamix.Bake;

public class BakeLoader
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("BakeLoader");

	private AssetHandle m_CommonDataHandle;

	private AssetHandle m_PlatformDataHandle;

	private Dictionary<string, PrefabData> m_PrefabDataDict;

	private readonly Dictionary<string, BakeAssetHandle> m_AssetHandleDict = new Dictionary<string, BakeAssetHandle>();

	private readonly List<BakeLodAssetHandles> m_PendingTasks = new List<BakeLodAssetHandles>();

	private Action<int, int, Mesh[], Material[][], bool> m_OnComplete;

	private bool m_Initialized;

	private Platform m_Platform;

	public void SetPlatform(Platform platform)
	{
		if (m_Platform != platform)
		{
			m_Platform = platform;
			sLog.Info("Set platform to " + platform);
		}
		EnsureInitialized();
	}

	public void SetOnComplete(Action<int, int, Mesh[], Material[][], bool> onComplete)
	{
		m_OnComplete = onComplete;
	}

	private void EnsureInitialized()
	{
		if (!m_Initialized)
		{
			Init();
		}
	}

	private void Init()
	{
		if (m_Initialized)
		{
			sLog.Warn("BakeLoader already initialized, platform {0}", m_Platform);
			return;
		}
		m_PrefabDataDict = new Dictionary<string, PrefabData>();
		string dataPath = BakeConst.GetDataPath(Platform.Common);
		if (!LoadAndMerge(dataPath, ref m_CommonDataHandle))
		{
			sLog.Error("Failed to load Common bake data at path: {0}", dataPath);
		}
		if (m_Platform != Platform.Common)
		{
			string dataPath2 = BakeConst.GetDataPath(m_Platform);
			if (!LoadAndMerge(dataPath2, ref m_PlatformDataHandle))
			{
				sLog.Error("Failed to load {0} bake data at path: {1}", m_Platform, dataPath2);
			}
		}
		m_Initialized = true;
		sLog.Info("BakeLoader initialized with {0} prefab entries (Common + {1})", m_PrefabDataDict.Count, m_Platform);
	}

	private bool LoadAndMerge(string dataPath, ref AssetHandle handle)
	{
		handle = AzurAssets.LoadAssetSync<BakeDataAsset>(dataPath);
		if (handle == null || !handle.IsValid)
		{
			sLog.Error("Failed to load BakeDataAsset at '{0}'", dataPath);
			return false;
		}
		BakeDataAsset assetObject = handle.GetAssetObject<BakeDataAsset>();
		if (assetObject == null || assetObject.prefabDatas == null)
		{
			sLog.Error("BakeDataAsset or prefabDatas is null at '{0}'", dataPath);
			return false;
		}
		for (int i = 0; i < assetObject.prefabDatas.Count; i++)
		{
			PrefabData prefabData = assetObject.prefabDatas.get_Item(i);
			if (!string.IsNullOrEmpty(prefabData.prefabHash))
			{
				m_PrefabDataDict.set_Item(prefabData.prefabHash, prefabData);
			}
		}
		return true;
	}

	public bool TryGet(string prefabHash, out PrefabData prefabData)
	{
		EnsureInitialized();
		if (!m_Initialized)
		{
			sLog.Error("BakeLoader failed to initialize");
			prefabData = null;
			return false;
		}
		return m_PrefabDataDict.TryGetValue(prefabHash, out prefabData);
	}

	public BakeLodAssetHandles RequestLod(int archetypeId, string prefabHash, int lodLevel)
	{
		EnsureInitialized();
		if (!m_PrefabDataDict.TryGetValue(prefabHash, out var value))
		{
			sLog.Error("[RequestLod] '{0}' prefabData not found", prefabHash);
			return null;
		}
		if (lodLevel < 0 || lodLevel >= value.lodDatas.Length)
		{
			sLog.Error("[RequestLod] lodLevel {0} out of range for {1} {2}", lodLevel, prefabHash, value.prefabName);
			return null;
		}
		for (int i = 0; i < m_PendingTasks.Count; i++)
		{
			if (m_PendingTasks.get_Item(i).ArchetypeId == archetypeId && m_PendingTasks.get_Item(i).LodLevel == lodLevel)
			{
				return m_PendingTasks.get_Item(i);
			}
		}
		LodData lodData = value.lodDatas[lodLevel];
		int num = lodData.renderers.Length;
		BakeLodAssetHandles bakeLodAssetHandles = new BakeLodAssetHandles
		{
			ArchetypeId = archetypeId,
			PrefabHash = prefabHash,
			LodLevel = lodLevel,
			MeshHandles = new BakeAssetHandle[num],
			MatHandles = new BakeAssetHandle[num][],
			Loading = true,
			InUse = false,
			lastUsedTime = Time.unscaledTime
		};
		for (int j = 0; j < num; j++)
		{
			RendererData rendererData = lodData.renderers[j];
			if (!string.IsNullOrEmpty(rendererData.meshPath))
			{
				string meshPath = rendererData.meshPath;
				if (!m_AssetHandleDict.TryGetValue(meshPath, out var value2))
				{
					AssetHandle handle = AzurAssets.LoadAssetAsync<Mesh>(meshPath, LoadPriority.Mid);
					value2 = new BakeAssetHandle(meshPath, handle);
					m_AssetHandleDict.set_Item(meshPath, value2);
				}
				bakeLodAssetHandles.MeshHandles[j] = value2;
				value2.IncRef();
			}
			else
			{
				sLog.Error("[RequestLod] {0} {1}, lod {2} renderer {3} mesh name is null or empty", prefabHash, value.prefabName, lodLevel, j);
			}
			if (rendererData.matPaths == null || rendererData.matPaths.Length == 0)
			{
				sLog.Error("[RequestLod] {0} {1} lod {2} renderer {3} mats is null or empty", prefabHash, value.prefabName, lodLevel, j);
				continue;
			}
			int num2 = rendererData.matPaths.Length;
			bakeLodAssetHandles.MatHandles[j] = new BakeAssetHandle[num2];
			for (int k = 0; k < num2; k++)
			{
				if (!string.IsNullOrEmpty(rendererData.matPaths[k]))
				{
					string text = rendererData.matPaths[k];
					if (!m_AssetHandleDict.TryGetValue(text, out var value3))
					{
						AssetHandle handle2 = AzurAssets.LoadAssetAsync<Material>(text, LoadPriority.Mid);
						value3 = new BakeAssetHandle(text, handle2);
						m_AssetHandleDict.set_Item(text, value3);
					}
					bakeLodAssetHandles.MatHandles[j][k] = value3;
					value3.IncRef();
				}
				else
				{
					sLog.Error("[RequestLod] {0} lod {1} renderer {2} mat {3} name is null or empty", prefabHash + " " + value.prefabName, lodLevel, j, k);
				}
			}
		}
		m_PendingTasks.Add(bakeLodAssetHandles);
		sLog.Info("[RequestLod] Queued async load for {0} {1} LOD {2} ({3} renderers)", prefabHash, value.prefabName, lodLevel, num);
		return bakeLodAssetHandles;
	}

	public void Update()
	{
		if (!m_Initialized || m_PendingTasks.Count == 0)
		{
			return;
		}
		float unscaledTime = Time.unscaledTime;
		for (int num = m_PendingTasks.Count - 1; num >= 0; num--)
		{
			BakeLodAssetHandles bakeLodAssetHandles = m_PendingTasks.get_Item(num);
			if (CheckAllReady(bakeLodAssetHandles))
			{
				int num2 = bakeLodAssetHandles.MeshHandles.Length;
				Mesh[] array = new Mesh[num2];
				Material[][] array2 = new Material[num2][];
				bool flag = true;
				for (int i = 0; i < num2; i++)
				{
					if (bakeLodAssetHandles.MeshHandles[i] != null && bakeLodAssetHandles.MeshHandles[i].IsValid)
					{
						array[i] = bakeLodAssetHandles.MeshHandles[i].Handle.GetAssetObject<Mesh>();
					}
					if (array[i] == null)
					{
						flag = false;
						sLog.Error("Update : Load Mesh Failed, {0} Lod {1} Renderer {2}", bakeLodAssetHandles.PrefabHash, bakeLodAssetHandles.LodLevel, i);
					}
					int num3 = bakeLodAssetHandles.MatHandles[i].Length;
					array2[i] = new Material[num3];
					for (int j = 0; j < num3; j++)
					{
						if (bakeLodAssetHandles.MatHandles[i][j] != null && bakeLodAssetHandles.MatHandles[i][j].IsValid)
						{
							array2[i][j] = bakeLodAssetHandles.MatHandles[i][j].Handle.GetAssetObject<Material>();
						}
						if (array2[i][j] == null)
						{
							flag = false;
							sLog.Error("Update : Load Material Failed, {0} Lod {1} Renderer {2} slot {3}", bakeLodAssetHandles.PrefabHash, bakeLodAssetHandles.LodLevel, i, j);
						}
					}
				}
				sLog.Info("[Update] LOD {0} loaded for archetypeId={1}, prefabHash={2}, allSuccess={3}", bakeLodAssetHandles.LodLevel, bakeLodAssetHandles.ArchetypeId, bakeLodAssetHandles.PrefabHash, flag);
				bakeLodAssetHandles.Loading = false;
				bakeLodAssetHandles.lastUsedTime = unscaledTime;
				m_OnComplete?.Invoke(bakeLodAssetHandles.ArchetypeId, bakeLodAssetHandles.LodLevel, array, array2, flag);
				m_PendingTasks.RemoveAt(num);
			}
		}
	}

	private static bool CheckAllReady(BakeLodAssetHandles handles)
	{
		for (int i = 0; i < handles.MeshHandles.Length; i++)
		{
			AssetHandle handle = handles.MeshHandles[i].Handle;
			if (handle != null && handle.IsValid && handle.Status == EOperationStatus.Processing)
			{
				return false;
			}
			for (int j = 0; j < handles.MatHandles[i].Length; j++)
			{
				AssetHandle handle2 = handles.MatHandles[i][j].Handle;
				if (handle2 != null && handle2.IsValid && handle2.Status == EOperationStatus.Processing)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void TryRelease(BakeAssetHandle handle)
	{
		if (handle != null)
		{
			handle.DecRef();
			if (handle.RefCount <= 0)
			{
				handle.Dispose();
				sLog.Info("TryRelease : Release {0}", handle.Location);
				m_AssetHandleDict.Remove(handle.Location);
			}
			else
			{
				sLog.Info("TryRelease : Hold {0} RefCount {1}", handle.Location, handle.RefCount);
			}
		}
	}

	public void Release(BakeLodAssetHandles handle)
	{
		if (handle == null)
		{
			return;
		}
		for (int i = 0; i < handle.MeshHandles.Length; i++)
		{
			TryRelease(handle.MeshHandles[i]);
			if (handle.MatHandles[i] != null)
			{
				for (int j = 0; j < handle.MatHandles[i].Length; j++)
				{
					TryRelease(handle.MatHandles[i][j]);
				}
			}
		}
	}

	public void Clear()
	{
		m_PendingTasks.Clear();
		foreach (BakeAssetHandle value in m_AssetHandleDict.Values)
		{
			if (value != null && value.IsValid)
			{
				value.Dispose();
			}
		}
		m_AssetHandleDict.Clear();
	}

	public void Dispose()
	{
		Clear();
		if (m_CommonDataHandle != null && m_CommonDataHandle.IsValid)
		{
			m_CommonDataHandle.Release();
			m_CommonDataHandle = null;
		}
		if (m_PlatformDataHandle != null && m_PlatformDataHandle.IsValid)
		{
			m_PlatformDataHandle.Release();
			m_PlatformDataHandle = null;
		}
		m_PrefabDataDict?.Clear();
		m_PrefabDataDict = null;
		sLog.Info("BakeLoader disposed");
	}
}
