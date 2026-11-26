using System.Collections.Generic;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class DamageElementBase : BaseElement, IDamageElementBase, IFormulaElement
{
	protected int m_damageEffectId;

	protected TDamageEffect m_damageEffectCfg;

	protected TDamageElementParams.HitType m_hitType;

	protected TDamageElementParams.EDamageRotateType rotateType;

	protected int knockBackId;

	protected int knockBackForce;

	protected bool m_isModifyKnockBackConfig;

	protected Vector3 m_groundCurveRatio;

	protected Vector3 m_airCurveRatio;

	protected bool m_isLimitHeight;

	protected float m_limitHeight;

	protected float m_limitFallSpeed;

	protected TDamageElementParams.EEntityRotateType m_entityRotateType;

	protected int m_burstId = 1;

	protected bool useAttackerCacheInfo;

	protected Vector3 m_attackerPosition;

	protected Vector3 m_attackerForward;

	protected TDamageElementParams.EDamageSourceType m_damageSourceType;

	protected int m_recoverSP;

	protected int m_petRecoverSP;

	protected int m_recoverInterval;

	protected bool m_useShake;

	protected bool m_hitIgnoreTimeScale;

	protected MyFloat m_amp;

	protected int m_rotateOffset;

	protected int m_interruptPriority;

	protected List<CollisionInfo> performanceCollisionInfos;

	protected float m_displacementRotation;

	protected bool m_disableBoneShake;

	protected bool m_disableFlash;

	public PreciseCollisionType collisionType;

	protected IConfigTDamageElementParams m_config;

	public float preHitDelayTime { get; set; }

	public int criticalRandom { get; protected set; }

	public CollisionInfo collisionInfo { get; protected set; }

	public int GetCollisionType => (int)collisionType;

	public FormulaUtility.OutputDamageData outputDamageData { get; protected set; }

	public bool collisionIsValid => collisionInfo.IsValid();

	public bool useOneBreak { get; protected set; }

	IDamageElementParams IDamageElementBase.config => m_config;

	public IConfigTDamageElementParams iConfig => m_config;

	public int damageType => (int)m_config.damageType;

	public int damageElementalType => (int)m_config.damageElementalType;

	public int interruptionLevel => GetEffectiveInterruptPriority();

	public void ApplyAttackerToSelf()
	{
		IConfigTDamageElementParams configTDamageElementParams = m_config;
		if (configTDamageElementParams != null && configTDamageElementParams.setAttackerToSelf)
		{
			SetAttacker(p_executor);
			SetSource(p_executor);
		}
	}

	public override bool BeforeExecute()
	{
		using (new ProfilerScopeName("BeforeExecute"))
		{
			SetFunctionParams();
			if (!p_attackerData.isMainControl)
			{
				return false;
			}
			float num = BattleConfigManager.elementFormulaConfig.GetId(baseIntParams[0]).Calculate(this, functionParams, p_attackerData, p_executeData, p_sourceData);
			AliveEntity aliveEntity = p_executor.entity as AliveEntity;
			if (aliveEntity is HeroEntity && aliveEntity.data.aliveProperty.hp <= 0f)
			{
				return false;
			}
			num -= p_executeData.aliveProperty.GetBattlePropertyCurrentValue(225, isRatio: true);
			if ((float)BuffService.RandomRange(this, 0, 10000) > num * 10000f && p_attackerData.entityId != p_executeData.entityId)
			{
				return false;
			}
			CreateCriticalRandom();
			return true;
		}
	}

	protected void ExecuteKnock()
	{
		if (!CanHit())
		{
			return;
		}
		using (new ProfilerScopeName("CanHit Logic"))
		{
			EntityHandle entityHandle = p_executor;
			float battlePropertyCurrentValue = entityHandle.GetEntity<AliveEntity>().data.aliveProperty.GetBattlePropertyCurrentValue(113);
			if (CanKnockBack() && !WorldHelper.EntityIsWorldItem(p_executeData.entityType))
			{
				if (outputDamageData.outputDamage > 0f)
				{
					p_executeData?.InvokeElementCountChangedHandle(EElementCountChangedEvent.ReceiveDmgCount, 1);
				}
				ExecuteKnockBackArgs executeKnockBackArgs = CreateExecuteKnockBackArgs(uniqueId);
				HitEffectUtility.ExecuteKnockBack(executeKnockBackArgs);
				ClassManager.Free(executeKnockBackArgs);
			}
			VisualizeDebugManager.InvokeOnKnockBack(entityHandle.GetEntity<AliveEntity>().data.transform.position, GetEffectiveInterruptPriority(), Mathf.FloorToInt(battlePropertyCurrentValue));
		}
	}

	protected void AddToExistElements()
	{
		AliveData aliveData = p_executeData;
		if (aliveData != null)
		{
			aliveData.elementProperty.existElements.Add(this);
			ElementMonitorManager.AddElement(aliveData.entityId, this);
		}
	}

	protected void CreateCriticalRandom()
	{
		criticalRandom = 0;
		EDamageType eDamageType = (EDamageType)damageType;
		if (eDamageType != EDamageType.Heal && eDamageType != EDamageType.Real && eDamageType != EDamageType.Weakness && eDamageType != EDamageType.Shield)
		{
			criticalRandom = RandomUtility.Range(0, 10000);
		}
	}

	public override void SetCurrentCollisionInfo(CollisionInfo collisionInfo)
	{
		this.collisionInfo = collisionInfo;
		collisionType = collisionInfo.collisionType;
	}

	protected virtual void OverrideDamageProperty()
	{
		using (new ProfilerScopeName("overrideDamageProperty"))
		{
			IConfigTDamageElementParams configTDamageElementParams = iConfig;
			rotateType = configTDamageElementParams.rotateType;
			knockBackId = configTDamageElementParams.knockBackId;
			knockBackForce = configTDamageElementParams.knockBackForce;
			m_entityRotateType = configTDamageElementParams.entityRotateType;
			if (m_damageEffectId > 0)
			{
				m_damageEffectCfg = BattleConfigManager.damageEffect.GetId(m_damageEffectId);
				if (m_damageEffectCfg != null)
				{
					rotateType = (TDamageElementParams.EDamageRotateType)m_damageEffectCfg.rotateType;
					knockBackId = m_damageEffectCfg.selectKnockIndex;
					knockBackForce = m_damageEffectCfg.knockBackForce;
					m_hitType = (TDamageElementParams.HitType)m_damageEffectCfg.hitType;
					m_interruptPriority = m_damageEffectCfg.interruptPriority;
					m_amp = m_damageEffectCfg.amp;
					useOneBreak = m_damageEffectCfg.useOneBreak;
					m_isModifyKnockBackConfig = m_damageEffectCfg.isModifyKnockBackConfig;
					m_groundCurveRatio = m_damageEffectCfg.ListToVector3(m_damageEffectCfg.groundCurveRatio);
					m_airCurveRatio = m_damageEffectCfg.ListToVector3(m_damageEffectCfg.airCurveRatio);
					m_isLimitHeight = m_damageEffectCfg.isLimitHeight;
					m_limitHeight = m_damageEffectCfg.limitHeight;
					m_limitFallSpeed = m_damageEffectCfg.limitFallSpeed;
					m_entityRotateType = (TDamageElementParams.EEntityRotateType)m_damageEffectCfg.entityRotateType;
					m_displacementRotation = m_damageEffectCfg.displacementRotation;
				}
			}
		}
	}

	public void PlayHitEffect()
	{
		AliveEntity aliveEntity = p_executor.entity as AliveEntity;
		if (attacker == null || attacker.entity == null || attacker.entity.data == null || aliveEntity.data == null)
		{
			return;
		}
		if (CanHit())
		{
			if (!m_disableFlash)
			{
				HitEffectUtility.PlayFlash(p_executor, collisionInfo, m_burstId, performanceCollisionInfos);
			}
			if (!CanKnockBack() && !m_disableBoneShake)
			{
				if (isInFrozen())
				{
					if (FreezeManager.IsFreezingShake(p_executor.entity.data.entityId))
					{
						ICEBoneShaker(p_attacker, p_executor, m_hitType, m_amp);
					}
				}
				else
				{
					HitEffectUtility.StartBoneShaker(p_attacker, p_executor, collisionInfo, m_hitType, m_amp);
				}
			}
		}
		if (p_executeData.entityType != EEntityType.Item && p_executeData.entityType != EEntityType.BreakableItem)
		{
			if (!isRemote)
			{
				DamageHitEffectEchoGuard.Record(uniqueId);
			}
			HitEffectUtility.PlayHitEffect(attacker, p_executor, p_creator, p_source, collisionInfo, m_config, skillId, m_damageEffectId, isRemote);
		}
	}

	private void ICEBoneShaker(EntityHandle pAttacker, EntityHandle pExecutor, TDamageElementParams.HitType mHitType, MyFloat mAmp)
	{
		AliveEntity entity = pExecutor.GetEntity<AliveEntity>();
		if (entity?.data == null)
		{
			return;
		}
		if (entity is MonsterEntity)
		{
			Vector3 dir = pAttacker.GetEntity<AliveEntity>().transform.forward;
			switch (mHitType)
			{
			case TDamageElementParams.HitType.Left:
				dir = pAttacker.GetEntity<AliveEntity>().transform.right;
				break;
			case TDamageElementParams.HitType.Right:
				dir = -pAttacker.GetEntity<AliveEntity>().transform.right;
				break;
			}
			BoneShakeTransmitArgs boneShakeTransmitArgs = ClassManager.Get<BoneShakeTransmitArgs>();
			boneShakeTransmitArgs.bodyPart = EBodyPart.Global;
			boneShakeTransmitArgs.dir = dir;
			boneShakeTransmitArgs.shakeTime = 0.2f;
			boneShakeTransmitArgs.shakeRange = 0.2f;
			entity.Transmit(ETransmitType.BoneShaker, boneShakeTransmitArgs);
			boneShakeTransmitArgs.Free();
		}
		else
		{
			HitEffectUtility.StartBoneShaker(p_attacker, p_executor, collisionInfo, m_hitType, m_amp);
		}
	}

	public bool CanHit()
	{
		EDamageType eDamageType = m_config.damageType;
		_ = p_executor;
		bool flag = false;
		if (eDamageType != EDamageType.Heal)
		{
			return !flag;
		}
		return false;
	}

	public bool isInFrozen()
	{
		AliveEntity aliveEntity = p_executor.entity as AliveEntity;
		if (attacker.entity.data == null || aliveEntity.data == null)
		{
			return false;
		}
		if (aliveEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if ((p_executor.entity as AliveEntity).data.controlProperty.underFrozen)
		{
			return true;
		}
		return false;
	}

	public bool CanKnockBack()
	{
		AliveEntity aliveEntity = p_executor.entity as AliveEntity;
		if (attacker == null || attacker.entity == null || attacker.entity.data == null || aliveEntity.data == null)
		{
			return false;
		}
		if (aliveEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		AliveEntity aliveEntity2 = p_executor.entity as AliveEntity;
		if (aliveEntity2.data.controlProperty.underFrozen && FreezeManager.IsFreezingHit(p_executor.entity.data.entityId))
		{
			return false;
		}
		float num = aliveEntity2.data.aliveProperty.GetBattlePropertyCurrentValue(113);
		if (aliveEntity2.data.entityType == EEntityType.Hero && aliveEntity2 is HeroEntity heroEntity)
		{
			if (heroEntity.data.mountPetEntity != null && heroEntity.data.mountPetEntity.IsValid())
			{
				num += 50f;
			}
			if (heroEntity.state.IsSwimming())
			{
				num += 50f;
			}
			if (heroEntity.state.IsKiboCatchAim())
			{
				num += 99f;
			}
		}
		return (float)GetEffectiveInterruptPriority() >= num;
	}

	private int GetEffectiveInterruptPriority()
	{
		int num = m_interruptPriority;
		List<BaseElement> list = p_attackerData?.elementProperty?.existElements;
		if (list == null)
		{
			return num;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) is SpecialElement specialElement && specialElement.TryGetInterruptPriorityDelta(out var delta))
			{
				num += delta;
			}
		}
		return num;
	}

	public void RecoverSP()
	{
		if (m_recoverSP <= 0 && !KiboDuelAPI.IsInKiBoArena())
		{
			return;
		}
		using (new ProfilerScopeName("RecoverSP"))
		{
			if (!(p_attacker.entity is AliveEntity aliveEntity))
			{
				return;
			}
			if (p_executor.entity is KiBoEntity kiBoEntity)
			{
				using RecoverKiboSPArgs recoverKiboSPArgs = ClassManager.Get<RecoverKiboSPArgs>();
				recoverKiboSPArgs.damage = outputDamageData.outputDamage;
				recoverKiboSPArgs.baseDamage = outputDamageData.texFreeDamage;
				recoverKiboSPArgs.level = p_executor.entity.data.level;
				kiBoEntity.Transmit(ETransmitType.RecoverKiboSP, recoverKiboSPArgs);
			}
			using RecoverSPArgs recoverSPArgs = ClassManager.Get<RecoverSPArgs>();
			float num = (float)m_recoverSP / 10000f;
			float petDelta = (float)m_petRecoverSP / 10000f;
			recoverSPArgs.id = sourceParam;
			recoverSPArgs.baseDelta = num;
			recoverSPArgs.skillId = skillId;
			recoverSPArgs.sharePercent = BattleConfigManager.Data.shareEnergyPercent;
			recoverSPArgs.petSharePercent = BattleConfigManager.Data.petShareEnergyPercent;
			recoverSPArgs.mainPetSharePercent = 1f;
			float battlePropertyCurrentValue = aliveEntity.data.aliveProperty.GetBattlePropertyCurrentValue(105, isRatio: true);
			float battlePropertyCurrentValue2 = aliveEntity.data.aliveProperty.GetBattlePropertyCurrentValue(228, isRatio: true);
			if (snapshot)
			{
				battlePropertyCurrentValue = Singleton<SnapshotPropertyManager>.Instance.GetBattlePropertyCurrentValue(p_attackerEntityID, snapshotKey, 105, isRatio: true);
				battlePropertyCurrentValue2 = Singleton<SnapshotPropertyManager>.Instance.GetBattlePropertyCurrentValue(p_attackerEntityID, snapshotKey, 228, isRatio: true);
			}
			Entity entity = null;
			float delta = num * (1f + battlePropertyCurrentValue + battlePropertyCurrentValue2);
			recoverSPArgs.delta = delta;
			recoverSPArgs.petDelta = petDelta;
			recoverSPArgs.petUseAtkUp = true;
			recoverSPArgs.interval = (float)m_recoverInterval / 1000f;
			recoverSPArgs.tagType = TSpElementParams.ERecoverTagType.AttackRecoverySp;
			entity = ((aliveEntity.data.summonProperty.owner == null) ? attacker.entity : aliveEntity.data.summonProperty.owner.entity);
			entity.Transmit(ETransmitType.RecoverSP, recoverSPArgs);
		}
	}

	protected ExecuteKnockBackArgs CreateExecuteKnockBackArgs(ulong pUniqueId, bool isPreHit = false)
	{
		ExecuteKnockBackArgs executeKnockBackArgs = ClassManager.Get<ExecuteKnockBackArgs>();
		executeKnockBackArgs.SetValue(p_attackerData, p_executeData, p_executor, m_attackerPosition, m_entityRotateType, rotateType, useAttackerCacheInfo, m_attackerForward, m_displacementRotation, knockBackId, knockBackForce, m_groundCurveRatio, elementConfigId, skillId, m_isModifyKnockBackConfig, m_airCurveRatio, m_isLimitHeight, m_limitHeight, m_limitFallSpeed, m_hitType, m_hitIgnoreTimeScale, pUniqueId, isPreHit);
		return executeKnockBackArgs;
	}

	public abstract void ExecuteEnd();
}
