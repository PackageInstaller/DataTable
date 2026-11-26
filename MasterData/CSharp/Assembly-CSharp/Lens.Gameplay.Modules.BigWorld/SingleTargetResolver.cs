using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

internal class SingleTargetResolver : ITargetResolver
{
	private static bool IsTargetUnselectable(EntityHandle handle)
	{
		AliveData aliveData = handle.GetEntity<AliveEntity>()?.data;
		if (aliveData == null)
		{
			return true;
		}
		EEntityType entityType = aliveData.entityType;
		if ((entityType == EEntityType.Hero || entityType == EEntityType.Monster || entityType == EEntityType.Pet || entityType == EEntityType.KiBo || entityType == EEntityType.KiBoMonster) && aliveData.aliveState == EEntityAliveState.Alive && !(aliveData.aliveProperty.hp <= 0f) && aliveData.banishProperty.canBeSelected && aliveData.active)
		{
			return !aliveData.controlProperty.show;
		}
		return true;
	}

	private static bool IsValidTarget(EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return false;
		}
		if (entity.data.entityType == EEntityType.Throwable)
		{
			return false;
		}
		if (entity.data.entityType == EEntityType.Formation)
		{
			return false;
		}
		if (entity.data.entityType == EEntityType.Player)
		{
			return false;
		}
		if (entity.data.entityType == EEntityType.AICommander)
		{
			return false;
		}
		return true;
	}

	public void Resolve(ElementTriggerDataBase triggerData, ElementTriggerDataBase selfData, int targetType, int factionType, bool onlyCheck, List<EntityHandle> resultList)
	{
		resultList.Clear();
		BaseData data = triggerData.target.entity.data;
		ECampType targetFaction = GetTargetFaction(data, factionType);
		EntityHandle entityHandle = null;
		switch ((ETriggerEffectTargetType)targetType)
		{
		case ETriggerEffectTargetType.Self:
			entityHandle = triggerData.self;
			break;
		case ETriggerEffectTargetType.Target:
			entityHandle = triggerData.target;
			break;
		case ETriggerEffectTargetType.Source:
			entityHandle = triggerData.source;
			break;
		case ETriggerEffectTargetType.Pet:
			entityHandle = GetPet(triggerData.target);
			break;
		case ETriggerEffectTargetType.SelfPet:
			entityHandle = GetSelfPet(triggerData.target);
			break;
		case ETriggerEffectTargetType.ControllingPet:
			entityHandle = GetControllingPet();
			break;
		case ETriggerEffectTargetType.ControllingHero:
			entityHandle = EntityManager.ControllingEntity;
			break;
		case ETriggerEffectTargetType.PetOwner:
			entityHandle = GetPetOwner(triggerData.target);
			break;
		case ETriggerEffectTargetType.ClosetEntity:
			entityHandle = GetClosetEntity(targetFaction, triggerData.target);
			break;
		case ETriggerEffectTargetType.CurrentMaxHp:
			entityHandle = GetCurrentMaxHp(targetFaction);
			break;
		case ETriggerEffectTargetType.CurrentMinHp:
			entityHandle = GetCurrentMinHp(targetFaction);
			break;
		case ETriggerEffectTargetType.CurrentMaxHpPercent:
			entityHandle = GetCurrentMaxHpPercent(targetFaction);
			break;
		case ETriggerEffectTargetType.CurrentMinHpPercent:
			entityHandle = GetCurrentMinHpPercent(targetFaction);
			break;
		case ETriggerEffectTargetType.ElementOwner:
			entityHandle = selfData.self;
			break;
		case ETriggerEffectTargetType.ElementSource:
			entityHandle = selfData.source;
			break;
		case ETriggerEffectTargetType.CurEnemyTarget:
			entityHandle = triggerData.self.entity.data.lockTarget;
			break;
		case ETriggerEffectTargetType.Player:
			entityHandle = EntityManager.MainPlayer;
			break;
		}
		if (entityHandle != null)
		{
			resultList.Add(entityHandle);
		}
	}

	private ECampType GetTargetFaction(BaseData executorData, int factionType)
	{
		ECampType result = executorData.campType;
		if (factionType == 1)
		{
			result = ((executorData.campType == ECampType.Player) ? ECampType.Monster : ECampType.Player);
		}
		return result;
	}

	private EntityHandle GetPet(EntityHandle executor)
	{
		EntityHandle entityHandle = GetSelfPet(executor);
		if (entityHandle == null)
		{
			entityHandle = GetControllingPet();
		}
		return entityHandle;
	}

	private EntityHandle GetSelfPet(EntityHandle executor)
	{
		if (executor.entity.data.entityType != EEntityType.Hero)
		{
			return null;
		}
		return (executor.entity.data as HeroData)?.petEntity;
	}

	private EntityHandle GetControllingPet()
	{
		if (EntityManager.ControllingEntity.entity.data is HeroData heroData)
		{
			return heroData.petEntity;
		}
		if (EntityManager.ControllingEntity.entity.data is MountData { rider: not null } mountData && mountData.rider.entity is HeroEntity heroEntity && heroEntity.data.petEntity != null)
		{
			return heroEntity.data.petEntity;
		}
		return null;
	}

	private EntityHandle GetPetOwner(EntityHandle executor)
	{
		if (executor.entity.data.entityType != EEntityType.Pet)
		{
			return null;
		}
		return (executor.entity.data as PetData)?.heroEntity ?? null;
	}

	private EntityHandle GetClosetEntity(ECampType targetFaction, EntityHandle executor)
	{
		MyFloat myFloat = MyFloat.MaxValue;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		BaseData data = executor.entity.data;
		EntityHandle result = null;
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle.entity.data.campType == targetFaction && IsValidTarget(entityHandle) && !IsTargetUnselectable(entityHandle))
			{
				MyFloat myFloat2 = MyVector3.Distance(entityHandle.entity.data.transform.position, data.transform.position);
				if (myFloat2 < myFloat)
				{
					myFloat = myFloat2;
					result = entityHandle;
				}
			}
		}
		return result;
	}

	private EntityHandle GetCurrentMaxHp(ECampType targetFaction)
	{
		EntityHandle result = null;
		MyFloat myFloat = MyFloat.Zero;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle != null && entityHandle.entity.data.campType == targetFaction && IsValidTarget(entityHandle) && entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp > myFloat)
			{
				myFloat = entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp;
				result = entityHandle;
			}
		}
		return result;
	}

	private EntityHandle GetCurrentMinHp(ECampType targetFaction)
	{
		MyFloat myFloat = MyFloat.MaxValue;
		EntityHandle result = null;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle != null && entityHandle.entity.data.campType == targetFaction && IsValidTarget(entityHandle) && entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp < myFloat)
			{
				myFloat = entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp;
				result = entityHandle;
			}
		}
		return result;
	}

	private EntityHandle GetCurrentMaxHpPercent(ECampType targetFaction)
	{
		MyFloat myFloat = MyFloat.Zero;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		EntityHandle result = null;
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle != null && entityHandle.entity.data.campType == targetFaction && IsValidTarget(entityHandle))
			{
				float num = entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp / entityHandle.GetEntity<AliveEntity>().data.aliveProperty.maxHp;
				if (num > myFloat)
				{
					myFloat = num;
					result = entityHandle;
				}
			}
		}
		return result;
	}

	private EntityHandle GetCurrentMinHpPercent(ECampType targetFaction)
	{
		MyFloat myFloat = MyFloat.MaxValue;
		EntityHandle result = null;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle != null && entityHandle.entity.data.campType == targetFaction && IsValidTarget(entityHandle))
			{
				float num = entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp / entityHandle.GetEntity<AliveEntity>().data.aliveProperty.maxHp;
				if (num < myFloat)
				{
					myFloat = num;
					result = entityHandle;
				}
			}
		}
		return result;
	}
}
