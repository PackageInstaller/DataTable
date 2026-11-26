using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreWeakBreakSystem : BaseManualUpdateSystem, ITransmit
{
	private EntityHandle m_petEntity;

	private bool m_pause;

	private readonly List<int> m_existMonsters = new List<int>();

	private readonly List<ClassHandler<AliveEntity>> m_canBreakMonsters = new List<ClassHandler<AliveEntity>>();

	private RaycastHit[] m_hits;

	private int m_layerMask;

	public override string className { get; set; } = "PreWeakBreakSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticBeforeUpdateCondition => false;

	public override bool staticLateUpdateCondition => false;

	public override void OnReset()
	{
		m_petEntity = null;
		m_existMonsters.Clear();
		m_canBreakMonsters.Clear();
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_petEntity = entity;
		m_hits = new RaycastHit[10];
		m_layerMask = LayerMask.GetMask("Terrain", "Default", "AirWall");
	}

	public override void OnBeforeUpdate()
	{
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (!BattleManager.IsInBattle(m_petEntity) || controllingEntity == null || !(EntityManager.ControllingEntity.GetEntity<AliveEntity>().data is HeroData { petEntity: var petEntity }))
		{
			return;
		}
		if (m_pause && m_petEntity.GetEntity<PetEntity>().data.IsPresent())
		{
			m_pause = false;
		}
		if (petEntity != m_petEntity || m_pause)
		{
			return;
		}
		m_existMonsters.Clear();
		foreach (ClassHandler<AliveEntity> canBreakMonster in m_canBreakMonsters)
		{
			if (canBreakMonster.IsValid())
			{
				m_existMonsters.Add(canBreakMonster.classObj.data.entityId);
			}
		}
		m_canBreakMonsters.Clear();
		UpdatePreBreakThreshold();
		if (!m_petEntity.GetEntity<PetEntity>().data.existPetBreakTarget)
		{
			return;
		}
		using OnCanWeakBreakTriggerParams onCanWeakBreakTriggerParams = ClassManager.Get<OnCanWeakBreakTriggerParams>();
		onCanWeakBreakTriggerParams.entities.AddRange(m_canBreakMonsters);
		SmartTriggerManager.Trigger(ETriggerType.OnCanWeakBreak, onCanWeakBreakTriggerParams);
	}

	public override bool CheckDirty()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (m_petEntity == null || !BattleManager.IsInBattle(m_petEntity) || controllingEntity == null)
		{
			return false;
		}
		if (!(controllingEntity.GetEntity<AliveEntity>().data is HeroData heroData))
		{
			return false;
		}
		if (heroData.petEntity != m_petEntity)
		{
			return m_pause;
		}
		return true;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void UpdatePreBreakThreshold()
	{
		EntityHandle heroEntity = m_petEntity.GetEntity<PetEntity>().data.heroEntity;
		if (m_petEntity.GetEntity<PetEntity>().data.aliveState != EEntityAliveState.Alive || m_petEntity.GetEntity<PetEntity>().data.aliveProperty.hp <= 0f || heroEntity == null || !heroEntity.IsValid())
		{
			m_petEntity.GetEntity<PetEntity>().data.existPetBreakTarget = false;
			return;
		}
		List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
		bool flag = !PlayerJointStrikeSkillCastCheck(heroEntity) || !PetJointStrikeSkillCastCheck(m_petEntity);
		bool flag2 = IsPlayerSkillReady(heroEntity) && IsPetSkillReady(m_petEntity);
		bool flag3 = false;
		bool flag4 = false;
		foreach (EntityHandle item in allMonsters)
		{
			MonsterEntity entity = item.GetEntity<MonsterEntity>();
			if (entity.data.aliveState != EEntityAliveState.Alive || !entity.data.config.isCanBreak || entity.data.controlProperty.inWeakState || entity.data.controlProperty.isRage || ServiceProxy.Instance.Get<SkillService>().CannotBeJointStrike(entity.data.UUID) || !entity.data.controlProperty.canBreak)
			{
				continue;
			}
			flag3 = true;
			if (!flag2)
			{
				continue;
			}
			if (entity.data.aliveProperty.forceBreak)
			{
				flag4 = true;
				m_canBreakMonsters.Add(new ClassHandler<AliveEntity>(entity));
			}
			else if (!flag && entity.data.IsCanJointStrike() && CheckConnectivity(EntityManager.ControllingHeroEntity.entity.transform.position, entity.transform.position))
			{
				float num = Vector3.Distance(entity.transform.position, EntityManager.ControllingEntity.entity.data.transform.position);
				float num2 = Mathf.Abs(entity.transform.position.y - EntityManager.ControllingEntity.entity.data.transform.position.y);
				float num3 = BattleConfigManager.Data.jointStrikeSkillTriggerDistance;
				float num4 = BattleConfigManager.Data.jointStrikeSkillInterruptDistance;
				float num5 = BattleConfigManager.Data.jointStrikeSkillTriggerHeight;
				float num6 = BattleConfigManager.Data.jointStrikeSkillInterruptHeight;
				if (entity.data.config.GetKnisAttackDistance().Count >= 2)
				{
					num3 = entity.data.config.GetKnisAttackDistance().get_Item(0);
					num4 = entity.data.config.GetKnisAttackDistance().get_Item(1);
				}
				if (entity.data.config.GetKnisAttackDistance().Count == 4)
				{
					num5 = entity.data.config.GetKnisAttackDistance().get_Item(2);
					num6 = entity.data.config.GetKnisAttackDistance().get_Item(3);
				}
				if ((m_existMonsters.Contains(entity.data.entityId) && num < num4 && num2 < num6) || (!m_existMonsters.Contains(entity.data.entityId) && num < num3 && num2 < num5))
				{
					flag4 = true;
					m_canBreakMonsters.Add(new ClassHandler<AliveEntity>(entity));
				}
			}
		}
		if (!flag3)
		{
			m_petEntity.GetEntity<PetEntity>().data.existPetBreakTarget = false;
			m_petEntity.GetEntity<PetEntity>().data.jointStrikeType = EPetJoinStrikeType.None;
			m_petEntity.GetEntity<PetEntity>().data.jointStrikeCoolDownTime = 0f;
		}
		else if (!flag4)
		{
			m_petEntity.GetEntity<PetEntity>().data.existPetBreakTarget = false;
			m_petEntity.GetEntity<PetEntity>().data.jointStrikeType = EPetJoinStrikeType.None;
			m_petEntity.GetEntity<PetEntity>().data.jointStrikeCoolDownTime = 0f;
		}
		else
		{
			if (!flag4)
			{
				return;
			}
			bool existPetBreakTarget = false;
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity != null && controllingEntity.IsValid())
			{
				HeroEntity entity2 = controllingEntity.GetEntity<HeroEntity>();
				using GetSkillLockDirection2Args getSkillLockDirection2Args = ClassManager.Get<GetSkillLockDirection2Args>();
				LockUtility.GetPreBreakTarget(entity2.data, getSkillLockDirection2Args, ETargetType.Enemy);
				if (getSkillLockDirection2Args.lockTarget?.GetEntity<AliveEntity>() is MonsterEntity monsterEntity)
				{
					PetData data = m_petEntity.GetEntity<PetEntity>().data;
					MonsterData data2 = monsterEntity.data;
					if (data2.IsWeaknessPointBreak)
					{
						data.jointStrikeType = EPetJoinStrikeType.Break;
						existPetBreakTarget = true;
					}
					else
					{
						data.jointStrikeType = EPetJoinStrikeType.KinsAtk;
						data.jointStrikeCoolDownTime = data2.WeaknessIdxCoolDownTime;
						existPetBreakTarget = true;
					}
				}
			}
			m_petEntity.GetEntity<PetEntity>().data.existPetBreakTarget = existPetBreakTarget;
		}
	}

	public bool PlayerJointStrikeSkillCastCheck(EntityHandle entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (AzurWorld.HomeMgr.isInHome)
		{
			return false;
		}
		AliveData data = entity.GetEntity<AliveEntity>().data;
		if (data == null || data.aliveState != EEntityAliveState.Alive || data.skillSyncInfo.curSkillSlot == 4 || data.fluentBehaviorType == EFluentBehaviorType.PetUltimate || data.fluentBehaviorType == EFluentBehaviorType.Die || entity.GetEntity<AliveEntity>().state.GetCurrentStateType() == EFsmStateType.PetCatch)
		{
			return false;
		}
		if (CheckForceReceiveInputType(entity, EInputEventType.Dodge) || CheckForceReceiveInputType(entity, EInputEventType.JointStrikeSkill))
		{
			return true;
		}
		if (!EntityManager.MainPlayer.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignoreJointStrikeSkill))
		{
			return false;
		}
		return true;
	}

	public bool IsPlayerSkillReady(EntityHandle entity)
	{
		bool num = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(208)?.Ready() ?? false;
		AliveData data = entity.GetEntity<AliveEntity>().data;
		if (!num || data == null || data.fluentBehaviorType == EFluentBehaviorType.JointStrikeSkill)
		{
			return false;
		}
		return true;
	}

	private bool PetJointStrikeSkillCastCheck(EntityHandle entity)
	{
		if (entity == null)
		{
			return false;
		}
		if (!BattleManager.IsInBattle(m_petEntity))
		{
			return false;
		}
		AliveData data = entity.GetEntity<AliveEntity>().data;
		if (data == null || data.skillSyncInfo.curSkillSlot == 206 || data.aliveState != EEntityAliveState.Alive || data.fluentBehaviorType == EFluentBehaviorType.PetUltimate)
		{
			return false;
		}
		return true;
	}

	public bool IsPetSkillReady(EntityHandle entity)
	{
		bool num = entity.GetEntity<AliveEntity>().data.skillProperty.GetSkillBySlot(601)?.Ready() ?? false;
		AliveData data = entity.GetEntity<AliveEntity>().data;
		if (!num || data == null || data.fluentBehaviorType == EFluentBehaviorType.JointStrikeSkill)
		{
			return false;
		}
		return true;
	}

	private bool CheckForceReceiveInputType(EntityHandle entity, EInputEventType inputEventType)
	{
		bool flag = entity.GetEntity<AliveEntity>().data.skillSyncInfo.curSkillId > 0;
		bool flag2 = entity.GetEntity<AliveEntity>().data.controlProperty.CanForceReceiveInputType(inputEventType);
		if (flag | flag2)
		{
			return flag2;
		}
		return true;
	}

	private bool CheckConnectivity(Vector3 startPos, Vector3 targetPos)
	{
		using (new ProfilerScopeName("CheckConnectivity"))
		{
			startPos.y += 0.5f;
			targetPos.y += 0.5f;
			return Physics.SphereCastNonAlloc(startPos, 0.1f, (targetPos - startPos).normalized, m_hits, Vector3.Distance(targetPos, startPos), m_layerMask, QueryTriggerInteraction.Ignore) == 0;
		}
	}

	public override void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.PetExitBattle)
		{
			m_petEntity.GetEntity<PetEntity>().data.existPetBreakTarget = false;
		}
	}
}
