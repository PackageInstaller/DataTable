using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;

namespace Lens.Gameplay.Modules.BigWorld;

internal class TriggerTargetHelper
{
	private readonly SingleTargetResolver m_SingleResolver = new SingleTargetResolver();

	private readonly MultiTargetResolver m_MultiResolver = new MultiTargetResolver();

	private List<EntityHandle> m_allAllyKiBos = new List<EntityHandle>();

	public void GetTriggerTarget(ElementTriggerDataBase triggerData, ElementTriggerDataBase selfData, int targetType, int factionType, bool onlyCheck, List<EntityHandle> resultList)
	{
		resultList.Clear();
		BaseData baseData = triggerData?.target?.entity?.data;
		if (baseData != null)
		{
			ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(baseData.campType, (factionType == 1) ? ETargetType.Enemy : ETargetType.Ally);
			ResolveEffectTargets(triggerData, selfData, targetType, targetCampType, onlyCheck, resultList);
		}
	}

	public void GetTriggerCheckTarget(List<EntityHandle> triggerTargetList, int triggerTargetParam1, int triggerTargetParam2, ElementTriggerDataBase triggerData, ElementTriggerDataBase selfData, int targetType)
	{
		triggerTargetList.Clear();
		BaseData baseData = triggerData?.target?.entity?.data;
		if (baseData != null)
		{
			ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(baseData.campType, (triggerTargetParam1 == 1) ? ETargetType.Enemy : ETargetType.Ally);
			ResolveCheckTargets(triggerData, selfData, targetType, triggerTargetParam1, triggerTargetParam2, targetCampType, triggerTargetList);
		}
	}

	private void ResolveEffectTargets(ElementTriggerDataBase triggerData, ElementTriggerDataBase selfData, int targetType, ECampTypeFilter campMask, bool onlyCheck, List<EntityHandle> resultList)
	{
		switch ((ETriggerEffectTargetType)targetType)
		{
		case ETriggerEffectTargetType.Self:
			AddTarget(resultList, triggerData.self);
			break;
		case ETriggerEffectTargetType.Target:
			AddTarget(resultList, triggerData.target);
			break;
		case ETriggerEffectTargetType.Source:
			AddTarget(resultList, triggerData.source);
			break;
		case ETriggerEffectTargetType.Pet:
			AddTarget(resultList, GetPet(triggerData.target));
			break;
		case ETriggerEffectTargetType.SelfPet:
			AddTarget(resultList, GetSelfPet(triggerData.target));
			break;
		case ETriggerEffectTargetType.ControllingPet:
			AddTarget(resultList, GetControllingPet());
			break;
		case ETriggerEffectTargetType.ControllingHero:
			AddTarget(resultList, EntityManager.ControllingEntity);
			break;
		case ETriggerEffectTargetType.PetOwner:
			AddTarget(resultList, GetPetOwner(triggerData.target));
			break;
		case ETriggerEffectTargetType.ClosetEntity:
			AddTarget(resultList, GetClosetEntity(campMask, triggerData.target));
			break;
		case ETriggerEffectTargetType.CurrentMaxHp:
			AddTarget(resultList, GetCurrentMaxHp(campMask));
			break;
		case ETriggerEffectTargetType.CurrentMinHp:
			AddTarget(resultList, GetCurrentMinHp(campMask));
			break;
		case ETriggerEffectTargetType.CurrentMaxHpPercent:
			AddTarget(resultList, GetCurrentMaxHpPercent(campMask));
			break;
		case ETriggerEffectTargetType.CurrentMinHpPercent:
			AddTarget(resultList, GetCurrentMinHpPercent(campMask));
			break;
		case ETriggerEffectTargetType.ElementOwner:
			AddTarget(resultList, selfData.self);
			break;
		case ETriggerEffectTargetType.ElementSource:
			AddTarget(resultList, selfData.source);
			break;
		case ETriggerEffectTargetType.CurEnemyTarget:
			AddTarget(resultList, triggerData.self.entity.data.lockTarget);
			break;
		case ETriggerEffectTargetType.Player:
			AddTarget(resultList, EntityManager.MainPlayer);
			break;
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
			GetAllyKiBo(selfData.self, ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.EnemyKiBo:
			GetEnemyKiBo(selfData.self, ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllyKiBoCard:
			GetAllyKiBoCard(selfData.self, ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.EnemyKiBoCard:
			GetEnemyKiBoCard(selfData.self, ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllyKiBoBattle:
			GetAllyKiBoBattle(selfData.self, ref resultList, onlyCheck);
			break;
		case ETriggerEffectTargetType.EnemyKiBoBattle:
			GetEnemyKiBoBattle(selfData.self, ref resultList, onlyCheck);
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
		}
	}

	private void ResolveCheckTargets(ElementTriggerDataBase triggerData, ElementTriggerDataBase selfData, int targetType, int triggerTargetParam1, int triggerTargetParam2, ECampTypeFilter campMask, List<EntityHandle> resultList)
	{
		switch ((EElementTriggerTargetType)targetType)
		{
		case EElementTriggerTargetType.Self:
			AddTarget(resultList, triggerData.self);
			break;
		case EElementTriggerTargetType.Target:
			AddTarget(resultList, triggerData.target);
			break;
		case EElementTriggerTargetType.Source:
			AddTarget(resultList, triggerData.source);
			break;
		case EElementTriggerTargetType.Pet:
			AddTarget(resultList, GetPet(triggerData.target));
			break;
		case EElementTriggerTargetType.SelfPet:
			AddTarget(resultList, GetSelfPet(triggerData.target));
			break;
		case EElementTriggerTargetType.PetOwner:
			AddTarget(resultList, GetPetOwner(triggerData.target));
			break;
		case EElementTriggerTargetType.ControllingPet:
			AddTarget(resultList, GetControllingPet());
			break;
		case EElementTriggerTargetType.ClosetEntity:
			AddTarget(resultList, GetClosetEntity(campMask, triggerData.target));
			break;
		case EElementTriggerTargetType.CurrentMaxHp:
			AddTarget(resultList, GetCurrentMaxHp(campMask));
			break;
		case EElementTriggerTargetType.CurrentMinHp:
			AddTarget(resultList, GetCurrentMinHp(campMask));
			break;
		case EElementTriggerTargetType.CurrentMaxHpPercent:
			AddTarget(resultList, GetCurrentMaxHpPercent(campMask));
			break;
		case EElementTriggerTargetType.CurrentMinHpPercent:
			AddTarget(resultList, GetCurrentMinHpPercent(campMask));
			break;
		case EElementTriggerTargetType.ControllingHero:
			AddTarget(resultList, EntityManager.ControllingEntity);
			break;
		case EElementTriggerTargetType.Player:
			AddTarget(resultList, EntityManager.MainPlayer);
			break;
		case EElementTriggerTargetType.Summon:
			triggerData.self.GetData<AliveData>().summonProperty.GetSummonedEntities(resultList);
			break;
		case EElementTriggerTargetType.EntitiesInRange:
			GetEntitiesInRange(triggerData.target.entity.data, triggerTargetParam2, campMask, resultList);
			break;
		case EElementTriggerTargetType.AllHero:
			GetAllHero(ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllyHero:
			GetAllyHero(ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllPet:
			GetAllPet(ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllyKiBo:
			GetAllyKiBo(selfData.self, ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.EnemyKiBo:
			GetEnemyKiBo(selfData.self, ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllyKiBoCard:
			GetAllyKiBoCard(selfData.self, ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.EnemyKiBoCard:
			GetEnemyKiBoCard(selfData.self, ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllyKiBoBattle:
			GetAllyKiBoBattle(selfData.self, ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.EnemyKiBoBattle:
			GetEnemyKiBoBattle(selfData.self, ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllEnemy:
			GetAllEnemies(ref resultList, onlyCheck: false, triggerData.target);
			break;
		case EElementTriggerTargetType.BackfieldHeroes:
			GetBackfieldHeroes(ref resultList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.BackfieldPets:
			GetBackfieldPets(ref resultList, onlyCheck: false);
			break;
		}
	}

	private static void AddTarget(List<EntityHandle> resultList, EntityHandle target)
	{
		if (target != null)
		{
			resultList.Add(target);
		}
	}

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

	private EntityHandle GetClosetEntity(ECampTypeFilter campMask, EntityHandle executor)
	{
		MyFloat myFloat = MyFloat.MaxValue;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		BaseData data = executor.entity.data;
		EntityHandle result = null;
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (((uint)campMask & (uint)(1 << (int)entityHandle.entity.data.campType)) != 0 && IsValidTarget(entityHandle) && !IsTargetUnselectable(entityHandle))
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

	private EntityHandle GetCurrentMaxHp(ECampTypeFilter campMask)
	{
		EntityHandle result = null;
		MyFloat myFloat = MyFloat.Zero;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle != null && ((uint)campMask & (uint)(1 << (int)entityHandle.entity.data.campType)) != 0 && IsValidTarget(entityHandle) && entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp > myFloat)
			{
				myFloat = entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp;
				result = entityHandle;
			}
		}
		return result;
	}

	private EntityHandle GetCurrentMinHp(ECampTypeFilter campMask)
	{
		MyFloat myFloat = MyFloat.MaxValue;
		EntityHandle result = null;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle != null && ((uint)campMask & (uint)(1 << (int)entityHandle.entity.data.campType)) != 0 && IsValidTarget(entityHandle) && entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp < myFloat)
			{
				myFloat = entityHandle.GetEntity<AliveEntity>().data.aliveProperty.hp;
				result = entityHandle;
			}
		}
		return result;
	}

	private EntityHandle GetCurrentMaxHpPercent(ECampTypeFilter campMask)
	{
		MyFloat myFloat = MyFloat.Zero;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		EntityHandle result = null;
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle != null && ((uint)campMask & (uint)(1 << (int)entityHandle.entity.data.campType)) != 0 && IsValidTarget(entityHandle))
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

	private EntityHandle GetCurrentMinHpPercent(ECampTypeFilter campMask)
	{
		MyFloat myFloat = MyFloat.MaxValue;
		EntityHandle result = null;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle != null && ((uint)campMask & (uint)(1 << (int)entityHandle.entity.data.campType)) != 0 && IsValidTarget(entityHandle))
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
		m_allAllyKiBos.Clear();
		if (EntityManager.MainPlayer.entity.data.campType == ECampType.Red)
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Red, m_allAllyKiBos);
		}
		else if (EntityManager.MainPlayer.entity.data.campType == ECampType.Blue)
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Blue, m_allAllyKiBos);
		}
		foreach (EntityHandle allAllyKiBo in m_allAllyKiBos)
		{
			AliveEntity entity2 = allAllyKiBo.GetEntity<AliveEntity>();
			if (entity2.isAlive && entity2.data.isMainControl)
			{
				targets.Add(allAllyKiBo);
				if (onlyCheck)
				{
					break;
				}
			}
		}
	}

	private void GetAllyKiBo(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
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
		ECampType eCampType = self.entity.data.campType;
		if (self.entity.data.campType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.None, onlyCheck);
			break;
		case ECampType.Blue:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.None, onlyCheck);
			break;
		}
	}

	private void GetEnemyKiBo(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (self.entity.data.campType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.None, onlyCheck);
			break;
		case ECampType.Blue:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.None, onlyCheck);
			break;
		}
	}

	private void GetAllyKiBoCard(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (self.entity.data.campType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.Card, onlyCheck);
			break;
		case ECampType.Blue:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.Card, onlyCheck);
			break;
		}
	}

	private void GetEnemyKiBoCard(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (self.entity.data.campType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.Card, onlyCheck);
			break;
		case ECampType.Blue:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.Card, onlyCheck);
			break;
		}
	}

	private void GetAllyKiBoBattle(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (self.entity.data.campType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.Battle, onlyCheck);
			break;
		case ECampType.Blue:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.Battle, onlyCheck);
			break;
		}
	}

	private void GetEnemyKiBoBattle(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (self.entity.data.campType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.Battle, onlyCheck);
			break;
		case ECampType.Blue:
			TriggerElementGetTarget.GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.Battle, onlyCheck);
			break;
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

	private void GetEntitiesInRange(BaseData executorData, int distanceParam, ECampTypeFilter campMask, List<EntityHandle> resultList)
	{
		MyFloat myFloat = distanceParam.ToFloat() / 1000;
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			if (entityHandle != null && ((uint)campMask & (uint)(1 << (int)entityHandle.entity.data.campType)) != 0 && IsValidTarget(entityHandle) && !IsTargetUnselectable(entityHandle) && MyVector3.Distance(entityHandle.entity.data.transform.position, executorData.transform.position) <= myFloat)
			{
				resultList.Add(entityHandle);
			}
		}
	}
}
