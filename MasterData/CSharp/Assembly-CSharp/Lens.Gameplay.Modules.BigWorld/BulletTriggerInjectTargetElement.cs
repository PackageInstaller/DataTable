using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(500)]
public class BulletTriggerInjectTargetElement : BulletTriggerBase
{
	private List<EntityHandle> m_entities = new List<EntityHandle>(16);

	public override void OnReset()
	{
		base.OnReset();
		m_entities.Clear();
	}

	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		ConfigArray<ConfigElementInfo> elementInfos = m_bulletActionConfig.actionElementParameter.elementInfos;
		IBulletLogicObject bulletLogic = m_bulletLogic;
		BulletHitResult bulletHitResult = bulletActionActuator.bulletHitResult;
		m_entities.Clear();
		List<CollisionInfo> collisionInfos = bulletHitResult.collisionInfos;
		for (int i = 0; i < collisionInfos.Count; i++)
		{
			if (bulletLogic.CheckTarget(collisionInfos.get_Item(i).entity, bulletHitResult))
			{
				m_entities.Add(collisionInfos.get_Item(i).entity);
			}
		}
		if (m_entities.Count > 1)
		{
			m_entities.Sort(OnSortEntities);
		}
		BulletData bulletData = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>()?.data;
		ulong customReboundId = ServiceProxy.Instance.Get<SkillService>().GetCustomReboundId();
		for (int j = 0; j < m_entities.Count; j++)
		{
			if (m_entities.get_Item(j) != null)
			{
				HeroReboundBehaviorData.ReboundType reboundType = HeroReboundBehaviorData.ReboundType.None;
				if (bulletData != null && bulletData.canBeRebound)
				{
					reboundType = HeroReboundBehaviorData.ReboundType.Bullet;
				}
				CollisionInfo nearestCollision = CollisionManager.GetNearestCollision(bulletData.GetPosition(), bulletHitResult.collisionInfos, m_entities.get_Item(j));
				for (int k = 0; k < elementInfos.Count; k++)
				{
					ExecuteElementToTarget(elementInfos[k].elementId, m_entities.get_Item(j), nearestCollision, customReboundId, reboundType);
				}
			}
		}
	}

	private int OnSortEntities(EntityHandle a, EntityHandle b)
	{
		Entity entity = a.GetEntity<Entity>();
		Entity entity2 = b.GetEntity<Entity>();
		int num = 0;
		int num2 = (entity.data as MonsterData)?.config.enemyType ?? 9;
		int value = (entity2.data as MonsterData)?.config.enemyType ?? 9;
		num += num2.CompareTo(value) * 2;
		if (num == 0)
		{
			float num3 = ((bulletData.lockTarget == a) ? 0f : (entity.data.transform.position - bulletData.curPos).sqrMagnitude);
			float value2 = ((bulletData.lockTarget == b) ? 0f : (entity2.data.transform.position - bulletData.curPos).sqrMagnitude);
			num += num3.CompareTo(value2);
		}
		return num;
	}

	private void ExecuteElementToTarget(int elementId, EntityHandle entity, CollisionInfo info, ulong customReboundId, HeroReboundBehaviorData.ReboundType reboundType)
	{
		Entity entity2 = entity.GetEntity<Entity>();
		if (entity2 == null || (BattleManager.IsInKiBoBattle() && entity2.data.entityType == EEntityType.BreakableItem))
		{
			return;
		}
		EntityHandle entity3 = m_bulletLogicAgent.GetEntity();
		BulletEntity entity4 = entity3.GetEntity<BulletEntity>();
		BulletData bulletData = entity4?.data;
		if (entity4 == null || bulletData == null)
		{
			return;
		}
		ConfigObject element = SkillConfigManager.GetElement(elementId);
		if (!(element == null))
		{
			CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
			{
				relatedIndex = bulletData.verifyInfo.battleIndex,
				skillVerifyType = SkillVerifyType.SkillVerifyTypeBullet,
				source_id = (uint)triggerActionIndex,
				opTime = (ulong)TimeUtility.NowMillisecond
			};
			IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
			element2.SetCustomReboundId(customReboundId);
			element2.SetCustomReboundType((uint)reboundType);
			if (element2 is DamageElement)
			{
				DamageElement obj = element2 as DamageElement;
				obj.SetDamageEffectId(bulletData.damageEffectId);
				obj.SetAttackerCacheInfo(bulletData.bornPosition, bulletData.shootMatrix4x4.rotation * Vector3.forward);
			}
			else if (element2 is ConsumePackElement consumePackElement)
			{
				consumePackElement.SetDamageEffectId(bulletData.damageEffectId);
				consumePackElement.SetAttackerCacheInfo(bulletData.bornPosition, bulletData.shootMatrix4x4.rotation * Vector3.forward);
				List<EntityHandle> entities = m_entities;
				consumePackElement.SetCanConsume(entity == entities.get_Item(entities.Count - 1));
			}
			bulletData.bulletConditionInfo.AddElementInjectCount(elementId, entity2.data.entityId);
			EntityHandle owner = bulletData.GetOwner();
			EntityHandle entityHandle = owner;
			if (m_bulletActionConfig.actionElementParameter.useSelfSource)
			{
				entityHandle = bulletData.owner;
			}
			if (entityHandle != null)
			{
				element2.SetExecutor(entityHandle, entity, owner, entity3);
				element2?.Parse(element, new SkillSourceStruct(bulletData.ownSkillId, bulletData.ownSkillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeBulletUid, bulletData.entityId)), verifyInfo);
				element2.SetCurrentCollisionInfo(info);
				entity2.Execute(element2);
			}
		}
	}
}
