using System.Collections.Generic;
using AK.Wwise;
using Azur.Core.MMap;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.UIEffect;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class HitNetwork : BaseNetwork
{
	private const string RestraintVantageSfx = "Play_SFX_CREAT_Common_Vantage_QBF";

	private static float s_lastVantageSfxTime = -1f;

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		m_entity.handler?.onCommonDamageRecordHandler.Add(OnReceiveDamage);
		m_entity.handler?.onElementEffectType.Add(OnElementEffect);
		m_entity.data.damageRecordProperty.damageTextHandle += OnDamageTextEvent;
	}

	private void OnDamageTextEvent(int type, AliveData source, MyFloat value)
	{
		switch (type)
		{
		case 3:
			if (!ServiceProxy.Instance.Get<DamageService>().isServerDamage && source.isMainControl)
			{
				DamageTextManager.OnReceiveHeal(source, m_EntityHandle, value);
			}
			break;
		case 4:
			if (source.isMainControl)
			{
				DamageTextManager.OnImmue(m_EntityHandle);
			}
			ServiceProxy.Instance.Get<HitService>().AddDodge(source, m_entity.data);
			break;
		}
	}

	private void OnElementEffect(AliveData source, AliveData execute, List<int> tags)
	{
		DamageTextManager.OnElementEffect(execute, tags);
	}

	private void OnReceiveDamage(DamageRecord record)
	{
		EntityHandle attacker = record.attacker;
		AliveEntity entity = m_entity;
		if (record.damage != 0f)
		{
			TryPlayRestraintVantageAudio(record);
			if (Macro.IsBattleSimulator || Macro.IsKiboRingSimulator || Macro.IsKiboDuelSimulator)
			{
				OnLocalDamageText(attacker, entity, record);
			}
			else if (!ServiceProxy.Instance.Get<DamageService>().isServerDamage)
			{
				OnLocalDamageText(attacker, entity, record);
			}
		}
	}

	public void PlayBattleComboAudio(EntityHandle receiver)
	{
		if (receiver.GetEntity<AliveEntity>() is MonsterEntity monsterEntity && monsterEntity.GetMonsterScene() == EEntityScene.Battle)
		{
			MediaPackUtility.CustomMediaPackPlay(receiver, EMediaPackBattleEvent.Play_SFX_System_FB_Battle_Combo_100);
		}
	}

	private static void TryPlayRestraintVantageAudio(DamageRecord record)
	{
		if (!KiboDuelAPI.IsInKiBoArena() || record.restraintValue <= 0f)
		{
			return;
		}
		AliveEntity aliveEntity = record.attacker?.GetEntity<AliveEntity>();
		if (aliveEntity == null || aliveEntity.data.campType != KiboDuelDefine.SelfCamp)
		{
			return;
		}
		float num = BattleConfigManager.Data.restraintVantageSfxCd * 0.001f;
		if (num > 0f)
		{
			MyFloat myFloat = TimeManager.globalTime.ToFloat();
			if (myFloat - s_lastVantageSfxTime < num)
			{
				return;
			}
			s_lastVantageSfxTime = myFloat;
		}
		AudioManager.Play("Play_SFX_CREAT_Common_Vantage_QBF");
	}

	public void OnServerDamageInfoSync(SCDamageInfo damageInfo)
	{
		uint val = damageInfo.val;
		uint mask = damageInfo.mask;
		uint elementConfId = damageInfo.elementConfId;
		AliveEntity aliveEntity = EntityManager.GetAliveEntityByUUIDFast(damageInfo.fromId)?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(damageInfo.tarId);
		if (aliveEntityByUUIDFast == null)
		{
			return;
		}
		AliveEntity entity = aliveEntityByUUIDFast.GetEntity<AliveEntity>();
		if (!entity.data.isMainControl)
		{
			entity.data.aliveProperty.SetHp(damageInfo.tarHp, fromServer: true);
		}
		bool flag = (mask & 2) != 0;
		if (flag && aliveEntity.data.isMainControl)
		{
			PlayBattleComboAudio(aliveEntityByUUIDFast);
		}
		bool flag2 = (mask & 1) != 0;
		bool flag3 = (mask & 4) != 0;
		if (flag2)
		{
			DamageTextManager.OnReceiveHeal(aliveEntity.data, aliveEntityByUUIDFast, val);
			return;
		}
		if (flag3)
		{
			Vector3 hitPosition = GetHitPosition(aliveEntityByUUIDFast);
			DamageTextManager.OnReceiveDamage(aliveEntity.data, entity.data, val, hitPosition, (int)elementConfId, flag, 0f, isLink: true);
		}
		else
		{
			using ConfigInterfaceHandle configInterfaceHandle = SkillConfigManager.GetElement((int)elementConfId).ReadAsInterface();
			if (!configInterfaceHandle.isValid)
			{
				return;
			}
			IConfigTDamageElementParams configTDamageElementParams = configInterfaceHandle.TryAs<IConfigTDamageElementParams>();
			if (configTDamageElementParams != null)
			{
				Vector3 hitPosition2 = GetHitPosition(aliveEntityByUUIDFast);
				float restraintValue = FormulaUtility.Restraint(configTDamageElementParams, entity.data);
				DamageTextManager.OnReceiveDamage(aliveEntity.data, entity.data, val, hitPosition2, (int)elementConfId, flag, restraintValue);
				ComboAttack(aliveEntity, entity, val);
			}
		}
		if (flag)
		{
			TriggerAfterCriticalDamage(aliveEntity, entity, (int)elementConfId);
		}
	}

	private static void TriggerAfterCriticalDamage(AliveEntity attacker, AliveEntity receiver, int configId)
	{
		ConfigObject element = SkillConfigManager.GetElement(configId);
		using ConfigInterfaceHandle configInterfaceHandle = element.ReadAsInterface();
		if (!configInterfaceHandle.isValid)
		{
			return;
		}
		IConfigTDamageElementParams configTDamageElementParams = configInterfaceHandle.TryAs<IConfigTDamageElementParams>();
		if (configTDamageElementParams != null && !configTDamageElementParams.ignoreDamageEvent && configTDamageElementParams.damageType != EDamageType.Heal && configTDamageElementParams.damageType != EDamageType.Shield)
		{
			EntityHandle bindHandle = attacker.BindHandle;
			EntityHandle bindHandle2 = receiver.BindHandle;
			DamageEventTriggerUtility.OnAfterCriticalDamage(bindHandle, bindHandle, bindHandle2, element, configTDamageElementParams);
			if (attacker is ItemEntity itemEntity && itemEntity.data.owner != null)
			{
				EntityHandle owner = itemEntity.data.owner;
				DamageEventTriggerUtility.OnAfterCriticalDamage(owner, owner, bindHandle2, element, configTDamageElementParams);
			}
		}
	}

	private Vector3 GetHitPosition(EntityHandle executor)
	{
		Vector3 result;
		using (new ProfilerScopeName("GetHitPosition"))
		{
			Vector3 vector = executor.entity.data.transform.position;
			if (executor.entity.data.collisionProperty == null)
			{
				goto IL_008e;
			}
			result = executor.entity.data.collisionProperty.GetHitOffset();
			if (result.Equals(Vector3.zero))
			{
				goto IL_008e;
			}
			result = executor.entity.data.transform.localToWorldMatrix.MultiplyPoint(executor.entity.data.collisionProperty.GetHitOffset());
			goto end_IL_000c;
			IL_008e:
			if (executor.GetEntity<AliveEntity>().model != null && executor.GetEntity<AliveEntity>().model is ICollider collider)
			{
				Collider collider2 = collider.GetCollider(null);
				if (collider2 != null)
				{
					vector = collider2.bounds.center;
				}
			}
			result = vector;
			end_IL_000c:;
		}
		return result;
	}

	public void OnImmue()
	{
		AliveEntity entity = m_EntityHandle.GetEntity<AliveEntity>();
		if (entity != null && entity.IsValid() && !entity.data.isMainControl)
		{
			DamageTextManager.OnImmue(m_EntityHandle);
		}
	}

	private void OnLocalDamageText(EntityHandle attacker, AliveEntity receiver, DamageRecord record)
	{
		DamageRecord latestRecord = receiver.data.damageRecordProperty.latestRecord;
		AliveEntity entity = attacker.GetEntity<AliveEntity>();
		DamageTextManager.OnReceiveDamage(entity.data, receiver.data, latestRecord.damage, GetHitPosition(EntityManager.GetAliveEntity(receiver.data.entityId)), latestRecord.elementId, latestRecord.isCritical, latestRecord.restraintValue);
		EnqueueComboAttack(entity.data.entityId, receiver.data.entityId, record.damage);
	}

	private void ComboAttack(AliveEntity attackerEntity, AliveEntity receiver, float damage)
	{
		if (!(!attackerEntity.data.isMainControl | (attackerEntity.data.campType != ECampType.Player)) && attackerEntity.data.entityId != receiver.data.entityId && (attackerEntity.data.entityType == EEntityType.Hero || attackerEntity.data.entityType == EEntityType.Pet))
		{
			EnqueueComboAttack(attackerEntity.data.entityId, receiver.data.entityId, damage);
		}
	}

	public override void Dispose()
	{
		if (m_entity != null)
		{
			m_entity.handler?.onCommonDamageRecordHandler.Remove(OnReceiveDamage);
			m_entity.handler?.onElementEffectType.Remove(OnElementEffect);
			m_entity.data.damageRecordProperty.damageTextHandle -= OnDamageTextEvent;
		}
		base.Dispose();
	}

	private static void EnqueueComboAttack(int attackerEntityId, int receiverEntityId, float comboDamage)
	{
		SkillUIEventProcess.SkillUIEventInfo skillUIEventInfo = ClassManager.Get<SkillUIEventProcess.SkillUIEventInfo>();
		skillUIEventInfo.entityId = receiverEntityId;
		skillUIEventInfo.eventType = SkillUIEventProcess.ESkillUIEventType.ComboAttack;
		skillUIEventInfo.attackerEntityId = attackerEntityId;
		skillUIEventInfo.receiverEntityId = receiverEntityId;
		skillUIEventInfo.comboDamage = comboDamage;
		VarList varList = VarList.Get();
		varList.AddObject(skillUIEventInfo);
		EventAdapter<EBattleEvents>.instance.Dispatch(EBattleEvents.SkillUIRefreshEvent, varList);
	}
}
