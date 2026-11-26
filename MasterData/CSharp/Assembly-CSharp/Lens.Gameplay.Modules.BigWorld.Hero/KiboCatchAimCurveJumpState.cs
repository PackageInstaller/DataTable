using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Hero;

public class KiboCatchAimCurveJumpState : BaseState
{
	private AnimationCurve m_highCurve;

	private AnimationCurve m_distanceCurve;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_velocity;

	private Vector3 m_initVelocity;

	private float m_duration;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		TJumpGroup tJumpGroup = BattleConfigManager.jumpData.list.get_Item(0);
		if (entity.entity.data.entityType == EEntityType.Mount)
		{
			tJumpGroup = BattleConfigManager.jumpData.list.get_Item(1);
		}
		if (tJumpGroup != null)
		{
			TJump tJump = ((entity.entity.data.entityType != EEntityType.Mount) ? tJumpGroup.subGroups.get_Item(1) : tJumpGroup.subGroups.get_Item(0));
			m_highCurve = tJump.highCurve;
			m_distanceCurve = tJump.distanceCurve;
			m_duration = tJump.duration;
		}
	}

	public override void OnUpdate()
	{
		m_currentTime += blackBoard.deltaTime;
		m_velocity = CalcDesiredVelocity();
		m_lastTime = m_currentTime;
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 vector = Vector3.zero;
		if (m_distanceCurve != null)
		{
			if (!m_entity.GetEntity<AliveEntity>().data.moveProperty.moveDirection.Equals(Vector3.zero))
			{
				m_initVelocity = m_entity.GetEntity<AliveEntity>().data.moveProperty.moveDirection;
			}
			vector = m_initVelocity * (m_distanceCurve.Evaluate(m_currentTime) - m_distanceCurve.Evaluate(m_lastTime));
			vector *= m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio;
		}
		if (m_highCurve != null)
		{
			vector.y = m_highCurve.Evaluate(m_currentTime) - m_highCurve.Evaluate(m_lastTime);
		}
		return vector / blackBoard.deltaTime;
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		if (m_currentTime >= m_duration || m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded() || !m_entity.GetEntity<AliveEntity>().state.GetBool(m_entity.GetEntity<AliveEntity>().state.globalData.IsKiboCatchAim) || (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.PreCheckSwimming() && m_entity.GetEntity<AliveEntity>().characterMovement.velocity.y < 0f))
		{
			return true;
		}
		return false;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: false);
		base.Leave(toStateId);
		if (!BattleManager.IsInBattle(m_entity))
		{
			CameraManager.isNeedShowFace = true;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_highCurve = null;
		m_distanceCurve = null;
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("KiboCatchAimJump", 0.05f);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		m_velocity = Vector3.zero;
		m_currentTime = 0f;
		m_initVelocity = m_entity.GetEntity<AliveEntity>().data.moveProperty.moveDirection;
	}

	public override void Move(bool addVelocity = false)
	{
		if (m_currentTime < m_duration)
		{
			SetVelocity(m_velocity, immediatelyMove: true, blackBoard.deltaTime);
		}
	}

	protected override void UpdateRotation()
	{
		Vector3 forward = Vector3.ProjectOnPlane(CameraManager.mainCamera.transform.forward, Vector3.up);
		m_entity.GetEntity<AliveEntity>().SetRotation(Quaternion.Slerp(m_entity.GetEntity<AliveEntity>().transform.rotation, Quaternion.LookRotation(forward), 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * blackBoard.deltaTime)));
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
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
