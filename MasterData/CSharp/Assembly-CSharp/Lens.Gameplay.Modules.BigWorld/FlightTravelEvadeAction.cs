using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FlightTravelEvadeAction : PlayerSkillInputAction, IInputUpdate
{
	private float m_evadeKeyPressTime;

	private bool m_evadePressed;

	protected override void OnInputKey(bool ispress)
	{
		base.OnInputKey(ispress);
		OnCharacterEvade(ispress);
	}

	private void OnCharacterEvade(bool isPress)
	{
		if (!isPress)
		{
			m_evadePressed = isPress;
		}
		else
		{
			if (!CheckCanInput() || Macro.FORBID_PLAYER_INPUT || !(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity) || !StateSkillLagTimeCheck(aliveEntity.state, ESkillSlotType.FlightDownRoll) || !SkillCastCheck(EInputEventType.Dodge, ESkillSlotType.FlightLeftRoll))
			{
				return;
			}
			m_evadePressed = isPress;
			m_evadeKeyPressTime = 0f;
			aliveEntity.data.controlProperty.isEvadeKeyPressOverTime = false;
			DispatchInterruptEvent(EInputEventType.Dodge);
			m_shareInputData.ResetInput();
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			m_playerEntity.GetEntity<PlayerEntity>().data.SetIsInBattleState(_isInBattleState: true);
			m_playerEntity.GetEntity<PlayerEntity>().data.SetLastEnterBattleTime(TimeManager.globalTime);
			MyVector2 playerMoveAxis = m_playerEntity.GetEntity<PlayerEntity>().data.playerMoveAxis;
			int num = 756;
			if (playerMoveAxis == MyVector2.zero)
			{
				if (aliveEntity.data.moveProperty.railOffset.x <= 0f)
				{
					num = 757;
					aliveEntity.data.skillSyncInfo.SetEvadeType(EEvadeDirectionType.Right);
				}
				else
				{
					aliveEntity.data.skillSyncInfo.SetEvadeType(EEvadeDirectionType.Left);
				}
			}
			else
			{
				float num2 = Vector2.SignedAngle(Vector2.up, playerMoveAxis);
				if (Mathf.Abs(num2) <= 45f)
				{
					num = 758;
					aliveEntity.data.skillSyncInfo.SetEvadeType(EEvadeDirectionType.Up);
				}
				else if (Mathf.Abs(num2) > 135f)
				{
					num = 759;
					aliveEntity.data.skillSyncInfo.SetEvadeType(EEvadeDirectionType.Down);
				}
				else if (num2 < 0f)
				{
					num = 757;
					aliveEntity.data.skillSyncInfo.SetEvadeType(EEvadeDirectionType.Right);
				}
				else
				{
					aliveEntity.data.skillSyncInfo.SetEvadeType(EEvadeDirectionType.Left);
				}
			}
			SkillProperty.Skill skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot(num);
			SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.slot = num;
			skillTransmitArgs.direction = playerMoveAxis;
			skillTransmitArgs.isRotateToTarget = false;
			skillTransmitArgs.skillId = skillBySlot.id;
			aliveEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
			skillTransmitArgs.Free();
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
			OnCharacterEvade(isPress: true);
			m_shareInputData.ResetInput();
		}
	}
}
