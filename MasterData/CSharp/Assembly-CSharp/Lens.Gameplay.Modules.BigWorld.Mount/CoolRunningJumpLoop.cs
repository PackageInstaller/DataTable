using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Common;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class CoolRunningJumpLoop : BaseState
{
	protected override void EnterDefaultPose()
	{
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
	}

	public override void Leave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			base.Leave(toStateId);
			return;
		}
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: false);
		base.Leave(toStateId);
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

	public override void Move(bool addVelocity = false)
	{
		Vector3 vector = CalcDesiredVelocity();
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.useGravity && !m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded())
		{
			Falling(vector);
			m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
		}
		else
		{
			SetVelocity(vector, immediatelyMove: true, blackBoard.deltaTime);
		}
	}

	protected override void UpdateRotation()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Quaternion currentRotation = entity.data.moveProperty.railControl.GetCurrentRotation();
		currentRotation = Quaternion.LookRotation((currentRotation * Vector3.forward).toXZ());
		entity.transform.rotation = Quaternion.Slerp(entity.transform.rotation, currentRotation, blackBoard.deltaTime * entity.data.characterControlProperty.flyRotationRate * 2f);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		Vector3 zero = Vector3.zero;
		_ = calculationVelocityType & EFsmCharacterVelocityType.Translate;
		_ = 8;
		if ((calculationVelocityType & EFsmCharacterVelocityType.RootMotion) == EFsmCharacterVelocityType.RootMotion)
		{
			zero += m_entity.GetEntity<AliveEntity>().LogicRotation * m_entity.GetEntity<AliveEntity>().GetRootMotionVelocity(blackBoard.deltaTime);
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Logic) == EFsmCharacterVelocityType.Logic)
		{
			zero += m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Forward) == EFsmCharacterVelocityType.Forward)
		{
			zero += m_entity.GetEntity<AliveEntity>().LogicForward * GetMaxSpeed();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.Curve) == EFsmCharacterVelocityType.Curve)
		{
			zero += CalcDesiredCurveVelocity();
		}
		if ((calculationVelocityType & EFsmCharacterVelocityType.RailMove) == EFsmCharacterVelocityType.RailMove && blackBoard.deltaTime > 0f)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			zero += entity.data.moveProperty.railControl.GetRailVelocity(blackBoard.deltaTime, entity.data.aliveProperty.SpeedReviseRatio, entity.data.moveProperty.railOffset);
		}
		return zero + blackBoard.skillVelocity;
	}
}
