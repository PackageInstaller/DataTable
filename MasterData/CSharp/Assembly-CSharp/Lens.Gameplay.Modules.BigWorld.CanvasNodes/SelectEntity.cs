using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/单位选择")]
[Description("根据选取规则将目标Entity保存至指定的黑板变量中")]
[Name("Entity选择", 0)]
public class SelectEntity : ActionTask
{
	public enum SelectRule
	{
		[InspectorName("玩家主控单位")]
		MainPlayer,
		[InspectorName("玩家当前目标")]
		MainPlayerTarget,
		[InspectorName("Entity当前锁定目标")]
		EntityCurrentTarget,
		[InspectorName("自身")]
		SelfEntity,
		[InspectorName("拥有者")]
		Owner,
		[InspectorName("最近的敌人[按玩家位置计算]")]
		NearestEnemy,
		[InspectorName("编队内角色")]
		FormationIndex
	}

	[Name("选取规则", 0)]
	public SelectRule rule;

	[ShowIf("rule", 5, false)]
	[Name("最近的敌人搜索最大距离", 0)]
	public BBParameter<float> nearestEnemyDis;

	[Name("自动时间脱锁开启", 0)]
	public BBParameter<bool> unlockTimeOpen;

	[Name("自动距离脱锁开启", 0)]
	public BBParameter<bool> unlockDisOpen;

	[ShowIf("unlockTimeOpenInt", 1, false)]
	[Name("自动脱锁时间", 0)]
	public BBParameter<float> unlockTime;

	[ShowIf("unlockDisOpenInt", 1, false)]
	[Name("自动脱锁距离[按玩家位置计算]", 0)]
	public BBParameter<float> unlockDis;

	[ShowIf("rule", 6, false)]
	[Name("编队内index", 0)]
	public int formationIndex;

	[ShowIf("rule", 2, false)]
	[BlackboardOnly]
	[Name("Entity", 0)]
	public BBParameter<EntityWrap> entityParam;

	[Name("选取结果", 0)]
	[BlackboardOnly]
	[RequiredField]
	public BBParameter<EntityWrap> result;

	private float m_resultTime;

	private bool isRegister;

	private int lastHeroEntityId;

	protected override string info => $"保存[{rule.ToName()}]至[{result}]";

	private int unlockTimeOpenInt
	{
		get
		{
			if (!unlockTimeOpen.value)
			{
				return 0;
			}
			return 1;
		}
	}

	private int unlockDisOpenInt
	{
		get
		{
			if (!unlockDisOpen.value)
			{
				return 0;
			}
			return 1;
		}
	}

	protected override void OnExecute()
	{
		EntityWrap entityWrap = new EntityWrap
		{
			tag = (int)rule
		};
		switch (rule)
		{
		case SelectRule.MainPlayer:
			entityWrap.entity = EntityManager.ControllingEntity;
			entityWrap.isMain = true;
			result.value = entityWrap;
			break;
		case SelectRule.MainPlayerTarget:
			if (EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.mountEntity != null && EntityManager.ControllingEntity == EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.mountEntity)
			{
				entityWrap.entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>().data?.mountEntity.GetEntity<MountEntity>().data?.lockTarget;
			}
			else
			{
				entityWrap.entity = EntityManager.MainPlayer?.GetEntity<PlayerEntity>().data?.lockTarget;
			}
			CheckUnlock(in entityWrap);
			Counterattack();
			break;
		case SelectRule.EntityCurrentTarget:
			entityWrap.entity = entityParam.value.entity.GetEntity<AliveEntity>().data.lockTarget;
			CheckUnlock(in entityWrap);
			Counterattack();
			break;
		case SelectRule.SelfEntity:
			if (unitId != 0)
			{
				entityWrap.unitId = unitId;
			}
			else
			{
				entityWrap.entity = entity;
			}
			result.value = entityWrap;
			break;
		case SelectRule.Owner:
			if (entity.entity is PetEntity petEntity2)
			{
				entityWrap.entity = petEntity2.data.heroEntity;
			}
			else
			{
				if (entity.GetEntity<AliveEntity>().data.summonProperty.owner == null)
				{
					result.value = entityWrap;
					EndAction(success: false);
					return;
				}
				entityWrap.entity = entity.GetEntity<AliveEntity>().data.summonProperty.owner;
			}
			result.value = entityWrap;
			break;
		case SelectRule.NearestEnemy:
		{
			if (result.value.entity != null && result.value.tag != 5)
			{
				EndAction(success: false);
				return;
			}
			AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
			if (entity.entity is PetEntity petEntity)
			{
				aliveEntity = petEntity.data.heroEntity.GetEntity<AliveEntity>();
			}
			if (aliveEntity == null || !aliveEntity.IsValid())
			{
				EndAction(success: false);
				return;
			}
			List<EntityHandle> allEntitiesByCampMask = EntityManager.GetAllEntitiesByCampMask(LockUtility.GetTargetCampType(aliveEntity.data.campType, ETargetType.Enemy));
			float num = MyMath.Sqr(nearestEnemyDis.value);
			foreach (EntityHandle item in allEntitiesByCampMask)
			{
				if (item.GetEntity<AliveEntity>().data.entityType == EEntityType.Monster && item.GetEntity<AliveEntity>().data.banishProperty.canBeSelected && item.GetEntity<AliveEntity>().data.active)
				{
					float num2 = Vector3.SqrMagnitude(aliveEntity.transform.position - item.entity.transform.position);
					if (num2 <= num)
					{
						num = num2;
						entityWrap.entity = item;
					}
				}
			}
			CheckUnlock(in entityWrap);
			Counterattack();
			break;
		}
		case SelectRule.FormationIndex:
			entityWrap.entity = AzurWorld.playerMgr.myPlayerData.GetHeroEntity(formationIndex);
			result.value = entityWrap;
			break;
		}
		EndAction();
	}

	private void CheckUnlock(in EntityWrap entityWrap)
	{
		if (entityWrap.entity != null)
		{
			m_resultTime = TimeManager.globalTime;
			result.value = entityWrap;
			return;
		}
		if (!unlockTimeOpen.value && !unlockDisOpen.value)
		{
			result.value = entityWrap;
			m_resultTime = TimeManager.globalTime;
			return;
		}
		if (unlockTimeOpen.value && TimeManager.globalTime - m_resultTime >= unlockTime.value)
		{
			result.value = entityWrap;
			m_resultTime = TimeManager.globalTime;
		}
		if (!unlockDisOpen.value || result.value.entity == null)
		{
			return;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (entity.entity is PetEntity petEntity)
		{
			EntityHandle heroEntity = petEntity.data.heroEntity;
			if (heroEntity != null && heroEntity.IsValid())
			{
				aliveEntity = petEntity.data.heroEntity.GetEntity<AliveEntity>();
			}
		}
		if (Vector3.SqrMagnitude(aliveEntity.transform.position - result.value.entity.entity.transform.position) >= MyMath.Sqr(unlockDis.value))
		{
			result.value = entityWrap;
			m_resultTime = TimeManager.globalTime;
		}
	}

	private void Counterattack()
	{
		if (!(entity.entity is PetEntity petEntity) || entity.GetEntity<AliveEntity>().data.entityType != EEntityType.Pet || petEntity.data.PetType == 3)
		{
			return;
		}
		if (!isRegister)
		{
			if (petEntity.data.heroEntity.IsValid())
			{
				petEntity.data.heroEntity.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Add(OnCommonDamageRecord);
				isRegister = true;
				lastHeroEntityId = petEntity.data.heroEntity.entity.data.entityId;
			}
		}
		else if (petEntity.data.heroEntity.IsValid() && petEntity.data.heroEntity.entity.data.entityId != lastHeroEntityId)
		{
			if (EntityManager.GetEntity(lastHeroEntityId)?.entity is HeroEntity heroEntity && heroEntity.IsValid())
			{
				heroEntity.handler.onCommonDamageRecordHandler.Remove(OnCommonDamageRecord);
			}
			petEntity.data.heroEntity.GetEntity<AliveEntity>().handler.onCommonDamageRecordHandler.Add(OnCommonDamageRecord);
			lastHeroEntityId = petEntity.data.heroEntity.GetEntity<AliveEntity>().data.entityId;
		}
	}

	private void OnCommonDamageRecord(DamageRecord obj)
	{
		if (result.value.entity == null)
		{
			EntityWrap value = new EntityWrap
			{
				entity = obj.attacker
			};
			result.value = value;
			m_resultTime = TimeManager.globalTime;
		}
	}
}
