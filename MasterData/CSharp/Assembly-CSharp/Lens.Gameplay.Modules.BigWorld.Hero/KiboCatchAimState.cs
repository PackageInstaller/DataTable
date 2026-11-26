using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Hero;

public class KiboCatchAimState : BaseState
{
	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		blackBoard.inputDirEase = Vector2.Lerp(blackBoard.inputDirEase, m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.normalized, 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * blackBoard.deltaTime));
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_X, blackBoard.inputDirEase.x);
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_Y, blackBoard.inputDirEase.y);
	}

	protected override void EnterDefaultPose()
	{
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
