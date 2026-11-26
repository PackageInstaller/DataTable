using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Service.Map;

public class LocalMap
{
	private Dictionary<EWorldObjectType, List<int>> m_TypeObjects;

	private HashSet<int> m_SceneCreateObjects;

	private HashSet<int> m_ScenePreloadObjects;

	private Dictionary<int, bool> m_ClientVisibleOverride;

	private Dictionary<int, bool> m_DefaultCompleteCache;

	private int m_CacheMapId;

	public void Create()
	{
		m_TypeObjects = new Dictionary<EWorldObjectType, List<int>>();
		m_ClientVisibleOverride = new Dictionary<int, bool>();
		m_SceneCreateObjects = new HashSet<int>();
		m_ScenePreloadObjects = new HashSet<int>();
		m_DefaultCompleteCache = new Dictionary<int, bool>(2048);
		m_CacheMapId = -1;
	}

	public void Dispose()
	{
		m_TypeObjects = null;
		m_ClientVisibleOverride = null;
		m_SceneCreateObjects = null;
		m_ScenePreloadObjects = null;
		m_DefaultCompleteCache = null;
		m_CacheMapId = -1;
	}

	public void InitWorldMapData()
	{
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(AzurWorld.Instance.CurWorldId);
		if (worldMapsByCityId == null)
		{
			return;
		}
		bool flag = !AzurWorld.service.map.IsOwningMultiPlayerMode() && AzurWorld.Instance.IsWorldmapObjectNeedSync;
		int curWorldId = AzurWorld.Instance.CurWorldId;
		for (int i = 0; i < worldMapsByCityId.Count; i++)
		{
			int num = worldMapsByCityId.get_Item(i);
			TDWorldmap data = TDWorldmapTable.GetData(num, curWorldId);
			if (data == null)
			{
				MJLog.LogError("[InitWorldMapData]地图{0}中，{1}对象没有配置WorldMap数据", curWorldId, num);
				continue;
			}
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2 != null)
			{
				if (!m_TypeObjects.TryGetValue((EWorldObjectType)data2.objectType, out var value))
				{
					value = new List<int>();
					m_TypeObjects.Add((EWorldObjectType)data2.objectType, value);
				}
				value.Add(num);
				if ((data2.objectType != 50 && data2.objectType != 53 && data2.objectType != 51) || !flag)
				{
					m_SceneCreateObjects.Add(num);
				}
			}
		}
	}

	public void ClearWorldMapData()
	{
		m_TypeObjects.Clear();
		m_ClientVisibleOverride.Clear();
		m_SceneCreateObjects.Clear();
		m_ScenePreloadObjects.Clear();
		m_DefaultCompleteCache.Clear();
		m_CacheMapId = -1;
	}

	private void EnsureCacheForCurrentMap()
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (m_CacheMapId != curWorldId)
		{
			m_CacheMapId = curWorldId;
			m_DefaultCompleteCache.Clear();
		}
	}

	public void MarkObjectActiveState(int objId, bool isActive)
	{
		m_ClientVisibleOverride.set_Item(objId, isActive);
	}

	public void AddObjectPreload(int objId)
	{
		m_ScenePreloadObjects.Add(objId);
	}

	public void RemoveObjectPreload(int objId)
	{
		m_ScenePreloadObjects.Remove(objId);
	}

	public bool IsPreloadObject(int objId)
	{
		return m_ScenePreloadObjects.Contains(objId);
	}

	public bool IsObjectActive(int objId)
	{
		if (TDWorldmapTable.IsDynamicObject(objId))
		{
			return true;
		}
		if (m_ClientVisibleOverride.TryGetValue(objId, out var value))
		{
			return value;
		}
		if (!AzurWorld.service.map.IsOwningMultiPlayerMode() && AzurWorld.service.map.HaveServerData(objId) && AzurWorld.Instance.IsWorldmapObjectNeedSync)
		{
			return true;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TDWorldmap data = TDWorldmapTable.GetData(objId, curWorldId);
		if (data == null)
		{
			if (objId != 0 && !PlayableUnitHelper.IsServerPlayableEnemyGroup(objId))
			{
				MJLog.LogError("{0}: 地图{1}中，{2}对象没有配置WorldMap数据", "[WORLD MAP]", curWorldId, objId);
			}
			return true;
		}
		return !data.referObject;
	}

	public bool IsObjectDefaultComplete(int objId)
	{
		EnsureCacheForCurrentMap();
		if (m_DefaultCompleteCache.TryGetValue(objId, out var value))
		{
			return value;
		}
		if (TDWorldmapTable.IsDynamicObject(objId))
		{
			m_DefaultCompleteCache.set_Item(objId, false);
			return false;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		TDWorldmap data = TDWorldmapTable.GetData(objId, curWorldId);
		if (data == null)
		{
			return false;
		}
		bool initialComplete = data.InitialComplete;
		m_DefaultCompleteCache.set_Item(objId, initialComplete);
		return initialComplete;
	}

	public bool IsObjNeedCreate(int objId)
	{
		if (!m_SceneCreateObjects.Contains(objId))
		{
			return m_ScenePreloadObjects.Contains(objId);
		}
		return true;
	}

	public List<int> GetObjectsIdByType(EWorldObjectType objectType)
	{
		if (m_TypeObjects.TryGetValue(objectType, out var value))
		{
			return value;
		}
		return null;
	}

	public List<int> GetObjectsByFilterMarkType(int sceneId, int markType)
	{
		HashSet<int> objectTypesByMarkType = TDPlayableTrackTable.GetObjectTypesByMarkType(markType);
		if (objectTypesByMarkType == null || objectTypesByMarkType.Count == 0)
		{
			return new List<int>();
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in objectTypesByMarkType)
		{
			List<int> objectsIdByType = GetObjectsIdByType((EWorldObjectType)item);
			if (objectsIdByType == null)
			{
				continue;
			}
			foreach (int item2 in objectsIdByType)
			{
				hashSet.Add(item2);
			}
		}
		return new List<int>(hashSet);
	}
}
