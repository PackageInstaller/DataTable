using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class KibossMapRangeCheckAction : WorldInteractActionBase
{
	private bool m_IsEnter;

	public override void InitAction(WorldInteractObject interact)
	{
		m_IsEnter = false;
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	public override bool OnDeactive()
	{
		if (m_IsEnter)
		{
			OnTriggerInteract(WorldInteractActionInvoker.InteractReason.Leave);
			return true;
		}
		return base.OnDeactive();
	}

	protected override void OnDestroy()
	{
		if (m_IsEnter)
		{
			OnTriggerInteract(WorldInteractActionInvoker.InteractReason.Leave);
		}
		base.OnDestroy();
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Enter:
		{
			m_IsEnter = true;
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null && (!(worldEntity is MonsterEntity) || !EntityManager.IsEntityDead(worldEntity.data.entityId)))
			{
				StoreManager.GetStore<MapStore>().SetMythicalPetEntity(worldEntity);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnKibossEnterMapRange, VarList.Get() < worldEntity.data.entityId);
			}
			break;
		}
		case WorldInteractActionInvoker.InteractReason.Leave:
			if (!IsPlayerStillInMapDisplayRange())
			{
				m_IsEnter = false;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnKibossExitMapRange);
				StoreManager.GetStore<MapStore>().SetMythicalPet(null);
			}
			break;
		}
	}

	private bool IsPlayerStillInMapDisplayRange()
	{
		if (Host == null)
		{
			return false;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return false;
		}
		if (worldEntity is MonsterEntity && EntityManager.IsEntityDead(worldEntity.data.entityId))
		{
			return false;
		}
		Entity entity = EntityManager.ControllingEntity?.entity;
		if (entity == null)
		{
			return false;
		}
		float num = Data.Range;
		if (num <= 0.01f && Data.Config != null)
		{
			num = Data.Config.interactRange;
		}
		if (num <= 0.01f)
		{
			return false;
		}
		Vector3 worldPosition = Host.GetWorldPosition();
		return (entity.transform.position - worldPosition).sqrMagnitude <= num * num;
	}
}
