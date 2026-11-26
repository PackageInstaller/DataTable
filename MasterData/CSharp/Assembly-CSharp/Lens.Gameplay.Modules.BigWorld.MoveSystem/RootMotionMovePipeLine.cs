using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class RootMotionMovePipeLine : MovePostPipeline
{
	private DoMoveState m_state;

	private float m_XSharpness = 2f;

	private float m_ZSharpness = 10f;

	private static readonly string LocomotionX = "LocomotionX";

	private static readonly string LocomotionZ = "LocomotionZ";

	public override void PostPipeLine(DoMoveState state, float deltaTime)
	{
		base.PostPipeLine(state, deltaTime);
		m_state = state;
		MoveDirectionPipeline(deltaTime);
		MoveSpeedPipeline(deltaTime);
		MoveVelocityPipeline(deltaTime);
	}

	private void MoveSpeedPipeline(float deltaTime)
	{
		float a = m_entity.GetEntity<AliveEntity>().data.animator.GetFloat(AnimParamHash.LocomotionX);
		float num = m_ZSharpness;
		if (m_state.LocomotionZ == 0f)
		{
			num = m_XSharpness;
		}
		float num2 = m_ZSharpness;
		float num3 = Mathf.Lerp(a, m_state.LocomotionX, 1f - Mathf.Exp((0f - num) * deltaTime));
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.LocomotionX, num3);
		float num4 = m_entity.GetEntity<AliveEntity>().data.animator.GetFloat(AnimParamHash.LocomotionZ);
		if (num4 < 0f && m_state.LocomotionZ > 0f)
		{
			num2 = 1.5f;
		}
		float num5 = Mathf.Lerp(num4, m_state.LocomotionZ, 1f - Mathf.Exp((0f - num2) * deltaTime));
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.LocomotionZ, num5);
		m_state.CurrentSpeed = m_state.TargetSpeed;
		m_entity.GetEntity<AliveEntity>().data.doMoveProperty.LocomotionX = num3;
		m_entity.GetEntity<AliveEntity>().data.doMoveProperty.LocomotionZ = num5;
	}

	private void MoveDirectionPipeline(float deltaTime)
	{
		m_state.CurrentDirection = m_state.TargetDirection;
	}

	private void MoveVelocityPipeline(float deltaTime)
	{
		m_state.CurrentVelocity = m_state.CurrentDirection * m_state.CurrentSpeed;
	}
}
