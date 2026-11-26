using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Guide;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerSkillInputAction : PlayerInputAction, IInputUpdate
{
	public enum EInputKeyState
	{
		None,
		Pressed
	}

	private EInputKeyState m_inputKeyState;

	private float m_pressedTime;

	private static LuaTable m_guideTable;

	private static LuaFunction m_notForceCastSkillFunc;

	protected override void OnTriggerInputAction(BaseEventArgs obj)
	{
		if (obj is GuideInputActionArgs guideInputActionArgs)
		{
			if ((guideInputActionArgs.inputEventType == GuideConst.InputKey2ActionMap.get_Item(EInputKeyType.EBack) || guideInputActionArgs.inputEventType == GuideConst.InputKey2ActionMap.get_Item(EInputKeyType.EMainMouseLock) || guideInputActionArgs.inputEventType == GuideConst.InputKey2ActionMap.get_Item(EInputKeyType.EMainMouseLockAlways)) && guideInputActionArgs.isPress)
			{
				ForceOnTriggerCharge();
			}
			base.OnTriggerInputAction(obj);
		}
	}

	protected override void OnInputKey(bool isPress)
	{
		if (isPress && Macro.FORBID_PLAYER_INPUT)
		{
			return;
		}
		switch (m_inputKeyState)
		{
		case EInputKeyState.None:
			if (isPress)
			{
				OnKeyDown();
				m_inputKeyState = EInputKeyState.Pressed;
				m_pressedTime = 0f;
			}
			else
			{
				OnTriggerCharge();
			}
			break;
		case EInputKeyState.Pressed:
			if (!isPress)
			{
				m_inputKeyState = EInputKeyState.None;
				OnKeyUp();
			}
			break;
		}
	}

	public override void OnReset()
	{
		if (Macro.SKILL_OPT_VALUE)
		{
			base.OnReset();
			m_inputKeyState = EInputKeyState.None;
			m_pressedTime = 0f;
		}
	}

	protected virtual void OnKeyDown()
	{
	}

	protected virtual void OnKeyUp()
	{
	}

	protected virtual bool OnKeyPress(float pressedTime)
	{
		return false;
	}

	protected virtual void OnTriggerCharge()
	{
	}

	protected virtual void ForceOnTriggerCharge()
	{
	}

	public virtual void Update(float deltaTime)
	{
		if (m_inputKeyState == EInputKeyState.Pressed)
		{
			m_pressedTime += deltaTime;
			if (OnKeyPress(m_pressedTime))
			{
				m_inputKeyState = EInputKeyState.None;
			}
		}
	}

	protected bool TryGetPlayableAimWorldEffectId(EntityHandle entity, int slot, out int worldEffectId)
	{
		worldEffectId = 0;
		SkillProperty.Skill skill = GetSkill(entity, slot);
		if (skill == null)
		{
			return false;
		}
		IReadOnlyList<int> listVal = TDGameTable.GetData("WORLD_PUZZLE_PLAYABLE_AIM").listVal;
		if (listVal == null || listVal.Count < 3)
		{
			return false;
		}
		for (int i = 0; i + 1 < listVal.Count; i += 3)
		{
			if (listVal.get_Item(i) == skill.id)
			{
				worldEffectId = listVal.get_Item(i + 2);
				return true;
			}
		}
		return false;
	}

	protected bool TryGetPlayableDuangSkill(EntityHandle entity, int slot, out int skillId)
	{
		skillId = -1;
		if (GetSkill(entity, slot) == null)
		{
			return false;
		}
		IReadOnlyList<int> listVal = TDGameTable.GetData("WORLD_PUZZLE_PLAYABLE_AIM").listVal;
		if (listVal == null || listVal.Count < 3)
		{
			return false;
		}
		skillId = listVal.get_Item(1);
		return true;
	}

	public virtual bool OnSkill(EInputEventType inputEventType, ESkillSlotType slot, EInputTriggerType inputTriggerType, bool record = true)
	{
		if (Macro.FORBID_PLAYER_INPUT)
		{
			return false;
		}
		AliveEntity aliveEntity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity as AliveEntity;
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
		if (m_playerEntity.GetEntity<PlayerEntity>().data.replaying)
		{
			return true;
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
		Singleton<RecordInputManager>.Instance.OnSkillCast(m_playerEntity.GetEntity<PlayerEntity>(), skillTransmitArgs.slot, skillTransmitArgs.direction, skillTransmitArgs.skillId);
		aliveEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
		skillTransmitArgs.Free();
		return true;
	}

	protected SkillProperty.Skill GetSkill(EntityHandle aliveEntity, int slot)
	{
		return aliveEntity?.GetEntity<AliveEntity>()?.data.skillProperty.GetSkillBySlot(slot);
	}

	public ESkillSlotType GetSkillSlotType(EInputEventType type)
	{
		return type switch
		{
			EInputEventType.Attack => ESkillSlotType.Attack, 
			EInputEventType.Skill1 => ESkillSlotType.Skill1, 
			EInputEventType.Skill2 => ESkillSlotType.Skill2, 
			EInputEventType.Skill3 => ESkillSlotType.UltraSkill, 
			EInputEventType.PetUltimate => ESkillSlotType.CommandPetUltra, 
			EInputEventType.JointStrikeSkill => ESkillSlotType.PetJointStrikeSkill, 
			EInputEventType.KiBoVersusCommonSkill1 => ESkillSlotType.KiBoVersusCommonSkill1, 
			EInputEventType.KiBoVersusCommonSkill2 => ESkillSlotType.KiBoVersusCommonSkill2, 
			EInputEventType.PopperPartySkill => ESkillSlotType.PopperPartySkill, 
			EInputEventType.FlightShootSkill => ESkillSlotType.FlightShootSkill, 
			EInputEventType.FlightUltimate => ESkillSlotType.FlightUltimateSkill, 
			EInputEventType.FlightMeleeSkill => ESkillSlotType.FlightMeleeSkill, 
			EInputEventType.CoolRunningSkill => ESkillSlotType.CoolRunningSkill, 
			_ => (ESkillSlotType)(type - 2 + 2), 
		};
	}

	protected bool SkillCastCheck(EInputEventType inputEventType, ESkillSlotType slot, bool record = true, EInputTriggerType inputTriggerType = EInputTriggerType.None)
	{
		if (slot == ESkillSlotType.None)
		{
			return false;
		}
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity { data: var data } aliveEntity))
		{
			return false;
		}
		SkillProperty.Skill skillBySlot = data.skillProperty.GetSkillBySlot((int)slot);
		SkillProperty.Skill skill = ((skillBySlot == null) ? null : (data.skillProperty.GetSkill(skillBySlot.id) ?? skillBySlot));
		bool flag = skill?.Ready() ?? false;
		if (slot == ESkillSlotType.UltraSkill)
		{
			flag = aliveEntity.data.aliveProperty.sp >= (float)skill.config.spCost;
		}
		if (!flag)
		{
			return false;
		}
		EPlayerInputType type = EPlayerInputType.ignoreNone;
		switch (inputEventType)
		{
		case EInputEventType.Attack:
			type = EPlayerInputType.ignoreAttack;
			break;
		case EInputEventType.Skill1:
		case EInputEventType.Skill2:
			type = EPlayerInputType.ignoreSkill;
			break;
		case EInputEventType.Skill3:
			type = EPlayerInputType.ignoreUltimateSkill;
			break;
		case EInputEventType.Dodge:
			type = EPlayerInputType.ignoreEvade;
			break;
		case EInputEventType.PetPuzzleSkill:
			type = EPlayerInputType.ignoreUltimateSkill;
			break;
		case EInputEventType.PetUltimate:
			type = EPlayerInputType.ignorePetSkill;
			break;
		case EInputEventType.JointStrikeSkill:
			type = EPlayerInputType.ignoreJointStrikeSkill;
			break;
		case EInputEventType.Countermeasures:
			type = EPlayerInputType.ignoreCountermeasures;
			break;
		case EInputEventType.PopperPartySkill:
			type = EPlayerInputType.ignorePopperPartySkill;
			break;
		case EInputEventType.FlightShootSkill:
		case EInputEventType.FlightMeleeSkill:
			type = EPlayerInputType.ignoreFlightSkill;
			break;
		case EInputEventType.FlightUltimate:
			type = EPlayerInputType.ignoreFlightUltimateSkill;
			break;
		case EInputEventType.FlightRush:
			type = EPlayerInputType.ignoreFlightTravelRush;
			break;
		}
		if (!CheckCanCastSkill(inputEventType, (int)slot, aliveEntity) || !skill.CanReleaseSkill(data) || !m_playerEntity.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(type))
		{
			if (aliveEntity.state.IsSwimming())
			{
				m_shareInputData.ResetInput();
				return false;
			}
			if (aliveEntity.state.Jump() || aliveEntity.state.currentFsmStateType == EFsmStateType.JumpLoop)
			{
				m_shareInputData.ResetInput();
				return false;
			}
			if (record)
			{
				m_shareInputData.RecordPreInput(inputEventType, (int)slot, inputTriggerType);
			}
			return false;
		}
		m_shareInputData.RecordPreInput(EInputEventType.None, 0, EInputTriggerType.None);
		return true;
	}

	private void CacheGuideFunctions()
	{
		m_guideTable = LuaShitManager.GuideManager;
		m_notForceCastSkillFunc = m_guideTable.Get<LuaFunction>("getIsNotForceCastSkill");
	}

	protected bool CheckCanCastSkill(EInputEventType type, int slot, AliveEntity entity)
	{
		bool flag = true;
		if (Macro.SKILL_OPT_VALUE)
		{
			if (m_notForceCastSkillFunc == null)
			{
				CacheGuideFunctions();
			}
			flag = m_notForceCastSkillFunc != null && m_notForceCastSkillFunc.Func<LuaTable, bool>(m_guideTable);
		}
		else
		{
			flag = LuaShitManager.GuideManager.DoFunc<bool>("getIsNotForceCastSkill");
		}
		if (flag)
		{
			return false;
		}
		bool flag2 = entity.data.skillSyncInfo.curSkillId > 0;
		if (!entity.data.moveProperty.OnAnyGround && !CanAerialAttack(entity.BindHandle, slot))
		{
			return false;
		}
		bool flag3 = entity.data.controlProperty.CanForceReceiveInputType(type);
		if (flag2 | flag3)
		{
			return flag3;
		}
		if (!entity.data.controlProperty.canSkill && type != EInputEventType.Attack)
		{
			return false;
		}
		if (!entity.data.controlProperty.canPopperPartySkill && type == EInputEventType.PopperPartySkill)
		{
			return false;
		}
		return entity.data.controlProperty.GetFreezeSkillSlotCounter(slot) == 0;
	}

	protected bool CanAerialAttack(EntityHandle entity, int slot)
	{
		if (entity.entity.data.entityType == EEntityType.Mount)
		{
			return true;
		}
		if (entity.entity.data.entityType != EEntityType.Mount && slot == 301)
		{
			return true;
		}
		if (entity.entity.data.entityType == EEntityType.ControllableEntity && slot == 4)
		{
			return true;
		}
		return false;
	}

	protected Vector2 GetSkillDirection(TDSkillsubLogic skillConfig)
	{
		PlayerData playerData = m_playerEntity.GetEntity<PlayerEntity>()?.data;
		if (playerData != null && playerData.replaying)
		{
			return playerData.GetRecordSkillDirections();
		}
		EntityHandle entityHandle = playerData?.controllingEntity;
		return LockUtility.GetSkillLockDirection(skillConfig, entityHandle);
	}

	protected void DispatchSkillEvent(EInputEventType type, ESkillEventType ev)
	{
		if (m_playerEntity.GetEntity<PlayerEntity>().data.replaying)
		{
			return;
		}
		using SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
		skillEventTransmitArgs.type = ev;
		skillEventTransmitArgs.inputControlType = type;
		Entity entity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity;
		Singleton<RecordInputManager>.Instance.OnSkillInterrupt(m_playerEntity.GetEntity<PlayerEntity>(), skillEventTransmitArgs);
		entity?.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
	}
}
