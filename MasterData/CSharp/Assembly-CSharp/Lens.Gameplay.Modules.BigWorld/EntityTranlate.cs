using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityTranlate : EntityAction
{
	public Vector3 offset;

	public override void OnEnter()
	{
		base.OnEnter();
		if (m_entity.entity.deltaTimeFrame > Mathf.Epsilon)
		{
			m_entity.GetEntity<AliveEntity>().TranslateTo(offset, accumulatedVelocity: false);
		}
	}

	public override bool IsFinished()
	{
		return true;
	}
}
