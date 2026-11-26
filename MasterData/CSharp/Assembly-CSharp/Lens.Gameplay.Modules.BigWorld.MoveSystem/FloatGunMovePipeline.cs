using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class FloatGunMovePipeline : MovePostPipeline
{
	private DoMoveState m_state;

	public override void PostPipeLine(DoMoveState state, float deltaTime)
	{
		base.PostPipeLine(state, deltaTime);
		m_state = state;
		MoveDirectionPipeline(deltaTime);
		MoveSpeedPipeline(deltaTime);
		MoveVelocityPipeline(deltaTime);
		RotationPipeline(deltaTime);
	}

	private void MoveSpeedPipeline(float deltaTime)
	{
		m_state.CurrentSpeed = m_state.TargetSpeed;
	}

	private void MoveDirectionPipeline(float deltaTime)
	{
		m_state.CurrentDirection = m_state.TargetDirection;
	}

	private void MoveVelocityPipeline(float deltaTime)
	{
		m_state.CurrentVelocity = m_state.CurrentDirection * m_state.CurrentSpeed;
	}

	private void RotationPipeline(float deltaTime)
	{
		float num = ((AngularVelocity != 0f) ? AngularVelocity : ((float)m_entity.GetEntity<AliveEntity>().data.unitConfig.rotationAngularVelocity));
		if (m_state.CurrentRotation != m_state.TargetRotation)
		{
			Quaternion identity = Quaternion.identity;
			identity = ((!(m_state.CurrentRotation == Quaternion.identity)) ? m_state.CurrentRotation : Quaternion.LookRotation(m_entity.entity.transform.forward));
			float t = 1f - Mathf.Exp((0f - num) * deltaTime);
			m_state.CurrentRotation = Quaternion.Slerp(identity, m_state.TargetRotation, t);
		}
	}
}
