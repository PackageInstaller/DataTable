using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Mount;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Gameplay.Modules.BigWorld.Entity.Mount.State;

public class HookFlyDismountState : MountState
{
	private EntityHandle m_rider;

	private float m_time;

	public override void OnUpdate()
	{
		m_time += blackBoard.deltaTime;
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		if (entity != null && m_time >= entity.data.mountControlConfig.delayDissolveTime + entity.data.mountControlConfig.dissolveTime)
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
		entity2.state.SetBool(entity2.state.globalData.HookFly, v: false);
		entity2.data.animator.SetBool(AnimParamHash.Dismount, value: false);
		m_rider = entity.data.rider;
		AliveEntity aliveEntity = m_rider?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			MJLog.LogError("rider is null", ELogModule.Entity);
		}
		aliveEntity?.rootMotionController.FlushAccumulatedDeltas();
		entity2.data.animator.CrossFade("Rideoff_H");
		entity.PlaySolveEffectEx(entity.data.mountControlConfig.dissolveTime, entity.data.mountControlConfig.delayDissolveTime, show: false);
		entity.RideOff();
		if (aliveEntity != null)
		{
			aliveEntity.state.lockState = false;
			aliveEntity.CrossFade("RideOff_H");
			aliveEntity.state.ChangeState(EFsmStateType.FlyRideOff);
			aliveEntity.state.lockState = true;
		}
	}

	public override void Move(bool addVelocity = false)
	{
		Vector3 velocity = CalcDesiredVelocity();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.characterMovement.velocity = velocity;
		entity.characterMovement.Move(blackBoard.deltaTime);
	}
}
