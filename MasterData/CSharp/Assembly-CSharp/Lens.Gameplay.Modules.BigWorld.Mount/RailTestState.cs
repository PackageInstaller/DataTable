using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class RailTestState : BaseState
{
	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: false);
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = true;
		m_entity.GetEntity<AliveEntity>().data.animator.Play("FlyMove");
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		float currentSpeed = entity.data.moveProperty.railControl.GetCurrentSpeed();
		float battlePropertyCurrentValue = entity.data.aliveProperty.GetBattlePropertyCurrentValue(47, isRatio: true);
		m_entity.GetEntity<AliveEntity>().data.animator.SetFloat(AnimParamHash.RunSpeedRate, currentSpeed * entity.data.aliveProperty.SpeedReviseRatio * battlePropertyCurrentValue / entity.data.aliveProperty.moveSpeed);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		Vector3 currentPosition = m_entity.GetEntity<AliveEntity>().data.moveProperty.railControl.GetCurrentPosition();
		return (Vector3.Lerp(m_entity.GetEntity<AliveEntity>().transform.position, currentPosition, blackBoard.deltaTime * 5f) - m_entity.GetEntity<AliveEntity>().transform.position) / blackBoard.deltaTime;
	}

	protected override void UpdateRotation()
	{
		Quaternion currentRotation = m_entity.GetEntity<AliveEntity>().data.moveProperty.railControl.GetCurrentRotation();
		m_entity.GetEntity<AliveEntity>().transform.rotation = Quaternion.Lerp(m_entity.GetEntity<AliveEntity>().transform.rotation, currentRotation, blackBoard.deltaTime * 5f);
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanUseGravity(canUseGravity: true);
	}
}
