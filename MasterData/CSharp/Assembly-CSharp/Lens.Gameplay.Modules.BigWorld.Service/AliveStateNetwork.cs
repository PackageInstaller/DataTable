using System;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld.Core.Synchronizing;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class AliveStateNetwork : BaseNetwork
{
	private AliveData m_aliveData;

	public override void InitNetwork(EntityHandle entityHandle)
	{
		base.InitNetwork(entityHandle);
		m_aliveData = entityHandle.GetEntity<AliveEntity>().data;
		InitAliveState();
		m_aliveData.aliveProperty.RegisterSpHpChangeEvent(OnStatusChange);
	}

	private void InitAliveState()
	{
		if (AzurWorld.service.entity.TryGetEntitySyncBlock(m_aliveData.UUID, out var _))
		{
			return;
		}
		if (m_aliveData.isLocalLogic)
		{
			if (m_aliveData.aliveProperty.hp > 0f || m_aliveData.entityType == EEntityType.Item)
			{
				m_aliveData.SetAliveState(EEntityAliveState.Alive);
				return;
			}
			Singleton<SnapshotPropertyManager>.Instance.AddSnapshot(m_aliveData.entityId, (ulong)m_aliveData.entityId, m_aliveData);
			m_aliveData.SetAliveState(EEntityAliveState.Dead);
		}
		else
		{
			m_aliveData.SetAliveState(EEntityAliveState.Alive);
		}
	}

	private void OnStatusChange(EAliveSpHpChangeType status, int _sub)
	{
		CheckLocalLiveState();
	}

	private void CheckLocalLiveState()
	{
		if (m_aliveData.entityType != EEntityType.Pet && m_aliveData.entityType != EEntityType.Mount && m_aliveData.isLocalLogic && m_entity.isAlive && m_aliveData.aliveProperty.hpIndex >= m_aliveData.aliveProperty.hpCount - 1 && Math.Round(m_aliveData.aliveProperty.hp) <= 0.0)
		{
			Dead();
		}
	}

	public void Dead()
	{
		m_entity.handler.onDeadHandler.Invoke(m_EntityHandle);
		if (m_aliveData.isMainControl)
		{
			MainControlDead();
		}
		else
		{
			RemoteEntityDead();
		}
	}

	private void MainControlDead()
	{
		if (!m_entity.isAlive)
		{
			return;
		}
		SkillUtility.InvokeTriggerElementHandle(m_EntityHandle, m_EntityHandle, null, EElementTriggerEventType.BeforeDie);
		if (m_aliveData.entityType == EEntityType.KiBo)
		{
			SkillUtility.InvokeTriggerElementHandle(m_EntityHandle, m_EntityHandle, null, EElementTriggerEventType.OnKiboExit);
		}
		if (m_aliveData.entityType == EEntityType.Hero)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.BroadcastAutoFightToUI, VarList.Get() < value: false);
			if (m_entity == EntityManager.ControllingHeroEntity?.entity)
			{
				EntityHandle controllingEntity = EntityManager.ControllingEntity;
				if (controllingEntity != null && controllingEntity.entity?.data.entityType == EEntityType.Mount)
				{
					m_aliveData.SetCorpseTime(0);
					goto IL_014c;
				}
			}
			float? animatorStateLength = m_aliveData.animator.GetAnimatorStateLength("Dead", 0);
			if (animatorStateLength.HasValue && m_aliveData.unitConfig.corpseTime <= animatorStateLength.Value)
			{
				m_aliveData.SetCorpseTime(animatorStateLength.Value);
			}
		}
		goto IL_014c;
		IL_014c:
		Singleton<SnapshotPropertyManager>.Instance.AddSnapshot(m_aliveData.entityId, (ulong)m_aliveData.entityId, m_aliveData);
		m_aliveData.SetAliveState((m_aliveData.corpseTime > 0) ? EEntityAliveState.Dying : EEntityAliveState.Dead);
		m_entity.Transmit(ETransmitType.Dead, null);
		using (new ProfilerScopeName("aliveStateChangeHandler"))
		{
			m_entity.handler.aliveStateChangeHandler?.Invoke(m_aliveData.aliveState);
		}
		SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		m_entity.state.SetTrigger(m_entity.state.globalData.Dead);
		m_entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		skillStopTransmitArgs.Free();
		SkillUtility.InvokeTriggerElementHandle(m_entity.BindHandle, m_entity.BindHandle, null, EElementTriggerEventType.AfterDie);
		m_aliveData.SetCanBeCollisionChecked(b: false);
		if (m_aliveData is KiBoData { master: { } master } && master.GetEntity<KiBoAIFriendEntity>() != null)
		{
			master.GetEntity<KiBoAIFriendEntity>().data.kiBoAICardProperty.ReduceSummonCount();
		}
		m_entity.Transmit(ETransmitType.EntityDead, null);
		EntityManager.OnEntityDead(m_aliveData.entityId);
	}

	private void RemoteEntityDead()
	{
		m_entity.state?.SetTrigger(m_entity.state.globalData.Dead);
		m_aliveData.SetAliveState((m_aliveData.corpseTime > 0) ? EEntityAliveState.Dying : EEntityAliveState.Dead);
		m_entity.Transmit(ETransmitType.Dead, null);
		SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		m_entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		m_entity.Transmit(ETransmitType.EntityDead, null);
		skillStopTransmitArgs.Free();
		EntityManager.OnEntityDead(m_aliveData.entityId);
	}

	public void EnterOverHurt(bool force = false)
	{
		if (!force && !m_entity.isAlive)
		{
			return;
		}
		if (m_aliveData.isMainControl)
		{
			if (AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerInMountStatus())
			{
				AzurWorld.mountMgr.ReqLeaveMount(isForce: true);
			}
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchOutMountMainControl(null, isForce: true);
			EntityHandle entityHandle = (m_entity.data as HeroData)?.petEntity;
			if (entityHandle != null)
			{
				using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
				heroSwitchBehaviorArgs.direction = entityHandle.entity.transform.forward;
				heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchExit;
				entityHandle.entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
			}
			Singleton<SnapshotPropertyManager>.Instance.AddSnapshot(m_aliveData.entityId, (ulong)m_aliveData.entityId, m_aliveData);
			m_aliveData.SetAliveState(EEntityAliveState.OverHurt);
			using (new ProfilerScopeName("aliveStateChangeHandler"))
			{
				m_entity.handler.aliveStateChangeHandler?.Invoke(m_aliveData.aliveState);
			}
			m_entity.Transmit(ETransmitType.OverHurt, null);
			SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
			skillStopTransmitArgs.stopNormalAttack = true;
			m_entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
			skillStopTransmitArgs.Free();
			m_entity.state.SetBool(m_entity.state.globalData.OverHurt, v: true);
			m_entity.state.ChangeState(EFsmStateType.OverHurt);
		}
		else
		{
			((m_entity.data as HeroData)?.mountPetEntity)?.GetEntity<MountEntity>().LeaveRide();
			m_aliveData.SetAliveState(EEntityAliveState.OverHurt);
			using (new ProfilerScopeName("aliveStateChangeHandler"))
			{
				m_entity.handler.aliveStateChangeHandler?.Invoke(m_aliveData.aliveState);
			}
			m_entity.Transmit(ETransmitType.OverHurt, null);
			SkillStopTransmitArgs skillStopTransmitArgs2 = ClassManager.Get<SkillStopTransmitArgs>();
			skillStopTransmitArgs2.stopNormalAttack = true;
			m_entity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs2);
			skillStopTransmitArgs2.Free();
			m_entity.state.SetBool(m_entity.state.globalData.OverHurt, v: true);
			m_entity.state.ChangeState(EFsmStateType.OverHurt);
		}
	}

	public void EnterRevive()
	{
		if (m_aliveData.aliveState != EEntityAliveState.OverHurt)
		{
			return;
		}
		if (m_aliveData.isMainControl)
		{
			m_aliveData.SetAliveState(EEntityAliveState.Alive);
			using (new ProfilerScopeName("aliveStateChangeHandler"))
			{
				m_entity.handler.aliveStateChangeHandler?.Invoke(m_aliveData.aliveState);
			}
			m_entity.state.lockState = false;
			m_entity.state.SetBool(m_entity.state.globalData.OverHurt, v: false);
			EntityHandle entityHandle = (m_entity.data as HeroData)?.petEntity;
			if (entityHandle != null)
			{
				Vector3 position = m_aliveData.transform.position;
				Quaternion rotation = m_aliveData.transform.rotation;
				using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
				heroSwitchBehaviorArgs.position = position + rotation * BattleConfigManager.Data.heroSwitchOffset;
				heroSwitchBehaviorArgs.direction = rotation * BattleConfigManager.Data.heroSwitchDirection;
				heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchEnter;
				entityHandle.entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
			}
		}
		else
		{
			m_aliveData.SetAliveState(EEntityAliveState.Alive);
			using (new ProfilerScopeName("aliveStateChangeHandler"))
			{
				m_entity.handler.aliveStateChangeHandler?.Invoke(m_aliveData.aliveState);
			}
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack("pre_common_recover");
		if (mediaPack != null)
		{
			AudioManager.Play("Play_SFX_System_FB_PamiAdventure_Rebirth_Finish", m_entity.characterMovement.transform.gameObject);
			MediaPackUtility.MediaPackPlay("pre_common_recover", m_EntityHandle, (float)mediaPack.vfxTime / 1000f, EEffectBindType.Local);
		}
	}

	public override void Dispose()
	{
		if (m_aliveData != null && m_aliveData.aliveProperty != null)
		{
			m_aliveData.aliveProperty.RemoveSpHpChangeEvent(OnStatusChange);
		}
		base.Dispose();
	}
}
