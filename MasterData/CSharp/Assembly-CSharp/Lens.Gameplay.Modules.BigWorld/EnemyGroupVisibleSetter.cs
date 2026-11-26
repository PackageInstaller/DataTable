using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class EnemyGroupVisibleSetter : VisibleSetter
{
	private Dictionary<ulong, HashSet<EEntityHideSource>> m_ReasonDict = new Dictionary<ulong, HashSet<EEntityHideSource>>();

	public override void OnAdd(EEntityHideSource reason, IVisibleSetterData data)
	{
		if (data is EnemyGroupVisibleSetterData { id: var id })
		{
			if (!m_ReasonDict.TryGetValue(id, out var value))
			{
				value = new HashSet<EEntityHideSource>();
				m_ReasonDict.set_Item(id, value);
			}
			value.Add(reason);
		}
	}

	public override void OnRemove(EEntityHideSource reason, IVisibleSetterData data)
	{
		if (data is EnemyGroupVisibleSetterData { id: var id } && m_ReasonDict.TryGetValue(id, out var value))
		{
			value.Remove(reason);
		}
	}

	public override bool CanShow(EntityHandle entity)
	{
		if (entity.entity is MonsterEntity monsterEntity && monsterEntity.data.BelongGroup != null && m_ReasonDict.TryGetValue(monsterEntity.data.BelongGroup.UUID, out var value))
		{
			if (value.Contains(EEntityHideSource.EnemyGroupMaxShow) && value.Count == 1)
			{
				return monsterEntity.data.BelongUnit.ObjIndex < monsterEntity.data.BelongGroup.NextFillEnemyIndex;
			}
			return value.Count == 0;
		}
		return true;
	}

	public override void GetHideReasons(EntityHandle entity, ref List<EEntityHideSource> reasons)
	{
		if (entity.entity is MonsterEntity monsterEntity && monsterEntity.data.BelongGroup != null && m_ReasonDict.TryGetValue(monsterEntity.data.BelongGroup.UUID, out var value))
		{
			reasons.AddRange(value);
		}
	}

	public override void GetRelatedEntity(IVisibleSetterData data, ref List<EntityHandle> result)
	{
		if (!(data is EnemyGroupVisibleSetterData enemyGroupVisibleSetterData))
		{
			return;
		}
		EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(enemyGroupVisibleSetterData.id);
		if (enemyGroupUnit == null)
		{
			return;
		}
		for (int i = 0; i < enemyGroupUnit.GetMostVisibleEnemyCount(); i++)
		{
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(enemyGroupUnit.GetEntityIDByEnemyIndex(i));
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				result.Add(aliveEntity);
			}
		}
	}
}
