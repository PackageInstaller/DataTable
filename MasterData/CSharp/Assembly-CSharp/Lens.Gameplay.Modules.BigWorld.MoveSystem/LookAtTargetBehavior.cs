using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class LookAtTargetBehavior : SteeringBehavior
{
	private int _targetId;

	public int targetEntityId
	{
		get
		{
			return _targetId;
		}
		set
		{
			_targetId = value;
		}
	}

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 10;
	}

	public override void Decorate(DoMoveState state)
	{
		EntityHandle entity = EntityManager.GetEntity(_targetId);
		if (entity != null && entity.GetEntity<AliveEntity>().transform.IsTransformValid())
		{
			Vector3 forward = entity.GetEntity<AliveEntity>().data.transform.position - m_entity.GetEntity<AliveEntity>().data.transform.position;
			forward.y = 0f;
			forward.Normalize();
			state.TargetRotation = Quaternion.LookRotation(forward);
		}
	}

	public override void OnReset()
	{
		targetEntityId = 0;
		base.OnReset();
	}
}
