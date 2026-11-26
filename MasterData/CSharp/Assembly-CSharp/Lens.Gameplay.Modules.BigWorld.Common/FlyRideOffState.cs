using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class FlyRideOffState : BaseState
{
	private AnimationCurve m_highCurve;

	private AnimationCurve m_distanceCurve;

	private float m_currentTime;

	private float m_lastTime;

	private Vector3 m_velocity;

	private Vector3 m_initVelocity;

	private float m_duration;

	private bool m_useMountCustomCurve;

	public override void OnUpdate()
	{
		m_currentTime += blackBoard.deltaTime;
		m_velocity = CalcDesiredVelocity();
		m_lastTime = m_currentTime;
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			MainControlUpdate();
		}
	}

	private void MainControlUpdate()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.characterControlProperty.IsGrounded() || m_duration <= m_currentTime)
		{
			entity.state.ChangeState(EFsmStateType.JumpLoop);
			entity.CrossFade("Jump_Loop");
		}
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		if (!m_useMountCustomCurve)
		{
			return Vector3.zero;
		}
		Vector3 vector = Vector3.zero;
		if (m_distanceCurve != null)
		{
			vector = m_entity.GetEntity<AliveEntity>().transform.forward * (m_distanceCurve.Evaluate(m_currentTime) - m_distanceCurve.Evaluate(m_lastTime));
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

	public override void Move(bool addVelocity = false)
	{
		if (!m_useMountCustomCurve)
		{
			base.Move();
		}
		SetVelocity(m_velocity, immediatelyMove: true, blackBoard.deltaTime);
	}

	public override bool CanLeave(long toStateId)
	{
		if (m_currentTime >= m_duration || m_entity.GetEntity<AliveEntity>().data.characterControlProperty.IsGrounded())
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
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: true);
		base.Leave(toStateId);
		if (!entity.data.isMainControl)
		{
			EFsmStateType stateType = entity.state.fsmConfig.GetFsmStateData(toStateId).stateType;
			entity.CrossFade((stateType == EFsmStateType.Idle) ? "Idle" : "Jump_Loop");
		}
		m_entity.GetEntity<HeroEntity>().data.SetMountPetEntity(null);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_highCurve = null;
		m_distanceCurve = null;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.characterMovement.PauseGroundConstraint();
		m_velocity = Vector3.zero;
		m_currentTime = 0f;
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: false);
		entity.data.animator.SetBool(AnimParamHash.OnGround, value: false);
		entity.data.moveProperty.OnAnyGround = false;
		EntityHandle entityHandle = (entity.data as HeroData)?.mountPetEntity;
		if (entityHandle == null)
		{
			return;
		}
		MountEntity entity2 = entityHandle.GetEntity<MountEntity>();
		List<MountCustomCurve> mountCustomCurves = entity2.data.mountControlConfig.mountCustomCurves;
		m_useMountCustomCurve = false;
		MountCustomCurve mountCustomCurve = null;
		foreach (MountCustomCurve item in mountCustomCurves)
		{
			if (item.moveType == entity2.data.controlProperty.currentMoveType)
			{
				mountCustomCurve = item;
				break;
			}
		}
		if (mountCustomCurve == null)
		{
			mountCustomCurve = mountCustomCurves.get_Item(0);
		}
		m_useMountCustomCurve = mountCustomCurve.useMountCustomCurve;
		if (m_useMountCustomCurve)
		{
			m_highCurve = mountCustomCurve.highCurve;
			m_distanceCurve = mountCustomCurve.distanceCurve;
		}
		m_duration = mountCustomCurve.GetDuration();
		Lens.Gameplay.Modules.BigWorld.CharacterMovement.CharacterMovement.MovingPlatform movingPlatform = entity2.characterMovement.movingPlatform;
		entity.characterMovement.SetPlatform(movingPlatform.platform, movingPlatform.platformType);
	}

	protected override void HandlePlayerInput_localControlled()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		bool flag = entity.data.characterControlProperty.IsGrounded();
		entity.state.SetBool(entity.state.globalData.OnGround, flag);
		entity.data.animator.SetBool(AnimParamHash.OnGround, flag);
	}
}
