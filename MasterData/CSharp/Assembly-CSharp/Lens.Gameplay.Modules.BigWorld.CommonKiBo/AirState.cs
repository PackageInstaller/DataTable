using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class AirState : BaseAirState
{
	private EntityHandle m_PetEntity;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		m_PetEntity = entityHandle;
	}

	protected override void UpdateStateParameter_localControlled()
	{
		AliveEntity entity = m_PetEntity.GetEntity<AliveEntity>();
		if (m_data.controlProperty.movementDirectionType == EMovementDirectionType.Rocker || m_data.controlProperty.movementDirectionType == EMovementDirectionType.NavAgent)
		{
			float magnitude = m_PetEntity.GetEntity<AliveEntity>().data.inputVector.magnitude;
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
		if (m_PetEntity != null && m_PetEntity.IsValid() && m_PetEntity.GetEntity<PetEntity>() != null && m_PetEntity.GetEntity<PetEntity>().data.IsFloatGun())
		{
			blackBoard.SetBool(blackBoard.OnGround, value: true);
			m_data.animator.SetBool(AnimParamHash.OnGround, value: true);
			blackBoard.SetBool(blackBoard.CanMove, m_data.controlProperty.canMove);
			return;
		}
		blackBoard.SetBool(blackBoard.OnGround, m_data.characterControlProperty.IsGrounded());
		if (!m_data.characterControlProperty.IsGrounded())
		{
			m_data.characterControlProperty.isInCollisionArea = entity.IsInCollisionArea();
		}
		m_data.animator.SetBool(AnimParamHash.OnGround, m_data.characterControlProperty.IsGrounded());
		blackBoard.SetBool(blackBoard.CanMove, m_data.controlProperty.canMove);
	}

	protected override void UpdateStateParameter_RemoteControlled()
	{
		AliveEntity entity = m_PetEntity.GetEntity<AliveEntity>();
		if (m_data.entityType == EEntityType.Mount)
		{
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
		if (m_PetEntity != null && m_PetEntity.GetEntity<PetEntity>().data.IsFloatGun())
		{
			blackBoard.SetBool(blackBoard.OnGround, value: true);
			m_data.animator.SetBool(AnimParamHash.OnGround, value: true);
			blackBoard.SetBool(blackBoard.CanMove, m_data.controlProperty.canMove);
			return;
		}
		blackBoard.SetBool(blackBoard.OnGround, m_data.characterControlProperty.IsGrounded());
		if (!m_data.characterControlProperty.IsGrounded())
		{
			m_data.characterControlProperty.isInCollisionArea = entity.IsInCollisionArea();
		}
		m_data.animator.SetBool(AnimParamHash.OnGround, m_data.characterControlProperty.IsGrounded());
		blackBoard.SetBool(blackBoard.CanMove, m_data.controlProperty.canMove);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_PetEntity = null;
	}
}
