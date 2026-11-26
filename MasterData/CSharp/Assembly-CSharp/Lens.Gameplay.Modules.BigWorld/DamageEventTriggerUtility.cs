using Azur.Core.MMap;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public static class DamageEventTriggerUtility
{
	public static void OnBeforeAttack(DamageElementBase damageElement, EntityHandle p_attacker, EntityHandle p_executor)
	{
		IConfigTDamageElementParams iConfig = damageElement.iConfig;
		if (iConfig.damageType != EDamageType.Heal && iConfig.damageType != EDamageType.Shield && !iConfig.ignoreDamageEvent)
		{
			SkillUtility.InvokeTriggerElement_DamageHandle(p_attacker, p_attacker, p_executor, EElementTriggerEventType.BeforeDamage, damageElement);
			p_attacker.GetEntity<AliveEntity>()?.data?.InvokeElementCountChangedHandle(EElementCountChangedEvent.AttackCount, 1);
			if (p_attacker.GetEntity<AliveEntity>() is ItemEntity itemEntity)
			{
				EntityHandle owner = itemEntity.data.owner;
				SkillUtility.InvokeTriggerElement_DamageHandle(owner, owner, p_executor, EElementTriggerEventType.BeforeDamage, damageElement);
			}
			AliveEntity entity = p_attacker.GetEntity<AliveEntity>();
			if (iConfig is ConfigTDamageElementParams)
			{
				entity.handler.startCalculateDamageHandler.Invoke(p_executor);
			}
		}
	}

	public static void OnBeforeHeal(DamageElementBase damageElement, EntityHandle p_attacker, EntityHandle p_executor)
	{
		if (damageElement.iConfig.damageType == EDamageType.Heal)
		{
			SkillUtility.InvokeTriggerElement_DamageHandle(p_attacker, p_attacker, p_executor, EElementTriggerEventType.BeforeHeal, damageElement);
		}
	}

	public static void OnBeforeBeHeal(DamageElementBase damageElement, EntityHandle p_attacker, EntityHandle p_executor)
	{
		if (damageElement.iConfig.damageType == EDamageType.Heal)
		{
			SkillUtility.InvokeTriggerElement_DamageHandle(p_executor, p_executor, p_attacker, EElementTriggerEventType.BeforeReceiveHeal, damageElement);
		}
	}

	public static void OnBeforeReceiveAttack(DamageElementBase damageElement, EntityHandle p_attacker, EntityHandle p_executor)
	{
		IConfigTDamageElementParams iConfig = damageElement.iConfig;
		if (iConfig.damageType != EDamageType.Heal && iConfig.damageType != EDamageType.Shield && !iConfig.ignoreDamageEvent)
		{
			SkillUtility.InvokeTriggerElement_DamageHandle(p_executor, p_executor, p_attacker, EElementTriggerEventType.BeforeReceiveDamage, damageElement);
			if (iConfig.useCountermeasures)
			{
				SkillUtility.InvokeTriggerElement_DamageHandle(p_executor, p_executor, p_attacker, EElementTriggerEventType.BeforeCountermeasuresDamage, damageElement);
			}
			p_executor.entity.Transmit(ETransmitType.BeforeBeAttacked, null);
		}
	}

	public static void OnAfterAttack(DamageElementBase damageElement, EntityHandle p_source, EntityHandle p_attacker, EntityHandle p_executor, FormulaUtility.OutputDamageData outputDamageData = default(FormulaUtility.OutputDamageData))
	{
		IConfigTDamageElementParams iConfig = damageElement.iConfig;
		if (iConfig.damageType == EDamageType.Heal || iConfig.damageType == EDamageType.Shield || iConfig.ignoreDamageEvent)
		{
			return;
		}
		AliveEntity aliveEntity = p_attacker.entity as AliveEntity;
		SkillUtility.InvokeTriggerElement_DamageHandle(p_attacker, p_attacker, p_executor, EElementTriggerEventType.AfterDamage, damageElement);
		if (aliveEntity is ItemEntity)
		{
			SkillUtility.InvokeTriggerElement_DamageHandle(p_source, p_source, p_executor, EElementTriggerEventType.AfterDamage, damageElement);
		}
		if (outputDamageData.isCritical)
		{
			SkillUtility.InvokeTriggerElement_DamageHandle(p_attacker, p_attacker, p_executor, EElementTriggerEventType.AfterCriticalDamage, damageElement);
			if (aliveEntity is ItemEntity)
			{
				SkillUtility.InvokeTriggerElement_DamageHandle(p_source, p_source, p_executor, EElementTriggerEventType.AfterCriticalDamage, damageElement);
			}
		}
		if (iConfig is ConfigTDamageElementParams)
		{
			aliveEntity.handler.endCalculateDamageHandler.Invoke(p_executor);
		}
	}

	public static void OnAfterCriticalDamage(EntityHandle p_source, EntityHandle p_attacker, EntityHandle p_executor, ConfigObject element, IConfigTDamageElementParams config)
	{
		SkillUtility.InvokeTriggerElement_DamageHandle(p_source, p_attacker, p_executor, EElementTriggerEventType.AfterCriticalDamage, element, config);
	}

	public static void OnAfterReceiveAttack(FormulaUtility.OutputDamageData outputDamageData, DamageElementBase damageElement, EntityHandle p_attacker, EntityHandle source, EntityHandle p_executor)
	{
		IConfigTDamageElementParams iConfig = damageElement.iConfig;
		if (iConfig.damageType != EDamageType.Heal && iConfig.damageType != EDamageType.Shield && !iConfig.ignoreDamageEvent)
		{
			SkillUtility.InvokeTriggerElement_DamageHandle(p_executor, p_executor, p_attacker, EElementTriggerEventType.AfterReceiveDamage, damageElement);
			if (outputDamageData.isCritical)
			{
				SkillUtility.InvokeTriggerElement_DamageHandle(p_executor, p_executor, p_attacker, EElementTriggerEventType.AfterReceiveCriticalDamage, damageElement);
			}
			if (outputDamageData.realDamage > 0f)
			{
				SkillUtility.InvokeTriggerElement_DamageHandle(p_executor, p_executor, p_attacker, EElementTriggerEventType.AfterReceiveDamageActually, damageElement);
			}
			if (outputDamageData.isShield)
			{
				SkillUtility.InvokeTriggerElement_DamageHandle(source, p_executor, p_executor, EElementTriggerEventType.OnShieldHurt, damageElement);
			}
		}
	}

	public static void OnAfterHeal(DamageElementBase damageElement, EntityHandle p_source, EntityHandle p_attacker, EntityHandle p_executor)
	{
		AliveEntity aliveEntity = p_attacker.entity as AliveEntity;
		if (damageElement.iConfig.damageType == EDamageType.Heal)
		{
			if (aliveEntity is ItemEntity)
			{
				SkillUtility.InvokeTriggerElement_DamageHandle(p_source, p_source, p_executor, EElementTriggerEventType.AfterHeal, damageElement);
			}
			SkillUtility.InvokeTriggerElement_DamageHandle(p_attacker, p_attacker, p_executor, EElementTriggerEventType.AfterHeal, damageElement);
			aliveEntity?.handler.onDealDamageHandler.Invoke(p_attacker, p_executor);
		}
	}

	public static void OnAfterReceiveHeal(DamageElementBase damageElement, EntityHandle p_source, EntityHandle p_attacker, EntityHandle p_executor)
	{
		SkillUtility.InvokeTriggerElement_DamageHandle(p_executor, p_executor, p_attacker, EElementTriggerEventType.AfterReceiveHeal, damageElement);
	}
}
