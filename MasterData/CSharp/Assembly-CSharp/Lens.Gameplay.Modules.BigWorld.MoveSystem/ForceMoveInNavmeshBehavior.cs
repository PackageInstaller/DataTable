using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class ForceMoveInNavmeshBehavior : SteeringBehavior
{
	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 2000;
	}

	public override void Decorate(DoMoveState state)
	{
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
		{
			Vector3 position = m_entity.GetEntity<AliveEntity>().data.transform.position;
			float deltaTimeFrame = m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
			float radius = m_entity.GetEntity<AliveEntity>().characterMovement.radius;
			Vector3 vector = position + state.TargetDirection * radius + state.TargetVelocity * (deltaTimeFrame * 5f);
			if (!PathFinder.FindNearest(vector, out var nearest) || CheckIsOutNavmeshByDeltaPos(vector - nearest))
			{
				state.TargetSpeed = 0f;
				state.TargetVelocity = Vector3.zero;
			}
		}
	}

	private bool CheckIsOutNavmeshByDeltaPos(Vector3 deltaPos)
	{
		float value = Mathf.Abs(deltaPos.y);
		float num = Mathf.Lerp(0.2f, 0.5f, Mathf.Clamp01(MathHelper.Remap(value, 0f, 0.6f, 0f, 1f)));
		return deltaPos.ToVector2XZ().sqrMagnitude > num;
	}
}
