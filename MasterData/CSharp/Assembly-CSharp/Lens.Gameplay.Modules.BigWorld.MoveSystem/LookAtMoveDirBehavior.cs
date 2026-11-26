using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class LookAtMoveDirBehavior : SteeringBehavior
{
	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 10;
	}

	public override void Decorate(DoMoveState state)
	{
		if (state.CurrentVelocity != Vector3.zero && m_entity.GetEntity<AliveEntity>().data.controlProperty.canRotate)
		{
			Vector3 currentVelocity = state.CurrentVelocity;
			currentVelocity = currentVelocity.toXZ();
			if (currentVelocity.sqrMagnitude > 1E-06f)
			{
				state.TargetRotation = Quaternion.LookRotation(currentVelocity, Vector3.up);
			}
		}
		else if (state.CurrentDirection != Vector3.zero && m_entity.GetEntity<AliveEntity>().data.controlProperty.canRotate)
		{
			Vector3 currentDirection = state.CurrentDirection;
			currentDirection = currentDirection.toXZ();
			if (currentDirection.sqrMagnitude > 1E-06f)
			{
				state.TargetRotation = Quaternion.LookRotation(currentDirection, Vector3.up);
			}
		}
	}
}
