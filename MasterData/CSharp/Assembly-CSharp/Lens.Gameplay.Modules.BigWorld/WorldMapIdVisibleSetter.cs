using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldMapIdVisibleSetter : VisibleSetter
{
	private Dictionary<int, HashSet<EEntityHideSource>> m_ReasonDict = new Dictionary<int, HashSet<EEntityHideSource>>();

	public override void OnAdd(EEntityHideSource reason, IVisibleSetterData data)
	{
		int id = (data as MapIdVisibleSetterData).id;
		if (!m_ReasonDict.TryGetValue(id, out var value))
		{
			value = new HashSet<EEntityHideSource>();
			m_ReasonDict.set_Item(id, value);
		}
		value.Add(reason);
	}

	public override void OnRemove(EEntityHideSource reason, IVisibleSetterData data)
	{
		int id = (data as MapIdVisibleSetterData).id;
		if (m_ReasonDict.TryGetValue(id, out var value))
		{
			value.Remove(reason);
		}
	}

	public override bool CanShow(EntityHandle entity)
	{
		if (entity.entity is MonsterEntity monsterEntity && monsterEntity.data.BelongGroup != null && m_ReasonDict.TryGetValue(monsterEntity.data.BelongGroup.ObjID, out var value))
		{
			return value.Count == 0;
		}
		if (entity.entity is HeroEntity heroEntity && heroEntity.data.objID > 0 && m_ReasonDict.TryGetValue(heroEntity.data.objID, out var value2))
		{
			return value2.Count == 0;
		}
		if (entity.entity is WorldEntity worldEntity && m_ReasonDict.TryGetValue(worldEntity.GetWorldGuid(), out var value3))
		{
			return value3.Count == 0;
		}
		return true;
	}

	public bool CanEMPShow(int worldMapId)
	{
		if (m_ReasonDict.TryGetValue(worldMapId, out var value))
		{
			return value.Count == 0;
		}
		return true;
	}

	public bool WorldMapIdCanShow(int worldMapId)
	{
		m_ReasonDict.TryGetValue(worldMapId, out var value);
		if (value != null)
		{
			return value.Count == 0;
		}
		return true;
	}

	public override void GetHideReasons(EntityHandle entity, ref List<EEntityHideSource> reasons)
	{
		HashSet<EEntityHideSource> value2;
		if (entity.entity is MonsterEntity monsterEntity)
		{
			if (m_ReasonDict.TryGetValue(monsterEntity.data.BelongGroup.ObjID, out var value))
			{
				reasons.AddRange(value);
			}
		}
		else if (entity.entity is WorldEntity worldEntity && m_ReasonDict.TryGetValue(worldEntity.GetWorldGuid(), out value2))
		{
			reasons.AddRange(value2);
		}
	}

	public override void GetRelatedEntity(IVisibleSetterData data, ref List<EntityHandle> result)
	{
		if (!(data is MapIdVisibleSetterData mapIdVisibleSetterData))
		{
			return;
		}
		WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(mapIdVisibleSetterData.id);
		if (worldMapUnit == null)
		{
			return;
		}
		if (worldMapUnit is WorldEnemyGroup worldEnemyGroup)
		{
			if (worldEnemyGroup.Group == null)
			{
				return;
			}
			for (int i = 0; i < worldEnemyGroup.Group.GetMostVisibleEnemyCount(); i++)
			{
				EntityHandle aliveEntity = EntityManager.GetAliveEntity(worldEnemyGroup.Group.GetEntityIDByEnemyIndex(i));
				if (aliveEntity != null)
				{
					result.Add(aliveEntity);
				}
			}
		}
		else
		{
			EntityHandle entityHandle = AzurWorld.WorldMapMgr.TryGetEntity(mapIdVisibleSetterData.id);
			if (entityHandle != null)
			{
				result.Add(entityHandle);
			}
		}
	}
}
