using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldObjTypeVisibleSetter : VisibleSetter
{
	private Dictionary<EWorldObjectType, HashSet<EEntityHideSource>> m_ReasonDict = new Dictionary<EWorldObjectType, HashSet<EEntityHideSource>>();

	public override void OnAdd(EEntityHideSource reason, IVisibleSetterData data)
	{
		EWorldObjectType type = (data as WorldObjTypeVisibleSetterData).type;
		if (!m_ReasonDict.TryGetValue(type, out var value))
		{
			value = new HashSet<EEntityHideSource>();
			m_ReasonDict.set_Item(type, value);
		}
		value.Add(reason);
	}

	public override void OnRemove(EEntityHideSource reason, IVisibleSetterData data)
	{
		EWorldObjectType type = (data as WorldObjTypeVisibleSetterData).type;
		if (m_ReasonDict.TryGetValue(type, out var value))
		{
			value.Remove(reason);
		}
	}

	public override bool CanShow(EntityHandle entity)
	{
		if (entity.entity is MonsterEntity)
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
		if (entity.entity is WorldEntity worldEntity && m_ReasonDict.TryGetValue(worldEntity.worldData.worldType, out var value4))
		{
			return value4.Count == 0;
		}
		return true;
	}

	public override void GetHideReasons(EntityHandle entity, ref List<EEntityHideSource> reasons)
	{
		if (entity.entity is WorldEntity worldEntity && m_ReasonDict.TryGetValue(worldEntity.worldData.worldType, out var value))
		{
			reasons.AddRange(value);
		}
	}

	public override void GetRelatedEntity(IVisibleSetterData data, ref List<EntityHandle> result)
	{
		EWorldObjectType type = (data as WorldObjTypeVisibleSetterData).type;
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (type == EWorldObjectType.FixedEnemies || type == EWorldObjectType.AffixBoss || type == EWorldObjectType.RandomEnemies)
			{
				if (allEntity.GetEntity<MonsterEntity>() != null)
				{
					result.Add(allEntity);
				}
			}
			else if (allEntity.entity is WorldEntity worldEntity && worldEntity.worldData.worldType == type)
			{
				result.Add(allEntity);
			}
		}
	}
}
