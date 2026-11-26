using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class FlyIdleState : BaseAirState
{
	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void OnUpdate()
	{
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		Vector3 submitVelocity = CalcDesiredVelocity();
		Flying(entity.data.characterControlProperty.RideFlyVelocity(m_entity, submitVelocity, blackBoard.flyVerticalDir == -1));
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	protected void Flying(Vector3 desiredVelocity)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		float friction = 0.5f * entity.data.characterControlProperty.flyingFriction;
		Vector3 vector = CalcVelocity(entity.characterMovement.velocity, desiredVelocity, friction, isFluid: true);
		Vector3 velocity = entity.transform.forward * Vector3.ProjectOnPlane(vector, Vector3.up).magnitude;
		velocity.y = vector.y;
		entity.characterMovement.velocity = velocity;
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.characterMovement.constrainToGround = false;
		entity.MarkAllManualUpdateSystemsDirty();
	}

	protected override void UpdateStateParameter_localControlled()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		float magnitude = entity.data.inputVector.magnitude;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		blackBoard.straightAngle = 0f;
		if (vector != Vector3.zero)
		{
			blackBoard.straightAngle = Vector3.Angle(entity.transform.forward, vector);
		}
		if (entity.state.globalData.movementDirection != Vector3.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: true);
			entity.SetAnimatorBool(AnimParamHash.Running, value: true);
		}
		else
		{
			entity.state.SetBool(entity.state.globalData.Run, v: false);
			entity.SetAnimatorBool(AnimParamHash.Running, value: false);
		}
		entity.state.SetInteger(entity.state.globalData.FlyVerticalDir, blackBoard.flyVerticalDir);
		blackBoard.speedRate = Mathf.Lerp(blackBoard.speedRate, magnitude, 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * Time.deltaTime));
		entity.SetAnimatorFloat(AnimParamHash.StraightAngle, blackBoard.straightAngle);
		entity.SetAnimatorInteger(AnimParamHash.FlyVerticalDir, Mathf.Max(blackBoard.flyVerticalDir, blackBoard.flyVerticalMin));
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
	}

	protected override void UpdateStateParameter_RemoteControlled()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		float magnitude = entity.data.inputVector.magnitude;
		Vector3 vector = blackBoard.movementDirection.projectedOnPlane(Vector3.up);
		blackBoard.straightAngle = 0f;
		if (vector != Vector3.zero)
		{
			blackBoard.straightAngle = Vector3.Angle(entity.transform.forward, vector);
		}
		if (entity.state.globalData.movementDirection != Vector3.zero)
		{
			entity.state.SetBool(entity.state.globalData.Run, v: true);
			entity.SetAnimatorBool(AnimParamHash.Running, value: true);
		}
		else
		{
			entity.state.SetBool(entity.state.globalData.Run, v: false);
			entity.SetAnimatorBool(AnimParamHash.Running, value: false);
		}
		entity.state.SetInteger(entity.state.globalData.FlyVerticalDir, blackBoard.flyVerticalDir);
		blackBoard.speedRate = Mathf.Lerp(blackBoard.speedRate, magnitude, 1f - Mathf.Exp((0f - blackBoard.forwardAxisSharpness) * Time.deltaTime));
		entity.SetAnimatorFloat(AnimParamHash.StraightAngle, blackBoard.straightAngle);
		entity.SetAnimatorInteger(AnimParamHash.FlyVerticalDir, Mathf.Max(blackBoard.flyVerticalDir, blackBoard.flyVerticalMin));
		entity.SetAnimatorFloat(AnimParamHash.SpeedRate, Mathf.Abs(blackBoard.speedRate));
	}

	public override void Leave(long toStateId)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			base.Leave(toStateId);
		}
		else
		{
			entity.characterMovement.constrainToGround = true;
			base.Leave(toStateId);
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
