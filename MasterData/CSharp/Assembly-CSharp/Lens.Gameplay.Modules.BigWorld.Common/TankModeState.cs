using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class TankModeState : BaseState
{
	private Vector3 m_tankModeDir;

	private Vector2 m_inputDecayVector2;

	private int m_rotateModeId;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnUpdate()
	{
		if (!object.Equals(m_tankModeDir, blackBoard.tankModeDir))
		{
			m_tankModeDir = blackBoard.tankModeDir;
			Quaternion rotation = Quaternion.Euler(m_tankModeDir);
			m_entity.GetEntity<AliveEntity>().data.transform.rotation = rotation;
		}
		base.OnUpdate();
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
		blackBoard.fsmControlMode = EFsmControlMode.BattleMode;
		m_tankModeDir = Vector3.zero;
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.TankMode, value: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: true);
		m_entity.GetEntity<AliveEntity>().data.animator.speed = 1f;
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		blackBoard.fsmControlMode = EFsmControlMode.TankMode;
		m_tankModeDir = blackBoard.tankModeDir;
		Quaternion rotation = Quaternion.Euler(m_tankModeDir);
		m_entity.GetEntity<AliveEntity>().data.transform.rotation = rotation;
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.TankMode, value: true);
		m_entity.GetEntity<AliveEntity>().data.animator.Play("TankMode");
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanRotate(canRotate: false);
		m_entity.GetEntity<AliveEntity>().data.animator.speed = BattleConfigManager.Data.moveSpeed;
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
		if (m_entity.GetEntity<AliveEntity>().state.globalData.fsmControlMode == EFsmControlMode.TankMode)
		{
			if (Keyboard.current.wKey.isPressed)
			{
				blackBoard.movementDirection = Vector3.forward;
			}
			else if (Keyboard.current.sKey.isPressed)
			{
				blackBoard.movementDirection = Vector3.back;
			}
			else if (Keyboard.current.aKey.isPressed)
			{
				blackBoard.movementDirection = Vector3.left;
			}
			else if (Keyboard.current.dKey.isPressed)
			{
				blackBoard.movementDirection = Vector3.right;
			}
		}
		blackBoard.movementDirection = blackBoard.movementDirection.relativeTo(m_entity.GetEntity<AliveEntity>().transform.forward).normalized;
		m_entity.GetEntity<AliveEntity>().data.inputVector = new Vector2(blackBoard.movementDirection.x, blackBoard.movementDirection.z);
		Vector3 vector = m_entity.GetEntity<AliveEntity>().transform.InverseTransformDirection(blackBoard.movementDirection);
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_X, vector.x);
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_Y, vector.z);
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
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDirectionMagnitude, m_entity.GetEntity<AliveEntity>().data.inputVector.magnitude);
		m_entity.GetEntity<AliveEntity>().data.characterControlProperty.SetMovementDirection(blackBoard.movementDirection);
		m_entity.GetEntity<AliveEntity>().data.moveProperty.SetMoveDirection(blackBoard.movementDirection);
		m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.CanMove, m_entity.GetEntity<AliveEntity>().data.controlProperty.canMove);
		if (!(m_entity.GetEntity<AliveEntity>().characterMovement == null))
		{
			if (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection() == Vector3.zero)
			{
				m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.Run, v: false);
				m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.FastRun, v: false);
				m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Running, value: false);
				m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.FastRunning, value: false);
			}
			else
			{
				m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.Run, v: true);
				m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Running, value: true);
			}
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = m_entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0);
			m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.RunTimeProperty, (float)currentAnimatorStateInfo.normalizedTime);
			float magnitude = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetMovementDirection().magnitude;
			m_entity.GetEntity<AliveEntity>().state.globalData.speedRate = Mathf.Lerp(m_entity.GetEntity<AliveEntity>().state.globalData.speedRate, magnitude, 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * Time.deltaTime));
			m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.SpeedRate, Mathf.Abs(m_entity.GetEntity<AliveEntity>().state.globalData.speedRate));
			if (magnitude >= m_entity.GetEntity<AliveEntity>().state.globalData.speedRate)
			{
				m_inputDecayVector2 = new Vector2(m_entity.GetEntity<AliveEntity>().data.animator.GetFloat(AnimParamHash.InputDir_X), m_entity.GetEntity<AliveEntity>().data.animator.GetFloat(AnimParamHash.InputDir_Y));
				m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_XWithSpeedRate, m_inputDecayVector2.x * Mathf.Abs(m_entity.GetEntity<AliveEntity>().state.globalData.speedRate));
				m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_YWithSpeedRate, m_inputDecayVector2.y * Mathf.Abs(m_entity.GetEntity<AliveEntity>().state.globalData.speedRate));
			}
			else
			{
				m_inputDecayVector2.Normalize();
				m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_XWithSpeedRate, m_inputDecayVector2.x * Mathf.Abs(m_entity.GetEntity<AliveEntity>().state.globalData.speedRate));
				m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.InputDir_YWithSpeedRate, m_inputDecayVector2.y * Mathf.Abs(m_entity.GetEntity<AliveEntity>().state.globalData.speedRate));
			}
			m_entity.GetEntity<AliveEntity>().data.moveProperty.OnAnyGround = m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded();
			m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.OnGround, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded());
			m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.OnGround, m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded());
		}
	}
}
