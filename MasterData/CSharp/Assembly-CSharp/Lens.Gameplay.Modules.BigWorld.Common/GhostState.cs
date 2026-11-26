using System.Text;
using Azur.Gameplay.Core.Net;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class GhostState : BaseState
{
	private LayerMask m_collisionLayers;

	public override void OnUpdate()
	{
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
		using ChangeEntityFadeArgs changeEntityFadeArgs = ClassManager.Get<ChangeEntityFadeArgs>();
		changeEntityFadeArgs.fadeValue = 1f;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ChangeEntityFade, changeEntityFadeArgs);
		m_entity.GetEntity<AliveEntity>().characterMovement.collisionLayers = m_collisionLayers;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: true);
		if (CameraManager.GetTactics().GetVirtualCamera().TryGetComponent<WorldCinemachineCollider>(out var component))
		{
			component.enabled = true;
		}
		m_entity.GetEntity<AliveEntity>().characterMovement.constrainToGround = true;
		SendSeverGhostMove(isGhostMove: false);
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: false);
		SetVelocity(CalcDesiredVelocity());
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		m_entity.GetEntity<AliveEntity>().characterMovement.constrainToGround = false;
		m_collisionLayers = m_entity.GetEntity<AliveEntity>().characterMovement.collisionLayers;
		m_entity.GetEntity<AliveEntity>().characterMovement.collisionLayers = LayerMask.GetMask("Nothing");
		using ChangeEntityFadeArgs changeEntityFadeArgs = ClassManager.Get<ChangeEntityFadeArgs>();
		changeEntityFadeArgs.fadeValue = 0f;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ChangeEntityFade, changeEntityFadeArgs);
		if (CameraManager.GetTactics().GetVirtualCamera().TryGetComponent<WorldCinemachineCollider>(out var component))
		{
			component.enabled = false;
		}
		using SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		skillStopTransmitArgs.stopNormalAttack = true;
		m_entity.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		m_entity.GetEntity<AliveEntity>().data.animator.Play("Idle");
		SendSeverGhostMove(isGhostMove: true);
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 desiredVelocity = CalcDesiredVelocity();
		Flying(desiredVelocity);
		m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
	}

	protected override float GetMaxSpeed()
	{
		return m_entity.GetEntity<AliveEntity>().data.characterControlProperty.maxFlySpeed;
	}

	protected void Flying(Vector3 desiredVelocity)
	{
		float friction = 0.5f * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.flyingFriction;
		SetVelocity(CalcVelocity(m_entity.GetEntity<AliveEntity>().characterMovement.velocity, desiredVelocity, friction, isFluid: true));
	}

	protected override void HandlePlayerInput_localControlled()
	{
		EntityHandle player = m_entity.GetEntity<AliveEntity>().GetPlayer();
		if (EntityManager.ControllingEntity == null || EntityManager.ControllingEntity.entity.data.entityId != m_entity.GetEntity<AliveEntity>().data.entityId)
		{
			m_entity.GetEntity<AliveEntity>().state.globalData.movementInput = Vector2.zero;
		}
		else
		{
			m_entity.GetEntity<AliveEntity>().state.globalData.movementInput = player.GetEntity<PlayerEntity>().data.playerMoveAxis;
		}
		blackBoard.movementDirection = Vector3.zero;
		blackBoard.movementDirection += Vector3.right * m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.x;
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.movementDirectionType == EMovementDirectionType.OperaReplay)
		{
			Vector3 inputRelativeForward = m_entity.GetEntity<AliveEntity>().state.globalData.inputRelativeForward;
			blackBoard.movementDirection = blackBoard.movementDirection.relativeTo(inputRelativeForward);
			blackBoard.movementDirection += inputRelativeForward * m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.y;
		}
		else
		{
			blackBoard.movementDirection = blackBoard.movementDirection.relativeTo(CameraManager.mainCamera.transform);
			blackBoard.movementDirection += CameraManager.mainCamera.transform.forward * m_entity.GetEntity<AliveEntity>().state.globalData.movementInput.y;
		}
		if (Keyboard.current.spaceKey.isPressed)
		{
			blackBoard.movementDirection += m_entity.GetEntity<AliveEntity>().transform.up;
		}
		else if (Keyboard.current.leftCtrlKey.isPressed)
		{
			blackBoard.movementDirection += -m_entity.GetEntity<AliveEntity>().transform.up;
		}
		m_entity.GetEntity<AliveEntity>().data.inputVector = new Vector2(blackBoard.movementDirection.x, blackBoard.movementDirection.z);
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDirectionMagnitude, m_entity.GetEntity<AliveEntity>().data.inputVector.magnitude);
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
	}

	private void SendSeverGhostMove(bool isGhostMove)
	{
		int num = (isGhostMove ? 1 : 0);
		GMCommand gMCommand = new GMCommand
		{
			command = Encoding.UTF8.GetBytes("GhostMove")
		};
		gMCommand.args.Add(Encoding.UTF8.GetBytes(num.ToString()));
		NetManager.SendMessage(CSProtoIDType.CSProtoGMCommand, gMCommand);
	}
}
