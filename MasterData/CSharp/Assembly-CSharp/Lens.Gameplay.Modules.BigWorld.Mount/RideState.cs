using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Common;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class RideState : BaseState
{
	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void OnUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		m_entity.GetEntity<AliveEntity>()?.model.SetLayer(LayerMask.NameToLayer("Character"));
	}

	public override void Move(bool addVelocity = false)
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		Vector3 velocity = CalcDesiredVelocity();
		entity.characterMovement.velocity = velocity;
		entity.characterMovement.Move(blackBoard.deltaTime);
	}
}
