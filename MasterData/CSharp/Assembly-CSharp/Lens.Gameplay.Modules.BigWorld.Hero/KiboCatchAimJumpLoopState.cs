using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Hero;

public class KiboCatchAimJumpLoopState : BaseState
{
	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.entityType == EEntityType.BaseTower || entity.data.entityType == EEntityType.DefenseTower || entity.data.entityType == EEntityType.NPC)
		{
			return false;
		}
		if (entity.data.entityType == EEntityType.Pet || entity.data.entityType == EEntityType.HomePet)
		{
			return entity.data.characterControlProperty.isInCollisionArea;
		}
		return true;
	}

	protected override void EnterDefaultPose()
	{
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.entityType != EEntityType.Pet || !entity.data.transform.IsTransformValid() || entity.IsInCollisionArea())
		{
			Vector3 desiredVelocity = CalcDesiredVelocity();
			Falling(desiredVelocity, entity.state.GetPreviousState() == EFsmStateType.KiboCatchAimCurveJump || entity.state.GetPreviousState() == EFsmStateType.KiboCatchAimCurveStandJump);
			entity.characterMovement.Move(blackBoard.deltaTime);
		}
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().rootMotionController.FlushAccumulatedDeltas();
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

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}

	protected override void UpdateRotation()
	{
		Vector3 forward = Vector3.ProjectOnPlane(CameraManager.mainCamera.transform.forward, Vector3.up);
		m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.Slerp(m_entity.GetEntity<AliveEntity>().transform.rotation, Quaternion.LookRotation(forward), 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * blackBoard.deltaTime)));
	}

	protected override void HandlePlayerInput_localControlled()
	{
		base.HandlePlayerInput_localControlled();
		EntityHandle player = m_entity.GetEntity<AliveEntity>().GetPlayer();
		if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.GetEntity<AliveEntity>().data.entityId != m_entity.GetEntity<AliveEntity>().data.entityId)
		{
			m_entity.GetEntity<AliveEntity>().state.globalData.movementInput = Vector2.zero;
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().state.globalData.movementInput = player.GetEntity<PlayerEntity>().data.playerMoveAxis;
		}
		blackBoard.movementDirection = Vector3.zero;
		blackBoard.movementDirection += Vector3.right * m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.x;
		blackBoard.movementDirection += Vector3.forward * m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.y;
		blackBoard.inputDirEase = Vector2.Lerp(blackBoard.inputDirEase, m_entity.GetEntity<AliveEntity>().state.globalData.movementInput, 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * blackBoard.deltaTime));
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_X, blackBoard.inputDirEase.x);
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_Y, blackBoard.inputDirEase.y);
		Vector3 forward = Vector3.ProjectOnPlane(CameraManager.mainCamera.transform.forward, Vector3.up);
		blackBoard.movementDirection = blackBoard.movementDirection.relativeTo(forward).normalized;
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.interruptSkill && m_entity.GetEntity<AliveEntity>().data.controlProperty.CanForceReceiveInputType(EInputEventType.Move) && blackBoard.movementDirection.magnitude > 0f)
		{
			SkillEventTransmitArgs skillEventTransmitArgs = ClassManager.Get<SkillEventTransmitArgs>();
			skillEventTransmitArgs.type = ESkillEventType.InterruptSkill;
			skillEventTransmitArgs.inputControlType = EInputEventType.Move;
			m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillEvent, skillEventTransmitArgs);
			skillEventTransmitArgs.Free();
		}
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			blackBoard.movementDirection = Vector3.zero;
		}
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
		m_entity.GetEntity<AliveEntity>().data.moveProperty.OnAnyGround = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded();
		m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.OnGround, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded());
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.OnGround, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded());
	}
}
