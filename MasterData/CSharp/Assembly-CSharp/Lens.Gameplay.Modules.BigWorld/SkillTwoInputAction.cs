using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.World;

namespace Lens.Gameplay.Modules.BigWorld;

public class SkillTwoInputAction : PlayerSkillInputAction
{
	private SystemUnlockStore _systemUnlockStore;

	public override void UnRegisterInput()
	{
		base.UnRegisterInput();
		_systemUnlockStore = null;
	}

	private bool CanCast()
	{
		if (!CheckCanInput())
		{
			return false;
		}
		if (!SkillInputUtil.CheckCanAttack(Lens.Gameplay.World.ESkillType.Skill2))
		{
			return false;
		}
		if (!MountCheck())
		{
			return false;
		}
		if (_systemUnlockStore == null)
		{
			_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		}
		if (!_systemUnlockStore.GetSystemIsOpen(3000))
		{
			return false;
		}
		EntityHandle entityHandle = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		if (AzurWorld.HomeMgr.isInHome || AzurWorld.HomeDormMgr.IsInDorm)
		{
			return false;
		}
		return true;
	}

	protected override void OnKeyDown()
	{
		base.OnKeyDown();
		if (TryGetPlayableAimWorldEffectId(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill2), out var _) || !CanCast())
		{
			return;
		}
		SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill2));
		if (skill != null && skill.config.inputTriggerType == 0)
		{
			bool flag = OnSkill(EInputEventType.Skill2, GetSkillSlotType(EInputEventType.Skill2), EInputTriggerType.Down);
			if ((AzurWorld.mountMgr.GetRideMountId() != 0) & flag)
			{
				AzurWorld.mountMgr.ReqMountAction(EMountSatietyType.Skill);
			}
		}
	}

	protected override void OnKeyUp()
	{
		base.OnKeyUp();
		if (TryGetPlayableAimWorldEffectId(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill2), out var _))
		{
			if (!CanCast())
			{
				return;
			}
			SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill2));
			if (skill != null)
			{
				EInputTriggerType inputTriggerType = (EInputTriggerType)skill.config.inputTriggerType;
				bool flag = OnSkill(EInputEventType.Skill2, GetSkillSlotType(EInputEventType.Skill2), inputTriggerType);
				if ((AzurWorld.mountMgr.GetRideMountId() != 0) & flag)
				{
					AzurWorld.mountMgr.ReqMountAction(EMountSatietyType.Skill);
				}
			}
		}
		else
		{
			if (!CanCast())
			{
				return;
			}
			SkillProperty.Skill skill2 = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill2));
			if (skill2 != null && skill2.config.inputTriggerType == 2)
			{
				bool flag2 = OnSkill(EInputEventType.Skill2, GetSkillSlotType(EInputEventType.Skill2), EInputTriggerType.Up);
				if ((AzurWorld.mountMgr.GetRideMountId() != 0) & flag2)
				{
					AzurWorld.mountMgr.ReqMountAction(EMountSatietyType.Skill);
				}
			}
		}
	}

	protected override void OnTriggerCharge()
	{
		base.OnTriggerCharge();
		base.OnKeyUp();
		if (CanCast())
		{
			AliveEntity obj = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity as AliveEntity;
			int curSkillId = obj.data.skillSyncInfo.curSkillId;
			SkillProperty.Skill skill = obj.data.skillProperty.GetSkill(curSkillId);
			if (skill != null && skill.config.GetSkillTag().Contains(3))
			{
				DispatchSkillEvent(EInputEventType.Attack, ESkillEventType.Charging);
			}
		}
	}

	protected override bool OnKeyPress(float pressedTime)
	{
		base.OnKeyPress(pressedTime);
		if (!CanCast())
		{
			return false;
		}
		SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.Skill2));
		if (skill == null || skill.config.inputTriggerType != 1 || (float)skill.config.holdTriggerTime > pressedTime * 1000f)
		{
			return false;
		}
		return OnSkill(EInputEventType.Skill2, GetSkillSlotType(EInputEventType.Skill2), EInputTriggerType.Press);
	}

	private void TriggerCharge(EntityHandle entity)
	{
	}

	private bool MountCheck()
	{
		if (AzurWorld.mountMgr.GetRideMountId() == 0L)
		{
			return true;
		}
		if (CheckSatietyCanSkill())
		{
			return true;
		}
		WorldAdapter.ShowFlyMsg(TDWordsTable.Get("ui_notice_mount_skill"));
		return false;
	}

	private bool CheckSatietyCanSkill()
	{
		ulong rideMountId = AzurWorld.mountMgr.GetRideMountId();
		if (rideMountId == 0L || Macro.IgnoreMountSatiety)
		{
			return true;
		}
		float mountSatietyCostByType = AzurWorld.mountMgr.GetMountSatietyCostByType(rideMountId, EMountSatietyType.Skill);
		float num = 0f;
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(rideMountId);
		if (pet != null)
		{
			num = pet.satietyVal;
		}
		return num >= mountSatietyCostByType;
	}

	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);
		if (m_shareInputData.CheckCanPreInput() && m_shareInputData.preInputType == EInputEventType.Skill2)
		{
			switch (m_shareInputData.inputTriggerType)
			{
			case EInputTriggerType.Down:
				OnSkill(EInputEventType.Skill2, GetSkillSlotType(EInputEventType.Skill2), EInputTriggerType.Press, record: false);
				break;
			case EInputTriggerType.Up:
				OnSkill(EInputEventType.Skill2, GetSkillSlotType(EInputEventType.Skill2), EInputTriggerType.Press, record: false);
				break;
			case EInputTriggerType.None:
			case EInputTriggerType.Press:
				break;
			}
		}
	}

	public override bool OnSkill(EInputEventType inputEventType, ESkillSlotType slot, EInputTriggerType inputTriggerType, bool record = true)
	{
		if (Macro.FORBID_PLAYER_INPUT)
		{
			return false;
		}
		EntityHandle entityHandle = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		if (entityHandle.GetEntity<AliveEntity>().data.entityType == EEntityType.Mount)
		{
			return CastMountSkill(inputEventType, slot, inputTriggerType, record);
		}
		return CastHeroSkill(inputEventType, slot, inputTriggerType, record);
	}

	protected bool CastHeroSkill(EInputEventType inputEventType, ESkillSlotType slot, EInputTriggerType inputTriggerType, bool record = true)
	{
		EntityHandle entityHandle = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot((int)slot);
		if (skillBySlot.config.inputTriggerType != (int)inputTriggerType)
		{
			return false;
		}
		if (!StateSkillLagTimeCheck(entity.state, slot))
		{
			if (record)
			{
				m_shareInputData.RecordPreInput(inputEventType, (int)slot, inputTriggerType);
			}
			return false;
		}
		if (!SkillCastCheck(inputEventType, slot, InputManager.CanPreInput(), inputTriggerType))
		{
			return false;
		}
		DispatchInterruptEvent(inputEventType);
		m_shareInputData.ResetInput();
		m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
		if (m_playerEntity.GetEntity<PlayerEntity>().data.replaying)
		{
			return true;
		}
		SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.slot = (int)slot;
		skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
		skillTransmitArgs.skillId = skillBySlot.id;
		Singleton<RecordInputManager>.Instance.OnSkillCast(m_playerEntity.GetEntity<PlayerEntity>(), skillTransmitArgs.slot, skillTransmitArgs.direction, skillTransmitArgs.skillId);
		entity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		skillTransmitArgs.Free();
		return true;
	}

	protected bool CastMountSkill(EInputEventType inputEventType, ESkillSlotType slot, EInputTriggerType inputTriggerType, bool record = true)
	{
		MountEntity mountEntity = m_playerEntity.GetEntity<PlayerEntity>()?.data?.controllingEntity?.GetEntity<MountEntity>();
		if (mountEntity == null || !mountEntity.IsValid())
		{
			return false;
		}
		SkillProperty.Skill skillBySlot = mountEntity.data.skillProperty.GetSkillBySlot((int)slot);
		if (skillBySlot.config.inputTriggerType != (int)inputTriggerType)
		{
			return false;
		}
		if (!StateSkillLagTimeCheck(mountEntity.state, slot))
		{
			if (record)
			{
				m_shareInputData.RecordPreInput(inputEventType, (int)slot, inputTriggerType);
			}
			return false;
		}
		if (!(mountEntity.data.mountProperty is MountPetProperty { mountCfg: { skillCastType: var skillCastType } }))
		{
			return false;
		}
		if (skillCastType == null)
		{
			return false;
		}
		ControlProperty.EMoveType currentMoveType = mountEntity.data.controlProperty.currentMoveType;
		if (!skillCastType.TryGetValue((int)currentMoveType, out var value))
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_mount_unable_castskill"));
			return false;
		}
		if (currentMoveType == ControlProperty.EMoveType.Ground && !mountEntity.data.characterControlProperty.IsGrounded())
		{
			return false;
		}
		if (!SkillCastCheck(inputEventType, slot, InputManager.CanPreInput(), inputTriggerType))
		{
			return false;
		}
		DispatchInterruptEvent(inputEventType);
		m_shareInputData.ResetInput();
		m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
		SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.slot = (int)slot;
		skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
		skillTransmitArgs.skillId = skillBySlot.id;
		skillTransmitArgs.index = value;
		if (DataPropertyUtility.IsDisMountSkill(skillBySlot.id))
		{
			AzurWorld.mountMgr.SkillLeaveMount();
		}
		mountEntity.data.skillProperty.SetPlayedEnd(playedEnd: false);
		mountEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		skillTransmitArgs.Free();
		return true;
	}
}
