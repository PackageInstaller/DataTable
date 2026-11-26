using Azur.Core.Collection;
using Azur.Core.MMap;
using Gameplay.Utility;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

internal class SkillCasterExecutor : IEffectExecutor
{
	public void Execute(ConfigTriggerElementEffect effect, EntityHandle target, int effectIndex, ElementTriggerDataBase triggerData, ElementTriggerDataBase baseTriggerData, TriggerElementContext context, BaseElement owner)
	{
		using (new ProfilerScopeName("EE.SkillCaster.Execute"))
		{
			AliveEntity entity = target.GetEntity<AliveEntity>();
			if (entity == null || !entity.isAlive)
			{
				return;
			}
			int num = (effect.bParam3 ? (entity.data.configId * 100 + effect.param1) : effect.param1);
			SkillProperty.Skill skill = entity.data.skillProperty.GetSkill(num);
			SkillSyncInfo skillSyncInfo = entity.data.skillSyncInfo;
			Vector2 skillForceDirection = Vector2.zero;
			if (effect.bParam2)
			{
				TriggerElementGetTarget.GetTriggerTarget(triggerData, baseTriggerData, effect.param4, effect.param5, onlyCheck: true, context.TargetList);
				if (context.TargetList.Count > 0)
				{
					skillForceDirection = (context.TargetList.get_Item(0).entity.transform.position - entity.transform.position).normalized.ToVector2XZ();
					entity.data.SetLockTarget(context.TargetList.get_Item(0));
				}
			}
			if (skill == null)
			{
				using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
				skillTransmitArgs.skillId = num;
				skillTransmitArgs.slot = 0;
				skillTransmitArgs.level = 1;
				entity.Transmit(ETransmitType.LoadSkill, skillTransmitArgs);
				skill = entity.data.skillProperty.GetSkill(num);
				if (skill == null)
				{
					return;
				}
			}
			ExecuteSkill(entity, effect, num, skill, skillSyncInfo, skillForceDirection, target, triggerData, owner);
		}
	}

	private static void ExecuteSkill(AliveEntity targetEntity, ConfigTriggerElementEffect effect, int skillID, SkillProperty.Skill skill, SkillSyncInfo skillSyncInfo, Vector2 skillForceDirection, EntityHandle target, ElementTriggerDataBase triggerData, BaseElement owner)
	{
		if (skill.config.skillLogicType != 6)
		{
			ESkillSlotType curSkillSlot = (ESkillSlotType)targetEntity.data.skillSyncInfo.curSkillSlot;
			if (targetEntity.data.skillSyncInfo.curSkillSlot != -1 && effect.considerInterrupt && !effect.canInterruptSkillSlotTypes.Contains(curSkillSlot))
			{
				return;
			}
			if (skillSyncInfo.skillState == ESkillStateType.None)
			{
				using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
				skillTransmitArgs.skillId = skill.id;
				skillTransmitArgs.index = effect.param3;
				skillTransmitArgs.costHint = true;
				skillTransmitArgs.direction = (effect.bParam2 ? skillForceDirection : LockUtility.GetSkillLockDirection(skill.config, target));
				skillTransmitArgs.slot = targetEntity.data.skillProperty.GetSlotBySkillID(skill.id);
				targetEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
			}
			else
			{
				using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
				skillStopTransmitArgs.nextSkillId = skill.id;
				skillStopTransmitArgs.nextSkillIndex = effect.param3;
				skillStopTransmitArgs.costHint = effect.bParam1;
				skillStopTransmitArgs.lockSkillCast = true;
				if (effect.bParam2)
				{
					skillStopTransmitArgs.nextSkillDirection = skillForceDirection;
				}
				targetEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
			}
		}
		else if (skill is SkillProperty.PassiveSkill passiveSkill)
		{
			using PassiveSkillStartTransmitArgs passiveSkillStartTransmitArgs = ClassManager.Get<PassiveSkillStartTransmitArgs>();
			passiveSkillStartTransmitArgs.skillId = passiveSkill.id;
			passiveSkillStartTransmitArgs.skillIndex = effect.param3;
			passiveSkillStartTransmitArgs.switchSkillIndex = true;
			passiveSkillStartTransmitArgs.verifyInfo = owner.CreateRelatedVerifyInfo();
			targetEntity.Transmit(ETransmitType.PassiveSkillStart, passiveSkillStartTransmitArgs);
		}
		TriggerOnSkillReady(owner);
		HandleBulletRebound(effect, triggerData, skillID, targetEntity);
	}

	private static void TriggerOnSkillReady(BaseElement owner)
	{
		using ElementTriggerParams elementTriggerParams = ClassManager.Get<ElementTriggerParams>();
		elementTriggerParams.entity = owner.GetSource();
		elementTriggerParams.element = owner;
		SmartTriggerManager.Trigger(ETriggerType.OnTriggerElementTrigger, elementTriggerParams);
	}

	private static void HandleBulletRebound(ConfigTriggerElementEffect effect, ElementTriggerDataBase triggerData, int skillID, AliveEntity targetEntity)
	{
		if (triggerData.triggerEventType == EElementTriggerEventType.BeforeCountermeasuresDamage)
		{
			BulletEntity bulletEntity = triggerData.creator?.GetEntity<BulletEntity>();
			if (bulletEntity != null && bulletEntity.IsValid() && bulletEntity.data.canBeRebound)
			{
				ServiceProxy.Instance.Get<BulletService>().SendReboundBulletSkill(new BulletService.ReboundSkillInfo
				{
					reboundBulletPosition = bulletEntity.data.curPos,
					bulletId = (int)bulletEntity.data.bulletConfig.bulletId,
					bulletEntityId = bulletEntity.data.entityId,
					bulletUid = bulletEntity.data.UUID,
					bulletOwnerEntityId = bulletEntity.data.ownerEntityId,
					bulletOwnerUid = bulletEntity.data.ownerUid,
					reboundBulletSkillId = bulletEntity.data.reboundSkillId,
					reboundBulletSubSkillId = bulletEntity.data.reboundSubSkillId,
					reboundSkillId = skillID,
					reboundSubSkillId = effect.param3,
					castEntityId = targetEntity.data.entityId,
					castUid = targetEntity.data.UUID
				});
			}
		}
	}
}
