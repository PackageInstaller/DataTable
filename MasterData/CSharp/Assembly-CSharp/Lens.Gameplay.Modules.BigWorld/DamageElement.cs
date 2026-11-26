using System.Collections.Generic;
using Azur.Core.MMap;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Utility;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(200)]
public class DamageElement : DamageElementBase
{
	public ConfigTDamageElementParams realConfig { get; private set; }

	public void SetDamageEffectId(int id)
	{
		m_damageEffectId = id;
	}

	public override void ExecuteEffect()
	{
		if (isRemote)
		{
			p_executed = true;
			if (!DamageHitEffectEchoGuard.Consume(uniqueId))
			{
				PlayHitEffect();
			}
		}
	}

	public override void Execute()
	{
		OverrideDamageProperty();
		DoSnapshot();
		ConfigTDamageElementParams configTDamageElementParams = realConfig;
		EntityHandle entityHandle = p_executor;
		if (configTDamageElementParams.damageType == EDamageType.Zero)
		{
			outputDamageData = new FormulaUtility.OutputDamageData
			{
				isCritical = false,
				outputDamage = 0f,
				realDamage = 0f,
				isShield = false
			};
		}
		else
		{
			AliveEntity aliveEntity = GetAttacker()?.GetEntity<AliveEntity>();
			AliveEntity aliveEntity2 = entityHandle?.GetEntity<AliveEntity>();
			AliveEntity aliveEntity3 = p_source?.GetEntity<AliveEntity>();
			CombatNumericalCalculationUtility.OutputDamageData output = CombatNumericalCalculationUtility.GetOutput(this, aliveEntity, aliveEntity2, aliveEntity3, skillId, criticalRandom, realConfig.baseIntParams[1]);
			if (output.changeHp && Macro.IsBattleSimulator)
			{
				CombatNumericalCalculationUtility.ExternalServices?.TransmitMonsterHpChange(aliveEntity2);
				CombatNumericalCalculationUtility.ExternalServices?.InvokeTriggerElementHandle(aliveEntity, aliveEntity, aliveEntity2, CombatNumericalCalculationUtility.ETrigger_AttackHpIndexChange);
				CombatNumericalCalculationUtility.ExternalServices?.InvokeTriggerElementHandle(aliveEntity, aliveEntity2, aliveEntity2, CombatNumericalCalculationUtility.ETrigger_MonsterHpIndexChange);
			}
			outputDamageData = new FormulaUtility.OutputDamageData
			{
				outputDamage = output.outputDamage,
				realDamage = output.realDamage,
				texFreeDamage = output.texFreeDamage,
				isCritical = output.isCritical,
				isShield = output.isShield
			};
		}
		float realDamage = outputDamageData.realDamage;
		using (new ProfilerScopeName("DE.Execute.addToList"))
		{
			AddToExistElements();
		}
		using (new ProfilerScopeName("DE.Execute.knock"))
		{
			ExecuteKnock();
		}
		using (new ProfilerScopeName("DE.Execute.hitEffect"))
		{
			PlayHitEffect();
		}
		if (Macro.IsBattleSimulator && p_attacker != null)
		{
			DPSRecordManager.AddTempDamageRecord(p_attacker.entity.data.entityId, p_executor.entity.data.entityId, realDamage);
		}
	}

	public override CollisionInfo GetCurrentCollisionInfo()
	{
		return collisionInfo;
	}

	public void SetPerformanceCollisionInfo(List<CollisionInfo> collisionInfos)
	{
		performanceCollisionInfos = collisionInfos;
	}

	public void SetAttackerCacheInfo(Vector3 attackerPosition, Vector3 attackerForward)
	{
		useAttackerCacheInfo = true;
		m_attackerPosition = attackerPosition;
		m_attackerForward = attackerForward;
	}

	public override AttackPointInfo GetCurrentAttackPointInfo()
	{
		return new AttackPointInfo
		{
			attackPoint = m_attackerPosition,
			attackDir = m_attackerForward
		};
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTDamageElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTDamageElementParams configTDamageElementParams = realConfig;
		m_rotateOffset = configTDamageElementParams.rotateOffset;
		m_interruptPriority = configTDamageElementParams.interruptPriority;
		m_hitType = configTDamageElementParams.hitType;
		m_useShake = configTDamageElementParams.useShake;
		m_amp = configTDamageElementParams.amp;
		m_hitIgnoreTimeScale = configTDamageElementParams.hitIgnoreTimeScale;
		useOneBreak = configTDamageElementParams.useOneBreak;
		m_isModifyKnockBackConfig = configTDamageElementParams.isModifyKnockBackConfig;
		m_groundCurveRatio = configTDamageElementParams.groundCurveRatio;
		m_airCurveRatio = configTDamageElementParams.airCurveRatio;
		m_isLimitHeight = configTDamageElementParams.isLimitHeight;
		m_limitHeight = configTDamageElementParams.limitHeight;
		m_limitFallSpeed = configTDamageElementParams.limitFallSpeed;
		m_burstId = configTDamageElementParams.burstId;
		m_damageSourceType = configTDamageElementParams.damageSourceType;
		m_recoverSP = configTDamageElementParams.recoverSP;
		m_petRecoverSP = configTDamageElementParams.petRecoverSP;
		m_recoverInterval = configTDamageElementParams.recoverInterval;
		m_displacementRotation = configTDamageElementParams.displacementRotation;
		m_disableBoneShake = configTDamageElementParams.disableBoneShake;
		m_disableFlash = configTDamageElementParams.disableFlash;
		m_config = configTDamageElementParams;
	}

	public override void CollectAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.CollectAttributeEntries(attributeEntries);
		AttributeEntry attributeEntry = ProtoFactory.Get<AttributeEntry>();
		attributeEntry.key = 2;
		attributeEntry.i32Value = m_damageEffectId;
		attributeEntries.Add(attributeEntry);
		AttributeEntry attributeEntry2 = ProtoFactory.Get<AttributeEntry>();
		attributeEntry2.key = 10;
		attributeEntry2.i32Value = criticalRandom;
		attributeEntries.Add(attributeEntry2);
	}

	public override void OverrideAttributeEntries(List<AttributeEntry> attributeEntries)
	{
		base.OverrideAttributeEntries(attributeEntries);
		foreach (AttributeEntry attributeEntry in attributeEntries)
		{
			if (attributeEntry.key == 2)
			{
				m_damageEffectId = attributeEntry.i32Value;
			}
			if (attributeEntry.key == 10)
			{
				criticalRandom = attributeEntry.i32Value;
			}
		}
	}

	public override void ExecuteEnd()
	{
		free = true;
	}

	public override void Combine(IElement element)
	{
		base.Combine(element);
		element.Execute();
		ClassManager.Free(element);
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		DamageElement obj = element as DamageElement;
		obj.m_rotateOffset = m_rotateOffset;
		obj.m_interruptPriority = m_interruptPriority;
		obj.m_hitType = m_hitType;
		obj.m_useShake = m_useShake;
		obj.useOneBreak = useOneBreak;
		obj.m_amp = m_amp;
		obj.m_damageEffectId = m_damageEffectId;
		obj.m_hitIgnoreTimeScale = m_hitIgnoreTimeScale;
		obj.m_recoverSP = m_recoverSP;
		obj.m_petRecoverSP = m_petRecoverSP;
		obj.m_recoverInterval = m_recoverInterval;
		obj.realConfig = realConfig;
		obj.m_config = m_config;
	}

	protected override void OnReset_Internal()
	{
		m_burstId = 1;
		m_amp = 0;
		m_useShake = false;
		useOneBreak = false;
		m_interruptPriority = 0;
		collisionInfo = default;
		collisionType = PreciseCollisionType.Body;
		m_damageEffectId = 0;
		m_damageEffectCfg = null;
		m_hitIgnoreTimeScale = false;
		useAttackerCacheInfo = false;
		performanceCollisionInfos = null;
		m_attackerPosition = Vector3.zero;
		m_attackerForward = Vector3.zero;
		criticalRandom = 0;
		realConfig = default;
		m_config = null;
	}

	public override void PreRemoteExecute()
	{
		AliveEntity entity = p_executor.GetEntity<AliveEntity>();
		if (entity != null && entity.isAlive)
		{
			OverrideDamageProperty();
			ExecuteKnockBackArgs executeKnockBackArgs = CreateExecuteKnockBackArgs(0uL, isPreHit: true);
			HitEffectUtility.ExecuteKnockBack(executeKnockBackArgs);
			ClassManager.Free(executeKnockBackArgs);
			preHitDelayTime = 0f;
			base.PreRemoteExecute();
		}
	}
}
