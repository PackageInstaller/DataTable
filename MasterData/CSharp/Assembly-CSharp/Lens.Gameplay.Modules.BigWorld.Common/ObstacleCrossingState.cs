using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class ObstacleCrossingState : BaseState
{
	private AnimationCurve m_highCurve;

	private AnimationCurve m_distanceCurve;

	private Vector3 m_initVelocity;

	private float m_currentTime;

	private float m_lastTime;

	private float m_curveDuration;

	private Vector3 m_velocity;

	private float m_animationDuration;

	private float m_duration;

	private const float FIXED_TIMESTEP = 1f / 60f;

	private float m_accumulatedTime;

	private float m_logicTime;

	private float m_lastLogicTime;

	private Vector3 m_accumulatedMovement;

	private Vector3 m_horizontalMoveDir;

	private TJumpGroup jumpGroup;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
		jumpGroup = BattleConfigManager.jumpData.list.get_Item(0);
		if (entity.entity.data.entityType == EEntityType.Mount)
		{
			jumpGroup = BattleConfigManager.jumpData.list.get_Item(1);
		}
	}

	public override void OnUpdate()
	{
		m_accumulatedTime += blackBoard.deltaTime;
		while (m_accumulatedTime >= 1f / 60f)
		{
			ProcessLogicFrame();
			m_accumulatedTime -= 1f / 60f;
		}
		if (m_logicTime >= m_entity.GetEntity<AliveEntity>().data.characterControlProperty.obstacleCanDoubleJumpDelayTime)
		{
			m_entity.GetEntity<AliveEntity>().GetPlayer().GetEntity<PlayerEntity>()
				.data.doubleJump = false;
		}
		if (m_logicTime >= m_duration)
		{
			m_entity.GetEntity<AliveEntity>().state.SetBool(m_entity.GetEntity<AliveEntity>().state.globalData.ObstacleCrossing, v: false);
		}
	}

	private void ProcessLogicFrame()
	{
		m_lastLogicTime = m_logicTime;
		m_logicTime += 1f / 60f;
		Vector3 vector = CalcDesiredVelocity();
		m_accumulatedMovement += vector;
		Vector3 velocity = m_accumulatedMovement / (1f / 60f);
		SetVelocity(velocity, immediatelyMove: true, 1f / 60f);
		m_accumulatedMovement = Vector3.zero;
	}

	private Vector3 CalcLogicFrameMovement()
	{
		Vector3 result = Vector3.zero;
		if (m_distanceCurve != null)
		{
			float num = m_distanceCurve.Evaluate(m_logicTime);
			float num2 = m_distanceCurve.Evaluate(m_lastLogicTime);
			float num3 = num - num2;
			result = m_horizontalMoveDir * num3;
		}
		if (m_highCurve != null)
		{
			float num4 = m_highCurve.Evaluate(m_logicTime);
			float num5 = m_highCurve.Evaluate(m_lastLogicTime);
			float y = (num4 - num5) * m_entity.GetEntity<AliveEntity>().data.characterControlProperty.obstacleCrossingHeightScale;
			result.y = y;
		}
		return result;
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		return CalcLogicFrameMovement();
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
		m_currentTime = 0f;
		m_lastTime = 0f;
		m_logicTime = 0f;
		m_lastLogicTime = 0f;
		m_accumulatedTime = 0f;
		m_accumulatedMovement = Vector3.zero;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.state.SetBool(entity.state.globalData.ObstacleCrossing, v: false);
		entity.data.animator.SetBool(AnimParamHash.ObstacleCrossing, value: false);
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetCanRotate(canRotate: true);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Move, b: true);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: true);
		base.Leave(toStateId);
		if (!BattleManager.IsInBattle(m_entity))
		{
			CameraManager.isNeedShowFace = true;
		}
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (jumpGroup != null)
		{
			TJump tJump;
			if (entity.data.entityType == EEntityType.Mount)
			{
				tJump = jumpGroup.subGroups.get_Item(0);
			}
			else
			{
				tJump = ((!entity.data.characterControlProperty.obstacleCrossingHighGround) ? jumpGroup.subGroups.get_Item(5) : jumpGroup.subGroups.get_Item(6));
			}
			m_highCurve = tJump.highCurve;
			m_distanceCurve = tJump.distanceCurve;
			m_curveDuration = tJump.duration;
		}
		entity.GetPlayer().GetEntity<PlayerEntity>().data.doubleJump = true;
		entity.data.animator.SetBool(AnimParamHash.ObstacleCrossingHighGround, entity.data.characterControlProperty.obstacleCrossingHighGround);
		if (entity.data.animator.GetCurrentStateName(0).Contains("Swim"))
		{
			entity.data.animator.Play("Jump_W");
			entity.state.SetBool(entity.state.globalData.Swim, v: false);
			entity.data.animator.SetBool(AnimParamHash.Swim, value: false);
			entity.data.characterControlProperty.swim = false;
			if (!BattleManager.IsInBattle(m_entity))
			{
				CameraFixedFollow obj = (CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).fixFollow as CameraFixedFollow;
				CameraManager.isNeedShowFace = false;
				obj.ZoomOutWithTarget();
			}
		}
		else
		{
			entity.data.animator.CrossFade("ObstacleCrossStart", 0.15f);
			entity.data.animator.SetBool(AnimParamHash.ObstacleCrossing, value: true);
			m_animationDuration = entity.data.animator.GetCurrentAnimatorStateInfo(0).length;
			m_duration = m_curveDuration;
		}
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetCanRotate(canRotate: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Move, b: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: false);
		entity.data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, canUse: false);
		entity.characterMovement.PauseGroundConstraint(0.5f);
		m_velocity = Vector3.zero;
		m_currentTime = 0f;
		m_logicTime = 0f;
		m_lastLogicTime = 0f;
		m_accumulatedTime = 0f;
		m_accumulatedMovement = Vector3.zero;
		entity.SetPosition(blackBoard.obstacleStartPos);
		m_initVelocity = entity.data.moveProperty.moveDirection;
		PlayerEntity entity2 = EntityManager.GetAliveEntity(entity.data.playerId).GetEntity<PlayerEntity>();
		int obstacleCrossingCount = entity2.data.obstacleCrossingCount + 1;
		entity2.data.SetObstacleCrossingCount(obstacleCrossingCount);
		m_horizontalMoveDir = blackBoard.obstacleTargetPos - m_entity.GetEntity<AliveEntity>().transform.position;
		m_horizontalMoveDir = Vector3.ProjectOnPlane(m_horizontalMoveDir, Vector3.up).normalized;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_highCurve = null;
		m_distanceCurve = null;
		jumpGroup = null;
		m_accumulatedTime = 0f;
		m_logicTime = 0f;
		m_lastLogicTime = 0f;
		m_accumulatedMovement = Vector3.zero;
		m_horizontalMoveDir = Vector3.zero;
	}

	public override void Move(bool addVelocity = false)
	{
		if (blackBoard.deltaTime > 0f && m_accumulatedMovement.magnitude > 0f)
		{
			Vector3 velocity = m_accumulatedMovement / (1f / 60f);
			SetVelocity(velocity, immediatelyMove: true, 1f / 60f);
			m_accumulatedMovement = Vector3.zero;
		}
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
		Vector3 zero = Vector3.zero;
		zero = blackBoard.obstacleSurfaceNormal;
		zero.y = 0f;
		float num = Mathf.Abs(m_entity.GetEntity<AliveEntity>().data.characterControlProperty.lowSpeedRotationRate + (m_entity.GetEntity<AliveEntity>().data.characterControlProperty.rotationRate - m_entity.GetEntity<AliveEntity>().data.characterControlProperty.lowSpeedRotationRate) * blackBoard.fastRunSpeedRate);
		m_entity.GetEntity<AliveEntity>().characterMovement.RotateTowardsOrientToMovement((m_entity.GetEntity<AliveEntity>().data.characterControlProperty.rotationRate >= 0f) ? zero : (-zero), num * 0.5f * blackBoard.deltaTime);
	}
}
