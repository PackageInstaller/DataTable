using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine.Pool;

namespace Azur.Gameplay.World.Service;

public class EntityCacheElements
{
	private struct CachedElement
	{
		public BufChgInfo addInfo;

		public BufChgInfo chgInfo;
	}

	private List<ulong> m_tempElementUniqueIds = new List<ulong>();

	private Dictionary<ulong, CachedElement> m_CacheElementInfos = new Dictionary<ulong, CachedElement>();

	private Dictionary<ulong, List<ulong>> m_CacheExecutorElementUniqueIds = new Dictionary<ulong, List<ulong>>();

	private Dictionary<ulong, List<ulong>> m_CacheAttackerElementUniqueIds = new Dictionary<ulong, List<ulong>>();

	private Dictionary<ulong, Dictionary<ulong, ElementDataInfo>> m_cacheElementDataInfos = new Dictionary<ulong, Dictionary<ulong, ElementDataInfo>>();

	public void AddElementDataInfo(ulong executeorUid, ulong elementUid, ElementDataInfo elementDataInfo)
	{
		if (!m_cacheElementDataInfos.TryGetValue(executeorUid, out var value))
		{
			value = CollectionPool<Dictionary<ulong, ElementDataInfo>, KeyValuePair<ulong, ElementDataInfo>>.Get();
			m_cacheElementDataInfos.Add(executeorUid, value);
		}
		value.set_Item(elementUid, elementDataInfo);
	}

	public void AddElementInfo(BufChgInfo bufChgInfo)
	{
		if (bufChgInfo?.buff == null)
		{
			return;
		}
		using (new ProfilerScopeName("BuffService.AddElementInfo"))
		{
			switch (bufChgInfo.op)
			{
			case BuffOperator.BuffOpeAdd:
			{
				bufChgInfo.Retain();
				if (m_CacheElementInfos.TryGetValue(bufChgInfo.uniqueId, out var value2))
				{
					value2.addInfo = bufChgInfo;
				}
				else
				{
					value2 = new CachedElement
					{
						addInfo = bufChgInfo,
						chgInfo = null
					};
				}
				m_CacheElementInfos.set_Item(bufChgInfo.uniqueId, value2);
				if (!m_CacheExecutorElementUniqueIds.TryGetValue(bufChgInfo.buff.executorId, out var value3))
				{
					value3 = CollectionPool<List<ulong>, ulong>.Get();
					m_CacheExecutorElementUniqueIds.Add(bufChgInfo.buff.executorId, value3);
				}
				if (!value3.Contains(bufChgInfo.uniqueId))
				{
					value3.Add(bufChgInfo.uniqueId);
				}
				if (!m_CacheAttackerElementUniqueIds.TryGetValue(bufChgInfo.buff.attackerId, out var value4))
				{
					value4 = CollectionPool<List<ulong>, ulong>.Get();
					m_CacheAttackerElementUniqueIds.Add(bufChgInfo.buff.attackerId, value4);
				}
				if (!value4.Contains(bufChgInfo.uniqueId))
				{
					value4.Add(bufChgInfo.uniqueId);
				}
				break;
			}
			case BuffOperator.BuffOpeChg:
			{
				if (m_CacheElementInfos.TryGetValue(bufChgInfo.uniqueId, out var value5))
				{
					value5.chgInfo = bufChgInfo;
					m_CacheElementInfos.set_Item(bufChgInfo.uniqueId, value5);
					bufChgInfo.Retain();
				}
				break;
			}
			case BuffOperator.BuffOpeDel:
			{
				if (m_CacheElementInfos.TryGetValue(bufChgInfo.uniqueId, out var _))
				{
					m_CacheElementInfos.Remove(bufChgInfo.uniqueId);
					RemoveEntityReference(m_CacheExecutorElementUniqueIds, bufChgInfo.buff.executorId, bufChgInfo.uniqueId);
					RemoveEntityReference(m_CacheAttackerElementUniqueIds, bufChgInfo.buff.attackerId, bufChgInfo.uniqueId);
				}
				break;
			}
			}
		}
	}

	public void TryExecute(EntityHandle aliveEntity)
	{
		using (new ProfilerScopeName("BuffService.TryExecute"))
		{
			InjectElementByExecutor(aliveEntity);
			InjectElementByAttacker(aliveEntity);
		}
	}

	public void Clear()
	{
		foreach (CachedElement value in m_CacheElementInfos.Values)
		{
			value.addInfo?.Release();
			value.chgInfo?.Release();
		}
		m_CacheElementInfos.Clear();
		foreach (List<ulong> value2 in m_CacheExecutorElementUniqueIds.Values)
		{
			CollectionPool<List<ulong>, ulong>.Release(value2);
		}
		m_CacheExecutorElementUniqueIds.Clear();
		foreach (List<ulong> value3 in m_CacheAttackerElementUniqueIds.Values)
		{
			CollectionPool<List<ulong>, ulong>.Release(value3);
		}
		m_CacheAttackerElementUniqueIds.Clear();
		foreach (Dictionary<ulong, ElementDataInfo> value4 in m_cacheElementDataInfos.Values)
		{
			foreach (ElementDataInfo value5 in value4.Values)
			{
				value5.Release();
			}
			value4.Clear();
			CollectionPool<Dictionary<ulong, ElementDataInfo>, KeyValuePair<ulong, ElementDataInfo>>.Release(value4);
		}
		m_cacheElementDataInfos.Clear();
	}

	private void InjectElementByExecutor(EntityHandle executor)
	{
		AliveEntity entity = executor.GetEntity<AliveEntity>();
		if (entity == null || !m_CacheExecutorElementUniqueIds.TryGetValue(entity.data.UUID, out var value))
		{
			return;
		}
		m_tempElementUniqueIds.Clear();
		m_tempElementUniqueIds.AddRange(value);
		foreach (ulong tempElementUniqueId in m_tempElementUniqueIds)
		{
			if (!m_CacheElementInfos.TryGetValue(tempElementUniqueId, out var value2))
			{
				continue;
			}
			EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(value2.addInfo.buff.attackerId);
			if (aliveEntityByUUIDFast == null)
			{
				continue;
			}
			AliveEntity entity2 = aliveEntityByUUIDFast.GetEntity<AliveEntity>();
			if (entity2 != null)
			{
				BuffService.MultipleSyncElementNtf(entity, entity2, value2.addInfo);
				value2.addInfo.Release();
				if (value2.chgInfo != null)
				{
					BuffService.MultipleSyncElementNtf(entity, entity2, value2.chgInfo);
					value2.chgInfo.Release();
				}
				m_CacheElementInfos.Remove(tempElementUniqueId);
				RemoveEntityReference(m_CacheExecutorElementUniqueIds, entity.data.UUID, tempElementUniqueId);
				RemoveEntityReference(m_CacheAttackerElementUniqueIds, entity2.data.UUID, tempElementUniqueId);
			}
		}
	}

	private void InjectElementByAttacker(EntityHandle attacker)
	{
		AliveEntity entity = attacker.GetEntity<AliveEntity>();
		if (entity == null || !m_CacheAttackerElementUniqueIds.TryGetValue(entity.data.UUID, out var value))
		{
			return;
		}
		m_tempElementUniqueIds.Clear();
		m_tempElementUniqueIds.AddRange(value);
		foreach (ulong tempElementUniqueId in m_tempElementUniqueIds)
		{
			if (!m_CacheElementInfos.TryGetValue(tempElementUniqueId, out var value2))
			{
				continue;
			}
			EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(value2.addInfo.buff.executorId);
			if (aliveEntityByUUIDFast == null)
			{
				continue;
			}
			AliveEntity entity2 = aliveEntityByUUIDFast.GetEntity<AliveEntity>();
			if (entity2 != null)
			{
				BuffService.MultipleSyncElementNtf(entity2, entity, value2.addInfo);
				value2.addInfo.Release();
				if (value2.chgInfo != null)
				{
					BuffService.MultipleSyncElementNtf(entity2, entity, value2.chgInfo);
					value2.chgInfo.Release();
				}
				m_CacheElementInfos.Remove(tempElementUniqueId);
				RemoveEntityReference(m_CacheExecutorElementUniqueIds, entity2.data.UUID, tempElementUniqueId);
				RemoveEntityReference(m_CacheAttackerElementUniqueIds, entity.data.UUID, tempElementUniqueId);
			}
		}
	}

	private void RemoveEntityReference(Dictionary<ulong, List<ulong>> map, ulong entityId, ulong elementUniqueId)
	{
		if (map.TryGetValue(entityId, out var value) && value.Contains(elementUniqueId))
		{
			value.Remove(elementUniqueId);
			if (value.Count == 0)
			{
				CollectionPool<List<ulong>, ulong>.Release(value);
				map.Remove(entityId);
			}
		}
	}
}
