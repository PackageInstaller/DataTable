using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Args;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class PopperPartyWindAirState : BaseState
{
	private ulong m_uniqueId;

	private float m_verticalVelocity;

	public float upAcceleration = 5f;

	public float maxHeight = 10f;

	public float maxUpSpeed = 5f;

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.animator.GetCurrentAnimatorStateInfo(0).name == "FastRun")
		{
			if (entity.data.aliveProperty.moveSpeed < 1f || entity.data.aliveProperty.fastRunSpeedFactor < 1f)
			{
				entity.data.characterControlProperty.jumpLateralSpeed = 7.15f;
			}
			else
			{
				float jumpLateralSpeed = entity.data.aliveProperty.moveSpeed * entity.data.aliveProperty.fastRunSpeedFactor;
				entity.data.characterControlProperty.jumpLateralSpeed = jumpLateralSpeed;
			}
		}
		else if (entity.data.aliveProperty.moveSpeed < 1f)
		{
			entity.data.characterControlProperty.jumpLateralSpeed = 5.5f;
		}
		else
		{
			entity.data.characterControlProperty.jumpLateralSpeed = entity.data.aliveProperty.moveSpeed;
		}
		PopperPartyStateArgs popperPartyStateArgs = blackBoard.popperPartyStateArgs;
		m_uniqueId = popperPartyStateArgs.uniqueId;
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.animator.lockState = true;
		entity.data.animator.CrossFade("Jump_Loop", 0.25f);
		entity.characterMovement.constrainToGround = false;
		entity.characterMovement.PauseGroundConstraint();
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_verticalVelocity = 0f;
		calculationVelocityType = EFsmCharacterVelocityType.Logic;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl && !(m_entity.GetEntity<AliveEntity>().state.GetState<IFsmState>(toStateId) is CurveDoubleJumpState))
		{
			using FilterElementTransmitArgs filterElementTransmitArgs = ClassManager.Get<FilterElementTransmitArgs>();
			filterElementTransmitArgs.uniqueId = m_uniqueId;
			m_entity.entity.Transmit(ETransmitType.FreeElement, filterElementTransmitArgs);
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.animator.lockState = false;
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.characterMovement.constrainToGround = true;
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.entityType != EEntityType.Pet || !entity.data.transform.IsTransformValid() || entity.IsInCollisionArea())
		{
			Vector3 vector = CalcDesiredVelocity();
			Vector3 up = Vector3.up;
			if (entity.LogicPosition.y - maxHeight < maxHeight)
			{
				m_verticalVelocity += upAcceleration * blackBoard.deltaTime;
				m_verticalVelocity = Mathf.Min(m_verticalVelocity, maxUpSpeed);
			}
			else
			{
				m_verticalVelocity = 0f;
			}
			Vector3 vector2 = up.normalized * m_verticalVelocity;
			SetVelocity(vector + vector2);
			entity.characterMovement.Move(blackBoard.deltaTime);
		}
	}

	protected override float GetMaxSpeed()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.jumpLateralSpeed;
	}

	protected override float GetMaxAcceleration()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.maxAcceleration * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.airControl;
	}

	protected override float GetMaxBrakingDeceleration()
	{
		if (!m_entity.GetEntity<AliveEntity>().characterMovement.isOnGround)
		{
			return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.brakingDecelerationFalling;
		}
		return 0f;
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}
}
