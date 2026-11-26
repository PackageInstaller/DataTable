using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;

namespace Lens.Gameplay.Modules.BigWorld;

internal class MultiTargetResolver : ITargetResolver
{
	public void Resolve(ElementTriggerDataBase triggerData, ElementTriggerDataBase selfData, int targetType, int factionType, bool onlyCheck, List<EntityHandle> resultList)
	{
		resultList.Clear();
		BaseData data = triggerData.target.entity.data;
		GetTargetFaction(data, factionType);
		switch ((ETriggerEffectTargetType)targetType)
		{
		case ETriggerEffectTargetType.AllHero:
			GetAllHero(ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllyHero:
			GetAllyHero(ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllPet:
			GetAllPet(ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllyKiBo:
			GetAllyKiBo(ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.EnemyKiBo:
			GetEnemyKiBo(ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllEnemy:
			GetAllEnemies(ref resultList, onlyCheck, triggerData.target);
			break;
		case ETriggerEffectTargetType.BackfieldHeroes:
			GetBackfieldHeroes(ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.BackfieldPets:
			GetBackfieldPets(ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.CurEnemyTarget:
			break;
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

	private void GetAllHero(ref List<EntityHandle> targets, bool onlyCheck)
	{
		foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
		{
			HeroEntity entity = allHero.GetEntity<HeroEntity>();
			if (entity.isAlive && entity.data.isMainControl)
			{
				targets.Add(allHero);
				if (onlyCheck)
				{
					break;
				}
			}
		}
	}

	private void GetAllyHero(ref List<EntityHandle> targets, bool onlyCheck)
	{
		foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
		{
			if (allHero.GetEntity<HeroEntity>().isAlive)
			{
				targets.Add(allHero);
				if (onlyCheck)
				{
					break;
				}
			}
		}
	}

	private void GetAllPet(ref List<EntityHandle> targets, bool onlyCheck)
	{
		foreach (EntityHandle allPet in EntityManager.GetAllPets())
		{
			AliveEntity entity = allPet.GetEntity<AliveEntity>();
			if (entity.isAlive && entity.data.isMainControl)
			{
				targets.Add(allPet);
				if (onlyCheck)
				{
					break;
				}
			}
		}
		List<EntityHandle> list = new List<EntityHandle>();
		if (EntityManager.MainPlayer.entity.data.campType == ECampType.Red)
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Red, list);
		}
		else if (EntityManager.MainPlayer.entity.data.campType == ECampType.Blue)
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Blue, list);
		}
		foreach (EntityHandle item in list)
		{
			AliveEntity entity2 = item.GetEntity<AliveEntity>();
			if (entity2.isAlive && entity2.data.isMainControl)
			{
				targets.Add(item);
				if (onlyCheck)
				{
					break;
				}
			}
		}
	}

	private void GetAllyKiBo(ref List<EntityHandle> targets, bool onlyCheck)
	{
		foreach (EntityHandle allPet in EntityManager.GetAllPets())
		{
			if (allPet.GetEntity<AliveEntity>().isAlive)
			{
				targets.Add(allPet);
				if (onlyCheck)
				{
					return;
				}
			}
		}
		if (EntityManager.MainPlayer.entity.data.campType == ECampType.Red)
		{
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.None, onlyCheck);
		}
		else if (EntityManager.MainPlayer.entity.data.campType == ECampType.Blue)
		{
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.None, onlyCheck);
		}
	}

	private void GetEnemyKiBo(ref List<EntityHandle> targets, bool onlyCheck)
	{
		if (EntityManager.MainPlayer.entity.data.campType == ECampType.Red)
		{
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.None, onlyCheck);
		}
		else if (EntityManager.MainPlayer.entity.data.campType == ECampType.Blue)
		{
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.None, onlyCheck);
		}
	}

	private void GetAllEnemies(ref List<EntityHandle> targets, bool onlyCheck, EntityHandle executor)
	{
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(executor.entity.data.campType, ETargetType.Enemy);
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.entity is AliveEntity aliveEntity && ((uint)targetCampType & (uint)(1 << (int)aliveEntity.data.campType)) != 0 && aliveEntity.data.transform.gameObject.activeInHierarchy)
			{
				targets.Add(allEntity);
				if (onlyCheck)
				{
					break;
				}
			}
		}
	}

	private void GetBackfieldHeroes(ref List<EntityHandle> targets, bool onlyCheck)
	{
		foreach (EntityHandle aliveHero in EntityManager.GetAliveHeros())
		{
			if (aliveHero.GetEntity<HeroEntity>().IsStayType(EHeroPetStayType.NotStay))
			{
				targets.Add(aliveHero);
				if (onlyCheck)
				{
					break;
				}
			}
		}
	}

	private void GetBackfieldPets(ref List<EntityHandle> targets, bool onlyCheck)
	{
		foreach (EntityHandle allPet in EntityManager.GetAllPets())
		{
			if (allPet.GetEntity<PetEntity>().IsStayType(EHeroPetStayType.NotStay))
			{
				targets.Add(allPet);
				if (onlyCheck)
				{
					break;
				}
			}
		}
	}
}
