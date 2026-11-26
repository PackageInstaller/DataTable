using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.UI;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(600)]
public class InjectToOwnElementBehavior : SkillBehaviorBase
{
	private EntityHandle m_entity;

	private ConfigInjectToOwnElementBehaviorData m_data;

	private List<EntityHandle> m_targets = new List<EntityHandle>();

	private EEntityElementalType m_elementalType = EEntityElementalType.All;

	private List<(int, ulong)> m_elementUniqueIds = new List<(int, ulong)>();

	public override string behaviorName { get; set; } = "InjectToOwnElementBehavior";

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_entity = entity;
		m_data = data.ReadAs<ConfigInjectToOwnElementBehaviorData>();
		m_elementalType = m_data.elementalType;
		if (m_elementalType == 0)
		{
			m_elementalType = EEntityElementalType.All;
		}
		m_elementUniqueIds.Clear();
	}

	public override void Start()
	{
		base.Start();
		m_elementUniqueIds.Clear();
		List<EntityHandle> injectTargets = GetInjectTargets(m_data);
		for (int i = 0; i < m_data.elementDataList.Count; i++)
		{
			for (int j = 0; j < injectTargets.Count; j++)
			{
				AliveEntity aliveEntity = injectTargets.get_Item(j).entity as AliveEntity;
				if (aliveEntity == null || !aliveEntity.IsValid() || aliveEntity.data.elementProperty == null)
				{
					continue;
				}
				EntityHandle entityHandle = ((m_entity.GetEntity<AliveEntity>().data.GetOwner() != null) ? m_entity.GetEntity<AliveEntity>().data.GetOwner() : m_entity);
				EntityHandle attacker = entityHandle;
				if (m_data.useSelfSource)
				{
					attacker = m_entity;
				}
				if (aliveEntity is IndependentEntity independentEntity && independentEntity.data.owner != null)
				{
					aliveEntity = independentEntity.data.owner.GetEntity<AliveEntity>();
				}
				if (aliveEntity.data.entityType == EEntityType.Player || aliveEntity.data.entityType == EEntityType.WeatherEntity || aliveEntity.data.elementProperty.HasTargetElementType(m_elementalType))
				{
					int originalSkillId = m_entity.GetEntity<AliveEntity>().data.skillProperty.GetOriginalSkillId(((ISkillBehavior)this).skillId);
					IElement element = ElementRuntimeTypeMap.ParseToElement(m_data.elementDataList[i]);
					if (element == null)
					{
						MJLog.LogError("存在空元素 技能Id:{0}", skillId, ELogModule.Element);
						return;
					}
					element?.SetExecutor(attacker, injectTargets.get_Item(j), entityHandle);
					element?.Parse(ConfigUObjectTable.GetConfigObject(m_data.elementDataList[i]), new SkillSourceStruct(originalSkillId, skillIndex), CreateRelatedVerifyInfo(refreshBattleIndex: false));
					if (element is LinkElement linkElement)
					{
						linkElement.SetCollisionTargets(m_targets);
					}
					element.RemoveWhenSwitchClient = m_data.removeElementOnEnd;
					injectTargets.get_Item(j).entity.Execute(element);
					if (!element.free)
					{
						m_elementUniqueIds.Add((injectTargets.get_Item(j).entity.data.entityId, element.uniqueId));
					}
				}
			}
		}
		m_entity.entity.InjectClear();
	}

	private List<EntityHandle> GetInjectTargets(ConfigInjectToOwnElementBehaviorData data)
	{
		m_targets.Clear();
		EDirectInjectTargetType directInjectTargetType = data.directInjectTargetType;
		ECampType campType = m_entity.entity.data.campType;
		switch (directInjectTargetType)
		{
		case EDirectInjectTargetType.Self:
			m_targets.Add(m_entity);
			break;
		case EDirectInjectTargetType.ControllingHero:
			m_targets.Add(EntityManager.ControllingEntity);
			break;
		case EDirectInjectTargetType.ControllingPet:
			if (EntityManager.ControllingEntity.entity.data is HeroData heroData)
			{
				if (heroData.petEntity != null)
				{
					m_targets.Add(heroData.petEntity);
				}
			}
			else if (EntityManager.ControllingEntity.entity.data is MountData { rider: not null } mountData && mountData.rider.entity is HeroEntity heroEntity && heroEntity.data.petEntity != null)
			{
				m_targets.Add(heroEntity.data.petEntity);
			}
			break;
		case EDirectInjectTargetType.AllHero:
			foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
			{
				AliveEntity entity3 = allHero.GetEntity<AliveEntity>();
				if (entity3.isAlive && entity3.data.isMainControl)
				{
					m_targets.Add(allHero);
				}
			}
			break;
		case EDirectInjectTargetType.AllyHero:
			foreach (EntityHandle allHero2 in EntityManager.GetAllHeroes())
			{
				if (allHero2.GetEntity<AliveEntity>().isAlive)
				{
					m_targets.Add(allHero2);
				}
			}
			break;
		case EDirectInjectTargetType.AllPet:
		{
			foreach (EntityHandle allPet in EntityManager.GetAllPets())
			{
				AliveEntity entity = allPet.GetEntity<AliveEntity>();
				if (entity.isAlive && entity.data.isMainControl)
				{
					m_targets.Add(allPet);
				}
			}
			List<EntityHandle> list3 = new List<EntityHandle>();
			switch (campType)
			{
			case ECampType.Blue:
				EntityManager.GetKiBoList(ECampTypeFilter.Blue, list3);
				break;
			case ECampType.Red:
				EntityManager.GetKiBoList(ECampTypeFilter.Red, list3);
				break;
			}
			foreach (EntityHandle item in list3)
			{
				AliveEntity entity2 = item.GetEntity<AliveEntity>();
				if (entity2.isAlive && entity2.data.isMainControl)
				{
					m_targets.Add(item);
				}
			}
			break;
		}
		case EDirectInjectTargetType.AllyKiBo:
		{
			foreach (EntityHandle allPet2 in EntityManager.GetAllPets())
			{
				if (allPet2.GetEntity<AliveEntity>().isAlive)
				{
					m_targets.Add(allPet2);
				}
			}
			List<EntityHandle> list4 = new List<EntityHandle>();
			switch (campType)
			{
			case ECampType.Blue:
				EntityManager.GetKiBoList(ECampTypeFilter.Blue, list4);
				break;
			case ECampType.Red:
				EntityManager.GetKiBoList(ECampTypeFilter.Red, list4);
				break;
			}
			foreach (EntityHandle item2 in list4)
			{
				if (item2.GetEntity<AliveEntity>().isAlive)
				{
					m_targets.Add(item2);
				}
			}
			break;
		}
		case EDirectInjectTargetType.EnemyKiBo:
		{
			List<EntityHandle> list2 = new List<EntityHandle>();
			if (EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.campType == ECampType.Red)
			{
				EntityManager.GetKiBoList(ECampTypeFilter.Blue, list2);
			}
			else if (EntityManager.MainPlayer.GetEntity<AliveEntity>().data.campType == ECampType.Blue)
			{
				EntityManager.GetKiBoList(ECampTypeFilter.Red, list2);
			}
			m_targets.AddRange(list2);
			break;
		}
		case EDirectInjectTargetType.PetOwner:
			if (m_entity.entity is PetEntity petEntity && petEntity.data.heroEntity != null)
			{
				m_targets.Add(petEntity.data.heroEntity);
			}
			break;
		case EDirectInjectTargetType.SelfPet:
			if (m_entity.entity is HeroEntity heroEntity3 && heroEntity3.data.petEntity != null)
			{
				m_targets.Add(heroEntity3.data.petEntity);
			}
			break;
		case EDirectInjectTargetType.Pet:
			if (m_entity.entity.data is HeroData heroData2)
			{
				if (heroData2.petEntity != null)
				{
					m_targets.Add(heroData2.petEntity);
				}
			}
			else if (EntityManager.ControllingEntity.entity.data is HeroData heroData3)
			{
				if (heroData3.petEntity != null)
				{
					m_targets.Add(heroData3.petEntity);
				}
			}
			else if (EntityManager.ControllingEntity.entity.data is MountData { rider: not null } mountData2 && mountData2.rider.entity is HeroEntity heroEntity2 && heroEntity2.data.petEntity != null)
			{
				m_targets.Add(heroEntity2.data.petEntity);
			}
			break;
		case EDirectInjectTargetType.CurrentMaxHp:
		{
			MyFloat myFloat3 = MyFloat.Zero;
			List<EntityHandle> allEntities2 = EntityManager.GetAllEntities();
			EntityHandle entityHandle2 = null;
			for (int num = 0; num < allEntities2.Count; num++)
			{
				if (allEntities2.get_Item(num)?.entity is AliveEntity aliveEntity3 && aliveEntity3.data.campType == campType && IsValidTarget(allEntities2.get_Item(num)) && aliveEntity3.data.aliveProperty.hp > myFloat3)
				{
					myFloat3 = aliveEntity3.data.aliveProperty.hp;
					entityHandle2 = allEntities2.get_Item(num);
				}
			}
			if (entityHandle2 != null)
			{
				m_targets.Add(entityHandle2);
			}
			break;
		}
		case EDirectInjectTargetType.CurrentMinHp:
		{
			MyFloat myFloat6 = MyFloat.MaxValue;
			EntityHandle entityHandle5 = null;
			List<EntityHandle> allEntities5 = EntityManager.GetAllEntities();
			for (int num6 = 0; num6 < allEntities5.Count; num6++)
			{
				if (allEntities5.get_Item(num6)?.entity is AliveEntity aliveEntity6 && aliveEntity6.data.campType == campType && IsValidTarget(allEntities5.get_Item(num6)) && aliveEntity6.data.aliveProperty.hp < myFloat6)
				{
					myFloat6 = aliveEntity6.data.aliveProperty.hp;
					entityHandle5 = allEntities5.get_Item(num6);
				}
			}
			if (entityHandle5 != null)
			{
				m_targets.Add(entityHandle5);
			}
			break;
		}
		case EDirectInjectTargetType.CurrentMaxHpPercent:
		{
			MyFloat myFloat5 = MyFloat.Zero;
			EntityHandle entityHandle4 = null;
			List<EntityHandle> allEntities4 = EntityManager.GetAllEntities();
			for (int num4 = 0; num4 < allEntities4.Count; num4++)
			{
				if (allEntities4.get_Item(num4)?.entity is AliveEntity aliveEntity5 && aliveEntity5.data.campType == campType && IsValidTarget(allEntities4.get_Item(num4)))
				{
					float num5 = aliveEntity5.data.aliveProperty.hp / aliveEntity5.data.aliveProperty.maxHp;
					if (num5 > myFloat5)
					{
						myFloat5 = num5;
						entityHandle4 = allEntities4.get_Item(num4);
					}
				}
			}
			if (entityHandle4 != null)
			{
				m_targets.Add(entityHandle4);
			}
			break;
		}
		case EDirectInjectTargetType.CurrentMinHpPercent:
		{
			MyFloat myFloat4 = MyFloat.MaxValue;
			EntityHandle entityHandle3 = null;
			List<EntityHandle> allEntities3 = EntityManager.GetAllEntities();
			for (int num2 = 0; num2 < allEntities3.Count; num2++)
			{
				if (allEntities3.get_Item(num2)?.entity is AliveEntity aliveEntity4 && aliveEntity4.data.campType == campType && IsValidTarget(allEntities3.get_Item(num2)))
				{
					float num3 = aliveEntity4.data.aliveProperty.hp / aliveEntity4.data.aliveProperty.maxHp;
					if (num3 < myFloat4)
					{
						myFloat4 = num3;
						entityHandle3 = allEntities3.get_Item(num2);
					}
				}
			}
			if (entityHandle3 != null)
			{
				m_targets.Add(entityHandle3);
			}
			break;
		}
		case EDirectInjectTargetType.ClosetEntity:
		{
			MyFloat myFloat = MyFloat.MaxValue;
			List<EntityHandle> allEntities = EntityManager.GetAllEntities();
			EntityHandle entityHandle = null;
			for (int n = 0; n < allEntities.Count; n++)
			{
				AliveEntity aliveEntity2 = allEntities.get_Item(n)?.entity as AliveEntity;
				if (aliveEntity2.data.campType == campType && IsValidTarget(allEntities.get_Item(n)))
				{
					MyFloat myFloat2 = MyVector3.Distance(aliveEntity2.data.transform.position, m_entity.entity.transform.position);
					if (myFloat2 < myFloat)
					{
						myFloat = myFloat2;
						entityHandle = allEntities.get_Item(n);
					}
				}
			}
			if (entityHandle != null)
			{
				m_targets.Add(entityHandle);
			}
			break;
		}
		case EDirectInjectTargetType.Player:
			switch (campType)
			{
			case ECampType.Blue:
			{
				KiBoFieldEntity kiBoFieldEntity2 = BattleManager.kiBoFieldEntity?.GetEntity<KiBoFieldEntity>();
				if (kiBoFieldEntity2 != null && kiBoFieldEntity2.IsValid())
				{
					m_targets.Add(kiBoFieldEntity2.data.bluePlayer);
				}
				break;
			}
			case ECampType.Red:
			{
				KiBoFieldEntity kiBoFieldEntity = BattleManager.kiBoFieldEntity?.GetEntity<KiBoFieldEntity>();
				if (kiBoFieldEntity != null && kiBoFieldEntity.IsValid())
				{
					m_targets.Add(kiBoFieldEntity.data.redPlayer);
				}
				break;
			}
			default:
				m_targets.Add(EntityManager.MainPlayer);
				break;
			}
			break;
		case EDirectInjectTargetType.AllEntitiesWithoutSelf:
			foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
			{
				if (allEntity != null && allEntity != m_entity && BattleManager.IsInBattle(allEntity))
				{
					m_targets.Add(allEntity);
				}
			}
			break;
		case EDirectInjectTargetType.AllEnemies:
		{
			ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(m_entity.entity.data.campType, ETargetType.Enemy);
			foreach (EntityHandle allEntity2 in EntityManager.GetAllEntities())
			{
				if (allEntity2?.entity is AliveEntity aliveEntity && ((uint)targetCampType & (uint)(1 << (int)aliveEntity.data.campType)) != 0)
				{
					m_targets.Add(allEntity2);
				}
			}
			break;
		}
		case EDirectInjectTargetType.AllAlly:
		{
			ECampTypeFilter targetCampType2 = LockUtility.GetTargetCampType(m_entity.entity.data.campType, ETargetType.Ally);
			foreach (EntityHandle allEntity3 in EntityManager.GetAllEntities())
			{
				if (allEntity3?.entity is AliveEntity aliveEntity7 && ((uint)targetCampType2 & (uint)(1 << (int)aliveEntity7.data.campType)) != 0)
				{
					m_targets.Add(allEntity3);
				}
			}
			break;
		}
		case EDirectInjectTargetType.KiBoCard:
		{
			ECampTypeFilter eCampTypeFilter = ECampTypeFilter.Blue;
			switch (m_data.injectCardType)
			{
			case InjectToOwnElementBehaviorData.EInjectCardType.Enemy:
				if (m_entity.entity.data.campType == ECampType.Blue)
				{
					eCampTypeFilter = ECampTypeFilter.Red;
				}
				else if (m_entity.entity.data.campType == ECampType.Red)
				{
					eCampTypeFilter = ECampTypeFilter.Blue;
				}
				break;
			case InjectToOwnElementBehaviorData.EInjectCardType.Self:
				if (m_entity.entity.data.campType == ECampType.Blue)
				{
					eCampTypeFilter = ECampTypeFilter.Blue;
				}
				else if (m_entity.entity.data.campType == ECampType.Red)
				{
					eCampTypeFilter = ECampTypeFilter.Red;
				}
				break;
			}
			if (Macro.IsKiboRingSimulator)
			{
				if ((eCampTypeFilter & ECampTypeFilter.Blue) != 0)
				{
					List<KiboDuelFormationPetInfo> cardList = AzurWorld.KiboArenaSystemMgr.cardList;
					for (int i = 0; i < cardList.Count; i++)
					{
						KiboDuelFormationPetInfo kiboDuelFormationPetInfo = cardList.get_Item(i);
						if (((uint)m_data.injectCardIndex & (uint)(1 << i)) != 0)
						{
							EntityHandle cardKiBo = KiboDuelSimulatorManager.instance.GetCardKiBo(ECampType.Blue, kiboDuelFormationPetInfo.guid);
							if (cardKiBo != null)
							{
								m_targets.Add(cardKiBo);
							}
						}
					}
				}
				else
				{
					if ((eCampTypeFilter & ECampTypeFilter.Red) == 0)
					{
						break;
					}
					List<AliveProperty.KiBoInfo> currentKiBoCardList = KiboDuelSimulatorManager.instance.redKiBoRingSimulatorCardGroup.currentKiBoCardList;
					for (int j = 0; j < currentKiBoCardList.Count; j++)
					{
						AliveProperty.KiBoInfo kiBoInfo = currentKiBoCardList.get_Item(j);
						if (((uint)m_data.injectCardIndex & (uint)(1 << j)) != 0)
						{
							EntityHandle cardKiBo2 = KiboDuelSimulatorManager.instance.GetCardKiBo(ECampType.Red, kiBoInfo.cardUid);
							if (cardKiBo2 != null)
							{
								m_targets.Add(cardKiBo2);
							}
						}
					}
				}
			}
			else if (m_data.injectCardType == InjectToOwnElementBehaviorData.EInjectCardType.Self)
			{
				if (StoreManager.GetStore<KiboArenaStore>() == null)
				{
					break;
				}
				List<ulong> arenaPetguids = StoreManager.GetStore<KiboArenaStore>().ArenaPetguids;
				for (int k = 0; k < arenaPetguids.Count; k++)
				{
					if (((uint)m_data.injectCardIndex & (uint)(1 << k)) != 0)
					{
						EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(arenaPetguids.get_Item(k));
						if (kiBoBySourcePetUid != null)
						{
							m_targets.Add(kiBoBySourcePetUid);
						}
					}
				}
			}
			else
			{
				if (m_data.injectCardType != InjectToOwnElementBehaviorData.EInjectCardType.Enemy)
				{
					break;
				}
				List<ulong> list = ListPool<ulong>.Get();
				list?.Clear();
				List<ulong> allEnemyPetGuid = StoreManager.GetStore<KiboArenaStore>().allEnemyPetGuid;
				for (int l = 0; l < allEnemyPetGuid.Count; l++)
				{
					EntityHandle kiBoBySourcePetUid2 = EntityManager.GetKiBoBySourcePetUid(allEnemyPetGuid.get_Item(l));
					if (kiBoBySourcePetUid2 != null && kiBoBySourcePetUid2.GetData<AliveData>().kiBoCardProperty.state == KiBoCardProperty.State.Card)
					{
						list.Add(allEnemyPetGuid.get_Item(l));
					}
				}
				for (int m = 0; m < list.Count; m++)
				{
					if (((uint)m_data.injectCardIndex & (uint)(1 << m)) != 0)
					{
						EntityHandle kiBoBySourcePetUid3 = EntityManager.GetKiBoBySourcePetUid(list.get_Item(m));
						if (kiBoBySourcePetUid3 != null)
						{
							m_targets.Add(kiBoBySourcePetUid3);
						}
					}
				}
				ListPool<ulong>.Release(list);
			}
			break;
		}
		case EDirectInjectTargetType.WeatherEntity:
			m_targets.Add(KiboDuelAPI.GetWeatherEntity());
			break;
		}
		return m_targets;
	}

	private bool IsValidTarget(EntityHandle entity)
	{
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Throwable)
		{
			return false;
		}
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Formation)
		{
			return false;
		}
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.Player)
		{
			return false;
		}
		if (entity.GetEntity<AliveEntity>().data.entityType == EEntityType.AICommander)
		{
			return false;
		}
		return true;
	}

	public override void End()
	{
		base.End();
		if (m_data.removeElementOnEnd)
		{
			(int, ulong)[] array = m_elementUniqueIds.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				(int, ulong) tuple = array[i];
				AliveElementSystem.FreeElementByUniqueID(tuple.Item2, tuple.Item1);
			}
			m_elementUniqueIds.Clear();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_entity = null;
		m_data = default;
		m_targets.Clear();
		m_elementUniqueIds.Clear();
	}
}
