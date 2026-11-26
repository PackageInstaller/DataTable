using System;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class EntityLandOnProcess : BaseProcess
{
	private int m_EntityId;

	private Vector3 m_LandPos;

	public static EntityLandOnProcess GetProcess(int entityId, Vector3 landPos, Action endCallBack = null)
	{
		EntityLandOnProcess entityLandOnProcess = ClassManager.Get<EntityLandOnProcess>();
		entityLandOnProcess.m_EntityId = entityId;
		entityLandOnProcess.m_LandPos = landPos;
		entityLandOnProcess.Init(endCallBack);
		return entityLandOnProcess;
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
		if (entity != null && entity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air && entity.data.controlProperty.CanGround)
		{
			entity.data.animator.CrossFadeInFixedTime("Idle", 0.25f, -1, 0f, 0f, TransitionInterruptionSource.Destination);
			entity.state.SetInteger(entity.state.globalData.LandOnType, 1);
			entity.state.SetTrigger(entity.state.globalData.LandOn);
			entity.state.SetBool(entity.state.globalData.CanGround, v: true);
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
			if (entity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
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
