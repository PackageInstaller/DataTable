using Lens.Gameplay.Modules.BigWorld.Common;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class TakeOffWaterState : BaseWaterSurfaceState
{
	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		Vector3 velocity = CalcDesiredVelocity();
		entity.characterMovement.velocity = velocity;
		entity.characterMovement.Move(blackBoard.deltaTime);
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.controlProperty.SetCanSkill(canSkill: true);
		entity.data.controlProperty.SetCanAttack(canAttack: true);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.controlProperty.SetCanSkill(canSkill: false);
		entity.data.controlProperty.SetCanAttack(canAttack: false);
		entity.characterMovement.velocity = CalcDesiredVelocity();
		entity.CrossFade("Engage_Idle_Air", 0.25f);
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
	}
}
