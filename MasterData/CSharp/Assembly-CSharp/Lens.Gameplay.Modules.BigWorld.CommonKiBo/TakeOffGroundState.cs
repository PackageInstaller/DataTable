using Lens.Gameplay.Modules.BigWorld.Common;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class TakeOffGroundState : BaseGroundState
{
	public override void Move(bool addVelocity = false)
	{
		Vector3 velocity = CalcDesiredVelocity();
		m_entity.GetEntity<AliveEntity>().characterMovement.velocity = velocity;
		m_entity.GetEntity<AliveEntity>().characterMovement.Move(blackBoard.deltaTime);
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		m_entity.GetEntity<AliveEntity>().characterMovement.constrainToGround = true;
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: true);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: true);
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanSkill(canSkill: false);
		m_entity.GetEntity<AliveEntity>().data.controlProperty.SetCanAttack(canAttack: false);
		m_entity.GetEntity<AliveEntity>().characterMovement.velocity = CalcDesiredVelocity();
		m_entity.GetEntity<AliveEntity>().characterMovement.constrainToGround = false;
		m_entity.GetEntity<AliveEntity>().CrossFade("Engage_Idle_Air", 0.25f);
		m_entity.GetEntity<AliveEntity>().characterMovement.PauseGroundConstraint();
	}
}
