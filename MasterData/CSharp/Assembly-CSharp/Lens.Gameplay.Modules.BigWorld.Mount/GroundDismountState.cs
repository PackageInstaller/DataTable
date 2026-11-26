using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class GroundDismountState : MountState
{
	private EntityHandle m_rider;

	private float m_time;

	public override void OnUpdate()
	{
		m_time += blackBoard.deltaTime;
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		if (m_time >= entity.data.mountControlConfig.delayDissolveTime + entity.data.mountControlConfig.dissolveTime)
		{
			entity.DismountCheck();
		}
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Leave(long toStateId)
	{
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		if (m_time < entity.data.mountControlConfig.delayDissolveTime + entity.data.mountControlConfig.dissolveTime)
		{
			entity.DismountCheck();
		}
		base.Leave(toStateId);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_rider = null;
	}

	protected override void EnterDefaultPose()
	{
		m_time = 0f;
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
		if (entity2 == null || entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		m_rider = entity.data.rider;
		AliveEntity aliveEntity = m_rider?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			MJLog.LogError("rider is null", ELogModule.Entity);
		}
		entity2.data.animator.SetBool(AnimParamHash.Dismount, value: false);
		entity2.data.animator.Play("RideOff_G");
		entity.PlaySolveEffectEx(entity.data.mountControlConfig.dissolveTime, entity.data.mountControlConfig.delayDissolveTime, show: false);
		entity.RideOff();
		if (aliveEntity != null)
		{
			aliveEntity.state.lockState = false;
			aliveEntity.CrossFade("RideOff");
			aliveEntity.state.ChangeState(EFsmStateType.RideOff);
			aliveEntity.state.lockState = true;
		}
		entity2.MarkAllManualUpdateSystemsDirty();
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 velocity = CalcDesiredVelocity();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.characterMovement.velocity = velocity;
		entity.characterMovement.Move(entity.deltaTimeFrame);
	}
}
