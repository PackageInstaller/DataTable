using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class PlayerInputAction : IClass
{
	protected EntityHandle m_playerEntity;

	protected InputTypeParama m_inputTypeParama;

	protected InputShareData m_shareInputData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void RegisterInput(InputTypeParama inputTypeParama, EntityHandle playerEntity, InputShareData shareData)
	{
		m_playerEntity = playerEntity;
		m_inputTypeParama = inputTypeParama;
		m_shareInputData = shareData;
		if (inputTypeParama.inputKeyType != EInputKeyType.None)
		{
			InputManager.AddKeyListener(inputTypeParama.inputKeyType, OnInputKey);
		}
		if (inputTypeParama.inputAxisType != InputManager.EInputAxisType.None)
		{
			InputManager.AddAxisListener(inputTypeParama.inputAxisType, OnInputAxis);
		}
		if (inputTypeParama.inputSingleAxisType != InputManager.EInputSingleAxisType.None)
		{
			InputManager.AddSingleAxisListener(inputTypeParama.inputSingleAxisType, OnInputSingleAxis);
		}
	}

	public void RegisterRecordInput(InputTypeParama inputTypeParam, EntityHandle playerEntity, InputShareData shareData)
	{
		m_playerEntity = playerEntity;
		m_inputTypeParama = inputTypeParam;
		m_shareInputData = shareData;
	}

	protected virtual void OnTriggerInputAction(BaseEventArgs obj)
	{
	}

	public virtual void OnFocused(bool isFocused)
	{
	}

	public virtual void UnRegisterInput()
	{
		m_playerEntity = null;
		if (m_inputTypeParama.inputKeyType != EInputKeyType.None)
		{
			InputManager.RemoveKeyListener(m_inputTypeParama.inputKeyType, OnInputKey);
		}
		if (m_inputTypeParama.inputAxisType != InputManager.EInputAxisType.None)
		{
			InputManager.RemoveAxisListener(m_inputTypeParama.inputAxisType, OnInputAxis);
		}
		if (m_inputTypeParama.inputSingleAxisType != InputManager.EInputSingleAxisType.None)
		{
			InputManager.RemoveSingleAxisListener(m_inputTypeParama.inputSingleAxisType, OnInputSingleAxis);
		}
	}

	protected bool StateSkillLagTimeCheck(Fsm state, ESkillSlotType slot)
	{
		switch (slot)
		{
		case ESkillSlotType.Attack:
		case ESkillSlotType.Skill1:
		case ESkillSlotType.Skill2:
		case ESkillSlotType.EvadeAttack:
		case ESkillSlotType.EvadeBoostAttack:
		case ESkillSlotType.AerialAttack:
			return state.CheckStateTransitionValidity(EFsmStateType.Skill);
		case ESkillSlotType.Evade:
		case ESkillSlotType.EvadeBack:
			return state.CheckStateTransitionValidity(EFsmStateType.Evade);
		case ESkillSlotType.FlightLeftRoll:
		case ESkillSlotType.FlightRightRoll:
		case ESkillSlotType.FlightUpRoll:
		case ESkillSlotType.FlightDownRoll:
			return state.CheckStateTransitionValidity(EFsmStateType.FlightTravelEvade);
		case ESkillSlotType.DoubleJump:
			return state.CheckStateTransitionValidity(EFsmStateType.CurveDoubleJump);
		case ESkillSlotType.Jump:
			if (!state.CheckStateTransitionValidity(EFsmStateType.CurveJump) && !state.CheckStateTransitionValidity(EFsmStateType.CurveFastJump))
			{
				return state.CheckStateTransitionValidity(EFsmStateType.CurveStandJump);
			}
			return true;
		default:
			return true;
		}
	}

	protected bool CheckLock()
	{
		bool playerMouseLock = m_playerEntity.GetEntity<PlayerEntity>().data.playerMouseLock;
		_ = m_playerEntity.GetEntity<PlayerEntity>().data.replaying;
		if (InputManager.ignoreLock)
		{
			return false;
		}
		return playerMouseLock;
	}

	protected void DispatchInterruptEvent(EInputEventType type)
	{
		if (!SkillUtility.CanInterruptSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, type, Vector2.zero) || m_playerEntity.GetEntity<PlayerEntity>().data.replaying)
		{
			return;
		}
		using SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
		skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
		skillEventTransmitArgs.inputControlType = type;
		Entity entity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity;
		Singleton<RecordInputManager>.Instance.OnSkillInterrupt(m_playerEntity.GetEntity<PlayerEntity>(), skillEventTransmitArgs);
		entity?.Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
	}

	protected bool CheckCanInput()
	{
		if (TimeManager.pause)
		{
			return WorldAdapter.GetIsDetectSkillOn();
		}
		return true;
	}

	protected void OnInputSingleAxis(float singleaxis)
	{
	}

	protected virtual void OnInputAxis(Vector2 axis)
	{
	}

	protected virtual void OnInputKey(bool isPress)
	{
	}

	public void ManualInputSingleAxis(float singleAxis)
	{
		OnInputSingleAxis(singleAxis);
	}

	public void ManualInputAxis(Vector2 axis)
	{
		OnInputAxis(axis);
	}

	public void ManualInputKey(bool isPress)
	{
		OnInputKey(isPress);
	}

	public virtual void OnReset()
	{
		m_playerEntity = null;
		m_shareInputData = null;
	}
}
