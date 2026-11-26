using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld;

public class CountermeasuresInputAction : PlayerSkillInputAction
{
	private SystemUnlockStore _systemUnlockStore;

	public override void UnRegisterInput()
	{
		base.UnRegisterInput();
		_systemUnlockStore = null;
	}

	protected override void OnKeyDown()
	{
		base.OnKeyDown();
		OnCharacterCountermeasures(EInputTriggerType.Down);
	}

	protected override void OnKeyUp()
	{
		base.OnKeyUp();
		OnCharacterCountermeasures(EInputTriggerType.Up);
	}

	protected override bool OnKeyPress(float pressedTime)
	{
		base.OnKeyPress(pressedTime);
		EntityHandle aliveEntity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity;
		SkillProperty.Skill skill = GetSkill(aliveEntity, 209);
		if (skill == null || skill.config.inputTriggerType != 1 || (float)skill.config.holdTriggerTime > pressedTime * 1000f)
		{
			return false;
		}
		return OnCharacterCountermeasures(EInputTriggerType.Press);
	}

	protected override void OnTriggerCharge()
	{
		base.OnTriggerCharge();
		base.OnKeyUp();
		if (m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity && aliveEntity.data.skillProperty.GetSkill(aliveEntity.data.skillSyncInfo.curSkillId) != null)
		{
			DispatchSkillEvent(EInputEventType.Countermeasures, ESkillEventType.Charging);
		}
	}

	private bool OnCharacterCountermeasures(EInputTriggerType inputTriggerType)
	{
		if (Macro.FORBID_PLAYER_INPUT)
		{
			return false;
		}
		if (!CheckCanInput())
		{
			return false;
		}
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity) || aliveEntity.data.entityType == EEntityType.Mount)
		{
			return false;
		}
		if (!m_playerEntity.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignoreCountermeasures))
		{
			return false;
		}
		SkillProperty.Skill skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot(209);
		if (skillBySlot == null || skillBySlot.config.inputTriggerType != (int)inputTriggerType)
		{
			return false;
		}
		if (m_playerEntity.GetEntity<PlayerEntity>().data.replaying)
		{
			return true;
		}
		if (!StateSkillLagTimeCheck(aliveEntity.state, ESkillSlotType.Countermeasures))
		{
			return false;
		}
		if (!SkillCastCheck(EInputEventType.Countermeasures, ESkillSlotType.Countermeasures, InputManager.CanPreInput(), inputTriggerType))
		{
			return false;
		}
		if (_systemUnlockStore == null)
		{
			_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
		}
		if (!_systemUnlockStore.GetSystemIsOpen(3002))
		{
			return false;
		}
		DispatchInterruptEvent(EInputEventType.Countermeasures);
		m_shareInputData.ResetInput();
		m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
		m_playerEntity.GetEntity<PlayerEntity>().data.SetIsInBattleState(_isInBattleState: true);
		m_playerEntity.GetEntity<PlayerEntity>().data.SetLastEnterBattleTime(TimeManager.globalTime);
		SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.slot = 209;
		skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
		skillTransmitArgs.skillId = skillBySlot.id;
		Singleton<RecordInputManager>.Instance.OnSkillCast(m_playerEntity.GetEntity<PlayerEntity>(), skillTransmitArgs.slot, skillTransmitArgs.direction, skillTransmitArgs.skillId);
		aliveEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		skillTransmitArgs.Free();
		return true;
	}
}
