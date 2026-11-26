using System;
using System.Collections.Generic;
using System.Diagnostics;
using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class SceneBlock
{
	private struct LevelPrefabRequest
	{
		public string level;

		public VString path;
	}

	public HashSet<int> blockMeshes = new HashSet<int>();

	public Dictionary<string, HashSet<int>> level2BlockMeshes = new Dictionary<string, HashSet<int>>();

	private int[] m_baseColliders;

	private Dictionary<string, int[]> m_levelColliders = new Dictionary<string, int[]>();

	private readonly HashSet<string> m_activeLevels = new HashSet<string>();

	private string m_sceneName;

	private string m_platformName;

	private int m_version;

	private bool m_isLowLod;

	private int m_blockID;

	private bool m_allLoaded;

	private bool m_streamLoaded;

	private bool m_levelStreamLoaded;

	private ColliderStreaming m_colliderStreaming;

	private Collider m_obstacleColliderObject;

	private int m_loadedIndex;

	private int m_loadingIndex;

	private int m_loadCursor;

	private int m_loadLevelCursor;

	private Action OneColliderLoadFinishCallBack;

	private Stopwatch m_watch;

	private readonly HashSet<VString> m_basePrefabPaths = new HashSet<VString>();

	private readonly HashSet<VString> m_loadedBasePrefabPaths = new HashSet<VString>();

	private readonly Dictionary<string, HashSet<VString>> m_levelPrefabPaths = new Dictionary<string, HashSet<VString>>();

	private readonly Dictionary<string, HashSet<VString>> m_loadedLevelPrefabPaths = new Dictionary<string, HashSet<VString>>();

	private readonly Queue<VString> m_pendingBasePrefabs = new Queue<VString>();

	private readonly Queue<LevelPrefabRequest> m_pendingLevelPrefabs = new Queue<LevelPrefabRequest>();

	private readonly HashSet<VString> m_requestedBasePrefabs = new HashSet<VString>();

	private readonly Dictionary<VString, string> m_requestedLevelPrefabs = new Dictionary<VString, string>();

	private readonly List<string> m_removedLevels = new List<string>();

	private readonly List<string> m_addedLevels = new List<string>();

	private Action<InstantiateHandle> m_onBasePrefabLoadFinish;

	private Action<InstantiateHandle> m_onLevelPrefabLoadFinish;

	private WorldSceneColliderRuntimeData m_worldSceneColliderRuntimeData;

	private string FirstActiveLevel
	{
		get
		{
			using (HashSet<string>.Enumerator enumerator = m_activeLevels.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return string.Empty;
		}
	}

	public int blockID => m_blockID;

	public bool allLoaded => m_allLoaded;

	public Collider ObstacleColliderObject => m_obstacleColliderObject;

	public int LoadedCount => m_loadedIndex;

	public int LoadingCount => m_loadingIndex;

	public void Init(string sceneName, int sceneBlockID, string platformName, HashSet<string> levelIds, bool isLowLod, ColliderStreaming colliderStreaming, WorldSceneColliderRuntimeData worldSceneColliderRuntimeData)
	{
		m_sceneName = sceneName;
		m_platformName = platformName;
		m_blockID = sceneBlockID;
		m_activeLevels.Clear();
		if (levelIds != null)
		{
			foreach (string levelId in levelIds)
			{
				m_activeLevels.Add(levelId);
			}
		}
		m_streamLoaded = false;
		m_allLoaded = false;
		m_isLowLod = isLowLod;
		m_levelStreamLoaded = false;
		m_colliderStreaming = colliderStreaming;
		m_loadedIndex = 0;
		m_loadingIndex = 0;
		m_basePrefabPaths.Clear();
		m_loadedBasePrefabPaths.Clear();
		m_levelPrefabPaths.Clear();
		m_loadedLevelPrefabPaths.Clear();
		m_pendingBasePrefabs.Clear();
		m_pendingLevelPrefabs.Clear();
		m_requestedBasePrefabs.Clear();
		m_requestedLevelPrefabs.Clear();
		m_watch = Stopwatch.StartNew();
		m_worldSceneColliderRuntimeData = worldSceneColliderRuntimeData;
		OneColliderLoadFinishCallBack = OneColliderLoadFinish;
		m_onBasePrefabLoadFinish = OnBasePrefabLoadFinish;
		m_onLevelPrefabLoadFinish = OnLevelPrefabLoadFinish;
		InitObstacleCollider();
		PreparePendingLoads();
	}

	private void InitObstacleCollider()
	{
		int num = (ColliderStreaming.UseColliderPrefab ? m_worldSceneColliderRuntimeData.blockSize : m_colliderStreaming.ConfigData2.BlockSize);
		Vector3 sceneBlockCenter = ColliderCoordinateSystem.GetSceneBlockCenter(m_blockID, num);
		m_obstacleColliderObject = (ColliderStreaming.UseColliderPrefab ? m_colliderStreaming.ColliderLoader2.GetObstacleColliderObject() : m_colliderStreaming.ColliderLoader.GetObstacleColliderObject());
		m_obstacleColliderObject.transform.position = sceneBlockCenter;
		m_obstacleColliderObject.transform.localScale = Vector3.one;
		if (m_obstacleColliderObject is BoxCollider boxCollider)
		{
			boxCollider.size = new Vector3((float)num + 2f, 8000f, (float)num + 2f);
		}
		m_obstacleColliderObject.enabled = true;
	}

	public void Release()
	{
		if (ColliderStreaming.UseColliderPrefab)
		{
			foreach (VString requestedBasePrefab in m_requestedBasePrefabs)
			{
				m_colliderStreaming.ColliderLoader2.ReleaseColliderPrefab(requestedBasePrefab, m_onBasePrefabLoadFinish);
			}
			m_requestedBasePrefabs.Clear();
			ReleaseLevelPrefab();
		}
		if (!ColliderStreaming.UseColliderPrefab)
		{
			foreach (int blockMesh in blockMeshes)
			{
				m_colliderStreaming.ColliderLoader.RemoveColliderCallBack(blockMesh, OneColliderLoadFinishCallBack);
			}
		}
		if (m_obstacleColliderObject != null)
		{
			if (ColliderStreaming.UseColliderPrefab)
			{
				m_colliderStreaming.ColliderLoader2.ReturnObstacleColliderObject(m_obstacleColliderObject);
			}
			else
			{
				m_colliderStreaming.ColliderLoader.ReturnObstacleColliderObject(m_obstacleColliderObject);
			}
			m_obstacleColliderObject = null;
		}
		if (!ColliderStreaming.UseColliderPrefab)
		{
			foreach (KeyValuePair<string, HashSet<int>> level2BlockMesh in level2BlockMeshes)
			{
				foreach (int item in level2BlockMesh.Value)
				{
					m_colliderStreaming.ColliderLoader.RemoveColliderCallBack(item, OneColliderLoadFinishCallBack, immediateRelease: true);
				}
			}
		}
		level2BlockMeshes.Clear();
		blockMeshes.Clear();
		level2BlockMeshes.Clear();
		m_streamLoaded = false;
		m_allLoaded = false;
		m_levelStreamLoaded = false;
		m_platformName = string.Empty;
		m_sceneName = string.Empty;
		m_version++;
		m_blockID = -1;
		m_activeLevels.Clear();
		m_isLowLod = false;
		m_colliderStreaming = null;
		m_loadedIndex = 0;
		m_loadingIndex = 0;
		m_basePrefabPaths.Clear();
		m_loadedBasePrefabPaths.Clear();
		m_levelPrefabPaths.Clear();
		m_loadedLevelPrefabPaths.Clear();
		m_pendingBasePrefabs.Clear();
		m_pendingLevelPrefabs.Clear();
		m_requestedBasePrefabs.Clear();
		m_requestedLevelPrefabs.Clear();
		m_watch = null;
	}

	private void PreparePendingLoads()
	{
		if (ColliderStreaming.UseColliderPrefab)
		{
			ReadOnlySpan<VString> blockPrefabPathList = m_worldSceneColliderRuntimeData.GetBlockPrefabPathList(blockID);
			m_basePrefabPaths.Clear();
			m_loadedBasePrefabPaths.Clear();
			m_pendingBasePrefabs.Clear();
			if (blockPrefabPathList.Length > 0)
			{
				for (int i = 0; i < blockPrefabPathList.Length; i++)
				{
					m_basePrefabPaths.Add(blockPrefabPathList.get_Item(i));
					m_pendingBasePrefabs.Enqueue(blockPrefabPathList.get_Item(i));
				}
			}
			m_levelPrefabPaths.Clear();
			m_loadedLevelPrefabPaths.Clear();
			m_pendingLevelPrefabs.Clear();
			foreach (string activeLevel in m_activeLevels)
			{
				FillLevelPrefabPaths(activeLevel);
			}
			foreach (KeyValuePair<string, HashSet<VString>> levelPrefabPath in m_levelPrefabPaths)
			{
				foreach (VString item in levelPrefabPath.Value)
				{
					m_pendingLevelPrefabs.Enqueue(new LevelPrefabRequest
					{
						level = levelPrefabPath.Key,
						path = item
					});
				}
			}
			CheckPrefabAllLoaded();
		}
		else if (m_colliderStreaming.ColliderBlockStorage != null)
		{
			StartLoadDefaultCollider();
			StartLoadLevelCollider();
		}
	}

	private void StartLoadDefaultCollider()
	{
		if (m_colliderStreaming.ConfigData2 != null && m_colliderStreaming.ColliderBlockStorage != null)
		{
			ReadOnlySpan<int> blockBaseColliders = m_colliderStreaming.ColliderBlockStorage.GetBlockBaseColliders(m_blockID);
			if (blockBaseColliders.Length > 0)
			{
				m_baseColliders = new int[blockBaseColliders.Length];
				blockBaseColliders.CopyTo(m_baseColliders);
				m_loadingIndex += m_baseColliders.Length;
			}
		}
	}

	private void LoadDefaultCollider(int colliderID)
	{
		blockMeshes.Add(colliderID);
		m_colliderStreaming.ColliderLoader.LoadCollider(colliderID, m_colliderStreaming.ConfigData2, OneColliderLoadFinishCallBack);
	}

	private void LoadLevelCollider(int colliderID, string levelName)
	{
		if (!level2BlockMeshes.TryGetValue(levelName, out var value))
		{
			value = new HashSet<int>();
			level2BlockMeshes.Add(levelName, value);
		}
		value.Add(colliderID);
		m_colliderStreaming.ColliderLoader.LoadCollider(colliderID, m_colliderStreaming.ConfigData2, OneColliderLoadFinishCallBack);
	}

	private void StartLoadLevelCollider()
	{
		if (m_colliderStreaming.ConfigData2 == null || m_colliderStreaming.ColliderBlockStorage == null)
		{
			return;
		}
		string firstActiveLevel = FirstActiveLevel;
		ReadOnlySpan<int> blockLayerColliders = m_colliderStreaming.ColliderBlockStorage.GetBlockLayerColliders(m_blockID, firstActiveLevel);
		if (blockLayerColliders.Length > 0)
		{
			if (!m_levelColliders.TryGetValue(firstActiveLevel, out var value))
			{
				value = new int[blockLayerColliders.Length];
				blockLayerColliders.CopyTo(value);
				m_levelColliders.Add(firstActiveLevel, value);
			}
			m_loadingIndex += blockLayerColliders.Length;
		}
	}

	private void FillLevelPrefabPaths(string levelName)
	{
		if (string.IsNullOrEmpty(levelName))
		{
			return;
		}
		ReadOnlySpan<VString> blockLayerPrefabPathList = m_worldSceneColliderRuntimeData.GetBlockLayerPrefabPathList(blockID, levelName.ToVString());
		if (blockLayerPrefabPathList.Length > 0)
		{
			HashSet<VString> hashSet = new HashSet<VString>();
			for (int i = 0; i < blockLayerPrefabPathList.Length; i++)
			{
				hashSet.Add(blockLayerPrefabPathList.get_Item(i));
			}
			m_levelPrefabPaths.set_Item(levelName, hashSet);
			m_loadedLevelPrefabPaths.set_Item(levelName, new HashSet<VString>());
		}
		else
		{
			m_levelPrefabPaths.Remove(levelName);
			m_loadedLevelPrefabPaths.Remove(levelName);
		}
	}

	private void ReleaseLevelPrefab()
	{
		foreach (VString key in m_requestedLevelPrefabs.Keys)
		{
			m_colliderStreaming.ColliderLoader2.ReleaseColliderPrefab(key, m_onLevelPrefabLoadFinish);
		}
		m_requestedLevelPrefabs.Clear();
		m_levelPrefabPaths.Clear();
		m_loadedLevelPrefabPaths.Clear();
	}

	private void ReleaseOneLevelPrefabs(string levelName)
	{
		if (m_levelPrefabPaths.TryGetValue(levelName, out var value))
		{
			foreach (VString item in value)
			{
				if (m_requestedLevelPrefabs.Remove(item))
				{
					m_colliderStreaming.ColliderLoader2.ReleaseColliderPrefab(item, m_onLevelPrefabLoadFinish);
				}
			}
			m_levelPrefabPaths.Remove(levelName);
		}
		m_loadedLevelPrefabPaths.Remove(levelName);
	}

	public int GetReminderColliderNum()
	{
		if (ColliderStreaming.UseColliderPrefab)
		{
			int num = 0;
			foreach (KeyValuePair<string, HashSet<VString>> levelPrefabPath in m_levelPrefabPaths)
			{
				num += levelPrefabPath.Value.Count;
			}
			int num2 = 0;
			foreach (KeyValuePair<string, HashSet<VString>> loadedLevelPrefabPath in m_loadedLevelPrefabPaths)
			{
				num2 += loadedLevelPrefabPath.Value.Count;
			}
			return m_basePrefabPaths.Count - m_loadedBasePrefabPaths.Count + (num - num2);
		}
		return m_loadingIndex - m_loadedIndex;
	}

	private void OneColliderLoadFinish()
	{
		m_loadedIndex++;
		if (m_loadedIndex == m_loadingIndex)
		{
			CloseObstacleColliderObject();
			m_allLoaded = true;
		}
	}

	private void OnBasePrefabLoadFinish(InstantiateHandle handle)
	{
		if (handle.Status == EOperationStatus.Succeed)
		{
			VString vString = handle.assetHandle.GetAssetInfo().VString;
			if (m_basePrefabPaths.Contains(vString))
			{
				m_loadedBasePrefabPaths.Add(vString);
				CheckPrefabAllLoaded();
			}
		}
	}

	private void OnLevelPrefabLoadFinish(InstantiateHandle handle)
	{
		if (handle.Status == EOperationStatus.Succeed)
		{
			VString vString = handle.assetHandle.GetAssetInfo().VString;
			if (m_requestedLevelPrefabs.TryGetValue(vString, out var value) && m_loadedLevelPrefabPaths.TryGetValue(value, out var value2))
			{
				value2.Add(vString);
			}
			CheckPrefabAllLoaded();
		}
	}

	private void CheckPrefabAllLoaded()
	{
		if (m_loadedBasePrefabPaths.Count < m_basePrefabPaths.Count)
		{
			return;
		}
		foreach (KeyValuePair<string, HashSet<VString>> levelPrefabPath in m_levelPrefabPaths)
		{
			if (!m_loadedLevelPrefabPaths.TryGetValue(levelPrefabPath.Key, out var value) || value.Count < levelPrefabPath.Value.Count)
			{
				return;
			}
		}
		CloseObstacleColliderObject();
		m_allLoaded = true;
	}

	public void CloseObstacleColliderObject()
	{
		if (m_obstacleColliderObject != null)
		{
			if (ColliderStreaming.UseColliderPrefab)
			{
				m_colliderStreaming.ColliderLoader2.ReturnObstacleColliderObject(m_obstacleColliderObject);
			}
			else
			{
				m_colliderStreaming.ColliderLoader.ReturnObstacleColliderObject(m_obstacleColliderObject);
			}
			m_obstacleColliderObject = null;
		}
	}

	public void SetLevels(HashSet<string> targetLevels)
	{
		m_removedLevels.Clear();
		foreach (string activeLevel in m_activeLevels)
		{
			if (targetLevels == null || !targetLevels.Contains(activeLevel))
			{
				m_removedLevels.Add(activeLevel);
			}
		}
		m_addedLevels.Clear();
		if (targetLevels != null)
		{
			foreach (string targetLevel in targetLevels)
			{
				if (!m_activeLevels.Contains(targetLevel))
				{
					m_addedLevels.Add(targetLevel);
				}
			}
		}
		if (m_removedLevels.Count == 0 && m_addedLevels.Count == 0)
		{
			return;
		}
		if (ColliderStreaming.UseColliderPrefab)
		{
			foreach (string removedLevel in m_removedLevels)
			{
				ReleaseOneLevelPrefabs(removedLevel);
			}
			m_activeLevels.Clear();
			if (targetLevels != null)
			{
				foreach (string targetLevel2 in targetLevels)
				{
					m_activeLevels.Add(targetLevel2);
				}
			}
			if (m_addedLevels.Count > 0)
			{
				m_allLoaded = false;
				foreach (string addedLevel in m_addedLevels)
				{
					FillLevelPrefabPaths(addedLevel);
					if (!m_levelPrefabPaths.TryGetValue(addedLevel, out var value))
					{
						continue;
					}
					foreach (VString item in value)
					{
						m_pendingLevelPrefabs.Enqueue(new LevelPrefabRequest
						{
							level = addedLevel,
							path = item
						});
					}
				}
			}
			CheckPrefabAllLoaded();
		}
		else
		{
			string firstActiveLevel = FirstActiveLevel;
			m_activeLevels.Clear();
			if (targetLevels != null)
			{
				foreach (string targetLevel3 in targetLevels)
				{
					m_activeLevels.Add(targetLevel3);
				}
			}
			string firstActiveLevel2 = FirstActiveLevel;
			if (!string.Equals(firstActiveLevel, firstActiveLevel2))
			{
				ReleaseOneLevelAsset(firstActiveLevel);
				m_loadLevelCursor = 0;
				int loadingIndex = m_loadingIndex;
				StartLoadLevelCollider();
				if (m_loadingIndex > loadingIndex)
				{
					m_allLoaded = false;
				}
			}
		}
		m_removedLevels.Clear();
		m_addedLevels.Clear();
	}

	private void ReleaseOneLevelAsset(string oldLevel)
	{
		m_levelColliders.Clear();
		if (!level2BlockMeshes.TryGetValue(oldLevel, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			m_colliderStreaming.ColliderLoader.RemoveColliderCallBack(item, OneColliderLoadFinishCallBack, immediateRelease: true);
		}
		value.Clear();
		level2BlockMeshes.Remove(oldLevel);
	}

	public void RefreshLodMesh(bool isLowLod, ColliderConfigData2SOData colliderConfigData)
	{
		if (ColliderStreaming.UseColliderPrefab)
		{
			return;
		}
		m_isLowLod = isLowLod;
		foreach (int blockMesh in blockMeshes)
		{
			EColliderType colliderType = colliderConfigData.GetColliderInfo(blockMesh).colliderType;
			if (colliderType == EColliderType.Mesh)
			{
				int colliderLodMeshCount = colliderConfigData.GetColliderLodMeshCount(blockMesh);
				if (colliderLodMeshCount > 0)
				{
					int lodIndex = (m_isLowLod ? (colliderLodMeshCount - 1) : 0);
					int colliderLodMesh = colliderConfigData.GetColliderLodMesh(blockMesh, lodIndex);
					m_colliderStreaming.ColliderLoader.LoadLodMesh(blockMesh, colliderConfigData, colliderType, colliderLodMesh);
				}
			}
		}
	}

	public void Update()
	{
		if (m_watch != null)
		{
			long elapsedMilliseconds = m_watch.ElapsedMilliseconds;
			if (ColliderStreaming.UseColliderPrefab)
			{
				DispatchPendingPrefabs(elapsedMilliseconds);
			}
			else
			{
				DispatchPendingColliders(elapsedMilliseconds);
			}
		}
	}

	private void DispatchPendingPrefabs(long startTime)
	{
		while (m_pendingBasePrefabs.Count > 0)
		{
			VString vString = m_pendingBasePrefabs.Dequeue();
			if (m_basePrefabPaths.Contains(vString) && m_requestedBasePrefabs.Add(vString))
			{
				m_colliderStreaming.ColliderLoader2.LoadColliderPrefab(vString, m_onBasePrefabLoadFinish);
				if (!Macro.isForceSyncLoadAsset && m_watch.ElapsedMilliseconds - startTime >= ColliderStreaming.SceneBlockUpdateMaxTime)
				{
					return;
				}
			}
		}
		while (m_pendingLevelPrefabs.Count > 0)
		{
			LevelPrefabRequest levelPrefabRequest = m_pendingLevelPrefabs.Dequeue();
			if (m_levelPrefabPaths.TryGetValue(levelPrefabRequest.level, out var value) && value.Contains(levelPrefabRequest.path) && !m_requestedLevelPrefabs.ContainsKey(levelPrefabRequest.path))
			{
				m_requestedLevelPrefabs.set_Item(levelPrefabRequest.path, levelPrefabRequest.level);
				m_colliderStreaming.ColliderLoader2.LoadColliderPrefab(levelPrefabRequest.path, m_onLevelPrefabLoadFinish);
				if (!Macro.isForceSyncLoadAsset && m_watch.ElapsedMilliseconds - startTime >= ColliderStreaming.SceneBlockUpdateMaxTime)
				{
					break;
				}
			}
		}
	}

	private void DispatchPendingColliders(long startTime)
	{
		if (m_baseColliders == null)
		{
			return;
		}
		while (m_loadCursor < m_baseColliders.Length)
		{
			int colliderID = m_baseColliders[m_loadCursor];
			LoadDefaultCollider(colliderID);
			m_loadCursor++;
			if (!Macro.isForceSyncLoadAsset && m_watch.ElapsedMilliseconds - startTime >= ColliderStreaming.SceneBlockUpdateMaxTime)
			{
				break;
			}
		}
		string firstActiveLevel = FirstActiveLevel;
		if (string.IsNullOrEmpty(firstActiveLevel) || !m_levelColliders.TryGetValue(firstActiveLevel, out var value))
		{
			return;
		}
		while (m_loadLevelCursor < value.Length)
		{
			int colliderID2 = value[m_loadLevelCursor];
			LoadLevelCollider(colliderID2, firstActiveLevel);
			m_loadLevelCursor++;
			if (!Macro.isForceSyncLoadAsset && m_watch.ElapsedMilliseconds - startTime >= ColliderStreaming.SceneBlockUpdateMaxTime)
			{
				break;
			}
		}
	}

	public int GetLoadingCount()
	{
		if (!ColliderStreaming.UseColliderPrefab)
		{
			return m_loadingIndex;
		}
		int num = 0;
		foreach (KeyValuePair<string, HashSet<VString>> levelPrefabPath in m_levelPrefabPaths)
		{
			num += levelPrefabPath.Value.Count;
		}
		return m_basePrefabPaths.Count + num;
	}

	public int GetLoadedCount()
	{
		if (!ColliderStreaming.UseColliderPrefab)
		{
			return m_loadedIndex;
		}
		int num = 0;
		foreach (KeyValuePair<string, HashSet<VString>> loadedLevelPrefabPath in m_loadedLevelPrefabPaths)
		{
			num += loadedLevelPrefabPath.Value.Count;
		}
		return m_loadedBasePrefabPaths.Count + num;
	}
}
