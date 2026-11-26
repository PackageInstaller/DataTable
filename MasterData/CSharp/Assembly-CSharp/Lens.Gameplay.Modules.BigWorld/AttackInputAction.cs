using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.World;

namespace Lens.Gameplay.Modules.BigWorld;

public class AttackInputAction : PlayerSkillInputAction
{
	private SkillProperty.Skill GetNormalAttackSkill(out ESkillSlotType slot)
	{
		slot = ESkillSlotType.Attack;
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity))
		{
			return null;
		}
		if (BattleManager.IsInKiBoBattle())
		{
			slot = ESkillSlotType.KiBoVersusCommonSkill1;
		}
		else if (aliveEntity.state.GetCurrentStateType() == EFsmStateType.Evade)
		{
			slot = ESkillSlotType.EvadeAttack;
			if (aliveEntity.data.entityType == EEntityType.Hero && (aliveEntity.data as HeroData).InWitchTime)
			{
				slot = ESkillSlotType.EvadeBoostAttack;
			}
		}
		else if (aliveEntity.data.entityType == EEntityType.Hero && (aliveEntity.data as HeroData).InWitchTime)
		{
			slot = ESkillSlotType.EvadeBoostAttack;
		}
		if (!aliveEntity.data.moveProperty.OnAnyGround)
		{
			slot = ESkillSlotType.AerialAttack;
		}
		SkillProperty.Skill skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot((int)slot);
		if (skillBySlot == null && slot == ESkillSlotType.EvadeBoostAttack)
		{
			slot = ESkillSlotType.EvadeAttack;
			skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot((int)slot);
		}
		return skillBySlot;
	}

	private void OnTransformLeftMouseUp_ReleaseSkill()
	{
		if (!CheckCanInput() || !MountCheck() || !SkillInputUtil.CheckCanAttack(Lens.Gameplay.World.ESkillType.Attack))
		{
			return;
		}
		EntityHandle entityHandle = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity;
		if (!(entityHandle?.entity is AliveEntity aliveEntity) || (entityHandle != null && GetNormalAttackSkill(out var slot) != null && TryGetPlayableDuangSkill(entityHandle, (int)slot, out var skillId) && aliveEntity.data.skillSyncInfo.curSkillId == skillId))
		{
			return;
		}
		using SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
		skillEventTransmitArgs.type = ESkillEventType.DuangDuangDuangOver;
		skillEventTransmitArgs.inputControlType = EInputEventType.None;
		aliveEntity.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
	}

	protected override void OnKeyDown()
	{
		base.OnKeyDown();
		if (Macro.openAIControlMove || Macro.FORBID_PLAYER_INPUT || CheckLock() || !CheckCanInput() || !SkillInputUtil.CheckCanAttack(Lens.Gameplay.World.ESkillType.Attack) || !MountCheck())
		{
			return;
		}
		EntityHandle entityHandle = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity;
		AliveEntity aliveEntity = entityHandle?.entity as AliveEntity;
		if ((entityHandle == null || GetNormalAttackSkill(out var slot) == null || !TryGetPlayableAimWorldEffectId(entityHandle, (int)slot, out var _) || !TryGetPlayableDuangSkill(entityHandle, (int)slot, out var skillId) || aliveEntity.data.skillSyncInfo.curSkillId != skillId) && aliveEntity != null)
		{
			bool flag = CastKeyDown(aliveEntity.BindHandle, record: true);
			if ((AzurWorld.mountMgr.GetRideMountId() != 0) & flag)
			{
				AzurWorld.mountMgr.ReqMountAction(EMountSatietyType.Skill);
			}
		}
	}

	protected override void OnTriggerCharge()
	{
		base.OnTriggerCharge();
		if (m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity)
		{
			int curSkillId = aliveEntity.data.skillSyncInfo.curSkillId;
			SkillProperty.Skill skill = aliveEntity.data.skillProperty.GetSkill(curSkillId);
			if (skill != null && (skill.config.GetSkillTag().Contains(23) || skill.config.GetSkillTag().Contains(2) || skill.config.GetSkillTag().Contains(1)))
			{
				DispatchSkillEvent(EInputEventType.Attack, ESkillEventType.Charging);
			}
		}
	}

	protected override void ForceOnTriggerCharge()
	{
		if (CheckCanInput() && SkillInputUtil.CheckCanAttack(Lens.Gameplay.World.ESkillType.Attack) && m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity)
		{
			int curSkillId = aliveEntity.data.skillSyncInfo.curSkillId;
			SkillProperty.Skill skill = aliveEntity.data.skillProperty.GetSkill(curSkillId);
			if (skill != null && (skill.config.GetSkillTag().Contains(23) || skill.config.GetSkillTag().Contains(2) || skill.config.GetSkillTag().Contains(1)))
			{
				DispatchSkillEvent(EInputEventType.Attack, ESkillEventType.Charging);
			}
			base.ForceOnTriggerCharge();
		}
	}

	public bool CastKeyDown(EntityHandle entity, bool record)
	{
		SkillProperty.Skill normalAttackSkill = GetNormalAttackSkill(out var slot);
		if (normalAttackSkill == null)
		{
			return false;
		}
		if (normalAttackSkill.config.inputTriggerType != 0)
		{
			return false;
		}
		if (m_playerEntity.GetEntity<PlayerEntity>().data.replaying)
		{
			return true;
		}
		return CastNormalSkill(normalAttackSkill, entity.GetEntity<AliveEntity>(), slot, EInputTriggerType.Down, record);
	}

	public bool CastNormalSkill(SkillProperty.Skill normalAttack, AliveEntity entity, ESkillSlotType slot, EInputTriggerType inputTriggerType, bool record)
	{
		if (!StateSkillLagTimeCheck(entity.state, slot))
		{
			return false;
		}
		if (!SkillCastCheck(EInputEventType.Attack, slot, record, inputTriggerType))
		{
			return false;
		}
		DispatchInterruptEvent(EInputEventType.Attack);
		m_shareInputData.ResetInput();
		m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
		if (entity.data.skillSyncInfo.inContinuousAttack && slot != ESkillSlotType.EvadeBoostAttack)
		{
			SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
			skillEventTransmitArgs.type = ESkillEventType.ContinuousAttack;
			Singleton<RecordInputManager>.Instance.OnSkillInterrupt(m_playerEntity.GetEntity<PlayerEntity>(), skillEventTransmitArgs);
			entity.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
			skillEventTransmitArgs.Free();
		}
		else if (entity.data.skillSyncInfo.eventBridgeInterrupt)
		{
			SkillEventTransmitArgs skillEventTransmitArgs2 = ClassManager.Get<SkillEventTransmitArgs>();
			skillEventTransmitArgs2.type = ESkillEventType.InterruptSkill;
			skillEventTransmitArgs2.inputControlType = EInputEventType.Attack;
			Singleton<RecordInputManager>.Instance.OnSkillInterrupt(m_playerEntity.GetEntity<PlayerEntity>(), skillEventTransmitArgs2);
			entity.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs2);
			skillEventTransmitArgs2.Free();
		}
		else
		{
			SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.slot = (int)slot;
			skillTransmitArgs.direction = GetSkillDirection(normalAttack.config);
			skillTransmitArgs.skillId = normalAttack.id;
			Singleton<RecordInputManager>.Instance.OnSkillCast(m_playerEntity.GetEntity<PlayerEntity>(), skillTransmitArgs.slot, skillTransmitArgs.direction, skillTransmitArgs.skillId);
			entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
			skillTransmitArgs.Free();
		}
		return true;
	}

	protected override void OnKeyUp()
	{
		base.OnKeyUp();
		if (!Macro.openAIControlMove && !Macro.FORBID_PLAYER_INPUT && !CheckLock())
		{
			if (GetNormalAttackSkill(out var slot) != null && TryGetPlayableAimWorldEffectId(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)slot, out var _))
			{
				OnTransformLeftMouseUp_ReleaseSkill();
			}
			else
			{
				OnCastUp();
			}
		}
	}

	protected void OnCastUp()
	{
		if (CheckCanInput() && SkillInputUtil.CheckCanAttack(Lens.Gameplay.World.ESkillType.Attack) && m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity)
		{
			bool flag = CastKeyUp(aliveEntity.BindHandle, record: true);
			if ((AzurWorld.mountMgr.GetRideMountId() != 0) & flag)
			{
				AzurWorld.mountMgr.ReqMountAction(EMountSatietyType.Skill);
			}
		}
	}

	public bool CastKeyUp(EntityHandle entity, bool record)
	{
		SkillProperty.Skill normalAttackSkill = GetNormalAttackSkill(out var slot);
		if (normalAttackSkill == null)
		{
			return false;
		}
		if (normalAttackSkill.config.inputTriggerType != 2)
		{
			return false;
		}
		if (m_playerEntity.GetEntity<PlayerEntity>().data.replaying)
		{
			return true;
		}
		return CastNormalSkill(normalAttackSkill, entity.GetEntity<AliveEntity>(), slot, EInputTriggerType.Up, record);
	}

	protected override bool OnKeyPress(float pressedTime)
	{
		base.OnKeyPress(pressedTime);
		if (m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity == null)
		{
			return false;
		}
		SkillProperty.Skill skill1Skill = GetSkill1Skill();
		if (skill1Skill == null)
		{
			return false;
		}
		if (skill1Skill.config.inputTriggerType != 1)
		{
			return false;
		}
		if (pressedTime < (float)skill1Skill.config.holdTriggerTime * 0.001f)
		{
			return false;
		}
		AliveEntity aliveEntity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity as AliveEntity;
		if (aliveEntity.data.skillSyncInfo.skillState == ESkillStateType.InSkill && (!aliveEntity.data.controlProperty.interruptSkill || !aliveEntity.data.controlProperty.CanForceReceiveInputType(EInputEventType.Skill1)))
		{
			return false;
		}
		if (m_playerEntity.GetEntity<PlayerEntity>().data.replaying)
		{
			return true;
		}
		SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
		skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
		skillEventTransmitArgs.inputControlType = EInputEventType.Skill1;
		Entity entity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity;
		Singleton<RecordInputManager>.Instance.OnSkillInterrupt(m_playerEntity.GetEntity<PlayerEntity>(), skillEventTransmitArgs);
		entity?.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
		skillEventTransmitArgs.Free();
		bool flag = OnSkill(EInputEventType.Skill1, GetSkillSlotType(EInputEventType.Skill1), EInputTriggerType.Press);
		if (flag && aliveEntity.data.skillSyncInfo.nextSkillId > 0)
		{
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(aliveEntity.data.skillSyncInfo.nextSkillId);
			if (data.inputTriggerType == 1 && (data.GetSkillTag().Contains(23) || data.GetSkillTag().Contains(2) || data.GetSkillTag().Contains(1)))
			{
				aliveEntity.Transmit(ETransmitType.TriggerNextChargeSkill, null);
			}
		}
		return flag;
	}

	public override void OnFocused(bool isFocused)
	{
		if (!isFocused)
		{
			ForceOnTriggerCharge();
		}
	}

	protected SkillProperty.Skill GetSkill1Skill()
	{
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity))
		{
			return null;
		}
		return aliveEntity.data.skillProperty.GetSkillBySlot(2);
	}

	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);
		if (m_shareInputData.CheckCanPreInput() && m_shareInputData.preInputType == EInputEventType.Attack && !Macro.openAIControlMove && !CheckLock() && CheckCanInput() && m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity)
		{
			bool flag = false;
			switch (m_shareInputData.inputTriggerType)
			{
			case EInputTriggerType.Down:
				flag = CastKeyDown(aliveEntity.BindHandle, record: false);
				break;
			case EInputTriggerType.Up:
				flag = CastKeyUp(aliveEntity.BindHandle, record: false);
				break;
			}
			if (flag)
			{
				m_shareInputData.ResetInput();
			}
		}
	}

	private bool MountCheck()
	{
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (aliveEntity.data.entityType == EEntityType.Mount)
		{
			return false;
		}
		return true;
	}
}
