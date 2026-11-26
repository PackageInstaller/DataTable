using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class SwimStartState : SwimBaseState
{
	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return m_entity.GetEntity<AliveEntity>().state.fsmConfig.GetFsmStateData(stateId).stateType != EFsmStateType.Entry;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
	}

	protected override void UpdateSwimParameter()
	{
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 desiredVelocity = CalcDesiredVelocity();
		Swimming(desiredVelocity);
		m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
	}

	protected override void HandlePlayerInput_localControlled()
	{
	}

	protected override void HandlePlayerInput_RemoteControlled()
	{
	}

	protected override void EnterDefaultPose()
	{
		base.EnterDefaultPose();
		m_entity.GetEntity<AliveEntity>().data.animator.CrossFade("SwimingStart", 0.1f);
		MediaPackUtility.PlayEffectEnterWater(m_entity);
		LimitEnterSwimSpeed();
	}

	private void LimitEnterSwimSpeed()
	{
		if (m_entity.GetEntity<AliveEntity>().data.isMainControl)
		{
			Vector3 velocity = m_entity.GetEntity<AliveEntity>().characterMovement.velocity;
			Vector3 vector = -m_entity.GetEntity<AliveEntity>().data.characterControlProperty.GetGravityVector();
			Vector3 vector2 = Vector3.Project(velocity, vector);
			velocity = Vector3.ProjectOnPlane(velocity, vector);
			float num = 9.8f;
			if (velocity.magnitude > num)
			{
				SetVelocity(velocity.normalized * num + vector2);
			}
		}
	}
}
