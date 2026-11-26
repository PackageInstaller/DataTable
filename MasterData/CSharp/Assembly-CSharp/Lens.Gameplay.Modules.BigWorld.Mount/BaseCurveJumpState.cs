using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class BaseCurveJumpState : MountState
{
	protected AnimationCurve p_jumpUpCurve;

	protected AnimationCurve p_jumpForwardCurve;

	protected Vector3 m_velocity;

	private Vector3 m_initVelocity;

	protected float p_duration;

	public override void OnUpdate()
	{
		m_velocity = CalcDesiredVelocity();
	}

	protected override Vector3 CalcDesiredCurveVelocity()
	{
		Vector3 vector = Vector3.zero;
		if (p_jumpForwardCurve != null)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			if (entity == null)
			{
				MJLog.LogError("entity is null", ELogModule.Entity);
				return Vector3.zero;
			}
			if (!entity.data.moveProperty.moveDirection.Equals(Vector3.zero))
			{
				m_initVelocity = entity.data.moveProperty.moveDirection.normalized;
			}
			vector = m_initVelocity * GetCurveDiff(p_jumpForwardCurve, time, lastTime) * m_data.aliveProperty.GetBattlePropertyCurrentValue(40, isRatio: true);
			vector *= entity.data.aliveProperty.SpeedReviseRatio;
		}
		if (p_jumpUpCurve != null)
		{
			vector.y = GetCurveDiff(p_jumpUpCurve, time, lastTime) * m_data.aliveProperty.GetBattlePropertyCurrentValue(39, isRatio: true);
		}
		return vector / blackBoard.deltaTime;
	}

	public float GetCurveDiff(AnimationCurve curve, float time, float lastTime)
	{
		if (curve == null)
		{
			return 0f;
		}
		if (time > curve.keys[curve.length - 1].time)
		{
			lastTime = Mathf.Clamp(curve.keys[curve.length - 1].time - (time - lastTime), 0f, curve.keys[curve.length - 1].time);
			return curve.Evaluate(curve.keys[curve.length - 1].time) - curve.Evaluate(lastTime);
		}
		return curve.Evaluate(time) - curve.Evaluate(lastTime);
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return false;
		}
		if (time >= p_duration || entity.data.characterControlProperty.IsGrounded())
		{
			return true;
		}
		if (entity.data.characterControlProperty.PreCheckSwimming() && m_velocity.y < -0.1f)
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

	public override void OnReset()
	{
		base.OnReset();
		p_jumpUpCurve = null;
		p_jumpForwardCurve = null;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Attack, b: true);
		entity.characterMovement.PauseGroundConstraint(0.3f);
		entity.state.SetBool(entity.state.globalData.OnGround, entity.data.characterControlProperty.IsGrounded());
		entity.data.animator.SetBool(AnimParamHash.OnGround, entity.data.characterControlProperty.IsGrounded());
		m_velocity = Vector3.zero;
		m_initVelocity = entity.data.moveProperty.moveDirection;
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity != null && time < p_duration)
		{
			entity.characterMovement.velocity = m_velocity;
			entity.characterMovement.Move(blackBoard.deltaTime);
		}
	}

	public override Vector3 CalcDesiredVelocity()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null || !entity.data.controlProperty.canMove)
		{
			return Vector3.zero;
		}
		return base.CalcDesiredVelocity();
	}
}
