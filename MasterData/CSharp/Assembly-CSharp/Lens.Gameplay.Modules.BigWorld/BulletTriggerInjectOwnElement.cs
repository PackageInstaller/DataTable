using System.Collections.Generic;
using Azur.Core.Collection;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class BulletTriggerInjectOwnElement : BulletTriggerBase
{
	private List<EntityHandle> m_entities = new List<EntityHandle>();

	public override void OnReset()
	{
		base.OnReset();
		m_entities.Clear();
	}

	protected override void OnDoAction(BulletActionActuator bulletActionActuator)
	{
		if (m_bulletActionConfig.actionElementParameter == null)
		{
			return;
		}
		ConfigArray<ConfigElementInfo> elementInfos = m_bulletActionConfig.actionElementParameter.elementInfos;
		for (int i = 0; i < elementInfos.Count; i++)
		{
			if (bulletData.owner.IsValid())
			{
				ExecuteElement(elementInfos[i].elementId, bulletData.owner, bulletActionActuator.bulletHitResult);
			}
		}
	}

	private void ExecuteElement(int elementId, EntityHandle entity, BulletHitResult bulletHitResult)
	{
		BulletEntity entity2 = m_bulletLogicAgent.GetEntity().GetEntity<BulletEntity>();
		BulletData bulletData = entity2?.data;
		if (entity2 == null || bulletData == null)
		{
			MJLog.LogError("bulletEntity is null", ELogModule.Entity);
			return;
		}
		ConfigObject element = SkillConfigManager.GetElement(elementId);
		CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
		{
			relatedIndex = base.bulletData.verifyInfo.battleIndex,
			skillVerifyType = SkillVerifyType.SkillVerifyTypeBullet,
			source_id = (uint)triggerActionIndex,
			opTime = (ulong)TimeUtility.NowMillisecond
		};
		IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
		EntityHandle owner = bulletData.GetOwner();
		EntityHandle entityHandle = owner;
		if (m_bulletActionConfig.actionElementParameter.useSelfSource)
		{
			entityHandle = bulletData.owner;
		}
		if (entityHandle == null)
		{
			return;
		}
		element2?.SetExecutor(entityHandle, entity, owner, bullet);
		element2?.Parse(element, new SkillSourceStruct(bulletData.ownSkillId, bulletData.ownSkillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeBulletUid, bulletData.entityId)), verifyInfo);
		if (element2 is DamageElement)
		{
			(element2 as DamageElement).SetDamageEffectId(bulletData.damageEffectId);
		}
		else if (element2 is ConsumePackElement consumePackElement)
		{
			consumePackElement.SetDamageEffectId(bulletData.damageEffectId);
			IBulletLogicObject bulletLogic = m_bulletLogic;
			if (bulletHitResult.collisionInfos != null)
			{
				m_entities.Clear();
				for (int i = 0; i < bulletHitResult.collisionInfos.Count; i++)
				{
					if (bulletLogic.CheckTarget(bulletHitResult.collisionInfos.get_Item(i).entity, bulletHitResult))
					{
						m_entities.Add(bulletHitResult.collisionInfos.get_Item(i).entity);
					}
				}
			}
			if (m_entities.Count > 1)
			{
				m_entities.Sort(OnSortEntities);
			}
			consumePackElement.SetDamageEffectId(bulletData.damageEffectId);
			consumePackElement.SetAttackerCacheInfo(base.bulletData.bornPosition, base.bulletData.shootMatrix4x4.rotation * Vector3.forward);
			consumePackElement.SetTargets(m_entities, bulletHitResult.collisionInfos);
			consumePackElement.SetCanConsume(canConsume: true);
		}
		else if (element2 is SummonElement summonElement)
		{
			summonElement.SetOnePosTargetDataFromTarget(bulletData.lockTarget);
		}
		else if (element2 is LinkElement linkElement)
		{
			linkElement.SetCollisionTargets(bulletHitResult.customCheckTargetHandle);
		}
		entity.GetEntity<AliveEntity>()?.Execute(element2);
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
}
