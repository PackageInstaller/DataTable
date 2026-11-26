using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class IdleWState : MountWaterSurfaceState
{
	private float m_runTime;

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
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.characterMovement.constrainToGround = true;
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: false);
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
	}

	protected override void EnterDefaultPose()
	{
		m_runTime = 0f;
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		entity.characterMovement.constrainToGround = false;
		entity.data.controlProperty.SetForceReceiveInput(EInputEventType.Jump, b: true);
		entity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
	}

	public override Vector3 CalcDesiredVelocity()
	{
		if (!m_data.controlProperty.canMove)
		{
			return Swimming(Vector3.zero);
		}
		return Swimming(base.CalcDesiredVelocity());
	}
}
