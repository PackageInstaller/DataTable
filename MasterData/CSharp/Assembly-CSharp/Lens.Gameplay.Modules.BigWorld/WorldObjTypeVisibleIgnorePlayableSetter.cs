using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldObjTypeVisibleIgnorePlayableSetter : VisibleSetter
{
	private Dictionary<EWorldObjectType, HashSet<EEntityHideSource>> m_ReasonDict = new Dictionary<EWorldObjectType, HashSet<EEntityHideSource>>();

	private Dictionary<int, HashSet<EEntityHideSource>> m_IgnoreHidePlayableIds = new Dictionary<int, HashSet<EEntityHideSource>>();

	public override void OnAdd(EEntityHideSource reason, IVisibleSetterData data)
	{
		if (!(data is WorldObjTypeVisibleIgnorePlayableSetterData { type: var type, keepVisiblePlayableId: var keepVisiblePlayableId }))
		{
			return;
		}
		if (!m_ReasonDict.TryGetValue(type, out var value))
		{
			value = new HashSet<EEntityHideSource>();
			m_ReasonDict.set_Item(type, value);
		}
		value.Add(reason);
		if (keepVisiblePlayableId != 0)
		{
			if (!m_IgnoreHidePlayableIds.TryGetValue(keepVisiblePlayableId, out var value2))
			{
				value2 = HashSetPool<EEntityHideSource>.Get();
				value2.Clear();
				m_IgnoreHidePlayableIds.set_Item(keepVisiblePlayableId, value2);
			}
			value2.Add(reason);
		}
	}

	public override void OnRemove(EEntityHideSource reason, IVisibleSetterData data)
	{
		if (!(data is WorldObjTypeVisibleIgnorePlayableSetterData { type: var type }))
		{
			return;
		}
		if (m_ReasonDict.TryGetValue(type, out var value))
		{
			value.Remove(reason);
		}
		if (m_IgnoreHidePlayableIds.Count == 0)
		{
			return;
		}
		List<int> list = ListPool<int>.Get();
		list.Clear();
		foreach (KeyValuePair<int, HashSet<EEntityHideSource>> ignoreHidePlayableId in m_IgnoreHidePlayableIds)
		{
			ignoreHidePlayableId.Value.Remove(reason);
			if (ignoreHidePlayableId.Value.Count == 0)
			{
				list.Add(ignoreHidePlayableId.Key);
				HashSetPool<EEntityHideSource>.Release(ignoreHidePlayableId.Value);
			}
		}
		foreach (int item in list)
		{
			m_IgnoreHidePlayableIds.Remove(item);
		}
		ListPool<int>.Release(list);
	}

	public override bool CanShow(EntityHandle entity)
	{
		HashSet<EEntityHideSource> value4;
		if (entity.entity is MonsterEntity)
		{
			MonsterEntity entity2 = entity.GetEntity<MonsterEntity>();
			if (MonsterEntityPass(entity2))
			{
				m_ReasonDict.TryGetValue(EWorldObjectType.FixedEnemies, out var value);
				m_ReasonDict.TryGetValue(EWorldObjectType.AffixBoss, out var value2);
				m_ReasonDict.TryGetValue(EWorldObjectType.RandomEnemies, out var value3);
				if ((value == null || value.Count == 0) && (value2 == null || value2.Count == 0))
				{
					if (value3 != null)
					{
						return value3.Count == 0;
					}
					return true;
				}
				return false;
			}
		}
		else if (entity.entity is WorldEntity worldEntity && m_ReasonDict.TryGetValue(worldEntity.worldData.worldType, out value4) && WorldEntityPass(worldEntity, entity))
		{
			return value4.Count == 0;
		}
		return true;
	}

	public override void GetHideReasons(EntityHandle entity, ref List<EEntityHideSource> reasons)
	{
		MonsterEntity entity2 = entity.GetEntity<MonsterEntity>();
		HashSet<EEntityHideSource> value4;
		if (entity2 != null)
		{
			if (m_ReasonDict.TryGetValue(EWorldObjectType.FixedEnemies, out var value) && MonsterEntityPass(entity2))
			{
				reasons.AddRange(value);
			}
			if (m_ReasonDict.TryGetValue(EWorldObjectType.AffixBoss, out var value2) && MonsterEntityPass(entity2))
			{
				reasons.AddRange(value2);
			}
			if (m_ReasonDict.TryGetValue(EWorldObjectType.RandomEnemies, out var value3) && MonsterEntityPass(entity2))
			{
				reasons.AddRange(value3);
			}
		}
		else if (entity.entity is WorldEntity worldEntity && m_ReasonDict.TryGetValue(worldEntity.worldData.worldType, out value4) && WorldEntityPass(worldEntity, entity))
		{
			reasons.AddRange(value4);
		}
	}

	public override void GetRelatedEntity(IVisibleSetterData data, ref List<EntityHandle> result)
	{
		WorldObjTypeVisibleIgnorePlayableSetterData obj = data as WorldObjTypeVisibleIgnorePlayableSetterData;
		EWorldObjectType type = obj.type;
		int keepVisiblePlayableId = obj.keepVisiblePlayableId;
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (type == EWorldObjectType.FixedEnemies || type == EWorldObjectType.AffixBoss || type == EWorldObjectType.RandomEnemies)
			{
				MonsterEntity entity = allEntity.GetEntity<MonsterEntity>();
				if (entity != null && MonsterEntityPass(entity, keepVisiblePlayableId))
				{
					result.Add(allEntity);
				}
			}
			else if (allEntity.entity is WorldEntity worldEntity && WorldEntityPass(worldEntity, allEntity, keepVisiblePlayableId) && worldEntity.worldData.worldType == type)
			{
				result.Add(allEntity);
			}
		}
	}

	private bool MonsterEntityPass(MonsterEntity monsterEntity)
	{
		if (monsterEntity.data.BelongGroup != null && monsterEntity.data.BelongGroup.PropertyVariable.GetRuntimeValue<int>("PlayableUnitId", out var value) && (m_IgnoreHidePlayableIds.Count == 0 || m_IgnoreHidePlayableIds.ContainsKey(value)))
		{
			return false;
		}
		return true;
	}

	private bool MonsterEntityPass(MonsterEntity monsterEntity, int keepVisiblePlayableId)
	{
		if (monsterEntity.data.BelongGroup != null && monsterEntity.data.BelongGroup.PropertyVariable.GetRuntimeValue<int>("PlayableUnitId", out var value))
		{
			if (keepVisiblePlayableId == 0 || value == keepVisiblePlayableId)
			{
				return false;
			}
			if (m_IgnoreHidePlayableIds.ContainsKey(value))
			{
				return false;
			}
		}
		return true;
	}

	private bool WorldEntityPass(WorldEntity worldEntity, EntityHandle entity)
	{
		if (worldEntity != null && PlayableUnitHelper.GetEntityPlayableUnit(entity, out var playableUnitId) && (m_IgnoreHidePlayableIds.Count == 0 || m_IgnoreHidePlayableIds.ContainsKey(playableUnitId)))
		{
			return false;
		}
		return true;
	}

	private bool WorldEntityPass(WorldEntity worldEntity, EntityHandle entity, int keepVisiblePlayableId)
	{
		if (worldEntity != null && PlayableUnitHelper.GetEntityPlayableUnit(entity, out var playableUnitId))
		{
			if (keepVisiblePlayableId == 0 || playableUnitId == keepVisiblePlayableId)
			{
				return false;
			}
			if (m_IgnoreHidePlayableIds.ContainsKey(playableUnitId))
			{
				return false;
			}
		}
		return true;
	}
}
