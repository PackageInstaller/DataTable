using System;
using Azur.Gameplay.WorldElapse;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Args;

namespace Lens.Gameplay.Modules.BigWorld;

public class CommonSummonAgent : IClass
{
	public enum ESummonDieType
	{
		OutTime,
		WithOwner,
		OutMaxCount,
		OutBattle,
		WithChangeHero,
		WithBluePrint,
		WithKilled
	}

	private EntityHandle m_aliveEntity;

	private AliveData m_aliveData;

	private SummonProperty m_summonProperty;

	private Action m_onDie;

	private int m_dieSkillId;

	private bool m_dead;

	private ETimePauseFlag flag = ETimePauseFlag.AzurWorld;

	public bool dead => m_dead;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void Init(EntityHandle aliveEntity)
	{
		m_aliveEntity = aliveEntity;
		m_aliveData = m_aliveEntity.GetEntity<AliveEntity>().data;
		m_summonProperty = m_aliveData.summonProperty;
		RegisterEvent();
	}

	private void RegisterEvent()
	{
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.handler.onControllingEntitySwitch.Add(OnEntityChange);
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.ExitBattle, OnExitBattle);
	}

	public void OnDead()
	{
		if (m_aliveData != null)
		{
			EntityManager.RemoveEntityWithEntityId(m_aliveData.entityId);
		}
	}

	private void OnExitBattle(BaseTriggerParams obj)
	{
		if (Macro.IsBattleSimulator && m_aliveData.summonProperty.dieWithOutBattle)
		{
			DieWithOutBattle();
		}
	}

	public void DieWithOutBattle()
	{
		OnDie(ESummonDieType.OutBattle);
	}

	private void UnRegisterEvent()
	{
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.handler.onControllingEntitySwitch.Remove(OnEntityChange);
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.ExitBattle, OnExitBattle);
	}

	private void OnEntityChange(EntityHandle lastEntity, EntityHandle nextEntity)
	{
		if (Macro.IsBattleSimulator && m_aliveData.summonProperty.dieWithChangeHero)
		{
			DieWithChangeHero();
		}
	}

	public void DieWithChangeHero()
	{
		OnDie(ESummonDieType.WithChangeHero);
	}

	public void DieWithOutMaxCount()
	{
		OnDie(ESummonDieType.OutMaxCount);
	}

	public void DieWithBluePrint()
	{
		OnDie(ESummonDieType.WithBluePrint);
	}

	public void DieWithKilled()
	{
		OnDie(ESummonDieType.WithKilled);
	}

	public void DieWithOutTime()
	{
		OnDie(ESummonDieType.OutTime);
	}

	public void DieWithOwner()
	{
		OnDie(ESummonDieType.WithOwner);
	}

	public virtual void UpdateSummon(float deltaTime)
	{
		if (m_aliveData == null || m_dead || AzurWorld.WorldElapseMgr.IsPaused(flag) || !m_aliveData.isMainControl || m_aliveData.summonProperty == null)
		{
			return;
		}
		SummonProperty summonProperty = m_aliveData.summonProperty;
		if (summonProperty.summonTime > 0f)
		{
			summonProperty.SetSummonTime(summonProperty.summonTime - deltaTime);
		}
		if (summonProperty.summonTime <= 0f)
		{
			DieWithOutTime();
		}
		else if (summonProperty.owner != null)
		{
			AliveEntity entity = summonProperty.owner.GetEntity<AliveEntity>();
			if ((entity == null || entity.data.aliveState != EEntityAliveState.Alive) && summonProperty.dieWithOwner)
			{
				DieWithOwner();
			}
		}
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.OnSkillStop:
			if ((args as OnSkillStopTransmitArgs).skillId == m_dieSkillId)
			{
				OnDieSkillStop();
			}
			break;
		case ETransmitType.SkillUpdatePause:
			flag = (ETimePauseFlag)(AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.BattleSkill) ? 256 : 1);
			break;
		}
	}

	private void OnDie(ESummonDieType type)
	{
		if (m_dead)
		{
			return;
		}
		m_dead = true;
		if (m_aliveEntity.GetEntity<AliveEntity>() is ItemEntity itemEntity)
		{
			itemEntity.StartDie(type);
		}
		switch (type)
		{
		case ESummonDieType.OutTime:
		case ESummonDieType.WithKilled:
			if (m_summonProperty.dieOutTimeSkill > 0)
			{
				CastSkillWithDie(m_summonProperty.dieOutTimeSkill);
			}
			else
			{
				Dead();
			}
			break;
		case ESummonDieType.OutBattle:
			if (m_summonProperty.dieOutTimeSkill > 0)
			{
				CastSkillWithDie(m_summonProperty.dieOutTimeSkill);
			}
			else
			{
				Dead();
			}
			break;
		case ESummonDieType.WithOwner:
			if (m_summonProperty.dieWithOwnerSkill > 0)
			{
				CastSkillWithDie(m_summonProperty.dieWithOwnerSkill);
			}
			else
			{
				Dead();
			}
			break;
		case ESummonDieType.OutMaxCount:
			if (m_summonProperty.dieOutMaxCountSkill > 0)
			{
				CastSkillWithDie(m_summonProperty.dieOutMaxCountSkill);
			}
			else
			{
				Dead();
			}
			break;
		case ESummonDieType.WithChangeHero:
			if (m_summonProperty.dieWithChangeHeroSkill > 0)
			{
				CastSkillWithDie(m_summonProperty.dieWithChangeHeroSkill);
			}
			else
			{
				Dead();
			}
			break;
		case ESummonDieType.WithBluePrint:
			Dead();
			break;
		}
	}

	private void CastSkillWithDie(int skillId)
	{
		if (m_aliveData.aliveState != EEntityAliveState.Alive || m_aliveEntity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId == skillId)
		{
			return;
		}
		if (m_aliveEntity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId > 0)
		{
			using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
			m_aliveEntity.entity.Transmit(ETransmitType.SkillStop, args);
		}
		m_dieSkillId = skillId;
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skillId;
		skillTransmitArgs.slot = m_aliveEntity.GetEntity<AliveEntity>().data.skillProperty.GetSlotBySkillID(skillId);
		skillTransmitArgs.isRotateToTarget = false;
		m_aliveEntity.entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
	}

	private void OnDieSkillStop()
	{
		Dead();
	}

	private void Dead()
	{
		if (m_summonProperty.customDieEffect)
		{
			using DeadStateArgs deadStateArgs = ClassManager.Get<DeadStateArgs>();
			deadStateArgs.deadEffectStageType = m_summonProperty.dieEffectStageType;
			deadStateArgs.deadStateName = m_summonProperty.dieStateName;
			deadStateArgs.fadeDuration = m_summonProperty.dieFadeDuration;
			deadStateArgs.deadEffectMediaPack = m_summonProperty.dieEffectMediaPack;
			if (m_aliveEntity.entity.state != null)
			{
				m_aliveEntity.entity.state.globalData.SetDeadStateArgs(deadStateArgs);
			}
		}
		EntityManager.TriggerDead(m_aliveData.entityId);
	}

	public virtual void OnReset()
	{
		if (m_aliveEntity != null)
		{
			EntityManager.OnCreateSummonFailed(m_aliveEntity.GetEntity<AliveEntity>().data.summonProperty.verifyInfo.battleIndex);
			ulong uUID = m_aliveEntity.GetEntity<AliveEntity>().data.UUID;
			if (m_aliveEntity.GetEntity<AliveEntity>().data.isMainControl)
			{
				ServiceProxy.Instance.Get<SummonService>().SendRemoveSummon(uUID, 0);
			}
			if (Macro.IsBattleSimulator)
			{
				ServiceProxy.Instance.Get<SummonService>().SetControlData(uUID, isAdd: false);
			}
		}
		m_dead = false;
		UnRegisterEvent();
		m_aliveEntity = null;
		m_aliveData = null;
		m_onDie = null;
		m_dieSkillId = 0;
	}
}
