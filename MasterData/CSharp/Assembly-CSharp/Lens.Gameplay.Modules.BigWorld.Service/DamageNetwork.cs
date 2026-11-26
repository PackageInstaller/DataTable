using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.EntityControlStrategy;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class DamageNetwork : BaseNetwork
{
	private IEntityControlStrategy_Damage _mControlStrategyDamage;

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		IEntityControlStrategy_Damage mControlStrategyDamage;
		if (!m_entity.data.isMainControl)
		{
			IEntityControlStrategy_Damage entityControlStrategy_Damage = new RemoteControlStrategyDamage(m_EntityHandle);
			mControlStrategyDamage = entityControlStrategy_Damage;
		}
		else
		{
			IEntityControlStrategy_Damage entityControlStrategy_Damage = new MainControlStrategyDamage(m_EntityHandle);
			mControlStrategyDamage = entityControlStrategy_Damage;
		}
		_mControlStrategyDamage = mControlStrategyDamage;
	}

	public override void Dispose()
	{
		ClearData();
		base.Dispose();
	}

	public override void ChangePlayerNetworkState()
	{
		base.ChangePlayerNetworkState();
		IEntityControlStrategy_Damage mControlStrategyDamage;
		if (!m_entity.data.isMainControl)
		{
			IEntityControlStrategy_Damage entityControlStrategy_Damage = new RemoteControlStrategyDamage(m_EntityHandle);
			mControlStrategyDamage = entityControlStrategy_Damage;
		}
		else
		{
			IEntityControlStrategy_Damage entityControlStrategy_Damage = new MainControlStrategyDamage(m_EntityHandle);
			mControlStrategyDamage = entityControlStrategy_Damage;
		}
		_mControlStrategyDamage = mControlStrategyDamage;
	}

	public void OnBattlePhaseInfoSync(ObjBattlePhaseInfo battlePhaseInfo)
	{
		if (m_entity is MonsterEntity monsterEntity)
		{
			monsterEntity.data.CheckMultipleHpByServerData(battlePhaseInfo);
		}
		else if (m_entity is KiBoBossEntity kiBoBossEntity)
		{
			kiBoBossEntity.data.CheckMultipleHpByServerData(battlePhaseInfo);
		}
		EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(battlePhaseInfo.fromId);
		if (aliveEntityByUUIDFast != null)
		{
			SkillUtility.InvokeTriggerElementHandle(aliveEntityByUUIDFast, aliveEntityByUUIDFast, m_EntityHandle, EElementTriggerEventType.AttackHpIndexChange);
			SkillUtility.InvokeTriggerElementHandle(aliveEntityByUUIDFast, m_EntityHandle, m_EntityHandle, EElementTriggerEventType.MonsterHpIndexChange);
		}
	}

	public void ShieldInfoNtf(SCShieldInfo _info)
	{
		if (_info != null)
		{
			UpdateShieldData(_info.shields, m_entity);
		}
	}

	public void HurtInfoNtf(HurtInfo _hurt)
	{
		if (m_entity == null || m_entity.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		if (_hurt.fromId != 0L)
		{
			EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(_hurt.fromId);
			if (aliveEntityByUUIDFast != null)
			{
				m_entity.GetSystem<WeakBreakSystem>()?.RecordBreakAttacker(aliveEntityByUUIDFast);
			}
		}
		EntityTransmitRecvHurtInfo(m_entity, _hurt);
		UpdateShieldData(_hurt.shieldCurs, m_entity);
	}

	public void BreakNtf(BreakInfo _break)
	{
		if (!WeakBreakSystem.UseLocalBreakLogic && _break?.val != null)
		{
			if (_break.ShouldSerializeAttackerId())
			{
				EntityHandle attacker = ((_break.attackerId != 0L) ? EntityManager.GetAliveEntityByUUIDFast(_break.attackerId) : null);
				m_entity.GetSystem<WeakBreakSystem>()?.RecordBreakAttacker(attacker);
			}
			m_entity.GetSystem<WeakBreakSystem>()?.ApplyServerBreakData(_break.val);
		}
	}

	private void EntityTransmitRecvHurtInfo(Entity _hero, HurtInfo _hurt)
	{
		using TransmitArgRecvHurt transmitArgRecvHurt = ClassManager.Get<TransmitArgRecvHurt>();
		if (_hurt.ShouldSerializeCurHp())
		{
			transmitArgRecvHurt.isCurHp = true;
			transmitArgRecvHurt.curHp = _hurt.curHp;
			if (_hurt.hpChange < 0)
			{
				AliveEntity aliveEntity = _hero as AliveEntity;
				AliveEntity aliveEntity2 = EntityManager.GetAliveEntityByUUIDFast(_hurt.fromId)?.GetEntity<AliveEntity>();
				if (aliveEntity2 != null)
				{
					DPSRecordManager.AddTempDamageRecord(aliveEntity2.data.entityId, aliveEntity.data.entityId, -_hurt.hpChange);
				}
			}
		}
		if (_hurt.ShouldSerializeTarSp())
		{
			transmitArgRecvHurt.isCurSp = true;
			transmitArgRecvHurt.curSp = _hurt.tarSp;
		}
		if (_hurt.ShouldSerializeDeltaSp())
		{
			transmitArgRecvHurt.isDeltaSp = true;
			transmitArgRecvHurt.deltaSp = _hurt.deltaSp;
		}
		_hero?.Transmit(ETransmitType.RecvHurtInfo, transmitArgRecvHurt);
	}

	private void UpdateShieldData(List<ShieldInfo> shieldInfos, AliveEntity aliveEntity)
	{
		using (new ProfilerScopeName("DamageNetwork.UpdateShieldData"))
		{
			foreach (ShieldInfo shieldInfo in shieldInfos)
			{
				if (shieldInfo.id != 0)
				{
					UpdateShieldData((int)shieldInfo.id, shieldInfo.val, aliveEntity, aliveEntity.data.aliveProperty.shieldHitValueList);
					UpdateShieldData((int)shieldInfo.id, shieldInfo.val, aliveEntity, aliveEntity.data.aliveProperty.shieldOutputValueList);
				}
			}
		}
	}

	private void UpdateShieldData(int shieldID, int shieldHP, AliveEntity aliveEntity, List<ShieldData> shieldDatas)
	{
		ShieldData shieldData = shieldDatas.Find((ShieldData s) => s.id == shieldID);
		if (shieldData == null)
		{
			return;
		}
		shieldData.shieldHp = shieldHP;
		if (shieldData.shieldHp == 0)
		{
			shieldData.removeShieldHandler(aliveEntity.data.entityId);
			if (shieldData.isShowShieldUI)
			{
				CommonIntEventArgs e = ClassManager.Get<CommonIntEventArgs>();
				e.entityId = aliveEntity.data.entityId;
				ExternalManager.DispatchEvent(EExternalEventType.RemoveShield, e);
				ClassManager.Free(e);
				if (aliveEntity.data.campType == ECampType.Monster && (aliveEntity.data as MonsterData).config.enemyType == 1)
				{
					MediaPackUtility.CustomMediaPackPlay(aliveEntity.BindHandle, EMediaPackBattleEvent.BreakBossShield);
				}
			}
		}
		else if (shieldData.isShowShieldUI)
		{
			CommonFloatEventArgs e2 = ClassManager.Get<CommonFloatEventArgs>();
			e2.floatArg = shieldData.shieldHp / shieldData.shieldMaxHp;
			e2.entityId = aliveEntity.data.entityId;
			ExternalManager.DispatchEvent(EExternalEventType.RefreshShield, e2);
			ClassManager.Free(e2);
			if (aliveEntity.data.campType == ECampType.Monster && (aliveEntity.data as MonsterData).config.enemyType == 1)
			{
				MediaPackUtility.CustomMediaPackPlay(aliveEntity.BindHandle, EMediaPackBattleEvent.HitBossShield);
			}
		}
	}

	private void ClearData()
	{
	}
}
