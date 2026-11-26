using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public abstract class MoveBehavior : SteeringBehavior
{
	private float speedFactor;

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		speedFactor = 1f;
	}

	public override void Decorate(DoMoveState state)
	{
		if (!(m_entity.entity is AliveEntity aliveEntity))
		{
			return;
		}
		if (state.FsmStateType == EFsmStateType.Run)
		{
			if (aliveEntity.data.aliveProperty.runBattleSpeed == -1f)
			{
				if (!aliveEntity.data.animator.blackBoard.isBattle && aliveEntity.data.animator.hasRunWorld)
				{
					state.TargetSpeed = aliveEntity.GetStateRootMotionSpeed("Run_World", aliveEntity.data.GetModelScale().x, aliveEntity.data.aliveProperty.SpeedReviseRatio);
				}
				else
				{
					state.TargetSpeed = aliveEntity.GetStateRootMotionSpeed("Run", aliveEntity.data.GetModelScale().x, aliveEntity.data.aliveProperty.SpeedReviseRatio);
				}
			}
			else
			{
				state.TargetSpeed = m_entity.GetEntity<AliveEntity>().GetTheoreticalSpeed(aliveEntity.data.aliveProperty.runBattleSpeed, aliveEntity.data.aliveProperty.SpeedReviseRatio, aliveEntity.data.GetModelScale().x);
			}
		}
		if (state.FsmStateType == EFsmStateType.Engage)
		{
			if (aliveEntity.data.aliveProperty.engageSpeed == -1f || (aliveEntity.data.aliveProperty.engageSpeed != -1f && aliveEntity.data.aliveProperty.hasEngageRootmotion))
			{
				float rootMotionAverageSpeedNoScaleNoAniSpeed = aliveEntity.GetRootMotionAverageSpeedNoScaleNoAniSpeed(aliveEntity.data.aliveProperty.SpeedReviseRatio);
				state.TargetSpeed = (((double)rootMotionAverageSpeedNoScaleNoAniSpeed < 0.0001) ? 1f : rootMotionAverageSpeedNoScaleNoAniSpeed);
			}
			else
			{
				state.TargetSpeed = m_entity.GetEntity<AliveEntity>().GetTheoreticalSpeed(aliveEntity.data.aliveProperty.engageSpeed, aliveEntity.data.aliveProperty.SpeedReviseRatio, aliveEntity.data.GetModelScale().x);
			}
		}
	}

	public MoveBehavior SetSpeedFactor(float factor)
	{
		speedFactor = factor;
		return this;
	}

	protected float CalDecelerateDistance(float _currentSpeed, Vector3 _destination)
	{
		_ = (m_entity.GetEntity<AliveEntity>().data.transform.position - _destination).magnitude;
		float moveSpeedAcceleration = m_entity.GetEntity<AliveEntity>().data.unitConfig.moveSpeedAcceleration;
		float num = _currentSpeed / moveSpeedAcceleration;
		return _currentSpeed * num - 0.5f * moveSpeedAcceleration * num * num;
	}
}
