using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class WaterSurfaceDismountState : MountState
{
	private EntityHandle m_rider;

	private float m_time;

	public override void OnUpdate()
	{
		m_time += blackBoard.deltaTime;
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
		}
		else if (m_time >= entity.data.mountControlConfig.delayDissolveTime + entity.data.mountControlConfig.dissolveTime)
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
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		MountEntity entity2 = p_MountEntity.GetEntity<MountEntity>();
		if (entity == null || entity2 == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		m_rider = entity2.data.rider;
		AliveEntity aliveEntity = m_rider?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			MJLog.LogError("rider is null", ELogModule.Entity);
		}
		entity.data.animator.SetBool(AnimParamHash.Dismount, value: false);
		entity.data.animator.Play("RideOff_W");
		entity2.PlaySolveEffectEx(entity2.data.mountControlConfig.dissolveTime, entity2.data.mountControlConfig.delayDissolveTime, show: false);
		entity2.RideOff();
		if (aliveEntity != null)
		{
			aliveEntity.state.lockState = false;
			aliveEntity.CrossFade("RideOff");
			aliveEntity.state.ChangeState(EFsmStateType.RideOff);
			aliveEntity.state.lockState = true;
		}
		entity2.data.SetCorpseTime(0.5f);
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
