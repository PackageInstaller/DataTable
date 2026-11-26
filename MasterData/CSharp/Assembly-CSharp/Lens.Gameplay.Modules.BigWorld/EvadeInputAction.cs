using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EvadeInputAction : PlayerSkillInputAction, IInputUpdate
{
	private float m_evadeKeyPressTime;

	private bool m_evadePressed;

	private SystemUnlockStore _systemUnlockStore;

	public override void UnRegisterInput()
	{
		base.UnRegisterInput();
		_systemUnlockStore = null;
	}

	protected override void OnInputKey(bool ispress)
	{
		base.OnInputKey(ispress);
		if (!CheckLock())
		{
			if (_systemUnlockStore == null)
			{
				_systemUnlockStore = StoreManager.GetStore<SystemUnlockStore>();
			}
			OnCharacterEvade(ispress);
		}
	}

	private void OnCharacterEvade(bool isPress, bool fromPreInput = false)
	{
		if (!isPress)
		{
			m_evadePressed = isPress;
		}
		else
		{
			if (!CheckCanInput() || Macro.FORBID_PLAYER_INPUT || !(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity) || aliveEntity.data.entityType == EEntityType.Mount || !StateSkillLagTimeCheck(aliveEntity.state, ESkillSlotType.Evade) || !SkillCastCheck(EInputEventType.Dodge, ESkillSlotType.Evade) || !_systemUnlockStore.GetSystemIsOpen(3001))
			{
				return;
			}
			m_evadePressed = isPress;
			m_evadeKeyPressTime = 0f;
			aliveEntity.data.controlProperty.isEvadeKeyPressOverTime = false;
			if (fromPreInput)
			{
				using (Singleton<RecordInputManager>.Instance.EnterEvadePreInputInterrupt(aliveEntity))
				{
					DispatchInterruptEvent(EInputEventType.Dodge);
				}
			}
			else
			{
				DispatchInterruptEvent(EInputEventType.Dodge);
			}
			m_shareInputData.ResetInput();
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			m_playerEntity.GetEntity<PlayerEntity>().data.SetIsInBattleState(_isInBattleState: true);
			m_playerEntity.GetEntity<PlayerEntity>().data.SetLastEnterBattleTime(TimeManager.globalTime);
			using (fromPreInput ? Singleton<RecordInputManager>.Instance.EnterEvadePreInputCast(aliveEntity) : default(RecordInputManager.ReplayExecutionPointScope))
			{
				if (!m_playerEntity.GetEntity<PlayerEntity>().data.replaying)
				{
					SkillProperty.Skill skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot(101);
					SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
					skillTransmitArgs.slot = 101;
					skillTransmitArgs.direction = GetSkillDirection(skillBySlot.config);
					skillTransmitArgs.skillId = skillBySlot.id;
					if (skillTransmitArgs.direction == Vector2.zero)
					{
						skillTransmitArgs.slot = 102;
						skillTransmitArgs.skillId = aliveEntity.data.skillProperty.GetSkillBySlot(102).id;
					}
					Singleton<RecordInputManager>.Instance.OnSkillCast(m_playerEntity.GetEntity<PlayerEntity>(), skillTransmitArgs.slot, skillTransmitArgs.direction, skillTransmitArgs.skillId);
					aliveEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
					skillTransmitArgs.Free();
				}
			}
		}
	}

	public new void Update(float deltaTime)
	{
		if (m_evadePressed)
		{
			AliveEntity aliveEntity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity as AliveEntity;
			m_evadeKeyPressTime += deltaTime;
			if (aliveEntity != null && aliveEntity.IsValid() && m_evadeKeyPressTime >= aliveEntity.data.characterControlProperty.evadeKeyPressTime)
			{
				aliveEntity.data.controlProperty.isEvadeKeyPressOverTime = true;
			}
		}
		if (m_shareInputData.CheckCanPreInput() && m_shareInputData.preInputType == EInputEventType.Dodge && SkillCastCheck(m_shareInputData.preInputType, (ESkillSlotType)m_shareInputData.preInputSlot, record: false))
		{
			OnCharacterEvade(isPress: true, fromPreInput: true);
			m_shareInputData.ResetInput();
		}
	}
}
