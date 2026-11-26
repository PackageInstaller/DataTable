using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.BigWorld.Entity.Player.WorldPlayer.Input.InputAction;

public class FlightSkillInputAction : PlayerSkillInputAction
{
	protected override void OnKeyDown()
	{
		base.OnKeyDown();
		if (CanCast())
		{
			EInputEventType eInputEventType = (CanCastMeleeSkill() ? EInputEventType.FlightMeleeSkill : EInputEventType.FlightShootSkill);
			ESkillSlotType skillSlotType = GetSkillSlotType(eInputEventType);
			SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)skillSlotType);
			if (skill != null && skill.config.inputTriggerType == 0)
			{
				OnSkill(eInputEventType, skillSlotType, EInputTriggerType.Down);
			}
		}
	}

	protected override void OnKeyUp()
	{
		base.OnKeyUp();
		if (CanCast())
		{
			EInputEventType eInputEventType = (CanCastMeleeSkill() ? EInputEventType.FlightMeleeSkill : EInputEventType.FlightShootSkill);
			ESkillSlotType skillSlotType = GetSkillSlotType(eInputEventType);
			SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)skillSlotType);
			if (skill != null && skill.config.inputTriggerType == 2)
			{
				OnSkill(eInputEventType, skillSlotType, EInputTriggerType.Up);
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
		EInputEventType eInputEventType = (CanCastMeleeSkill() ? EInputEventType.FlightMeleeSkill : EInputEventType.FlightShootSkill);
		ESkillSlotType skillSlotType = GetSkillSlotType(eInputEventType);
		SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)skillSlotType);
		if (skill == null)
		{
			return false;
		}
		switch ((EInputTriggerType)skill.config.inputTriggerType)
		{
		default:
			return false;
		case EInputTriggerType.Down:
			OnSkill(eInputEventType, skillSlotType, EInputTriggerType.Down);
			return false;
		case EInputTriggerType.Press:
			if (!((float)skill.config.holdTriggerTime > pressedTime * 1000f))
			{
				return OnSkill(eInputEventType, skillSlotType, EInputTriggerType.Press);
			}
			return false;
		}
	}

	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);
		if (m_shareInputData.CheckCanPreInput() && m_shareInputData.preInputType == EInputEventType.FlightShootSkill && CanCast())
		{
			EInputEventType eInputEventType = (CanCastMeleeSkill() ? EInputEventType.FlightMeleeSkill : EInputEventType.FlightShootSkill);
			switch (m_shareInputData.inputTriggerType)
			{
			case EInputTriggerType.Down:
				OnSkill(eInputEventType, GetSkillSlotType(eInputEventType), EInputTriggerType.Down, record: false);
				break;
			case EInputTriggerType.Up:
				OnSkill(eInputEventType, GetSkillSlotType(eInputEventType), EInputTriggerType.Up, record: false);
				break;
			case EInputTriggerType.None:
			case EInputTriggerType.Press:
				break;
			}
		}
	}

	private bool CanCast()
	{
		if (CheckCanInput() && m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity != null)
		{
			PlayerEntity entity = m_playerEntity.GetEntity<PlayerEntity>();
			if (entity == null)
			{
				return false;
			}
			return entity.data.controllingEntity.entity.data.entityType == EEntityType.Mount;
		}
		return false;
	}

	private bool CanCastMeleeSkill()
	{
		return false;
	}

	public override bool OnSkill(EInputEventType inputEventType, ESkillSlotType slot, EInputTriggerType inputTriggerType, bool record = true)
	{
		if (Macro.FORBID_PLAYER_INPUT)
		{
			return false;
		}
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.entity as AliveEntity;
		SkillProperty.Skill skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot((int)slot);
		if (skillBySlot.config.inputTriggerType != (int)inputTriggerType)
		{
			return false;
		}
		if (!StateSkillLagTimeCheck(aliveEntity.state, slot))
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
		SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.slot = (int)slot;
		skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
		skillTransmitArgs.isRotateToTarget = false;
		skillTransmitArgs.skillId = skillBySlot.id;
		aliveEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		skillTransmitArgs.Free();
		return true;
	}
}
