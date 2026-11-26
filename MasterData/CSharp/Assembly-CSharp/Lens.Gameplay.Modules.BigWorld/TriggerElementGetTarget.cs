using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;

namespace Lens.Gameplay.Modules.BigWorld;

public class TriggerElementGetTarget
{
	public enum ETriggerECheckFactionType
	{
		Friendly,
		Enemy
	}

	private static List<EntityHandle> m_triggerEffectTargetList = new List<EntityHandle>(4);

	private static List<EntityHandle> m_triggerOnlyCheckEffectTargetList = new List<EntityHandle>(1);

	public static void GetTriggerTarget(ElementTriggerDataBase triggerData, ElementTriggerDataBase selfData, int targetType, int factionType, bool onlyCheck, List<EntityHandle> triggerEffectTargetList)
	{
		BaseData data = triggerData.target.entity.data;
		triggerEffectTargetList.Clear();
		ECampType targetFaction = data.campType;
		if (factionType == 1)
		{
			targetFaction = ((data.campType == ECampType.Player) ? ECampType.Monster : ECampType.Player);
		}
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
			entityHandle = GetPet(selfData.target);
			break;
		case ETriggerEffectTargetType.SelfPet:
			entityHandle = GetSelfPet(selfData.target);
			break;
		case ETriggerEffectTargetType.ControllingPet:
			entityHandle = GetControllingPet();
			break;
		case ETriggerEffectTargetType.ControllingHero:
			entityHandle = EntityManager.ControllingEntity;
			break;
		case ETriggerEffectTargetType.PetOwner:
			entityHandle = GetPetOwner(selfData.target);
			break;
		case ETriggerEffectTargetType.ClosetEntity:
			entityHandle = GetClosetEntity(targetFaction, selfData.target);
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
		case ETriggerEffectTargetType.AllHero:
			GetAllHero(ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllyHero:
			GetAllyHero(ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllPet:
			GetAllPet(ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllyKiBo:
			GetAllyKiBo(selfData.self, ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.EnemyKiBo:
			GetEnemyKiBo(selfData.self, ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllyKiBoCard:
			GetAllyKiBoCard(selfData.self, ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.EnemyKiBoCard:
			GetEnemyKiBoCard(selfData.self, ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.AllyKiBoBattle:
			GetAllyKiBoBattle(selfData.self, ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.EnemyKiBoBattle:
			GetEnemyKiBoBattle(selfData.self, ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.CurEnemyTarget:
			entityHandle = triggerData.self.entity.data.lockTarget;
			break;
		case ETriggerEffectTargetType.Player:
			entityHandle = EntityManager.MainPlayer;
			break;
		case ETriggerEffectTargetType.AllEnemy:
			GetAllEnemies(ref triggerEffectTargetList, onlyCheck, selfData.target);
			break;
		case ETriggerEffectTargetType.BackfieldHeroes:
			GetBackfieldHeroes(ref triggerEffectTargetList, onlyCheck);
			break;
		case ETriggerEffectTargetType.BackfieldPets:
			GetBackfieldPets(ref triggerEffectTargetList, onlyCheck);
			break;
		}
		if (entityHandle != null)
		{
			triggerEffectTargetList.Add(entityHandle);
		}
	}

	public static void GetTriggerCheckTarget(List<EntityHandle> triggerTargetList, int triggerTargetParam1, int triggerTargetParam2, ElementTriggerDataBase triggerData, ElementTriggerDataBase selfData, int targetType)
	{
		BaseData data = triggerData.target.entity.data;
		triggerTargetList.Clear();
		ECampType eCampType = data.campType;
		if (triggerTargetParam1 == 1)
		{
			eCampType = ((data.campType == ECampType.Player) ? ECampType.Monster : ECampType.Player);
		}
		EntityHandle entityHandle = null;
		switch ((EElementTriggerTargetType)targetType)
		{
		case EElementTriggerTargetType.Self:
			entityHandle = triggerData.self;
			break;
		case EElementTriggerTargetType.Target:
			entityHandle = triggerData.target;
			break;
		case EElementTriggerTargetType.Source:
			entityHandle = triggerData.source;
			break;
		case EElementTriggerTargetType.Pet:
			entityHandle = GetPet(selfData.target);
			break;
		case EElementTriggerTargetType.SelfPet:
			entityHandle = GetSelfPet(selfData.target);
			break;
		case EElementTriggerTargetType.PetOwner:
			entityHandle = GetPetOwner(selfData.target);
			break;
		case EElementTriggerTargetType.ControllingPet:
			entityHandle = GetControllingPet();
			break;
		case EElementTriggerTargetType.ClosetEntity:
			entityHandle = GetClosetEntity(eCampType, selfData.target);
			break;
		case EElementTriggerTargetType.EntitiesInRange:
		{
			MyFloat myFloat = triggerTargetParam2.ToFloat() / 1000;
			List<EntityHandle> allEntities = EntityManager.GetAllEntities();
			for (int i = 0; i < allEntities.Count; i++)
			{
				EntityHandle entityHandle2 = allEntities.get_Item(i);
				if (entityHandle2 != null && entityHandle2.entity.data.campType == eCampType && IsValidTarget(entityHandle2) && !IsTargetUnselectable(entityHandle2) && MyVector3.Distance(entityHandle2.entity.data.transform.position, data.transform.position) <= myFloat)
				{
					triggerTargetList.Add(entityHandle2);
				}
			}
			break;
		}
		case EElementTriggerTargetType.CurrentMaxHp:
			entityHandle = GetCurrentMaxHp(eCampType);
			break;
		case EElementTriggerTargetType.CurrentMinHp:
			entityHandle = GetCurrentMinHp(eCampType);
			break;
		case EElementTriggerTargetType.CurrentMaxHpPercent:
			entityHandle = GetCurrentMaxHpPercent(eCampType);
			break;
		case EElementTriggerTargetType.CurrentMinHpPercent:
			entityHandle = GetCurrentMinHpPercent(eCampType);
			break;
		case EElementTriggerTargetType.AllHero:
			GetAllHero(ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllyHero:
			GetAllyHero(ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllPet:
			GetAllPet(ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllyKiBo:
			GetAllyKiBo(selfData.self, ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.EnemyKiBo:
			GetEnemyKiBo(selfData.self, ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllyKiBoCard:
			GetAllyKiBoCard(selfData.self, ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.EnemyKiBoCard:
			GetEnemyKiBoCard(selfData.self, ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllyKiBoBattle:
			GetAllyKiBoBattle(selfData.self, ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.EnemyKiBoBattle:
			GetEnemyKiBoBattle(selfData.self, ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.AllEnemy:
			GetAllEnemies(ref triggerTargetList, onlyCheck: false, selfData.target);
			break;
		case EElementTriggerTargetType.BackfieldHeroes:
			GetBackfieldHeroes(ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.BackfieldPets:
			GetBackfieldPets(ref triggerTargetList, onlyCheck: false);
			break;
		case EElementTriggerTargetType.ControllingHero:
			entityHandle = EntityManager.ControllingEntity;
			break;
		case EElementTriggerTargetType.Player:
			entityHandle = EntityManager.MainPlayer;
			break;
		case EElementTriggerTargetType.Summon:
			triggerData.self.GetData<AliveData>().summonProperty.GetSummonedEntities(triggerTargetList);
			break;
		}
		if (entityHandle != null)
		{
			triggerTargetList.Add(entityHandle);
		}
	}

	public static bool IsPlayerCampTarget(int targetType)
	{
		switch ((EElementTriggerTargetType)targetType)
		{
		case EElementTriggerTargetType.ControllingHero:
		case EElementTriggerTargetType.PetOwner:
		case EElementTriggerTargetType.SelfPet:
		case EElementTriggerTargetType.AllHero:
		case EElementTriggerTargetType.Pet:
		case EElementTriggerTargetType.ControllingPet:
		case EElementTriggerTargetType.AllPet:
		case EElementTriggerTargetType.AllyKiBo:
		case EElementTriggerTargetType.BackfieldHeroes:
		case EElementTriggerTargetType.BackfieldPets:
		case EElementTriggerTargetType.Player:
		case EElementTriggerTargetType.AllyHero:
			return true;
		default:
			return false;
		}
	}

	public static bool IsPlayerCampEntity(AliveData aliveData)
	{
		if (aliveData == null)
		{
			return false;
		}
		if (aliveData is PlayerData || aliveData is HeroData || aliveData is PetData)
		{
			return true;
		}
		return false;
	}

	public static bool IsPlayerCampTargetEntity(AliveData aliveData, int targetType, AliveData targetData)
	{
		if (!IsPlayerCampEntity(aliveData) || !IsPlayerCampTarget(targetType))
		{
			return true;
		}
		switch ((EElementTriggerTargetType)targetType)
		{
		case EElementTriggerTargetType.ControllingHero:
		case EElementTriggerTargetType.PetOwner:
		case EElementTriggerTargetType.SelfPet:
		case EElementTriggerTargetType.AllHero:
		case EElementTriggerTargetType.Pet:
		case EElementTriggerTargetType.ControllingPet:
		case EElementTriggerTargetType.AllPet:
		case EElementTriggerTargetType.AllyKiBo:
		case EElementTriggerTargetType.BackfieldHeroes:
		case EElementTriggerTargetType.BackfieldPets:
		case EElementTriggerTargetType.Player:
		case EElementTriggerTargetType.AllyHero:
			return true;
		default:
			return false;
		}
	}

	private static bool IsTargetUnselectable(EntityHandle handle)
	{
		AliveData aliveData = handle.GetEntity<AliveEntity>()?.data;
		if (aliveData != null)
		{
			EEntityType entityType = aliveData.entityType;
			if ((entityType == EEntityType.Hero || entityType == EEntityType.Monster || entityType == EEntityType.Pet || entityType == EEntityType.KiBo || entityType == EEntityType.KiBoMonster) && aliveData.aliveState == EEntityAliveState.Alive && !(aliveData.aliveProperty.hp <= 0f) && aliveData.banishProperty.canBeSelected && aliveData.active)
			{
				return !aliveData.controlProperty.show;
			}
		}
		return true;
	}

	private static bool IsValidTarget(EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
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

	private static EntityHandle GetPet(EntityHandle executor)
	{
		EntityHandle entityHandle = GetSelfPet(executor);
		if (entityHandle == null)
		{
			entityHandle = GetControllingPet();
		}
		return entityHandle;
	}

	private static EntityHandle GetSelfPet(EntityHandle executor)
	{
		if (executor.entity.data.entityType != EEntityType.Hero)
		{
			return null;
		}
		return (executor.entity.data as HeroData)?.petEntity;
	}

	private static EntityHandle GetControllingPet()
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

	private static EntityHandle GetPetOwner(EntityHandle executor)
	{
		if (executor.entity.data.entityType != EEntityType.Pet)
		{
			return null;
		}
		return (executor.entity.data as PetData)?.heroEntity ?? null;
	}

	private static EntityHandle GetClosetEntity(ECampType targetFaction, EntityHandle executor)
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

	private static EntityHandle GetCurrentMaxHp(ECampType targetFaction)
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

	private static EntityHandle GetCurrentMinHp(ECampType targetFaction)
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

	private static EntityHandle GetCurrentMaxHpPercent(ECampType targetFaction)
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

	private static EntityHandle GetCurrentMinHpPercent(ECampType targetFaction)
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

	private static void GetAllHero(ref List<EntityHandle> targets, bool onlyCheck)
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

	private static void GetAllyHero(ref List<EntityHandle> targets, bool onlyCheck)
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

	private static void GetAllPet(ref List<EntityHandle> targets, bool onlyCheck)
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
		if (KiboDuelDefine.SelfCamp == ECampType.Red)
		{
			EntityManager.GetKiBoList(ECampTypeFilter.Red, list);
		}
		else if (KiboDuelDefine.SelfCamp == ECampType.Blue)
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

	private static void GetAllyKiBo(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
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
		if (eCampType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.None, onlyCheck);
			break;
		case ECampType.Blue:
			GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.None, onlyCheck);
			break;
		}
	}

	private static void GetEnemyKiBo(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (eCampType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.None, onlyCheck);
			break;
		case ECampType.Blue:
			GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.None, onlyCheck);
			break;
		}
	}

	private static void GetAllyKiBoCard(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (eCampType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.Card, onlyCheck);
			break;
		case ECampType.Blue:
			GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.Card, onlyCheck);
			break;
		}
	}

	private static void GetEnemyKiBoCard(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (eCampType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.Card, onlyCheck);
			break;
		case ECampType.Blue:
			GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.Card, onlyCheck);
			break;
		}
	}

	private static void GetAllyKiBoBattle(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (eCampType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.Battle, onlyCheck);
			break;
		case ECampType.Blue:
			GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.Battle, onlyCheck);
			break;
		}
	}

	private static void GetEnemyKiBoBattle(EntityHandle self, ref List<EntityHandle> targets, bool onlyCheck)
	{
		ECampType eCampType = self.entity.data.campType;
		if (eCampType == ECampType.None)
		{
			eCampType = KiboDuelDefine.SelfCamp;
		}
		switch (eCampType)
		{
		case ECampType.Red:
			GetKiBoList(ECampTypeFilter.Blue, targets, KiBoCardProperty.State.Battle, onlyCheck);
			break;
		case ECampType.Blue:
			GetKiBoList(ECampTypeFilter.Red, targets, KiBoCardProperty.State.Battle, onlyCheck);
			break;
		}
	}

	public static void GetKiBoList(ECampTypeFilter campTypeFilter, List<EntityHandle> kiBoEntities, KiBoCardProperty.State cardState, bool check)
	{
		foreach (EntityHandle kiBoEntity in EntityManager.GetKiBoEntityList())
		{
			if (kiBoEntity.entity is AliveEntity { isAlive: not false } aliveEntity && aliveEntity.data.kiBoCardProperty != null && (cardState == KiBoCardProperty.State.None || aliveEntity.data.kiBoCardProperty.state == cardState) && (int)((uint)(1 << (int)kiBoEntity.entity.data.campType) & (uint)campTypeFilter) > 0)
			{
				if (kiBoEntities != null && !kiBoEntities.Contains(kiBoEntity))
				{
					kiBoEntities.Add(kiBoEntity);
				}
				if (check)
				{
					break;
				}
			}
		}
	}

	private static void GetAllEnemies(ref List<EntityHandle> targets, bool onlyCheck, EntityHandle executor)
	{
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(executor.entity.data.campType, ETargetType.Enemy);
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity.entity is AliveEntity aliveEntity && ((uint)targetCampType & (uint)(1 << (int)aliveEntity.data.campType)) != 0 && aliveEntity.data.transform.gameObject.activeInHierarchy)
			{
				targets.Add(allEntity);
			}
			if (onlyCheck)
			{
				break;
			}
		}
	}

	private static void GetBackfieldHeroes(ref List<EntityHandle> targets, bool onlyCheck)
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

	private static void GetBackfieldPets(ref List<EntityHandle> targets, bool onlyCheck)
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
