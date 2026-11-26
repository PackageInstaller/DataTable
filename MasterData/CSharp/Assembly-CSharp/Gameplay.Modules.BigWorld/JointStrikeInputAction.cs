using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.World;
using Protocal.Cs;

namespace Gameplay.Modules.BigWorld;

public class JointStrikeInputAction : PlayerSkillInputAction
{
	private SystemUnlockStore _systemUnlockStore;

	public override void UnRegisterInput()
	{
		base.UnRegisterInput();
		_systemUnlockStore = null;
	}

	protected override void OnInputKey(bool ispress)
	{
		base.OnInputKey(ispress);
		if (ServiceProxy.Instance.Get<SkillService>().CanTriggerBreakCombine(out var monsterData))
		{
			if (!CanCastBreakCombine())
			{
				return;
			}
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
			{
				return;
			}
			HeroEntity entity = controllingHeroEntity.GetEntity<HeroEntity>();
			ulong uUID = m_playerEntity.GetData<AliveData>().UUID;
			if (!monsterData.HasPlayerTriggeredBreakCombine(uUID))
			{
				if (!WeakBreakSystem.UseLocalBreakLogic)
				{
					ServiceProxy.Instance.Get<SkillService>().SendReqBreakCombineAttackBegin(null, monsterData.UUID, entity.data.UUID);
				}
				EntityHandle entity2 = EntityManager.GetEntity(monsterData.entityId);
				ESkillSlotType skillSlotType = GetSkillSlotType(EInputEventType.Skill3);
				SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot((int)skillSlotType);
				if (skillBySlot != null)
				{
					DispatchInterruptEvent(EInputEventType.Skill3);
					m_shareInputData.ResetInput();
					m_playerEntity.entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.CastInput, null);
					entity.data.SetLockTarget(entity2);
					SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
					skillTransmitArgs.slot = (int)skillSlotType;
					skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
					skillTransmitArgs.skillId = skillBySlot.id;
					skillTransmitArgs.ignoreSkillCd = true;
					skillTransmitArgs.ignoreCantSkill = true;
					skillTransmitArgs.ignoreCheckSkillCondition = true;
					skillTransmitArgs.ignoreSpCost = true;
					skillTransmitArgs.breakCombine = true;
					entity.Transmit(Lens.Gameplay.Modules.BigWorld.ETransmitType.ForceSkillStart, skillTransmitArgs);
					skillTransmitArgs.Free();
					monsterData.AddPlayerTriggeredBreakCombine(uUID, entity.data.UUID, (uint)entity.data.configId);
					CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
					e.boolArg = true;
					ExternalManager.DispatchEvent(EExternalEventType.BreakCombineStateChange, e);
					ClassManager.Free(e);
				}
			}
		}
		else if (monsterData == null)
		{
			OnJointStrikeSkill(ispress);
		}
	}

	private bool CanCastBreakCombine()
	{
		if (!CheckCanInput())
		{
			return false;
		}
		if (!SkillInputUtil.CheckCanAttack(Lens.Gameplay.World.ESkillType.UltraSkill))
		{
			return false;
		}
		if (!WorldAdapter.GetSystemUnlock(100))
		{
			return false;
		}
		if (AzurWorld.HomeMgr.isInHome)
		{
			return false;
		}
		EntityHandle entityHandle = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity;
		if (entityHandle != null && entityHandle.entity.data.entityType == EEntityType.Mount)
		{
			return false;
		}
		if (_systemUnlockStore == null)
		{
			_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		}
		if (_systemUnlockStore == null || !_systemUnlockStore.GetSystemIsOpen(3003))
		{
			return false;
		}
		if (!(entityHandle?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (aliveEntity.data.skillSyncInfo.curSkillId > 0 && !aliveEntity.data.controlProperty.CanForceReceiveInputType(EInputEventType.Skill3))
		{
			return false;
		}
		if (!aliveEntity.data.controlProperty.canSkillSlot4)
		{
			return false;
		}
		return true;
	}

	protected bool JointStrikeSkillCastCheck(EntityHandle playerEntity, PetEntity petEntity)
	{
		if (playerEntity == null || petEntity == null)
		{
			return false;
		}
		if (AzurWorld.HomeMgr.isInHome)
		{
			return false;
		}
		if (!petEntity.data.existPetBreakTarget)
		{
			return false;
		}
		return petEntity.data.existPetBreakTarget;
	}

	public void OnJointStrikeSkill(bool isPress)
	{
		if (!isPress)
		{
			return;
		}
		EntityHandle battleFieldEntity = BattleManager.battleFieldEntity;
		if (battleFieldEntity != null && battleFieldEntity.GetEntity<BattleFieldEntity>().data.battleFieldState == EBattleFieldState.ForceOutState)
		{
			return;
		}
		Lens.Gameplay.Modules.BigWorld.Entity entity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity;
		HeroEntity hero = entity as HeroEntity;
		if (hero == null)
		{
			return;
		}
		PetEntity petEntity = hero.data.petEntity?.GetEntity<PetEntity>();
		if (!JointStrikeSkillCastCheck(hero.BindHandle, petEntity))
		{
			using (JointStrikeSkillArgs jointStrikeSkillArgs = ClassManager.Get<JointStrikeSkillArgs>())
			{
				jointStrikeSkillArgs.succeed = false;
				ExternalManager.DispatchEvent(EExternalEventType.JointStrikeSkill, jointStrikeSkillArgs);
				return;
			}
		}
		GetSkillLockDirection2Args skillLockDirection = LockUtility.GetSkillLockDirection2(hero.data.skillProperty.GetSkillBySlot(208).config, hero.BindHandle);
		if ((skillLockDirection.status & SkillLockStatus.LockTarget) == 0)
		{
			using (JointStrikeSkillArgs jointStrikeSkillArgs2 = ClassManager.Get<JointStrikeSkillArgs>())
			{
				jointStrikeSkillArgs2.succeed = false;
				ExternalManager.DispatchEvent(EExternalEventType.JointStrikeSkill, jointStrikeSkillArgs2);
				skillLockDirection.Free();
				return;
			}
		}
		AliveEntity lockTarget = skillLockDirection.lockTarget.GetEntity<AliveEntity>();
		if (WeakBreakSystem.UseLocalBreakLogic)
		{
			SkillUtility.CastJointStrikeSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, hero.data.petEntity, lockTarget.BindHandle, m_playerEntity);
		}
		else
		{
			MonsterEntity monster = lockTarget as MonsterEntity;
			if (monster != null)
			{
				if (monster.data.IsWeaknessPointBreak)
				{
					ServiceProxy.Instance.Get<SkillService>().SendCombineAttack((int errorCode, object msg) =>
					{
						if (errorCode != -9999)
						{
							CSUint32 obj = msg as CSUint32;
							if (obj != null && obj.u32 == 0)
							{
								SkillUtility.CastJointStrikeSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, hero.data.petEntity, lockTarget.BindHandle, m_playerEntity);
							}
						}
					}, hero.data.UUID, lockTarget.data.UUID);
				}
				else if (monster.data.WeaknessPointIdx >= 0 && monster.data.WeaknessIdxCoolDownTime > 0f && !monster.data.IsReleaseJointStrike && !monster.data.IsJointStrikeRequesting)
				{
					int requestWeaknessPointIdx = monster.data.WeaknessPointIdx;
					ulong requestWindowEndTime = monster.data.ServerCoolDownEndTime;
					monster.data.IsJointStrikeRequesting = true;
					ServiceProxy.Instance.Get<SkillService>().SendTeamCombineAttack((int errorCode, object msg) =>
					{
						if (monster.IsValid() && monster.data.WeaknessPointIdx == requestWeaknessPointIdx && monster.data.ServerCoolDownEndTime == requestWindowEndTime)
						{
							monster.data.IsJointStrikeRequesting = false;
							if (errorCode != -9999 && msg is RspTeamCombineAttackBegin { success: not false })
							{
								monster.data.IsReleaseJointStrike = true;
								SkillUtility.CastJointStrikeSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, hero.data.petEntity, lockTarget.BindHandle, m_playerEntity);
							}
						}
					}, hero.data.UUID, (uint)(requestWeaknessPointIdx + 1), lockTarget.data.UUID);
				}
			}
		}
		skillLockDirection.Free();
	}
}
