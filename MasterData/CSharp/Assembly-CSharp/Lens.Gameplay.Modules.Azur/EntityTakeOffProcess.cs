using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.Azur;

public class EntityTakeOffProcess : BaseProcess
{
	private int m_EntityId;

	public static EntityTakeOffProcess GetProcess(int entityId, Action endCallBack = null)
	{
		EntityTakeOffProcess entityTakeOffProcess = ClassManager.Get<EntityTakeOffProcess>();
		entityTakeOffProcess.m_EntityId = entityId;
		entityTakeOffProcess.Init(endCallBack);
		return entityTakeOffProcess;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_EntityId = 0;
	}

	protected override void OnStart()
	{
		base.OnStart();
		AliveEntity entity = EntityManager.GetAliveEntity(m_EntityId).GetEntity<AliveEntity>();
		if (entity != null && entity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air && entity.data.controlProperty.CanAir)
		{
			entity.data.animator.CrossFadeInFixedTime("Idle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
			entity.state.SetTrigger(entity.state.globalData.TakeOff);
			entity.state.SetBool(entity.state.globalData.CanAir, v: true);
		}
		else
		{
			End();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		AliveEntity entity = EntityManager.GetAliveEntity(m_EntityId).GetEntity<AliveEntity>();
		if (entity != null)
		{
			if (entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				End();
			}
		}
		else
		{
			End();
		}
	}
}
