using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldAbility.Ecology;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class FindFilter
{
	private int m_EcologyId;

	private int m_ConfigID;

	private Action<List<int>> m_EntityCallback;

	private Action<List<Vector3>> m_MovePosCallback;

	private Action<List<Vector3>> m_MoveRotCallback;

	private Action<List<Vector3>> m_AllMovePosCallback;

	private Action<List<Vector3>> m_AllMoveRotCallback;

	private Action<int, bool> m_FinishCallback;

	private float m_IntervalTime;

	private float m_TimeOut;

	private int m_Index;

	private int m_MinCount;

	private int m_MaxCount;

	private List<Vector3> m_MovePosList;

	private List<Vector3> m_MoveRotList;

	private List<Vector3> m_AllMovePosList;

	private List<Vector3> m_AllMoveRotList;

	private List<int> m_FilterEntityList;

	private TDWorldRangeFilter m_Config;

	private float m_CurrentTime;

	private float m_RunningTime;

	private bool m_IsTimeOut;

	public int GetEcologyId => m_EcologyId;

	public bool Init()
	{
		m_MovePosList = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		m_MoveRotList = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		m_AllMovePosList = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		m_AllMoveRotList = AzurCollectionPool<List<Vector3>, Vector3>.Get();
		m_FilterEntityList = AzurCollectionPool<List<int>, int>.Get();
		return true;
	}

	public bool StartAction(IEcologyData data)
	{
		if (data is RangeFilterActionData rangeFilterActionData)
		{
			m_CurrentTime = 0f;
			m_RunningTime = 0f;
			m_MovePosList.Clear();
			m_MoveRotList.Clear();
			m_FilterEntityList.Clear();
			m_TimeOut = rangeFilterActionData.timeOut;
			m_EcologyId = rangeFilterActionData.GetEcologyId();
			m_ConfigID = rangeFilterActionData.configId;
			m_IntervalTime = rangeFilterActionData.intervalTime;
			m_EntityCallback = rangeFilterActionData.entityCallback;
			m_MovePosCallback = rangeFilterActionData.movePosCallback;
			m_MoveRotCallback = rangeFilterActionData.moveRotCallback;
			m_FinishCallback = rangeFilterActionData.finishCallback;
			m_AllMovePosCallback = rangeFilterActionData.allMovePosCallback;
			m_AllMoveRotCallback = rangeFilterActionData.allMoveRotCallback;
			m_Index = rangeFilterActionData.index;
			m_MinCount = rangeFilterActionData.minCount;
			m_MaxCount = rangeFilterActionData.maxCount;
			LoadConfig(m_ConfigID);
			GetAllFilter();
			EntityManager.AddEntityOnRemoveHandler(OnEntityRemove);
		}
		return true;
	}

	private void LoadConfig(int configID)
	{
		m_Config = TDBaseTable<TDWorldRangeFilterTable, TDWorldRangeFilter, int>.GetData(configID);
	}

	private bool GetAllFilter()
	{
		if (m_Config == null || m_Config.GetFilterTypeDict.Count == 0)
		{
			return false;
		}
		if (!m_Config.GetFilterTypeDict.TryGetValue(m_Index, out var _))
		{
			return false;
		}
		m_FilterEntityList.Clear();
		m_MovePosList.Clear();
		m_MoveRotList.Clear();
		m_AllMovePosList.Clear();
		m_AllMoveRotList.Clear();
		GetEntityToId(m_Index);
		if (m_MaxCount != 0 && m_MinCount != 0 && (m_FilterEntityList.Count < m_MinCount || m_FilterEntityList.Count > m_MaxCount))
		{
			return false;
		}
		GetMoveData(m_Index);
		m_EntityCallback?.Invoke(m_FilterEntityList);
		m_MovePosCallback?.Invoke(m_MovePosList);
		m_MoveRotCallback?.Invoke(m_MoveRotList);
		m_AllMovePosCallback?.Invoke(m_AllMovePosList);
		m_AllMoveRotCallback?.Invoke(m_AllMoveRotList);
		m_FinishCallback?.Invoke(m_EcologyId, m_IsTimeOut);
		return true;
	}

	private bool GetEntityToId(int id)
	{
		if (m_Config == null)
		{
			return false;
		}
		if (!m_Config.GetRangeDict.TryGetValue(id, out var value))
		{
			return false;
		}
		if (!m_Config.GetCenterPointDict.TryGetValue(id, out var value2))
		{
			return false;
		}
		List<EntityHandle> entityIds = AzurCollectionPool<List<EntityHandle>, EntityHandle>.Get();
		if (!GetRangesEntity(value2, value, ref entityIds))
		{
			return false;
		}
		if (!m_Config.GetFilterDataDict.TryGetValue(id, out var value3))
		{
			return false;
		}
		CheckFilterTypeToEntity(id, value3, entityIds);
		AzurCollectionPool<List<EntityHandle>, EntityHandle>.Release(entityIds);
		return true;
	}

	private bool GetMoveData(int id)
	{
		if (m_Config == null)
		{
			return false;
		}
		if (!m_Config.GetMovePointDict.TryGetValue(id, out var value))
		{
			return false;
		}
		if (!m_Config.GetCenterPointDict.TryGetValue(id, out var value2))
		{
			return false;
		}
		for (int i = 0; i < value.Count; i++)
		{
			m_AllMovePosList.Add(value2 + value.get_Item(i).pos);
			m_AllMoveRotList.Add(value.get_Item(i).rot);
		}
		for (int j = 0; j < m_FilterEntityList.Count && value.Count > j; j++)
		{
			m_MovePosList.Add(value2 + value.get_Item(j).pos);
			m_MoveRotList.Add(value.get_Item(j).rot);
		}
		return true;
	}

	private bool CheckFilterTypeGroup(MonsterEntity entity, RangeFilterTypeToEnemyGroup filterType)
	{
		EnemyGroupUnit belongGroup = entity.data.BelongGroup;
		return filterType.worldMapIdList.Contains(belongGroup.GroupID);
	}

	private bool CheckFilterTypeEnemy(MonsterEntity entity, RangeFilterTypeToEnemy filterType)
	{
		return filterType.enemyTypeList.Contains(entity.data.config.id);
	}

	private bool GetEnemyList(int id, List<EntityHandle> entityList, RangeFilterTypeToEnemy filterType)
	{
		if (entityList.Count == 0 || filterType == null)
		{
			return false;
		}
		for (int i = 0; i < entityList.Count; i++)
		{
			EntityHandle entityHandle = entityList.get_Item(i);
			if (entityHandle != null)
			{
				MonsterEntity entity = entityHandle.GetEntity<MonsterEntity>();
				if (entity != null && CheckFilterTypeEnemy(entity, filterType))
				{
					m_FilterEntityList.Add(entity.data.entityId);
				}
			}
		}
		return true;
	}

	private bool GetEnemyGroupType(EntityHandle entity, RangeFilterTypeToEnemyGroup filterType, ref List<int> entities)
	{
		if (m_FilterEntityList.Contains(entity.entity.data.entityId))
		{
			return false;
		}
		MonsterEntity entity2 = entity.GetEntity<MonsterEntity>();
		if (entity2 == null)
		{
			return false;
		}
		if (!CheckFilterTypeGroup(entity2, filterType))
		{
			return false;
		}
		EnemyGroupUnit belongGroup = entity2.data.BelongGroup;
		for (int i = 0; i < belongGroup.MaxEnemyCount; i++)
		{
			int entityIDByEnemyIndex = belongGroup.GetEntityIDByEnemyIndex(i);
			if (entityIDByEnemyIndex > 0)
			{
				entities.Add(entityIDByEnemyIndex);
			}
		}
		return true;
	}

	private bool GetEnemyGroupTypeList(int id, List<EntityHandle> entityList, RangeFilterTypeToEnemyGroup filterType)
	{
		if (entityList.Count == 0 || filterType == null)
		{
			return false;
		}
		List<int> entities = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < entityList.Count; i++)
		{
			entities.Clear();
			if (GetEnemyGroupType(entityList.get_Item(i), filterType, ref entities))
			{
				m_FilterEntityList.AddRange(entities);
			}
		}
		entities.Clear();
		AzurCollectionPool<List<int>, int>.Release(entities);
		return true;
	}

	private bool GetSpawnerIdListEntity(int id, List<EntityHandle> entityList, RangeFilterTypeToSpawnerId filterType)
	{
		if (entityList.Count == 0 || filterType == null)
		{
			return false;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < entityList.Count; i++)
		{
			EntityHandle entityHandle = entityList.get_Item(i);
			if (entityHandle == null)
			{
				continue;
			}
			WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
			if (entity != null)
			{
				list.Clear();
				if (!m_FilterEntityList.Contains(entity.data.entityId) && filterType.spawnerIdList.Contains(entity.worldData.spawnerId))
				{
					m_FilterEntityList.Add(entity.data.entityId);
				}
			}
		}
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
		return true;
	}

	private bool GetWorldMapIdListEntity(int id, List<EntityHandle> entityList, RangeFilterTypeToWorldMapId filterType)
	{
		if (entityList.Count == 0 || filterType == null)
		{
			return false;
		}
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < entityList.Count; i++)
		{
			EntityHandle entityHandle = entityList.get_Item(i);
			if (entityHandle == null)
			{
				continue;
			}
			WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
			if (entity != null)
			{
				list.Clear();
				if (!m_FilterEntityList.Contains(entity.data.entityId) && filterType.worldMapIdList.Contains(entity.worldData.worldMapId))
				{
					m_FilterEntityList.Add(entity.data.entityId);
				}
			}
		}
		list.Clear();
		AzurCollectionPool<List<int>, int>.Release(list);
		return true;
	}

	private bool CheckFilterTypeToEntity(int id, FilterTypeBase filterType, List<EntityHandle> entityIds)
	{
		switch (filterType.GetFilterType())
		{
		case ERangeFilterType.EObjType:
			if (filterType is RangeFilterTypeToEnemy filterType5)
			{
				GetEnemyList(id, entityIds, filterType5);
			}
			break;
		case ERangeFilterType.EGroup:
			if (filterType is RangeFilterTypeToEnemyGroup filterType3)
			{
				GetEnemyGroupTypeList(id, entityIds, filterType3);
			}
			break;
		case ERangeFilterType.EWorldMapId:
			if (filterType is RangeFilterTypeToWorldMapId filterType4)
			{
				GetWorldMapIdListEntity(id, entityIds, filterType4);
			}
			break;
		case ERangeFilterType.ESpawnerId:
			if (filterType is RangeFilterTypeToSpawnerId filterType2)
			{
				GetSpawnerIdListEntity(id, entityIds, filterType2);
			}
			break;
		}
		return true;
	}

	private bool GetRangesEntity(Vector3 centerPos, float range, ref List<EntityHandle> entityIds)
	{
		List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
		for (int i = 0; i < allAliveEntity.Count; i++)
		{
			if (CheckEntityPos(centerPos, allAliveEntity.get_Item(i), range))
			{
				entityIds.Add(allAliveEntity.get_Item(i));
			}
		}
		return true;
	}

	private bool CheckEntityPos(Vector3 centerPos, EntityHandle target, float range)
	{
		if (centerPos == Vector3.zero || target == null || !target.IsValid())
		{
			return false;
		}
		return Vector3.Distance(centerPos, target.entity.transform.position) < range;
	}

	public bool StopAction(int ecologyId)
	{
		if (ecologyId == m_EcologyId)
		{
			m_MovePosList.Clear();
			m_MoveRotList.Clear();
			m_AllMovePosList.Clear();
			m_AllMoveRotList.Clear();
			m_FilterEntityList.Clear();
			m_EntityCallback = null;
			m_MovePosCallback = null;
			m_MoveRotCallback = null;
			m_AllMovePosList = null;
			m_AllMoveRotList = null;
			m_FinishCallback = null;
			m_CurrentTime = 0f;
			m_Config = default;
			m_IntervalTime = 0f;
			m_RunningTime = 0f;
			m_EcologyId = 0;
			m_IsTimeOut = false;
			EntityManager.RemoveEntityOnRemoveHandler(OnEntityRemove);
		}
		return true;
	}

	public bool Update(float deltaTime)
	{
		if (m_EcologyId == 0)
		{
			return false;
		}
		m_RunningTime += deltaTime;
		m_CurrentTime += deltaTime;
		if (m_RunningTime > m_TimeOut)
		{
			m_IsTimeOut = true;
			m_FinishCallback?.Invoke(m_EcologyId, m_IsTimeOut);
			return true;
		}
		if (m_CurrentTime > m_IntervalTime)
		{
			GetAllFilter();
			m_CurrentTime = 0f;
		}
		return true;
	}

	public bool Dispose()
	{
		m_MovePosList.Clear();
		AzurCollectionPool<List<Vector3>, Vector3>.Release(m_MovePosList);
		m_MoveRotList.Clear();
		AzurCollectionPool<List<Vector3>, Vector3>.Release(m_MoveRotList);
		m_FilterEntityList.Clear();
		AzurCollectionPool<List<int>, int>.Release(m_FilterEntityList);
		m_AllMovePosList.Clear();
		AzurCollectionPool<List<Vector3>, Vector3>.Release(m_AllMovePosList);
		m_AllMoveRotList.Clear();
		AzurCollectionPool<List<Vector3>, Vector3>.Release(m_AllMoveRotList);
		m_EntityCallback = null;
		m_MovePosCallback = null;
		m_MoveRotCallback = null;
		m_AllMovePosList = null;
		m_AllMoveRotList = null;
		m_FinishCallback = null;
		m_CurrentTime = 0f;
		m_Config = default;
		m_IntervalTime = 0f;
		m_RunningTime = 0f;
		m_EcologyId = 0;
		return true;
	}

	private void OnEntityRemove(EntityHandle entityHandle)
	{
		m_FilterEntityList.Remove(entityHandle.entity.data.entityId);
	}
}
